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
public class frmTSOffEmployee : frmOK
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblEmployee")]
	private Label _lblEmployee;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDateSet")]
	private Label _lblDateSet;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbEmployee")]
	private ComboBox _cmbEmployee;

	[CompilerGenerated]
	[AccessedThroughProperty("picProfile")]
	private PictureBox _picProfile;

	[CompilerGenerated]
	[AccessedThroughProperty("picDefault")]
	private PictureBox _picDefault;

	[CompilerGenerated]
	[AccessedThroughProperty("btnSearchEmployee")]
	private ccSearchButton _btnSearchEmployee;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbDepartment")]
	private ComboBox _cmbDepartment;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDepartment")]
	private Label _lblDepartment;

	public DateTime datSetBegin;

	public DateTime datSetEnd;

	public int intPeriodMonth;

	public int intPeriodYear;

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

	internal virtual PictureBox picProfile
	{
		[CompilerGenerated]
		get
		{
			return _picProfile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_picProfile = value;
		}
	}

	internal virtual PictureBox picDefault
	{
		[CompilerGenerated]
		get
		{
			return _picDefault;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_picDefault = value;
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
			EventHandler value2 = cmbDepartment_SelectedValueChanged;
			ComboBox comboBox = _cmbDepartment;
			if (comboBox != null)
			{
				comboBox.SelectedValueChanged -= value2;
			}
			_cmbDepartment = value;
			comboBox = _cmbDepartment;
			if (comboBox != null)
			{
				comboBox.SelectedValueChanged += value2;
			}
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

	public frmTSOffEmployee()
	{
		Load += frmTSPayrollEmployee_Load;
		Activated += frmTSEmployee_Activated;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Payroll_App.frmTSEmployee));
		this._pnlData = new System.Windows.Forms.Panel();
		this._cmbDepartment = new System.Windows.Forms.ComboBox();
		this._btnSearchEmployee = new Payroll_App.ccSearchButton();
		this._picProfile = new System.Windows.Forms.PictureBox();
		this._picDefault = new System.Windows.Forms.PictureBox();
		this._cmbEmployee = new System.Windows.Forms.ComboBox();
		this._lblEmployee = new System.Windows.Forms.Label();
		this._lblDepartment = new System.Windows.Forms.Label();
		this._lblDateSet = new System.Windows.Forms.Label();
		this._pnlData.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._picProfile).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._picDefault).BeginInit();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(465, 204);
		this.btnOK.Margin = new System.Windows.Forms.Padding(4);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(521, 12);
		this.btnClose.Margin = new System.Windows.Forms.Padding(4);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(489, 12);
		this.btnMinimize.Margin = new System.Windows.Forms.Padding(4);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Margin = new System.Windows.Forms.Padding(4);
		this.btnTitle.Size = new System.Drawing.Size(469, 25);
		this.btnTitle.Text = "_";
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._cmbDepartment);
		this._pnlData.Controls.Add(this._btnSearchEmployee);
		this._pnlData.Controls.Add(this._picProfile);
		this._pnlData.Controls.Add(this._picDefault);
		this._pnlData.Controls.Add(this._cmbEmployee);
		this._pnlData.Controls.Add(this._lblEmployee);
		this._pnlData.Controls.Add(this._lblDepartment);
		this._pnlData.Location = new System.Drawing.Point(12, 97);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(533, 100);
		this._pnlData.TabIndex = 0;
		this._cmbDepartment.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbDepartment.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbDepartment.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbDepartment.DisplayMember = "name";
		this._cmbDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbDepartment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbDepartment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbDepartment.ForeColor = System.Drawing.Color.Black;
		this._cmbDepartment.Location = new System.Drawing.Point(132, 23);
		this._cmbDepartment.Name = "cmbDepartment";
		this._cmbDepartment.Size = new System.Drawing.Size(315, 23);
		this._cmbDepartment.TabIndex = 0;
		this._cmbDepartment.ValueMember = "code";
		this._btnSearchEmployee.BackColor = System.Drawing.Color.Transparent;
		this._btnSearchEmployee.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnSearchEmployee.BackgroundImage");
		this._btnSearchEmployee.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnSearchEmployee.FlatAppearance.BorderSize = 0;
		this._btnSearchEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnSearchEmployee.ForeColor = System.Drawing.Color.Black;
		this._btnSearchEmployee.Location = new System.Drawing.Point(102, 53);
		this._btnSearchEmployee.Name = "btnSearchEmployee";
		this._btnSearchEmployee.Size = new System.Drawing.Size(24, 24);
		this._btnSearchEmployee.TabIndex = 1;
		this._btnSearchEmployee.Text = "                                       &S";
		this._btnSearchEmployee.UseVisualStyleBackColor = false;
		this._picProfile.BackColor = System.Drawing.Color.White;
		this._picProfile.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._picProfile.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._picProfile.Location = new System.Drawing.Point(453, 20);
		this._picProfile.Name = "picProfile";
		this._picProfile.Size = new System.Drawing.Size(58, 58);
		this._picProfile.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this._picProfile.TabIndex = 387;
		this._picProfile.TabStop = false;
		this._picProfile.Visible = false;
		this._picDefault.BackColor = System.Drawing.Color.White;
		this._picDefault.BackgroundImage = Payroll_App.My.Resources.Resources.Worker;
		this._picDefault.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._picDefault.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._picDefault.Location = new System.Drawing.Point(453, 20);
		this._picDefault.Name = "picDefault";
		this._picDefault.Size = new System.Drawing.Size(58, 58);
		this._picDefault.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this._picDefault.TabIndex = 386;
		this._picDefault.TabStop = false;
		this._cmbEmployee.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbEmployee.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbEmployee.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbEmployee.DisplayMember = "name";
		this._cmbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbEmployee.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbEmployee.ForeColor = System.Drawing.Color.Black;
		this._cmbEmployee.Location = new System.Drawing.Point(132, 55);
		this._cmbEmployee.Name = "cmbEmployee";
		this._cmbEmployee.Size = new System.Drawing.Size(315, 23);
		this._cmbEmployee.TabIndex = 2;
		this._cmbEmployee.ValueMember = "code";
		this._lblEmployee.AutoSize = true;
		this._lblEmployee.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblEmployee.ForeColor = System.Drawing.Color.Black;
		this._lblEmployee.Location = new System.Drawing.Point(20, 58);
		this._lblEmployee.Name = "lblEmployee";
		this._lblEmployee.Size = new System.Drawing.Size(61, 15);
		this._lblEmployee.TabIndex = 83;
		this._lblEmployee.Text = "Employee";
		this._lblDepartment.BackColor = System.Drawing.Color.Transparent;
		this._lblDepartment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDepartment.ForeColor = System.Drawing.Color.Black;
		this._lblDepartment.Location = new System.Drawing.Point(20, 23);
		this._lblDepartment.Name = "lblDepartment";
		this._lblDepartment.Size = new System.Drawing.Size(83, 22);
		this._lblDepartment.TabIndex = 166;
		this._lblDepartment.Text = "Department";
		this._lblDepartment.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblDateSet.BackColor = System.Drawing.Color.Black;
		this._lblDateSet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblDateSet.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDateSet.ForeColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._lblDateSet.Location = new System.Drawing.Point(12, 60);
		this._lblDateSet.Name = "lblDateSet";
		this._lblDateSet.Size = new System.Drawing.Size(250, 23);
		this._lblDateSet.TabIndex = 90;
		this._lblDateSet.Text = "September 20, 2017";
		this._lblDateSet.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(558, 240);
		base.Controls.Add(this._lblDateSet);
		base.Controls.Add(this._pnlData);
		base.Margin = new System.Windows.Forms.Padding(4);
		base.Name = "frmTSEmployee";
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this._pnlData, 0);
		base.Controls.SetChildIndex(this._lblDateSet, 0);
		this._pnlData.ResumeLayout(false);
		this._pnlData.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._picProfile).EndInit();
		((System.ComponentModel.ISupportInitialize)this._picDefault).EndInit();
		base.ResumeLayout(false);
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
		if (cmbEmployee.Items.Count > 0)
		{
			string left = strCurrentForm;
			if (Operators.CompareString(left, "OFF PAYROLL", TextCompare: false) == 0)
			{
				frmTSOffPayroll frmTSOffPayroll2 = new frmTSOffPayroll();
				frmTSOffPayroll2.strCurrentForm = "OFF PAYROLL";
				frmTSOffPayroll2.strAccessForm = "Transaction - Unofficial Payroll";
				frmTSOffPayroll2.datSetBegin = datSetBegin;
				frmTSOffPayroll2.datSetEnd = datSetEnd;
				frmTSOffPayroll2.intPeriodYear = intPeriodYear;
				frmTSOffPayroll2.intPeriodMonth = intPeriodMonth;
				frmTSOffPayroll2.intEmployeeCode = Conversions.ToInteger(cmbEmployee.SelectedValue);
				frmTSOffPayroll2.strEmployeeName = cmbEmployee.Text.Trim();
				Form Forms = frmTSOffPayroll2;
				ProcessForm(ref Forms, frmTSOffPayroll2.strAccessForm);
				frmTSOffPayroll2 = (frmTSOffPayroll)Forms;
			}
		}
		else
		{
			modMessages.NoSelectedRecordInfo();
		}
	}

	private void ProcessSearchEmployee()
	{
		frmSearchOffEmployeePeriod frmSearchOffEmployeePeriod2 = new frmSearchOffEmployeePeriod();
		frmSearchOffEmployeePeriod2.strCurrentForm = "EMPLOYEE";
		AddOwnedForm(frmSearchOffEmployeePeriod2);
		if (Operators.CompareString(modVariable.strShareUserAccessAllDepartment, "Y", TextCompare: false) == 0)
		{
			frmSearchOffEmployeePeriod2.strDepartmentCondition = "";
		}
		else
		{
			frmSearchOffEmployeePeriod2.strDepartmentCondition = modVariable.strShareUserAccessDepartmentCode;
		}
		frmSearchOffEmployeePeriod2.datStartDate = datSetBegin;
		frmSearchOffEmployeePeriod2.datEndDate = datSetEnd;
		frmSearchOffEmployeePeriod2.ShowDialog();
	}

	private void btnSearchEmployee_Click(object sender, EventArgs e)
	{
		ProcessSearchEmployee();
	}

	private void cmbDepartment_SelectedValueChanged(object sender, EventArgs e)
	{
		ComboBox o = cmbEmployee;
		modFunctions.FillEmployedDepartmentCombo("Employee", ref o, datSetBegin, datSetEnd, Conversions.ToInteger(cmbDepartment.SelectedValue), "", "U");
		cmbEmployee = o;
		if (cmbEmployee.Items.Count == 0)
		{
			PictureBox pictureBox = picProfile;
			PictureBox pictureBox2 = picDefault;
			modFunctions.SetEmployeePicture(0, ref pictureBox, ref pictureBox2);
			picDefault = pictureBox2;
			picProfile = pictureBox;
		}
	}

	private void cmbEmployee_SelectedValueChanged(object sender, EventArgs e)
	{
		int intEmployeeCode = Conversions.ToInteger(cmbEmployee.SelectedValue);
		PictureBox pictureBox = picProfile;
		PictureBox pictureBox2 = picDefault;
		modFunctions.SetEmployeePicture(intEmployeeCode, ref pictureBox, ref pictureBox2);
		picDefault = pictureBox2;
		picProfile = pictureBox;
	}

	private void frmTSPayrollEmployee_Load(object sender, EventArgs e)
	{
		ComboBox o;
		if (Operators.CompareString(modVariable.strShareUserAccessAllDepartment, "Y", TextCompare: false) == 0)
		{
			o = cmbDepartment;
			modFunctions.FillGlobalCombo("Department", ref o, "", "", "");
			cmbDepartment = o;
		}
		else
		{
			o = cmbDepartment;
			modFunctions.FillGlobalCombo("Department", ref o, " WHERE code IN " + modVariable.strShareUserAccessDepartmentCode, "", "");
			cmbDepartment = o;
		}
		o = cmbEmployee;
		modFunctions.FillEmployedDepartmentCombo("Employee", ref o, datSetBegin, datSetEnd, Conversions.ToInteger(cmbDepartment.SelectedValue), "", "U");
		cmbEmployee = o;
		string left = strCurrentForm;
		if (Operators.CompareString(left, "OFF PAYROLL", TextCompare: false) == 0)
		{
			btnTitle.Text = "UNOFFICIAL PAYROLL";
			lblDateSet.Text = Strings.Format(datSetBegin, "MMMM dd, yyyy") + " - " + Strings.Format(datSetEnd, "MMMM dd, yyyy");
		}
	}

	private void frmTSEmployee_Activated(object sender, EventArgs e)
	{
		if (Operators.CompareString(modVariable.strShareSearchCodeNumber, "", TextCompare: false) != 0)
		{
			cmbDepartment.SelectedValue = modVariable.strShareSearchEmployeeDepartmentCode;
			cmbEmployee.SelectedValue = modVariable.strShareSearchCodeNumber;
			modVariable.strShareSearchEmployeeDepartmentCode = "";
			modVariable.strShareSearchCodeNumber = "";
		}
	}
}
