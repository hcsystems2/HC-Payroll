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
public class frmRFBenefit : frmAUD
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblName")]
	private Label _lblName;

	[CompilerGenerated]
	[AccessedThroughProperty("txtName")]
	private ccTextBox _txtName;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCodeNumber")]
	private Label _lblCodeNumber;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCode")]
	private Label _lblCode;

	[CompilerGenerated]
	[AccessedThroughProperty("grpType")]
	private GroupBox _grpType;

	[CompilerGenerated]
	[AccessedThroughProperty("optOtherBenefit")]
	private RadioButton _optOtherBenefit;

	[CompilerGenerated]
	[AccessedThroughProperty("optLeave")]
	private RadioButton _optLeave;

	[CompilerGenerated]
	[AccessedThroughProperty("optInsurance")]
	private RadioButton _optInsurance;

	[CompilerGenerated]
	[AccessedThroughProperty("optDeMinimis")]
	private RadioButton _optDeMinimis;

	[CompilerGenerated]
	[AccessedThroughProperty("optOtherFormCompensation")]
	private RadioButton _optOtherFormCompensation;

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

	internal virtual Label lblName
	{
		[CompilerGenerated]
		get
		{
			return _lblName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblName = value;
		}
	}

	internal virtual ccTextBox txtName
	{
		[CompilerGenerated]
		get
		{
			return _txtName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtName = value;
		}
	}

	internal virtual Label lblCodeNumber
	{
		[CompilerGenerated]
		get
		{
			return _lblCodeNumber;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblCodeNumber = value;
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

	internal virtual RadioButton optOtherBenefit
	{
		[CompilerGenerated]
		get
		{
			return _optOtherBenefit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optOtherBenefit = value;
		}
	}

	internal virtual RadioButton optLeave
	{
		[CompilerGenerated]
		get
		{
			return _optLeave;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optLeave = value;
		}
	}

	internal virtual RadioButton optInsurance
	{
		[CompilerGenerated]
		get
		{
			return _optInsurance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optInsurance = value;
		}
	}

	internal virtual RadioButton optDeMinimis
	{
		[CompilerGenerated]
		get
		{
			return _optDeMinimis;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optDeMinimis = value;
		}
	}

	internal virtual RadioButton optOtherFormCompensation
	{
		[CompilerGenerated]
		get
		{
			return _optOtherFormCompensation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optOtherFormCompensation = value;
		}
	}

	public frmRFBenefit()
	{
		Load += frmRFDepartment_Load;
		Activated += frmRFBenefit_Activated;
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
		this._grpType = new System.Windows.Forms.GroupBox();
		this._optOtherFormCompensation = new System.Windows.Forms.RadioButton();
		this._optInsurance = new System.Windows.Forms.RadioButton();
		this._optDeMinimis = new System.Windows.Forms.RadioButton();
		this._optOtherBenefit = new System.Windows.Forms.RadioButton();
		this._optLeave = new System.Windows.Forms.RadioButton();
		this._lblName = new System.Windows.Forms.Label();
		this._txtName = new Payroll_App.ccTextBox();
		this._lblCodeNumber = new System.Windows.Forms.Label();
		this._lblCode = new System.Windows.Forms.Label();
		this._pnlData.SuspendLayout();
		this._grpType.SuspendLayout();
		base.SuspendLayout();
		this.btnAdd.FlatAppearance.BorderSize = 0;
		this.btnAdd.Location = new System.Drawing.Point(361, 269);
		this.btnUpdate.FlatAppearance.BorderSize = 0;
		this.btnUpdate.Location = new System.Drawing.Point(361, 269);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(424, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(394, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(376, 25);
		this.btnTitle.Text = "REFERENCE - BENEFIT";
		this.btnDelete.FlatAppearance.BorderSize = 0;
		this.btnDelete.Location = new System.Drawing.Point(12, 269);
		this.btnF2.FlatAppearance.BorderSize = 0;
		this.btnF2.Location = new System.Drawing.Point(309, 13);
		this.btnF5.FlatAppearance.BorderSize = 0;
		this.btnF5.Location = new System.Drawing.Point(216, 13);
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._grpType);
		this._pnlData.Controls.Add(this._lblName);
		this._pnlData.Controls.Add(this._txtName);
		this._pnlData.Controls.Add(this._lblCodeNumber);
		this._pnlData.Controls.Add(this._lblCode);
		this._pnlData.Location = new System.Drawing.Point(12, 65);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(429, 198);
		this._pnlData.TabIndex = 0;
		this._grpType.Controls.Add(this._optOtherFormCompensation);
		this._grpType.Controls.Add(this._optInsurance);
		this._grpType.Controls.Add(this._optDeMinimis);
		this._grpType.Controls.Add(this._optOtherBenefit);
		this._grpType.Controls.Add(this._optLeave);
		this._grpType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpType.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpType.Location = new System.Drawing.Point(19, 73);
		this._grpType.Name = "grpType";
		this._grpType.Size = new System.Drawing.Size(395, 107);
		this._grpType.TabIndex = 1;
		this._grpType.TabStop = false;
		this._grpType.Text = "Type Detail";
		this._optOtherFormCompensation.AutoSize = true;
		this._optOtherFormCompensation.Enabled = false;
		this._optOtherFormCompensation.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optOtherFormCompensation.ForeColor = System.Drawing.Color.Black;
		this._optOtherFormCompensation.Location = new System.Drawing.Point(150, 22);
		this._optOtherFormCompensation.Name = "optOtherFormCompensation";
		this._optOtherFormCompensation.Size = new System.Drawing.Size(242, 19);
		this._optOtherFormCompensation.TabIndex = 3;
		this._optOtherFormCompensation.Text = "Non-Taxable Other Form Compensation";
		this._optOtherFormCompensation.UseVisualStyleBackColor = true;
		this._optInsurance.AutoSize = true;
		this._optInsurance.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optInsurance.ForeColor = System.Drawing.Color.Black;
		this._optInsurance.Location = new System.Drawing.Point(15, 72);
		this._optInsurance.Name = "optInsurance";
		this._optInsurance.Size = new System.Drawing.Size(175, 19);
		this._optInsurance.TabIndex = 1;
		this._optInsurance.Text = "Health && Hospital Insurance";
		this._optInsurance.UseVisualStyleBackColor = true;
		this._optDeMinimis.AutoSize = true;
		this._optDeMinimis.Checked = true;
		this._optDeMinimis.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optDeMinimis.ForeColor = System.Drawing.Color.Black;
		this._optDeMinimis.Location = new System.Drawing.Point(15, 22);
		this._optDeMinimis.Name = "optDeMinimis";
		this._optDeMinimis.Size = new System.Drawing.Size(129, 19);
		this._optDeMinimis.TabIndex = 0;
		this._optDeMinimis.TabStop = true;
		this._optDeMinimis.Text = "De Minimis Benefit";
		this._optDeMinimis.UseVisualStyleBackColor = true;
		this._optOtherBenefit.AutoSize = true;
		this._optOtherBenefit.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optOtherBenefit.ForeColor = System.Drawing.Color.Black;
		this._optOtherBenefit.Location = new System.Drawing.Point(150, 47);
		this._optOtherBenefit.Name = "optOtherBenefit";
		this._optOtherBenefit.Size = new System.Drawing.Size(101, 19);
		this._optOtherBenefit.TabIndex = 4;
		this._optOtherBenefit.Text = "Other Benefit";
		this._optOtherBenefit.UseVisualStyleBackColor = true;
		this._optLeave.AutoSize = true;
		this._optLeave.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optLeave.ForeColor = System.Drawing.Color.Black;
		this._optLeave.Location = new System.Drawing.Point(15, 47);
		this._optLeave.Name = "optLeave";
		this._optLeave.Size = new System.Drawing.Size(57, 19);
		this._optLeave.TabIndex = 2;
		this._optLeave.Text = "Leave";
		this._optLeave.UseVisualStyleBackColor = true;
		this._lblName.AutoSize = true;
		this._lblName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblName.Location = new System.Drawing.Point(16, 48);
		this._lblName.Name = "lblName";
		this._lblName.Size = new System.Drawing.Size(40, 15);
		this._lblName.TabIndex = 83;
		this._lblName.Text = "Name";
		this._txtName.BackColor = System.Drawing.Color.White;
		this._txtName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtName.ForeColor = System.Drawing.Color.Black;
		this._txtName.Location = new System.Drawing.Point(62, 44);
		this._txtName.MaxLength = 50;
		this._txtName.Name = "txtName";
		this._txtName.Size = new System.Drawing.Size(319, 23);
		this._txtName.TabIndex = 0;
		this._lblCodeNumber.BackColor = System.Drawing.Color.White;
		this._lblCodeNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblCodeNumber.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCodeNumber.Location = new System.Drawing.Point(62, 12);
		this._lblCodeNumber.Name = "lblCodeNumber";
		this._lblCodeNumber.Size = new System.Drawing.Size(90, 23);
		this._lblCodeNumber.TabIndex = 84;
		this._lblCodeNumber.Text = "NEW";
		this._lblCodeNumber.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblCode.AutoSize = true;
		this._lblCode.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCode.Location = new System.Drawing.Point(16, 15);
		this._lblCode.Name = "lblCode";
		this._lblCode.Size = new System.Drawing.Size(35, 15);
		this._lblCode.TabIndex = 85;
		this._lblCode.Text = "Code";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(460, 307);
		base.Controls.Add(this._pnlData);
		base.Name = "frmRFBenefit";
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnF5, 0);
		base.Controls.SetChildIndex(this.btnF2, 0);
		base.Controls.SetChildIndex(this.btnUpdate, 0);
		base.Controls.SetChildIndex(this.btnAdd, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this.btnDelete, 0);
		base.Controls.SetChildIndex(this._pnlData, 0);
		this._pnlData.ResumeLayout(false);
		this._pnlData.PerformLayout();
		this._grpType.ResumeLayout(false);
		this._grpType.PerformLayout();
		base.ResumeLayout(false);
	}

	private void ClearInfo()
	{
		lblCodeNumber.Text = "NEW";
		txtName.Clear();
		optDeMinimis.Checked = true;
	}

	public override void PressF5()
	{
		ClearInfo();
		ModeAdd();
		txtName.Focus();
	}

	public override void AdditionalAdd()
	{
		grpType.Enabled = true;
	}

	public override void AdditionalEdit()
	{
		grpType.Enabled = true;
	}

	public override void ProcessAdd()
	{
		SqlConnection myConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		blnPass = true;
		ValidateData();
		if (!blnPass)
		{
			return;
		}
		myConnection.Open();
		sqlCommand.Connection = myConnection;
		sqlCommand.CommandText = "SELECT * FROM Benefit WHERE name = '" + txtName.Text.Trim() + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modMessages.ExistError("NAME");
			txtName.Focus();
			return;
		}
		sqlDataReader.Close();
		myConnection.Close();
		if (modMessages.AddMessage() == 1)
		{
			Enabled = false;
			myConnection.Open();
			sqlCommand.Connection = myConnection;
			SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
			sqlCommand.CommandText = "INSERT INTO Benefit (name, type) VALUES (@name, @type); SELECT SCOPE_IDENTITY()";
			sqlCommand.Parameters.AddWithValue("@name", txtName.Text.Trim());
			if (optDeMinimis.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@type", "D");
			}
			else if (optInsurance.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@type", "I");
			}
			else if (optLeave.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@type", "L");
			}
			else if (optOtherFormCompensation.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@type", "F");
			}
			else if (optOtherBenefit.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@type", "O");
			}
			lblCodeNumber.Text = Conversions.ToString(sqlCommand.ExecuteScalar());
			modFunctions.AddProcess(strAccessForm, 1, Conversions.ToDecimal(lblCodeNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneAddInfo();
			ModeEnable();
			ModeEdit();
			txtName.Focus();
		}
	}

	public override void ProcessDelete()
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
			sqlCommand.CommandText = "DELETE FROM Benefit WHERE code = @code";
			sqlCommand.Parameters.AddWithValue("@code", lblCodeNumber.Text.Trim());
			sqlCommand.ExecuteNonQuery();
			modFunctions.AddProcess(strAccessForm, 2, Conversions.ToDecimal(lblCodeNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneDeleteInfo();
			ClearInfo();
			ModeAdd();
			txtName.Focus();
		}
	}

	public override void ProcessUpdate()
	{
		SqlConnection myConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = myConnection;
		blnPass = true;
		ValidateData();
		if (!blnPass)
		{
			return;
		}
		myConnection.Open();
		sqlCommand.CommandText = "SELECT * FROM Benefit WHERE code <> " + lblCodeNumber.Text.Trim() + " AND name = '" + txtName.Text.Trim() + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modMessages.ExistError("NAME");
			txtName.Focus();
			return;
		}
		sqlDataReader.Close();
		myConnection.Close();
		if (modMessages.UpdateMessage() == 1)
		{
			Enabled = false;
			myConnection.Open();
			SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
			sqlCommand.CommandText = "UPDATE Benefit SET name = @name, type = @type WHERE code = @code";
			sqlCommand.Parameters.AddWithValue("@code", lblCodeNumber.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@name", txtName.Text.Trim());
			if (optDeMinimis.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@type", "D");
			}
			else if (optInsurance.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@type", "I");
			}
			else if (optLeave.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@type", "L");
			}
			else if (optOtherFormCompensation.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@type", "F");
			}
			else if (optOtherBenefit.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@type", "O");
			}
			sqlCommand.ExecuteNonQuery();
			modFunctions.AddProcess(strAccessForm, 3, Conversions.ToDecimal(lblCodeNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneUpdateInfo();
			txtName.Focus();
		}
	}

	private void ValidateData()
	{
		txtName.Text = Strings.Replace(txtName.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		string strFieldName = lblName.Text;
		ref bool reference = ref blnPass;
		TextBox o = txtName;
		modValidation.NotBlank(strFieldName, ref reference, ref o);
		txtName = (ccTextBox)o;
	}

	private void frmRFDepartment_Load(object sender, EventArgs e)
	{
		txtName.lblAssign = lblName;
	}

	private void frmRFBenefit_Activated(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		if (Operators.CompareString(modVariable.strShareSearchCodeNumber, "", TextCompare: false) != 0)
		{
			ModeEdit();
			ModeEnable();
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			sqlCommand.CommandText = "SELECT * FROM Benefit WHERE code = " + modVariable.strShareSearchCodeNumber;
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				lblCodeNumber.Text = Conversions.ToString(sqlDataReader.GetValue(0));
				txtName.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1)));
				object value = sqlDataReader.GetValue(2);
				if (Operators.ConditionalCompareObjectEqual(value, "D", TextCompare: false))
				{
					optDeMinimis.Checked = true;
				}
				else if (Operators.ConditionalCompareObjectEqual(value, "I", TextCompare: false))
				{
					optInsurance.Checked = true;
				}
				else if (Operators.ConditionalCompareObjectEqual(value, "L", TextCompare: false))
				{
					optLeave.Checked = true;
				}
				else if (Operators.ConditionalCompareObjectEqual(value, "F", TextCompare: false))
				{
					optOtherFormCompensation.Checked = true;
				}
				else if (Operators.ConditionalCompareObjectEqual(value, "O", TextCompare: false))
				{
					optOtherBenefit.Checked = true;
				}
			}
			sqlDataReader.Close();
			if (optOtherFormCompensation.Checked)
			{
				grpType.Enabled = false;
				btnDelete.Enabled = false;
				btnUpdate.Enabled = false;
			}
			if (Conversions.ToInteger(lblCodeNumber.Text) < 11)
			{
				grpType.Enabled = false;
				btnDelete.Enabled = false;
				btnUpdate.Enabled = false;
			}
			string[] array = new string[10] { "Table_Benefit_Detail", "Payroll_DeMinimis_Benefit", "Payroll_Insurance", "Payroll_Leave", "Payroll_Other_Benefit", "Payroll_Hidden_Benefit", "Off_Payroll_DeMinimis_Benefit", "Off_Payroll_Insurance", "Off_Payroll_Leave", "Off_Payroll_Other_Benefit" };
			int num = 0;
			do
			{
				if (btnDelete.Enabled)
				{
					sqlCommand.CommandText = "SELECT benefit_code FROM " + array[num] + " WHERE benefit_code = " + modVariable.strShareSearchCodeNumber;
					sqlDataReader = sqlCommand.ExecuteReader();
					if (sqlDataReader.Read())
					{
						grpType.Enabled = false;
						btnDelete.Enabled = false;
						sqlDataReader.Close();
						break;
					}
					sqlDataReader.Close();
				}
				num = checked(num + 1);
			}
			while (num <= 8);
			sqlConnection.Close();
			modVariable.strShareSearchCodeNumber = "";
			txtName.Focus();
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
				ProcessDelete();
			}
			modVariable.strShareFormAccess = "";
		}
	}
}
