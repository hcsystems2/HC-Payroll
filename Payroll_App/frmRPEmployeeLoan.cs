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
public class frmRPEmployeeLoan : frmOK
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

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
	[AccessedThroughProperty("optIndividualOutstandingLoanSummary")]
	private RadioButton _optIndividualOutstandingLoanSummary;

	[CompilerGenerated]
	[AccessedThroughProperty("optIndividualOutstandingLoanDetail")]
	private RadioButton _optIndividualOutstandingLoanDetail;

	[CompilerGenerated]
	[AccessedThroughProperty("optEmployeeOutstandingLoanSummary")]
	private RadioButton _optEmployeeOutstandingLoanSummary;

	[CompilerGenerated]
	[AccessedThroughProperty("btnSearchEmployee")]
	private ccSearchButton _btnSearchEmployee;

	[CompilerGenerated]
	[AccessedThroughProperty("optIndividualLoanDetail")]
	private RadioButton _optIndividualLoanDetail;

	[CompilerGenerated]
	[AccessedThroughProperty("grpLoan")]
	private GroupBox _grpLoan;

	[CompilerGenerated]
	[AccessedThroughProperty("optCompanyLoan")]
	private RadioButton _optCompanyLoan;

	[CompilerGenerated]
	[AccessedThroughProperty("optSSSLoan")]
	private RadioButton _optSSSLoan;

	[CompilerGenerated]
	[AccessedThroughProperty("optPagibigLoan")]
	private RadioButton _optPagibigLoan;

	[CompilerGenerated]
	[AccessedThroughProperty("optAll")]
	private RadioButton _optAll;

	private bool blnPass;

	private SqlDataAdapter myDAGrid;

	private DataSet myDSGrid;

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
			EventHandler value2 = cmbEmployee_SelectedIndexChanged;
			ComboBox comboBox = _cmbEmployee;
			if (comboBox != null)
			{
				comboBox.SelectedIndexChanged -= value2;
			}
			_cmbEmployee = value;
			comboBox = _cmbEmployee;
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

	internal virtual RadioButton optIndividualOutstandingLoanSummary
	{
		[CompilerGenerated]
		get
		{
			return _optIndividualOutstandingLoanSummary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optIndividualOutstandingLoanSummary_CheckedChanged;
			RadioButton radioButton = _optIndividualOutstandingLoanSummary;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optIndividualOutstandingLoanSummary = value;
			radioButton = _optIndividualOutstandingLoanSummary;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optIndividualOutstandingLoanDetail
	{
		[CompilerGenerated]
		get
		{
			return _optIndividualOutstandingLoanDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optIndividualOutstandingLoanDetail_CheckedChanged;
			RadioButton radioButton = _optIndividualOutstandingLoanDetail;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optIndividualOutstandingLoanDetail = value;
			radioButton = _optIndividualOutstandingLoanDetail;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optEmployeeOutstandingLoanSummary
	{
		[CompilerGenerated]
		get
		{
			return _optEmployeeOutstandingLoanSummary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optEmployeeOutstandingLoanSummary_CheckedChanged;
			RadioButton radioButton = _optEmployeeOutstandingLoanSummary;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optEmployeeOutstandingLoanSummary = value;
			radioButton = _optEmployeeOutstandingLoanSummary;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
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

	internal virtual RadioButton optIndividualLoanDetail
	{
		[CompilerGenerated]
		get
		{
			return _optIndividualLoanDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optIndividualLoanDetail_CheckedChanged;
			RadioButton radioButton = _optIndividualLoanDetail;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optIndividualLoanDetail = value;
			radioButton = _optIndividualLoanDetail;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpLoan
	{
		[CompilerGenerated]
		get
		{
			return _grpLoan;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpLoan = value;
		}
	}

	internal virtual RadioButton optCompanyLoan
	{
		[CompilerGenerated]
		get
		{
			return _optCompanyLoan;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optCompanyLoan = value;
		}
	}

	internal virtual RadioButton optSSSLoan
	{
		[CompilerGenerated]
		get
		{
			return _optSSSLoan;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optSSSLoan = value;
		}
	}

	internal virtual RadioButton optPagibigLoan
	{
		[CompilerGenerated]
		get
		{
			return _optPagibigLoan;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optPagibigLoan = value;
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

	public frmRPEmployeeLoan()
	{
		Load += frmRPEmployeeLoan_Load;
		Activated += frmRPEmployeeLoan_Activated;
		blnPass = true;
		myDAGrid = new SqlDataAdapter();
		myDSGrid = new DataSet();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Payroll_App.frmRPEmployeeLoan));
		this._pnlData = new System.Windows.Forms.Panel();
		this._btnSearchEmployee = new Payroll_App.ccSearchButton();
		this._lblEmployee = new System.Windows.Forms.Label();
		this._lblCodeData = new System.Windows.Forms.Label();
		this._cmbEmployee = new System.Windows.Forms.ComboBox();
		this._lblCode = new System.Windows.Forms.Label();
		this._grpEmployee = new System.Windows.Forms.GroupBox();
		this._optIndividualLoanDetail = new System.Windows.Forms.RadioButton();
		this._optIndividualOutstandingLoanSummary = new System.Windows.Forms.RadioButton();
		this._optIndividualOutstandingLoanDetail = new System.Windows.Forms.RadioButton();
		this._optEmployeeOutstandingLoanSummary = new System.Windows.Forms.RadioButton();
		this._grpLoan = new System.Windows.Forms.GroupBox();
		this._optCompanyLoan = new System.Windows.Forms.RadioButton();
		this._optSSSLoan = new System.Windows.Forms.RadioButton();
		this._optPagibigLoan = new System.Windows.Forms.RadioButton();
		this._optAll = new System.Windows.Forms.RadioButton();
		this._pnlData.SuspendLayout();
		this._grpEmployee.SuspendLayout();
		this._grpLoan.SuspendLayout();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(367, 249);
		this.btnOK.Margin = new System.Windows.Forms.Padding(4);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(423, 12);
		this.btnClose.Margin = new System.Windows.Forms.Padding(4);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(395, 12);
		this.btnMinimize.Margin = new System.Windows.Forms.Padding(4);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Margin = new System.Windows.Forms.Padding(4);
		this.btnTitle.Size = new System.Drawing.Size(375, 25);
		this.btnTitle.Text = " REPORT - EMPLOYEE LOAN";
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._grpLoan);
		this._pnlData.Controls.Add(this._btnSearchEmployee);
		this._pnlData.Controls.Add(this._lblEmployee);
		this._pnlData.Controls.Add(this._lblCodeData);
		this._pnlData.Controls.Add(this._cmbEmployee);
		this._pnlData.Controls.Add(this._lblCode);
		this._pnlData.Controls.Add(this._grpEmployee);
		this._pnlData.Location = new System.Drawing.Point(12, 63);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(435, 179);
		this._pnlData.TabIndex = 0;
		this._btnSearchEmployee.BackColor = System.Drawing.Color.Transparent;
		this._btnSearchEmployee.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnSearchEmployee.BackgroundImage");
		this._btnSearchEmployee.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnSearchEmployee.FlatAppearance.BorderSize = 0;
		this._btnSearchEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnSearchEmployee.ForeColor = System.Drawing.Color.Black;
		this._btnSearchEmployee.Location = new System.Drawing.Point(80, 141);
		this._btnSearchEmployee.Name = "btnSearchEmployee";
		this._btnSearchEmployee.Size = new System.Drawing.Size(24, 24);
		this._btnSearchEmployee.TabIndex = 2;
		this._btnSearchEmployee.Text = "                                       &S";
		this._btnSearchEmployee.UseVisualStyleBackColor = false;
		this._lblEmployee.BackColor = System.Drawing.Color.Transparent;
		this._lblEmployee.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblEmployee.ForeColor = System.Drawing.Color.Gray;
		this._lblEmployee.Location = new System.Drawing.Point(111, 119);
		this._lblEmployee.Name = "lblEmployee";
		this._lblEmployee.Size = new System.Drawing.Size(306, 21);
		this._lblEmployee.TabIndex = 404;
		this._lblEmployee.Text = "Employee";
		this._lblEmployee.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblCodeData.BackColor = System.Drawing.Color.White;
		this._lblCodeData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblCodeData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCodeData.ForeColor = System.Drawing.Color.Black;
		this._lblCodeData.Location = new System.Drawing.Point(15, 143);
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
		this._cmbEmployee.Location = new System.Drawing.Point(111, 143);
		this._cmbEmployee.Name = "cmbEmployee";
		this._cmbEmployee.Size = new System.Drawing.Size(306, 23);
		this._cmbEmployee.TabIndex = 3;
		this._cmbEmployee.ValueMember = "code";
		this._lblCode.BackColor = System.Drawing.Color.Transparent;
		this._lblCode.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCode.ForeColor = System.Drawing.Color.Black;
		this._lblCode.Location = new System.Drawing.Point(15, 119);
		this._lblCode.Name = "lblCode";
		this._lblCode.Size = new System.Drawing.Size(59, 21);
		this._lblCode.TabIndex = 406;
		this._lblCode.Text = "Code";
		this._lblCode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._grpEmployee.Controls.Add(this._optIndividualLoanDetail);
		this._grpEmployee.Controls.Add(this._optIndividualOutstandingLoanSummary);
		this._grpEmployee.Controls.Add(this._optIndividualOutstandingLoanDetail);
		this._grpEmployee.Controls.Add(this._optEmployeeOutstandingLoanSummary);
		this._grpEmployee.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpEmployee.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpEmployee.Location = new System.Drawing.Point(150, 3);
		this._grpEmployee.Name = "grpEmployee";
		this._grpEmployee.Size = new System.Drawing.Size(267, 109);
		this._grpEmployee.TabIndex = 1;
		this._grpEmployee.TabStop = false;
		this._grpEmployee.Text = "Type";
		this._optIndividualLoanDetail.AutoSize = true;
		this._optIndividualLoanDetail.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optIndividualLoanDetail.ForeColor = System.Drawing.Color.Black;
		this._optIndividualLoanDetail.Location = new System.Drawing.Point(12, 42);
		this._optIndividualLoanDetail.Name = "optIndividualLoanDetail";
		this._optIndividualLoanDetail.Size = new System.Drawing.Size(141, 19);
		this._optIndividualLoanDetail.TabIndex = 1;
		this._optIndividualLoanDetail.Text = "Individual Loan Detail";
		this._optIndividualLoanDetail.UseVisualStyleBackColor = true;
		this._optIndividualOutstandingLoanSummary.AutoSize = true;
		this._optIndividualOutstandingLoanSummary.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optIndividualOutstandingLoanSummary.ForeColor = System.Drawing.Color.Black;
		this._optIndividualOutstandingLoanSummary.Location = new System.Drawing.Point(12, 82);
		this._optIndividualOutstandingLoanSummary.Name = "optIndividualOutstandingLoanSummary";
		this._optIndividualOutstandingLoanSummary.Size = new System.Drawing.Size(231, 19);
		this._optIndividualOutstandingLoanSummary.TabIndex = 3;
		this._optIndividualOutstandingLoanSummary.Text = "Individual Outstanding Loan Summary";
		this._optIndividualOutstandingLoanSummary.UseVisualStyleBackColor = true;
		this._optIndividualOutstandingLoanDetail.AutoSize = true;
		this._optIndividualOutstandingLoanDetail.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optIndividualOutstandingLoanDetail.ForeColor = System.Drawing.Color.Black;
		this._optIndividualOutstandingLoanDetail.Location = new System.Drawing.Point(12, 62);
		this._optIndividualOutstandingLoanDetail.Name = "optIndividualOutstandingLoanDetail";
		this._optIndividualOutstandingLoanDetail.Size = new System.Drawing.Size(211, 19);
		this._optIndividualOutstandingLoanDetail.TabIndex = 2;
		this._optIndividualOutstandingLoanDetail.Text = "Individual Outstanding Loan Detail";
		this._optIndividualOutstandingLoanDetail.UseVisualStyleBackColor = true;
		this._optEmployeeOutstandingLoanSummary.AutoSize = true;
		this._optEmployeeOutstandingLoanSummary.Checked = true;
		this._optEmployeeOutstandingLoanSummary.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optEmployeeOutstandingLoanSummary.ForeColor = System.Drawing.Color.Black;
		this._optEmployeeOutstandingLoanSummary.Location = new System.Drawing.Point(12, 22);
		this._optEmployeeOutstandingLoanSummary.Name = "optEmployeeOutstandingLoanSummary";
		this._optEmployeeOutstandingLoanSummary.Size = new System.Drawing.Size(233, 19);
		this._optEmployeeOutstandingLoanSummary.TabIndex = 0;
		this._optEmployeeOutstandingLoanSummary.TabStop = true;
		this._optEmployeeOutstandingLoanSummary.Text = "Employee Outstanding Loan Summary";
		this._optEmployeeOutstandingLoanSummary.UseVisualStyleBackColor = true;
		this._grpLoan.Controls.Add(this._optCompanyLoan);
		this._grpLoan.Controls.Add(this._optSSSLoan);
		this._grpLoan.Controls.Add(this._optPagibigLoan);
		this._grpLoan.Controls.Add(this._optAll);
		this._grpLoan.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpLoan.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpLoan.Location = new System.Drawing.Point(15, 3);
		this._grpLoan.Name = "grpLoan";
		this._grpLoan.Size = new System.Drawing.Size(129, 109);
		this._grpLoan.TabIndex = 0;
		this._grpLoan.TabStop = false;
		this._grpLoan.Text = "Loan";
		this._optCompanyLoan.AutoSize = true;
		this._optCompanyLoan.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optCompanyLoan.ForeColor = System.Drawing.Color.Black;
		this._optCompanyLoan.Location = new System.Drawing.Point(12, 42);
		this._optCompanyLoan.Name = "optCompanyLoan";
		this._optCompanyLoan.Size = new System.Drawing.Size(105, 19);
		this._optCompanyLoan.TabIndex = 1;
		this._optCompanyLoan.Text = "Company Loan";
		this._optCompanyLoan.UseVisualStyleBackColor = true;
		this._optSSSLoan.AutoSize = true;
		this._optSSSLoan.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optSSSLoan.ForeColor = System.Drawing.Color.Black;
		this._optSSSLoan.Location = new System.Drawing.Point(12, 82);
		this._optSSSLoan.Name = "optSSSLoan";
		this._optSSSLoan.Size = new System.Drawing.Size(72, 19);
		this._optSSSLoan.TabIndex = 3;
		this._optSSSLoan.Text = "SSS Loan";
		this._optSSSLoan.UseVisualStyleBackColor = true;
		this._optPagibigLoan.AutoSize = true;
		this._optPagibigLoan.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optPagibigLoan.ForeColor = System.Drawing.Color.Black;
		this._optPagibigLoan.Location = new System.Drawing.Point(12, 62);
		this._optPagibigLoan.Name = "optPagibigLoan";
		this._optPagibigLoan.Size = new System.Drawing.Size(92, 19);
		this._optPagibigLoan.TabIndex = 2;
		this._optPagibigLoan.Text = "Pagibig Loan";
		this._optPagibigLoan.UseVisualStyleBackColor = true;
		this._optAll.AutoSize = true;
		this._optAll.Checked = true;
		this._optAll.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optAll.ForeColor = System.Drawing.Color.Black;
		this._optAll.Location = new System.Drawing.Point(12, 22);
		this._optAll.Name = "optAll";
		this._optAll.Size = new System.Drawing.Size(39, 19);
		this._optAll.TabIndex = 0;
		this._optAll.TabStop = true;
		this._optAll.Text = "All";
		this._optAll.UseVisualStyleBackColor = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(460, 285);
		base.Controls.Add(this._pnlData);
		base.Margin = new System.Windows.Forms.Padding(4);
		base.Name = "frmRPEmployeeLoan";
		base.Controls.SetChildIndex(this._pnlData, 0);
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		this._pnlData.ResumeLayout(false);
		this._grpEmployee.ResumeLayout(false);
		this._grpEmployee.PerformLayout();
		this._grpLoan.ResumeLayout(false);
		this._grpLoan.PerformLayout();
		base.ResumeLayout(false);
	}

	private void GridFill(string strThisSQL, string strThisSecondSQL, int intEmployeeCode, string strType, int intTableNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[2];
		DataColumn[] array2 = new DataColumn[4];
		DataColumn[] array3 = new DataColumn[1];
		if (Operators.CompareString(strType, "OUTSTANDING", TextCompare: false) == 0)
		{
			myDAGrid = new SqlDataAdapter("SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, gender, birthdate, civil_status, alias, phone, email, Province.name As province, City.name As city, street, emergency_name, emergency_relation, emergency_phone, emergency_address, tin, sss, philhealth, pagibig, unifed, national_id AS driver, picture_path FROM Employee INNER JOIN Province ON Employee.province = Province.code INNER JOIN City ON Employee.city = City.code", selectConnection);
			myDAGrid.Fill(myDSGrid, "Employee");
			array3[0] = myDSGrid.Tables[0].Columns["code"];
			myDSGrid.Tables[0].PrimaryKey = array3;
			myDAGrid = new SqlDataAdapter(strThisSQL, selectConnection);
			myDAGrid.Fill(myDSGrid, "Employee_Outstanding");
			array3[0] = myDSGrid.Tables[1].Columns["employee_code"];
			myDSGrid.Tables[1].PrimaryKey = array3;
		}
		else
		{
			myDAGrid = new SqlDataAdapter("SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, gender, birthdate, civil_status, alias, phone, email, Province.name As province, City.name As city, street, emergency_name, emergency_relation, emergency_phone, emergency_address, tin, sss, philhealth, pagibig, unifed, national_id AS driver, picture_path FROM Employee INNER JOIN Province ON Employee.province = Province.code INNER JOIN City ON Employee.city = City.code WHERE Employee.code = " + Conversions.ToString(intEmployeeCode), selectConnection);
			myDAGrid.Fill(myDSGrid, "Employee");
			array3[0] = myDSGrid.Tables[0].Columns["code"];
			myDSGrid.Tables[0].PrimaryKey = array3;
			myDAGrid = new SqlDataAdapter(strThisSQL, selectConnection);
			myDAGrid.Fill(myDSGrid, "Loan");
			array[0] = myDSGrid.Tables[1].Columns["loan_type"];
			array[1] = myDSGrid.Tables[1].Columns["form_no"];
			myDSGrid.Tables[1].PrimaryKey = array;
		}
		if (intTableNumber == 2)
		{
			myDAGrid = new SqlDataAdapter(strThisSecondSQL, selectConnection);
			myDAGrid.Fill(myDSGrid, "Payroll_Loan");
			array2[0] = myDSGrid.Tables[2].Columns["ref_code"];
			array2[1] = myDSGrid.Tables[2].Columns["loan_type"];
			array2[2] = myDSGrid.Tables[2].Columns["date_day"];
			array2[3] = myDSGrid.Tables[2].Columns["form_no"];
			myDSGrid.Tables[2].PrimaryKey = array2;
		}
	}

	private void GridDelete()
	{
		myDSGrid.Clear();
	}

	private int CheckFailPayslip(DateTime datFrom, DateTime datTo, double dblEmployeeCode)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT PaySlip.payslip_no FROM PaySlip INNER JOIN PaySlip_Detail ON PaySlip.payslip_no = PaySlip_Detail.payslip_no WHERE '" + Strings.Format(datFrom, "MM/dd/yyyy") + "' <= to_date And '" + Strings.Format(datTo, "MM/dd/yyyy") + "' >= from_date AND employee_code = " + Conversions.ToString(dblEmployeeCode);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		int result = ((!sqlDataReader.Read()) ? 1 : 0);
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public override void ProcessOK()
	{
		frmRPViewerReport frmRPViewerReport2 = new frmRPViewerReport();
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		string text = "";
		string text2 = "";
		int num = 0;
		string text3 = "";
		decimal num2 = 0m;
		int num3 = 0;
		_ = new object[2];
		blnPass = true;
		if (optAll.Checked)
		{
			if (optEmployeeOutstandingLoanSummary.Checked)
			{
				text = "SELECT employee_code, SUM(balance) AS balance, 0.0 AS amount_no_payslip FROM (SELECT employee_code, SUM(amount_loan - amount_paid) AS balance FROM Company_Loan WHERE status = 1 AND amount_loan <> amount_paid GROUP BY employee_code UNION SELECT employee_code, SUM(amount_loan + interest - amount_paid) AS balance FROM Pagibig_Loan WHERE status = 1 AND (amount_loan + interest) <> amount_paid GROUP BY employee_code UNION SELECT employee_code, SUM(amount_loan + interest - amount_paid) AS balance FROM SSS_Loan WHERE status = 1 AND (amount_loan + interest) <> amount_paid GROUP BY employee_code) AS Employee_Outstanding GROUP BY employee_code";
			}
			else if (optIndividualLoanDetail.Checked)
			{
				text2 = Conversions.ToString(Operators.ConcatenateObject("SELECT Payroll_Loan.ref_code, Payroll.period_month, Payroll.period_year, employee_code, date_day, loan_type, form_no, amount FROM Payroll_Loan INNER JOIN Payroll ON Payroll_Loan.ref_code = Payroll.ref_code WHERE Payroll.employee_code = ", cmbEmployee.SelectedValue));
				text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT 'C' AS loan_type, form_no, entry_date, employee_code, date_granted, remark, '' AS [type], '' AS reference_no, start_deduction, amount_loan, prior_deduction, 0 AS interest, amortization, amount_paid, status, 0.0 AS amount_no_payslip FROM Company_Loan WHERE (status = 1 OR status = 3) AND employee_code = ", cmbEmployee.SelectedValue), " UNION "), "SELECT 'P' AS loan_type, form_no, entry_date, employee_code, date_granted, '' AS remark, CASE [type] WHEN 'C' THEN 'Calamity Loan' WHEN 'R' THEN 'Regular' WHEN 'P' THEN 'Special Loan' END AS [type], reference_no, start_deduction, amount_loan, prior_deduction, interest, amortization, amount_paid, status, 0.0 AS amount_no_payslip FROM Pagibig_Loan WHERE (status = 1 OR status = 3) AND employee_code = "), cmbEmployee.SelectedValue), " UNION "), "SELECT 'S' AS loan_type, form_no, entry_date, employee_code, date_granted, '' AS remark, CASE [type] WHEN 'S' THEN 'Salary Loan' WHEN 'C' THEN 'Calamity Loan' WHEN 'E' THEN 'Educational Loan' WHEN 'M' THEN 'Emergency Loan' WHEN 'I' THEN 'Stock Investment Loan' END AS [type], reference_no, start_deduction, amount_loan, prior_deduction, interest, amortization, amount_paid, status, 0.0 AS amount_no_payslip FROM SSS_Loan WHERE (status = 1 OR status = 3) AND employee_code = "), cmbEmployee.SelectedValue));
			}
			else if (optIndividualOutstandingLoanDetail.Checked)
			{
				text2 = Conversions.ToString(Operators.ConcatenateObject("SELECT Payroll_Loan.ref_code,  Payroll.period_month, Payroll.period_year, employee_code, date_day, loan_type, form_no, amount FROM Payroll_Loan INNER JOIN Payroll ON Payroll_Loan.ref_code = Payroll.ref_code WHERE Payroll.employee_code = ", cmbEmployee.SelectedValue));
				text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT 'C' AS loan_type, form_no, entry_date, employee_code, date_granted, remark, '' AS [type], '' AS reference_no, start_deduction, amount_loan, prior_deduction, 0 AS interest, amortization, amount_paid, status, 0.0 AS amount_no_payslip FROM Company_Loan WHERE status = 1 AND amount_loan <> amount_paid AND employee_code = ", cmbEmployee.SelectedValue), " UNION "), "SELECT 'P' AS loan_type, form_no, entry_date, employee_code, date_granted, '' AS remark, CASE [type] WHEN 'C' THEN 'Calamity Loan' WHEN 'R' THEN 'Regular' WHEN 'P' THEN 'Special Loan' END AS [type], reference_no, start_deduction, amount_loan, prior_deduction, interest, amortization, amount_paid, status, 0.0 AS amount_no_payslip FROM Pagibig_Loan WHERE status = 1 AND (amount_loan + interest) <> amount_paid AND employee_code = "), cmbEmployee.SelectedValue), " UNION "), "SELECT 'S' AS loan_type, form_no, entry_date, employee_code, date_granted, '' AS remark, CASE [type] WHEN 'S' THEN 'Salary Loan' WHEN 'C' THEN 'Calamity Loan' WHEN 'E' THEN 'Educational Loan' WHEN 'M' THEN 'Emergency Loan' WHEN 'I' THEN 'Stock Investment Loan' END AS [type], reference_no, start_deduction, amount_loan, prior_deduction, interest, amortization, amount_paid, status, 0.0 AS amount_no_payslip FROM SSS_Loan WHERE status = 1 AND (amount_loan + interest) <> amount_paid AND employee_code = "), cmbEmployee.SelectedValue));
			}
			else if (optIndividualOutstandingLoanSummary.Checked)
			{
				text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT 'C' AS loan_type, form_no, entry_date, employee_code, date_granted, remark, '' AS [type], '' AS reference_no, start_deduction, amount_loan, prior_deduction, 0 AS interest, amortization, amount_paid, status, 0.0 AS amount_no_payslip FROM Company_Loan WHERE status = 1 AND amount_loan <> amount_paid AND employee_code = ", cmbEmployee.SelectedValue), " UNION "), "SELECT 'P' AS loan_type, form_no, entry_date, employee_code, date_granted, '' AS remark, CASE [type] WHEN 'C' THEN 'Calamity Loan' WHEN 'R' THEN 'Regular' WHEN 'P' THEN 'Special Loan' END AS [type], reference_no, start_deduction, amount_loan, prior_deduction, interest, amortization, amount_paid, status, 0.0 AS amount_no_payslip FROM Pagibig_Loan WHERE status = 1 AND (amount_loan + interest) <> amount_paid AND employee_code = "), cmbEmployee.SelectedValue), " UNION "), "SELECT 'S' AS loan_type, form_no, entry_date, employee_code, date_granted, '' AS remark, CASE [type] WHEN 'S' THEN 'Salary Loan' WHEN 'C' THEN 'Calamity Loan' WHEN 'E' THEN 'Educational Loan' WHEN 'M' THEN 'Emergency Loan' WHEN 'I' THEN 'Stock Investment Loan' END AS [type], reference_no, start_deduction, amount_loan, prior_deduction, interest, amortization, amount_paid, status, 0.0 AS amount_no_payslip FROM SSS_Loan WHERE status = 1 AND (amount_loan + interest) <> amount_paid AND employee_code = "), cmbEmployee.SelectedValue));
			}
		}
		else if (optCompanyLoan.Checked)
		{
			if (optEmployeeOutstandingLoanSummary.Checked)
			{
				text = "SELECT employee_code, SUM(amount_loan - amount_paid) AS balance, 0.0 AS amount_no_payslip FROM Company_Loan AS Employee_Outstanding WHERE status = 1 AND amount_loan <> amount_paid GROUP BY employee_code";
			}
			else if (optIndividualLoanDetail.Checked)
			{
				text2 = Conversions.ToString(Operators.ConcatenateObject("SELECT Payroll_Loan.ref_code,  Payroll.period_month, Payroll.period_year, employee_code, date_day, loan_type, form_no, amount FROM Payroll_Loan INNER JOIN Payroll ON Payroll_Loan.ref_code = Payroll.ref_code WHERE Payroll.employee_code = ", cmbEmployee.SelectedValue));
				text = Conversions.ToString(Operators.ConcatenateObject("SELECT 'C' AS loan_type, form_no, entry_date, employee_code, date_granted, remark, '' AS [type], '' AS reference_no, start_deduction, amount_loan, prior_deduction, 0 AS interest, amortization, amount_paid, status, 0.0 AS amount_no_payslip FROM Company_Loan WHERE (status = 1 OR status = 3) AND employee_code = ", cmbEmployee.SelectedValue));
			}
			else if (optIndividualOutstandingLoanDetail.Checked)
			{
				text2 = Conversions.ToString(Operators.ConcatenateObject("SELECT Payroll_Loan.ref_code,  Payroll.period_month, Payroll.period_year, employee_code, date_day, loan_type, form_no, amount FROM Payroll_Loan INNER JOIN Payroll ON Payroll_Loan.ref_code = Payroll.ref_code WHERE Payroll.employee_code = ", cmbEmployee.SelectedValue));
				text = Conversions.ToString(Operators.ConcatenateObject("SELECT 'C' AS loan_type, form_no, entry_date, employee_code, date_granted, remark, '' AS [type], '' AS reference_no, start_deduction, amount_loan, prior_deduction, 0 AS interest, amortization, amount_paid, 0.0 AS amount_no_payslip FROM Company_Loan WHERE status = 1 AND amount_loan <> amount_paid AND employee_code = ", cmbEmployee.SelectedValue));
			}
			else if (optIndividualOutstandingLoanSummary.Checked)
			{
				text = Conversions.ToString(Operators.ConcatenateObject("SELECT 'C' AS loan_type, form_no, entry_date, employee_code, date_granted, remark, '' AS [type], '' AS reference_no, start_deduction, amount_loan, prior_deduction, 0 AS interest, amortization, amount_paid, 0.0 AS amount_no_payslip FROM Company_Loan WHERE status = 1 AND amount_loan <> amount_paid AND employee_code = ", cmbEmployee.SelectedValue));
			}
		}
		else if (optPagibigLoan.Checked)
		{
			if (optEmployeeOutstandingLoanSummary.Checked)
			{
				text = "SELECT employee_code, SUM(amount_loan + interest - amount_paid) AS balance, 0.0 AS amount_no_payslip FROM Pagibig_Loan AS Employee_Outstanding WHERE status = 1 AND (amount_loan + interest) <> amount_paid GROUP BY employee_code";
			}
			else if (optIndividualLoanDetail.Checked)
			{
				text2 = Conversions.ToString(Operators.ConcatenateObject("SELECT Payroll_Loan.ref_code,  Payroll.period_month, Payroll.period_year, employee_code, date_day, loan_type, form_no, amount FROM Payroll_Loan INNER JOIN Payroll ON Payroll_Loan.ref_code = Payroll.ref_code WHERE Payroll.employee_code = ", cmbEmployee.SelectedValue));
				text = Conversions.ToString(Operators.ConcatenateObject("SELECT 'P' AS loan_type, form_no, entry_date, employee_code, date_granted, '' AS remark, CASE [type] WHEN 'C' THEN 'Calamity Loan' WHEN 'R' THEN 'Regular' WHEN 'P' THEN 'Special Loan' END AS [type], reference_no, start_deduction, amount_loan, prior_deduction, interest, amortization, amount_paid, status, 0.0 AS amount_no_payslip FROM Pagibig_Loan WHERE (status = 1 OR status = 3) AND employee_code = ", cmbEmployee.SelectedValue));
			}
			else if (optIndividualOutstandingLoanDetail.Checked)
			{
				text2 = Conversions.ToString(Operators.ConcatenateObject("SELECT Payroll_Loan.ref_code,  Payroll.period_month, Payroll.period_year, employee_code, date_day, loan_type, form_no, amount FROM Payroll_Loan INNER JOIN Payroll ON Payroll_Loan.ref_code = Payroll.ref_code WHERE Payroll.employee_code = ", cmbEmployee.SelectedValue));
				text = Conversions.ToString(Operators.ConcatenateObject("SELECT 'P' AS loan_type, form_no, entry_date, employee_code, date_granted, '' AS remark, CASE [type] WHEN 'C' THEN 'Calamity Loan' WHEN 'R' THEN 'Regular' WHEN 'P' THEN 'Special Loan' END AS [type], reference_no, start_deduction, amount_loan, prior_deduction, interest, amortization, amount_paid, 0.0 AS amount_no_payslip FROM Pagibig_Loan WHERE status = 1 AND (amount_loan + interest) <> amount_paid AND employee_code = ", cmbEmployee.SelectedValue));
			}
			else if (optIndividualOutstandingLoanSummary.Checked)
			{
				text = Conversions.ToString(Operators.ConcatenateObject("SELECT 'P' AS loan_type, form_no, entry_date, employee_code, date_granted, '' AS remark, CASE [type] WHEN 'C' THEN 'Calamity Loan' WHEN 'R' THEN 'Regular' WHEN 'P' THEN 'Special Loan' END AS [type], reference_no, start_deduction, amount_loan, prior_deduction, interest, amortization, amount_paid, 0.0 AS amount_no_payslip FROM Pagibig_Loan WHERE status = 1 AND (amount_loan + interest) <> amount_paid AND employee_code = ", cmbEmployee.SelectedValue));
			}
		}
		else if (optEmployeeOutstandingLoanSummary.Checked)
		{
			text = "SELECT employee_code, SUM(amount_loan + interest - amount_paid) AS balance, 0.0 AS amount_no_payslip FROM SSS_Loan AS Employee_Outstanding WHERE status = 1 AND (amount_loan + interest) <> amount_paid GROUP BY employee_code";
		}
		else if (optIndividualLoanDetail.Checked)
		{
			text2 = Conversions.ToString(Operators.ConcatenateObject("SELECT Payroll_Loan.ref_code,  Payroll.period_month, Payroll.period_year, employee_code, date_day, loan_type, form_no, amount FROM Payroll_Loan INNER JOIN Payroll ON Payroll_Loan.ref_code = Payroll.ref_code WHERE Payroll.employee_code = ", cmbEmployee.SelectedValue));
			text = Conversions.ToString(Operators.ConcatenateObject("SELECT 'S' AS loan_type, form_no, entry_date, employee_code, date_granted, '' AS remark, CASE [type] WHEN 'S' THEN 'Salary Loan' WHEN 'C' THEN 'Calamity Loan' WHEN 'E' THEN 'Educational Loan' WHEN 'M' THEN 'Emergency Loan' WHEN 'I' THEN 'Stock Investment Loan' END AS [type], reference_no, start_deduction, amount_loan, prior_deduction, interest, amortization, amount_paid, status, 0.0 AS amount_no_payslip FROM SSS_Loan WHERE (status = 1 OR status = 3) AND employee_code = ", cmbEmployee.SelectedValue));
		}
		else if (optIndividualOutstandingLoanDetail.Checked)
		{
			text2 = Conversions.ToString(Operators.ConcatenateObject("SELECT Payroll_Loan.ref_code,  Payroll.period_month, Payroll.period_year, employee_code, date_day, loan_type, form_no, amount FROM Payroll_Loan INNER JOIN Payroll ON Payroll_Loan.ref_code = Payroll.ref_code WHERE Payroll.employee_code = ", cmbEmployee.SelectedValue));
			text = Conversions.ToString(Operators.ConcatenateObject("SELECT 'S' AS loan_type, form_no, entry_date, employee_code, date_granted, '' AS remark, CASE [type] WHEN 'S' THEN 'Salary Loan' WHEN 'C' THEN 'Calamity Loan' WHEN 'E' THEN 'Educational Loan' WHEN 'M' THEN 'Emergency Loan' WHEN 'I' THEN 'Stock Investment Loan' END AS [type], reference_no, start_deduction, amount_loan, prior_deduction, interest, amortization, amount_paid, 0.0 AS amount_no_payslip FROM SSS_Loan WHERE status = 1 AND (amount_loan + interest) <> amount_paid AND employee_code = ", cmbEmployee.SelectedValue));
		}
		else if (optIndividualOutstandingLoanSummary.Checked)
		{
			text = Conversions.ToString(Operators.ConcatenateObject("SELECT 'S' AS loan_type, form_no, entry_date, employee_code, date_granted, '' AS remark, CASE [type] WHEN 'S' THEN 'Salary Loan' WHEN 'C' THEN 'Calamity Loan' WHEN 'E' THEN 'Educational Loan' WHEN 'M' THEN 'Emergency Loan' WHEN 'I' THEN 'Stock Investment Loan' END AS [type], reference_no, start_deduction, amount_loan, prior_deduction, interest, amortization, amount_paid, 0.0 AS amount_no_payslip FROM SSS_Loan WHERE status = 1 AND (amount_loan + interest) <> amount_paid AND employee_code = ", cmbEmployee.SelectedValue));
		}
		SqlDataReader sqlDataReader;
		if (optEmployeeOutstandingLoanSummary.Checked)
		{
			GridDelete();
			GridFill(text, "", Conversions.ToInteger(cmbEmployee.SelectedValue), "OUTSTANDING", 1);
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			DataRow[] array = myDSGrid.Tables["Employee_Outstanding"].Select("");
			foreach (DataRow dataRow in array)
			{
				num2 = 0m;
				if (optAll.Checked)
				{
					sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT Payroll_Loan.* FROM Payroll_Loan INNER JOIN Payroll ON Payroll_Loan.ref_code = Payroll.ref_code INNER JOIN Company_Loan ON Payroll_Loan.form_no = Company_Loan.form_no WHERE Company_Loan.status = 1 AND Payroll_Loan.loan_type = 'C' AND Payroll.employee_code = ", dataRow["employee_code"]), " UNION "), "SELECT Payroll_Loan.* FROM Payroll_Loan INNER JOIN Payroll ON Payroll_Loan.ref_code = Payroll.ref_code INNER JOIN Pagibig_Loan ON Payroll_Loan.form_no = Pagibig_Loan.form_no WHERE Pagibig_Loan.status = 1 AND Payroll_Loan.loan_type = 'P' AND Payroll.employee_code = "), dataRow["employee_code"]), " UNION "), "SELECT Payroll_Loan.* FROM Payroll_Loan INNER JOIN Payroll ON Payroll_Loan.ref_code = Payroll.ref_code INNER JOIN SSS_Loan ON Payroll_Loan.form_no = SSS_Loan.form_no WHERE SSS_Loan.status = 1 AND Payroll_Loan.loan_type = 'S' AND Payroll.employee_code = "), dataRow["employee_code"]));
				}
				else if (optCompanyLoan.Checked)
				{
					sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject("SELECT Payroll_Loan.* FROM Payroll_Loan INNER JOIN Payroll ON Payroll_Loan.ref_code = Payroll.ref_code INNER JOIN Company_Loan ON Payroll_Loan.form_no = Company_Loan.form_no WHERE Company_Loan.status = 1 AND Payroll_Loan.loan_type = 'C' AND Payroll.employee_code = ", dataRow["employee_code"]));
				}
				else if (optPagibigLoan.Checked)
				{
					sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject("SELECT Payroll_Loan.* FROM Payroll_Loan INNER JOIN Payroll ON Payroll_Loan.ref_code = Payroll.ref_code INNER JOIN Pagibig_Loan ON Payroll_Loan.form_no = Pagibig_Loan.form_no WHERE Pagibig_Loan.status = 1 AND Payroll_Loan.loan_type = 'P' AND Payroll.employee_code = ", dataRow["employee_code"]));
				}
				else
				{
					sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject("SELECT Payroll_Loan.* FROM Payroll_Loan INNER JOIN Payroll ON Payroll_Loan.ref_code = Payroll.ref_code INNER JOIN SSS_Loan ON Payroll_Loan.form_no = SSS_Loan.form_no WHERE SSS_Loan.status = 1 AND Payroll_Loan.loan_type = 'S' AND Payroll.employee_code = ", dataRow["employee_code"]));
				}
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					do
					{
						num3 = CheckFailPayslip(Conversions.ToDate(sqlDataReader.GetValue(1)), Conversions.ToDate(sqlDataReader.GetValue(1)), Conversions.ToDouble(dataRow["employee_code"]));
						if (num3 != 0 && num3 == 1)
						{
							num2 = Conversions.ToDecimal(Operators.AddObject(num2, sqlDataReader.GetValue(4)));
						}
					}
					while (sqlDataReader.Read());
				}
				else
				{
					num2 = 0m;
				}
				sqlDataReader.Close();
				if (decimal.Compare(num2, 0m) > 0)
				{
					dataRow["amount_no_payslip"] = Operators.AddObject(dataRow["amount_no_payslip"], num2);
				}
			}
			sqlConnection.Close();
		}
		else
		{
			GridDelete();
			if (optIndividualOutstandingLoanSummary.Checked)
			{
				GridFill(text, "", Conversions.ToInteger(cmbEmployee.SelectedValue), "LOAN", 1);
			}
			else
			{
				GridFill(text, text2, Conversions.ToInteger(cmbEmployee.SelectedValue), "LOAN", 2);
			}
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			DataRow[] array2 = myDSGrid.Tables["Loan"].Select("");
			foreach (DataRow dataRow in array2)
			{
				num2 = 0m;
				sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT * FROM Payroll_Loan INNER JOIN Payroll ON Payroll_Loan.ref_code = Payroll.ref_code WHERE employee_code = ", dataRow["employee_code"]), " AND form_no = "), dataRow["form_no"]), " AND loan_type = '"), dataRow["loan_type"]), "'"));
				sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.Read())
				{
					do
					{
						num3 = CheckFailPayslip(Conversions.ToDate(sqlDataReader.GetValue(1)), Conversions.ToDate(sqlDataReader.GetValue(1)), Conversions.ToDouble(dataRow["employee_code"]));
						if (num3 != 0 && num3 == 1)
						{
							num2 = Conversions.ToDecimal(Operators.AddObject(num2, sqlDataReader.GetValue(4)));
						}
					}
					while (sqlDataReader.Read());
				}
				else
				{
					num2 = 0m;
				}
				sqlDataReader.Close();
				if (decimal.Compare(num2, 0m) > 0)
				{
					dataRow["amount_no_payslip"] = Operators.AddObject(dataRow["amount_no_payslip"], num2);
				}
			}
			sqlConnection.Close();
		}
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = text;
		sqlDataReader = sqlCommand.ExecuteReader();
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
		num = Conversions.ToInteger(cmbEmployee.SelectedValue);
		if (blnPass)
		{
			frmRPViewerReport2.strReportForm = "frmRPEmployeeLoan";
			frmRPViewerReport2.strFormType = "REPORT";
			if (optAll.Checked)
			{
				text3 = " ";
			}
			else if (optCompanyLoan.Checked)
			{
				text3 = " Company ";
			}
			else
			{
				text3 = ((!optPagibigLoan.Checked) ? " SSS " : " Pagibig ");
			}
			if (optEmployeeOutstandingLoanSummary.Checked)
			{
				frmRPViewerReport2.strReportArraySql[0] = text;
				frmRPViewerReport2.strReportArrayTable[0] = "Employee_Outstanding";
				frmRPViewerReport2.strReportArraySql[1] = "SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, gender, birthdate, civil_status, alias, phone, email, Province.name As province, City.name AS city, street, emergency_name, emergency_relation, emergency_phone, emergency_address tin, sss, philhealth, pagibig, unifed, national_id AS  driver, picture_path FROM Employee INNER JOIN Province ON Employee.province = Province.code INNER JOIN City ON Employee.city = City.code ";
				frmRPViewerReport2.strReportArrayTable[1] = "Employee";
				frmRPViewerReport2.dblReportArrayNumber = 1m;
				frmRPViewerReport2.myPublicDS = myDSGrid;
				frmRPViewerReport2.strReportType = "Employee Outstanding Loan Summary";
				frmRPViewerReport2.strReportTitle = "Employee Outstanding " + text3 + " Loan Summary";
				frmRPViewerReport2.strReportSubTitle = "As of " + Strings.Format(DateAndTime.Now, "MMMM dd, yyyy");
				frmRPViewerReport2.blnNeedRunSQL = false;
			}
			else if (optIndividualLoanDetail.Checked)
			{
				frmRPViewerReport2.strReportArraySql[0] = text;
				frmRPViewerReport2.strReportArrayTable[0] = "Loan";
				frmRPViewerReport2.strReportArraySql[1] = text2;
				frmRPViewerReport2.strReportArrayTable[1] = "Payroll_Loan";
				frmRPViewerReport2.strReportArraySql[2] = "SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, gender, birthdate, civil_status, alias, phone, email, Province.name As province, City.name AS city, street, emergency_name, emergency_relation, emergency_phone, emergency_address, tin, sss, philhealth, pagibig, unifed, national_id AS  driver, picture_path FROM Employee INNER JOIN Province ON Employee.province = Province.code INNER JOIN City ON Employee.city = City.code WHERE Employee.code = " + Conversions.ToString(num);
				frmRPViewerReport2.strReportArrayTable[2] = "Employee";
				frmRPViewerReport2.dblReportArrayNumber = 2m;
				frmRPViewerReport2.myPublicDS = myDSGrid;
				frmRPViewerReport2.strReportType = "Individual Loan Detail";
				frmRPViewerReport2.strReportTitle = "Individual " + text3 + " Loan Detail";
				frmRPViewerReport2.strReportSubTitle = "As of " + Strings.Format(DateAndTime.Now, "MMMM dd, yyyy");
				frmRPViewerReport2.blnNeedRunSQL = false;
			}
			else if (optIndividualOutstandingLoanDetail.Checked)
			{
				frmRPViewerReport2.strReportArraySql[0] = text;
				frmRPViewerReport2.strReportArrayTable[0] = "Loan";
				frmRPViewerReport2.strReportArraySql[1] = text2;
				frmRPViewerReport2.strReportArrayTable[1] = "Payroll_Loan";
				frmRPViewerReport2.strReportArraySql[2] = "SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, gender, birthdate, civil_status, alias, phone, email, Province.name As province, City.name AS city, street, emergency_name, emergency_relation, emergency_phone, emergency_address, tin, sss, philhealth, pagibig, unifed, national_id AS  driver, picture_path FROM Employee INNER JOIN Province ON Employee.province = Province.code INNER JOIN City ON Employee.city = City.code WHERE Employee.code = " + Conversions.ToString(num);
				frmRPViewerReport2.strReportArrayTable[2] = "Employee";
				frmRPViewerReport2.dblReportArrayNumber = 2m;
				frmRPViewerReport2.myPublicDS = myDSGrid;
				frmRPViewerReport2.strReportType = "Individual Outstanding Loan Detail";
				frmRPViewerReport2.strReportTitle = "Individual Outstanding " + text3 + " Loan Detail";
				frmRPViewerReport2.strReportSubTitle = "As of " + Strings.Format(DateAndTime.Now, "MMMM dd, yyyy");
				frmRPViewerReport2.blnNeedRunSQL = false;
			}
			else if (optIndividualOutstandingLoanSummary.Checked)
			{
				frmRPViewerReport2.strReportArraySql[0] = text;
				frmRPViewerReport2.strReportArrayTable[0] = "Loan";
				frmRPViewerReport2.strReportArraySql[1] = "SELECT Employee.code, company_id, last_name, first_name, middle_name, suffix, gender, birthdate, civil_status, alias, phone, email, Province.name As province, City.name AS city, street, emergency_name, emergency_relation, emergency_phone, emergency_address, tin, sss, philhealth, pagibig, unifed, national_id AS  driver, picture_path FROM Employee INNER JOIN Province ON Employee.province = Province.code INNER JOIN City ON Employee.city = City.code WHERE Employee.code = " + Conversions.ToString(num);
				frmRPViewerReport2.strReportArrayTable[1] = "Employee";
				frmRPViewerReport2.dblReportArrayNumber = 1m;
				frmRPViewerReport2.myPublicDS = myDSGrid;
				frmRPViewerReport2.strReportType = "Individual Outstanding Loan Summary";
				frmRPViewerReport2.strReportTitle = "Individual Outstanding " + text3 + " Loan Summary";
				frmRPViewerReport2.strReportSubTitle = "As of " + Strings.Format(DateAndTime.Now, "MMMM dd, yyyy");
				frmRPViewerReport2.blnNeedRunSQL = false;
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

	private void cmbEmployee_SelectedIndexChanged(object sender, EventArgs e)
	{
		lblCodeData.Text = Conversions.ToString(cmbEmployee.SelectedValue);
	}

	private void frmRPEmployeeLoan_Load(object sender, EventArgs e)
	{
		ComboBox o = cmbEmployee;
		modFunctions.FillGlobalCombo("Employee", ref o, "", "", "");
		cmbEmployee = o;
	}

	private void frmRPEmployeeLoan_Activated(object sender, EventArgs e)
	{
		if (Operators.CompareString(modVariable.strShareSearchCodeNumber, "", TextCompare: false) != 0)
		{
			cmbEmployee.SelectedValue = modVariable.strShareSearchCodeNumber;
		}
	}

	private void optEmployeeOutstandingLoanSummary_CheckedChanged(object sender, EventArgs e)
	{
		if (optEmployeeOutstandingLoanSummary.Checked)
		{
			lblEmployee.ForeColor = Color.Gray;
			cmbEmployee.Enabled = false;
			btnSearchEmployee.Enabled = false;
		}
	}

	private void optIndividualLoanDetail_CheckedChanged(object sender, EventArgs e)
	{
		if (optIndividualLoanDetail.Checked)
		{
			lblEmployee.ForeColor = Color.Black;
			cmbEmployee.Enabled = true;
			btnSearchEmployee.Enabled = true;
		}
	}

	private void optIndividualOutstandingLoanDetail_CheckedChanged(object sender, EventArgs e)
	{
		if (optIndividualOutstandingLoanDetail.Checked)
		{
			lblEmployee.ForeColor = Color.Black;
			cmbEmployee.Enabled = true;
			btnSearchEmployee.Enabled = true;
		}
	}

	private void optIndividualOutstandingLoanSummary_CheckedChanged(object sender, EventArgs e)
	{
		if (optIndividualOutstandingLoanSummary.Checked)
		{
			lblEmployee.ForeColor = Color.Black;
			cmbEmployee.Enabled = true;
			btnSearchEmployee.Enabled = true;
		}
	}
}
