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
public class frmRFAdjustment : frmAUD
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
	[AccessedThroughProperty("optOther")]
	private RadioButton _optOther;

	[CompilerGenerated]
	[AccessedThroughProperty("optAdvanceGovernmentDeduction")]
	private RadioButton _optAdvanceGovernmentDeduction;

	[CompilerGenerated]
	[AccessedThroughProperty("optIncludetoBasicSalary")]
	private RadioButton _optIncludetoBasicSalary;

	[CompilerGenerated]
	[AccessedThroughProperty("optAdvanceContribution")]
	private RadioButton _optAdvanceContribution;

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

	internal virtual RadioButton optOther
	{
		[CompilerGenerated]
		get
		{
			return _optOther;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optOther = value;
		}
	}

	internal virtual RadioButton optAdvanceGovernmentDeduction
	{
		[CompilerGenerated]
		get
		{
			return _optAdvanceGovernmentDeduction;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optAdvanceGovernmentDeduction = value;
		}
	}

	internal virtual RadioButton optIncludetoBasicSalary
	{
		[CompilerGenerated]
		get
		{
			return _optIncludetoBasicSalary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optIncludetoBasicSalary = value;
		}
	}

	internal virtual RadioButton optAdvanceContribution
	{
		[CompilerGenerated]
		get
		{
			return _optAdvanceContribution;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optAdvanceContribution = value;
		}
	}

	public frmRFAdjustment()
	{
		Load += frmRFAdjustment_Load;
		Activated += frmRFAdjustment_Activated;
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
		this._optAdvanceContribution = new System.Windows.Forms.RadioButton();
		this._optOther = new System.Windows.Forms.RadioButton();
		this._optAdvanceGovernmentDeduction = new System.Windows.Forms.RadioButton();
		this._optIncludetoBasicSalary = new System.Windows.Forms.RadioButton();
		this._lblName = new System.Windows.Forms.Label();
		this._txtName = new Payroll_App.ccTextBox();
		this._lblCodeNumber = new System.Windows.Forms.Label();
		this._lblCode = new System.Windows.Forms.Label();
		this._pnlData.SuspendLayout();
		this._grpType.SuspendLayout();
		base.SuspendLayout();
		this.btnAdd.FlatAppearance.BorderSize = 0;
		this.btnAdd.Location = new System.Drawing.Point(397, 236);
		this.btnUpdate.FlatAppearance.BorderSize = 0;
		this.btnUpdate.Location = new System.Drawing.Point(397, 236);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(454, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(424, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(406, 25);
		this.btnTitle.Text = "REFERENCE - ADJUSTMENT";
		this.btnDelete.FlatAppearance.BorderSize = 0;
		this.btnDelete.Location = new System.Drawing.Point(12, 236);
		this.btnF2.FlatAppearance.BorderSize = 0;
		this.btnF2.Location = new System.Drawing.Point(343, 13);
		this.btnF5.FlatAppearance.BorderSize = 0;
		this.btnF5.Location = new System.Drawing.Point(250, 13);
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._grpType);
		this._pnlData.Controls.Add(this._lblName);
		this._pnlData.Controls.Add(this._txtName);
		this._pnlData.Controls.Add(this._lblCodeNumber);
		this._pnlData.Controls.Add(this._lblCode);
		this._pnlData.Location = new System.Drawing.Point(12, 65);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(465, 165);
		this._pnlData.TabIndex = 0;
		this._grpType.Controls.Add(this._optAdvanceContribution);
		this._grpType.Controls.Add(this._optOther);
		this._grpType.Controls.Add(this._optAdvanceGovernmentDeduction);
		this._grpType.Controls.Add(this._optIncludetoBasicSalary);
		this._grpType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpType.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpType.Location = new System.Drawing.Point(62, 73);
		this._grpType.Name = "grpType";
		this._grpType.Size = new System.Drawing.Size(385, 77);
		this._grpType.TabIndex = 1;
		this._grpType.TabStop = false;
		this._grpType.Text = "Type Detail";
		this._optAdvanceContribution.AutoSize = true;
		this._optAdvanceContribution.Enabled = false;
		this._optAdvanceContribution.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optAdvanceContribution.ForeColor = System.Drawing.Color.Black;
		this._optAdvanceContribution.Location = new System.Drawing.Point(15, 22);
		this._optAdvanceContribution.Name = "optAdvanceContribution";
		this._optAdvanceContribution.Size = new System.Drawing.Size(144, 19);
		this._optAdvanceContribution.TabIndex = 0;
		this._optAdvanceContribution.Text = "Advance Contribution";
		this._optAdvanceContribution.UseVisualStyleBackColor = true;
		this._optOther.AutoSize = true;
		this._optOther.Checked = true;
		this._optOther.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optOther.ForeColor = System.Drawing.Color.Black;
		this._optOther.Location = new System.Drawing.Point(233, 47);
		this._optOther.Name = "optOther";
		this._optOther.Size = new System.Drawing.Size(58, 19);
		this._optOther.TabIndex = 3;
		this._optOther.TabStop = true;
		this._optOther.Text = "Other";
		this._optOther.UseVisualStyleBackColor = true;
		this._optAdvanceGovernmentDeduction.AutoSize = true;
		this._optAdvanceGovernmentDeduction.Enabled = false;
		this._optAdvanceGovernmentDeduction.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optAdvanceGovernmentDeduction.ForeColor = System.Drawing.Color.Black;
		this._optAdvanceGovernmentDeduction.Location = new System.Drawing.Point(15, 47);
		this._optAdvanceGovernmentDeduction.Name = "optAdvanceGovernmentDeduction";
		this._optAdvanceGovernmentDeduction.Size = new System.Drawing.Size(203, 19);
		this._optAdvanceGovernmentDeduction.TabIndex = 1;
		this._optAdvanceGovernmentDeduction.Text = "Advance Government Deduction";
		this._optAdvanceGovernmentDeduction.UseVisualStyleBackColor = true;
		this._optIncludetoBasicSalary.AutoSize = true;
		this._optIncludetoBasicSalary.Enabled = false;
		this._optIncludetoBasicSalary.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optIncludetoBasicSalary.ForeColor = System.Drawing.Color.Black;
		this._optIncludetoBasicSalary.Location = new System.Drawing.Point(233, 22);
		this._optIncludetoBasicSalary.Name = "optIncludetoBasicSalary";
		this._optIncludetoBasicSalary.Size = new System.Drawing.Size(141, 19);
		this._optIncludetoBasicSalary.TabIndex = 2;
		this._optIncludetoBasicSalary.Text = "Include in Basic Salary";
		this._optIncludetoBasicSalary.UseVisualStyleBackColor = true;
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
		this._txtName.Size = new System.Drawing.Size(385, 23);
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
		base.ClientSize = new System.Drawing.Size(490, 273);
		base.Controls.Add(this._pnlData);
		base.Name = "frmRFAdjustment";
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
		optOther.Checked = true;
	}

	public override void PressF5()
	{
		ClearInfo();
		ModeAdd();
		txtName.Focus();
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
		sqlCommand.CommandText = "SELECT * FROM Adjustment WHERE name = '" + txtName.Text.Trim() + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modMessages.ExistError("NAME");
			txtName.Focus();
			blnPass = false;
		}
		sqlDataReader.Close();
		sqlCommand.CommandText = "SELECT * FROM Adjustment WHERE name = '" + txtName.Text.Trim() + "'";
		SqlDataReader sqlDataReader2 = sqlCommand.ExecuteReader();
		if (sqlDataReader2.Read())
		{
			modMessages.ExistError("NAME");
			txtName.Focus();
			blnPass = false;
		}
		sqlDataReader2.Close();
		myConnection.Close();
		if (blnPass && modMessages.AddMessage() == 1)
		{
			Enabled = false;
			myConnection.Open();
			sqlCommand.Connection = myConnection;
			SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
			sqlCommand.CommandText = "INSERT INTO Adjustment (name, type) VALUES (@name, @type); SELECT SCOPE_IDENTITY()";
			sqlCommand.Parameters.AddWithValue("@name", txtName.Text.Trim());
			if (optOther.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@type", "O");
			}
			else if (optAdvanceGovernmentDeduction.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@type", "D");
			}
			else if (optIncludetoBasicSalary.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@type", "I");
			}
			else if (optAdvanceContribution.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@type", "C");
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
			sqlCommand.CommandText = "DELETE FROM Adjustment WHERE code = @code";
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
		sqlCommand.CommandText = "SELECT * FROM Adjustment WHERE code <> " + lblCodeNumber.Text.Trim() + " AND name = '" + txtName.Text.Trim() + "'";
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
			sqlCommand.CommandText = "UPDATE Adjustment SET name = @name, type = @type WHERE code = @code";
			sqlCommand.Parameters.AddWithValue("@code", lblCodeNumber.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@name", txtName.Text.Trim());
			if (optOther.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@type", "O");
			}
			else if (optAdvanceGovernmentDeduction.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@type", "D");
			}
			else if (optIncludetoBasicSalary.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@type", "I");
			}
			else if (optAdvanceContribution.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@type", "C");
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

	private void frmRFAdjustment_Load(object sender, EventArgs e)
	{
		txtName.lblAssign = lblName;
	}

	private void frmRFAdjustment_Activated(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		if (Operators.CompareString(modVariable.strShareSearchCodeNumber, "", TextCompare: false) != 0)
		{
			ModeEdit();
			ModeEnable();
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			sqlCommand.CommandText = "SELECT * FROM Adjustment WHERE code = " + modVariable.strShareSearchCodeNumber;
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				lblCodeNumber.Text = Conversions.ToString(sqlDataReader.GetValue(0));
				txtName.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1)));
				object value = sqlDataReader.GetValue(2);
				if (Operators.ConditionalCompareObjectEqual(value, "D", TextCompare: false))
				{
					optAdvanceGovernmentDeduction.Checked = true;
				}
				else if (Operators.ConditionalCompareObjectEqual(value, "I", TextCompare: false))
				{
					optIncludetoBasicSalary.Checked = true;
				}
				else if (Operators.ConditionalCompareObjectEqual(value, "O", TextCompare: false))
				{
					optOther.Checked = true;
				}
				else if (Operators.ConditionalCompareObjectEqual(value, "C", TextCompare: false))
				{
					optAdvanceContribution.Checked = true;
				}
			}
			sqlDataReader.Close();
			if (optIncludetoBasicSalary.Checked)
			{
				btnDelete.Enabled = false;
				btnUpdate.Enabled = false;
			}
			if (Conversions.ToDouble(lblCodeNumber.Text.Trim()) < 11.0)
			{
				btnDelete.Enabled = false;
				btnUpdate.Enabled = false;
			}
			string[] array = new string[2] { "Payroll_Adjustment", "Off_Payroll_Adjustment" };
			int num = 0;
			do
			{
				if (btnDelete.Enabled)
				{
					sqlCommand.CommandText = "SELECT adjustment_code FROM " + array[num] + " WHERE adjustment_code = " + modVariable.strShareSearchCodeNumber;
					sqlDataReader = sqlCommand.ExecuteReader();
					if (sqlDataReader.Read())
					{
						btnDelete.Enabled = false;
						sqlDataReader.Close();
						break;
					}
					sqlDataReader.Close();
				}
				num = checked(num + 1);
			}
			while (num <= 1);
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
