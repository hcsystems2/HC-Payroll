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
public class frmRFEmployeeSalaryRateEdit : frmDialog
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("lblRegion")]
	private Label _lblRegion;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbRegion")]
	private ccCombo _cmbRegion;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbGrouping")]
	private ComboBox _cmbGrouping;

	[CompilerGenerated]
	[AccessedThroughProperty("txtCompanyPosition")]
	private ccTextBox _txtCompanyPosition;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbDepartment")]
	private ComboBox _cmbDepartment;

	[CompilerGenerated]
	[AccessedThroughProperty("lblGrouping")]
	private Label _lblGrouping;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCompanyPosition")]
	private Label _lblCompanyPosition;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDepartment")]
	private Label _lblDepartment;

	[CompilerGenerated]
	[AccessedThroughProperty("lblStatus")]
	private Label _lblStatus;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbStatus")]
	private ComboBox _cmbStatus;

	[CompilerGenerated]
	[AccessedThroughProperty("grpAccount")]
	private GroupBox _grpAccount;

	[CompilerGenerated]
	[AccessedThroughProperty("btnOK")]
	private Button _btnOK;

	public string strRegion;

	public int intDepartmentCode;

	public string strCompanyPosition;

	public int intGroupCode;

	public string strStatus;

	private bool blnPass;

	internal virtual Label lblRegion
	{
		[CompilerGenerated]
		get
		{
			return _lblRegion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblRegion = value;
		}
	}

	internal virtual ccCombo cmbRegion
	{
		[CompilerGenerated]
		get
		{
			return _cmbRegion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbRegion = value;
		}
	}

	internal virtual ComboBox cmbGrouping
	{
		[CompilerGenerated]
		get
		{
			return _cmbGrouping;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbGrouping = value;
		}
	}

	internal virtual ccTextBox txtCompanyPosition
	{
		[CompilerGenerated]
		get
		{
			return _txtCompanyPosition;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtCompanyPosition = value;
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

	internal virtual Label lblGrouping
	{
		[CompilerGenerated]
		get
		{
			return _lblGrouping;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblGrouping = value;
		}
	}

	internal virtual Label lblCompanyPosition
	{
		[CompilerGenerated]
		get
		{
			return _lblCompanyPosition;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblCompanyPosition = value;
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

	internal virtual ComboBox cmbStatus
	{
		[CompilerGenerated]
		get
		{
			return _cmbStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbStatus = value;
		}
	}

	internal virtual GroupBox grpAccount
	{
		[CompilerGenerated]
		get
		{
			return _grpAccount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpAccount = value;
		}
	}

	protected virtual Button btnOK
	{
		[CompilerGenerated]
		get
		{
			return _btnOK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnOK_Click;
			Button button = _btnOK;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnOK = value;
			button = _btnOK;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	public frmRFEmployeeSalaryRateEdit()
	{
		Load += frmRFEmployeeSalaryRateEdit_Load;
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
		this._lblRegion = new System.Windows.Forms.Label();
		this._cmbRegion = new Payroll_App.ccCombo();
		this._cmbGrouping = new System.Windows.Forms.ComboBox();
		this._txtCompanyPosition = new Payroll_App.ccTextBox();
		this._cmbDepartment = new System.Windows.Forms.ComboBox();
		this._lblGrouping = new System.Windows.Forms.Label();
		this._lblCompanyPosition = new System.Windows.Forms.Label();
		this._lblDepartment = new System.Windows.Forms.Label();
		this._lblStatus = new System.Windows.Forms.Label();
		this._cmbStatus = new System.Windows.Forms.ComboBox();
		this._grpAccount = new System.Windows.Forms.GroupBox();
		this._btnOK = new System.Windows.Forms.Button();
		this._grpAccount.SuspendLayout();
		base.SuspendLayout();
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(374, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(356, 25);
		this.btnTitle.Text = " PAYROLL - EMPLOYEE SALARY RATE INFO";
		this._lblRegion.BackColor = System.Drawing.Color.Transparent;
		this._lblRegion.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblRegion.ForeColor = System.Drawing.Color.Black;
		this._lblRegion.Location = new System.Drawing.Point(24, 31);
		this._lblRegion.Name = "lblRegion";
		this._lblRegion.Size = new System.Drawing.Size(50, 23);
		this._lblRegion.TabIndex = 124;
		this._lblRegion.Text = "Region";
		this._lblRegion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._cmbRegion.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbRegion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbRegion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbRegion.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbRegion.ForeColor = System.Drawing.Color.Black;
		this._cmbRegion.FormattingEnabled = true;
		this._cmbRegion.Items.AddRange(new object[17]
		{
			"I", "II", "III", "IV-A", "IV-B", "V", "VI", "VII", "VIII", "IX",
			"X", "XI", "XII", "XIII", "ARMM", "CAR", "NCR"
		});
		this._cmbRegion.Location = new System.Drawing.Point(139, 32);
		this._cmbRegion.Name = "cmbRegion";
		this._cmbRegion.Size = new System.Drawing.Size(75, 23);
		this._cmbRegion.TabIndex = 0;
		this._cmbGrouping.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbGrouping.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbGrouping.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbGrouping.DisplayMember = "name";
		this._cmbGrouping.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbGrouping.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbGrouping.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbGrouping.ForeColor = System.Drawing.Color.Black;
		this._cmbGrouping.Location = new System.Drawing.Point(139, 128);
		this._cmbGrouping.Name = "cmbGrouping";
		this._cmbGrouping.Size = new System.Drawing.Size(210, 23);
		this._cmbGrouping.TabIndex = 3;
		this._cmbGrouping.ValueMember = "code";
		this._txtCompanyPosition.BackColor = System.Drawing.Color.White;
		this._txtCompanyPosition.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtCompanyPosition.ForeColor = System.Drawing.Color.Black;
		this._txtCompanyPosition.Location = new System.Drawing.Point(139, 96);
		this._txtCompanyPosition.MaxLength = 40;
		this._txtCompanyPosition.Name = "txtCompanyPosition";
		this._txtCompanyPosition.Size = new System.Drawing.Size(210, 23);
		this._txtCompanyPosition.TabIndex = 2;
		this._cmbDepartment.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbDepartment.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbDepartment.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbDepartment.DisplayMember = "name";
		this._cmbDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbDepartment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbDepartment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbDepartment.ForeColor = System.Drawing.Color.Black;
		this._cmbDepartment.Location = new System.Drawing.Point(139, 64);
		this._cmbDepartment.Name = "cmbDepartment";
		this._cmbDepartment.Size = new System.Drawing.Size(210, 23);
		this._cmbDepartment.TabIndex = 1;
		this._cmbDepartment.ValueMember = "code";
		this._lblGrouping.BackColor = System.Drawing.Color.Transparent;
		this._lblGrouping.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblGrouping.ForeColor = System.Drawing.Color.Black;
		this._lblGrouping.Location = new System.Drawing.Point(24, 128);
		this._lblGrouping.Name = "lblGrouping";
		this._lblGrouping.Size = new System.Drawing.Size(85, 23);
		this._lblGrouping.TabIndex = 123;
		this._lblGrouping.Text = "Grouping";
		this._lblGrouping.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblCompanyPosition.BackColor = System.Drawing.Color.Transparent;
		this._lblCompanyPosition.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCompanyPosition.ForeColor = System.Drawing.Color.Black;
		this._lblCompanyPosition.Location = new System.Drawing.Point(24, 96);
		this._lblCompanyPosition.Name = "lblCompanyPosition";
		this._lblCompanyPosition.Size = new System.Drawing.Size(109, 23);
		this._lblCompanyPosition.TabIndex = 122;
		this._lblCompanyPosition.Text = "Company Position";
		this._lblCompanyPosition.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblDepartment.BackColor = System.Drawing.Color.Transparent;
		this._lblDepartment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDepartment.ForeColor = System.Drawing.Color.Black;
		this._lblDepartment.Location = new System.Drawing.Point(24, 64);
		this._lblDepartment.Name = "lblDepartment";
		this._lblDepartment.Size = new System.Drawing.Size(75, 23);
		this._lblDepartment.TabIndex = 121;
		this._lblDepartment.Text = "Department";
		this._lblDepartment.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblStatus.BackColor = System.Drawing.Color.Transparent;
		this._lblStatus.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblStatus.ForeColor = System.Drawing.Color.Black;
		this._lblStatus.Location = new System.Drawing.Point(24, 163);
		this._lblStatus.Name = "lblStatus";
		this._lblStatus.Size = new System.Drawing.Size(85, 23);
		this._lblStatus.TabIndex = 125;
		this._lblStatus.Text = "Status";
		this._lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._cmbStatus.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbStatus.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbStatus.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbStatus.DisplayMember = "name";
		this._cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbStatus.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbStatus.ForeColor = System.Drawing.Color.Black;
		this._cmbStatus.Items.AddRange(new object[6] { "Regular", "Casual", "Contractual/Project-Based", "Seasonal", "Probationary", "Apprentices/Learners" });
		this._cmbStatus.Location = new System.Drawing.Point(139, 160);
		this._cmbStatus.Name = "cmbStatus";
		this._cmbStatus.Size = new System.Drawing.Size(210, 23);
		this._cmbStatus.TabIndex = 4;
		this._cmbStatus.ValueMember = "code";
		this._grpAccount.Controls.Add(this._cmbStatus);
		this._grpAccount.Controls.Add(this._cmbRegion);
		this._grpAccount.Controls.Add(this._lblStatus);
		this._grpAccount.Controls.Add(this._lblDepartment);
		this._grpAccount.Controls.Add(this._lblRegion);
		this._grpAccount.Controls.Add(this._lblCompanyPosition);
		this._grpAccount.Controls.Add(this._lblGrouping);
		this._grpAccount.Controls.Add(this._cmbGrouping);
		this._grpAccount.Controls.Add(this._cmbDepartment);
		this._grpAccount.Controls.Add(this._txtCompanyPosition);
		this._grpAccount.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpAccount.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpAccount.Location = new System.Drawing.Point(12, 64);
		this._grpAccount.Name = "grpAccount";
		this._grpAccount.Size = new System.Drawing.Size(386, 201);
		this._grpAccount.TabIndex = 0;
		this._grpAccount.TabStop = false;
		this._grpAccount.Text = "Employee Detail";
		this._btnOK.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnOK.FlatAppearance.BorderSize = 0;
		this._btnOK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnOK.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnOK.ForeColor = System.Drawing.Color.Black;
		this._btnOK.Location = new System.Drawing.Point(318, 271);
		this._btnOK.Name = "btnOK";
		this._btnOK.Size = new System.Drawing.Size(80, 25);
		this._btnOK.TabIndex = 76;
		this._btnOK.Text = "&OK";
		this._btnOK.UseVisualStyleBackColor = false;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(410, 305);
		base.Controls.Add(this._btnOK);
		base.Controls.Add(this._grpAccount);
		base.Name = "frmRFEmployeeSalaryRateEdit";
		base.Controls.SetChildIndex(this._grpAccount, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this._btnOK, 0);
		this._grpAccount.ResumeLayout(false);
		this._grpAccount.PerformLayout();
		base.ResumeLayout(false);
	}

	private void ProcessOK()
	{
		blnPass = true;
		txtCompanyPosition.Text = Strings.Replace(txtCompanyPosition.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		string strFieldName = lblCompanyPosition.Text;
		ref bool reference = ref blnPass;
		TextBox o = txtCompanyPosition;
		modValidation.NotBlank(strFieldName, ref reference, ref o);
		txtCompanyPosition = (ccTextBox)o;
		if (blnPass)
		{
			modVariable.strShareEmpRegion = cmbRegion.Text.Trim();
			modVariable.intShareEmpDepartmentCode = Conversions.ToInteger(cmbDepartment.SelectedValue);
			modVariable.strShareEmpDepartmentName = cmbDepartment.Text.Trim();
			modVariable.strShareEmpCompanyPosition = txtCompanyPosition.Text.Trim();
			modVariable.intShareEmpGroupCode = Conversions.ToInteger(cmbGrouping.SelectedValue);
			modVariable.strShareEmpGroupName = cmbGrouping.Text.Trim();
			modVariable.strShareEmpStatus = cmbStatus.Text.Trim();
			modVariable.blnShareEmpSalaryEdit = true;
			Close();
		}
		else
		{
			modVariable.blnShareEmpSalaryEdit = false;
		}
	}

	private void frmRFEmployeeSalaryRateEdit_Load(object sender, EventArgs e)
	{
		modVariable.blnShareEmpSalaryEdit = false;
		txtCompanyPosition.lblAssign = lblCompanyPosition;
		ComboBox o = cmbDepartment;
		modFunctions.FillGlobalCombo("Department", ref o, "", "", "");
		cmbDepartment = o;
		o = cmbGrouping;
		modFunctions.FillGlobalCombo("Grouping", ref o, "", "", "");
		cmbGrouping = o;
		cmbRegion.Text = modVariable.strShareEmpRegion;
		cmbDepartment.SelectedValue = modVariable.intShareEmpDepartmentCode;
		txtCompanyPosition.Text = modVariable.strShareEmpCompanyPosition;
		cmbGrouping.SelectedValue = modVariable.intShareEmpGroupCode;
		cmbStatus.Text = modVariable.strShareEmpStatus;
		cmbRegion.Focus();
	}

	private void btnOK_Click(object sender, EventArgs e)
	{
		ProcessOK();
	}
}
