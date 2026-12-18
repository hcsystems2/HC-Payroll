using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Payroll_App;

[DesignerGenerated]
public class frmRFTableWithholdingTaxType : frmOK
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblType")]
	private Label _lblType;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbType")]
	private ComboBox _cmbType;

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
			_cmbType = value;
		}
	}

	public frmRFTableWithholdingTaxType()
	{
		Load += frmRFTableWithholdingTaxType_Load;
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
		this._cmbType = new System.Windows.Forms.ComboBox();
		this._lblType = new System.Windows.Forms.Label();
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
		this.btnTitle.Text = "WITHHOLDING TAX";
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._cmbType);
		this._pnlData.Controls.Add(this._lblType);
		this._pnlData.Location = new System.Drawing.Point(12, 62);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(237, 49);
		this._pnlData.TabIndex = 0;
		this._cmbType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbType.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbType.ForeColor = System.Drawing.Color.Black;
		this._cmbType.Items.AddRange(new object[3] { "Weekly", "Semi-Monthly", "Monthly" });
		this._cmbType.Location = new System.Drawing.Point(61, 13);
		this._cmbType.Name = "cmbType";
		this._cmbType.Size = new System.Drawing.Size(161, 23);
		this._cmbType.TabIndex = 116;
		this._lblType.AutoSize = true;
		this._lblType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblType.Location = new System.Drawing.Point(22, 16);
		this._lblType.Name = "lblType";
		this._lblType.Size = new System.Drawing.Size(33, 15);
		this._lblType.TabIndex = 83;
		this._lblType.Text = "Type";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(260, 154);
		base.Controls.Add(this._pnlData);
		base.Name = "frmRFTableWithholdingTaxType";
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
		string strTableName = "";
		string strTableNameDetail = "";
		string text = "";
		text = cmbType.Text;
		switch (cmbType.Text)
		{
		case "Weekly":
			strTableName = "Table_Withholding_Tax_Weekly";
			strTableNameDetail = "Table_Withholding_Tax_Weekly_Detail";
			break;
		case "Semi-Monthly":
			strTableName = "Table_Withholding_Tax_Semi";
			strTableNameDetail = "Table_Withholding_Tax_Semi_Detail";
			break;
		case "Monthly":
			strTableName = "Table_Withholding_Tax";
			strTableNameDetail = "Table_Withholding_Tax_Detail";
			break;
		}
		frmRFTableWithholdingTax frmRFTableWithholdingTax2 = new frmRFTableWithholdingTax();
		frmRFTableWithholdingTax2.strCurrentForm = "TABLE WITHHOLDING TAX";
		frmRFTableWithholdingTax2.strAccessForm = "Reference - Table Withholding Tax";
		frmRFTableWithholdingTax2.strTableName = strTableName;
		frmRFTableWithholdingTax2.strTableNameDetail = strTableNameDetail;
		frmRFTableWithholdingTax2.lblTypeSet.Text = text;
		Form Forms = frmRFTableWithholdingTax2;
		ProcessForm(ref Forms, frmRFTableWithholdingTax2.strAccessForm);
		frmRFTableWithholdingTax2 = (frmRFTableWithholdingTax)Forms;
	}

	private void frmRFTableWithholdingTaxType_Load(object sender, EventArgs e)
	{
		cmbType.SelectedIndex = 0;
	}
}
