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
public class frmTSDate : frmOK
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDate")]
	private Label _lblDate;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpDate")]
	private DateTimePicker _dtpDate;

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

	public frmTSDate()
	{
		Load += frmTSDate_Load;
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
		this._lblDate = new System.Windows.Forms.Label();
		this._dtpDate = new System.Windows.Forms.DateTimePicker();
		this._pnlData.SuspendLayout();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(169, 117);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(224, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(195, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(176, 25);
		this.btnTitle.Text = "_";
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._lblDate);
		this._pnlData.Controls.Add(this._dtpDate);
		this._pnlData.Location = new System.Drawing.Point(12, 62);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(237, 49);
		this._pnlData.TabIndex = 0;
		this._lblDate.AutoSize = true;
		this._lblDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDate.Location = new System.Drawing.Point(22, 16);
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
		this._dtpDate.CustomFormat = "MMMM, yyyy";
		this._dtpDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpDate.Location = new System.Drawing.Point(66, 12);
		this._dtpDate.MinDate = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
		this._dtpDate.Name = "dtpDate";
		this._dtpDate.Size = new System.Drawing.Size(140, 23);
		this._dtpDate.TabIndex = 0;
		base.AcceptButton = this.btnOK;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(260, 154);
		base.Controls.Add(this._pnlData);
		base.Name = "frmTSDate";
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this._pnlData, 0);
		this._pnlData.ResumeLayout(false);
		this._pnlData.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void CheckTable(string strTableName, string strTable, string strCondition)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT * FROM " + strTable + strCondition;
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (!sqlDataReader.Read())
		{
			blnPass = false;
			modMessages.SetTableInfo(strTableName);
		}
		sqlDataReader.Close();
		sqlConnection.Close();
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
		DateTime datMonthStartSet = Conversions.ToDate(Strings.Format(Conversions.ToDate(Conversions.ToString(dtpDate.Value.Month) + "/01/" + Conversions.ToString(dtpDate.Value.Year)), "MM/dd/yyyy"));
		DateTime datMonthEndSet = Conversions.ToDate(Strings.Format(Conversions.ToDate(Conversions.ToString(dtpDate.Value.Month) + "/" + Conversions.ToString(DateTime.DaysInMonth(dtpDate.Value.Year, dtpDate.Value.Month)) + "/" + Conversions.ToString(dtpDate.Value.Year)), "MM/dd/yyyy"));
		switch (strCurrentForm)
		{
		case "COMPANY LOAN":
		{
			frmTSCompanyLoan frmTSCompanyLoan2 = new frmTSCompanyLoan();
			frmTSCompanyLoan2.strCurrentForm = "COMPANY LOAN";
			frmTSCompanyLoan2.strAccessForm = "Transaction - Company Loan";
			frmTSCompanyLoan2.datMonthStartSet = datMonthStartSet;
			frmTSCompanyLoan2.datMonthEndSet = datMonthEndSet;
			Form Forms = frmTSCompanyLoan2;
			ProcessForm(ref Forms, frmTSCompanyLoan2.strAccessForm);
			frmTSCompanyLoan2 = (frmTSCompanyLoan)Forms;
			break;
		}
		case "PAGIBIG LOAN":
		{
			frmTSPagibigLoan frmTSPagibigLoan2 = new frmTSPagibigLoan();
			frmTSPagibigLoan2.strCurrentForm = "PAGIBIG LOAN";
			frmTSPagibigLoan2.strAccessForm = "Transaction - Pagibig Loan";
			frmTSPagibigLoan2.datMonthStartSet = datMonthStartSet;
			frmTSPagibigLoan2.datMonthEndSet = datMonthEndSet;
			Form Forms = frmTSPagibigLoan2;
			ProcessForm(ref Forms, frmTSPagibigLoan2.strAccessForm);
			frmTSPagibigLoan2 = (frmTSPagibigLoan)Forms;
			break;
		}
		case "SSS LOAN":
		{
			frmTSSSSLoan frmTSSSSLoan2 = new frmTSSSSLoan();
			frmTSSSSLoan2.strCurrentForm = "SSS LOAN";
			frmTSSSSLoan2.strAccessForm = "Transaction - SSS Loan";
			frmTSSSSLoan2.datMonthStartSet = datMonthStartSet;
			frmTSSSSLoan2.datMonthEndSet = datMonthEndSet;
			Form Forms = frmTSSSSLoan2;
			ProcessForm(ref Forms, frmTSSSSLoan2.strAccessForm);
			frmTSSSSLoan2 = (frmTSSSSLoan)Forms;
			break;
		}
		}
	}

	private void frmTSDate_Load(object sender, EventArgs e)
	{
		switch (strCurrentForm)
		{
		case "COMPANY LOAN":
			btnTitle.Text = "COMPANY LOAN";
			break;
		case "PAGIBIG LOAN":
			btnTitle.Text = "PAGIBIG LOAN";
			break;
		case "SSS LOAN":
			btnTitle.Text = "SSS LOAN";
			break;
		case "MONTH RECORD":
			btnTitle.Text = "MONTH RECORD";
			break;
		}
	}
}
