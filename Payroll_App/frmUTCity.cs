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
public class frmUTCity : frmAUD
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblProvince")]
	private Label _lblProvince;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbProvince")]
	private ComboBox _cmbProvince;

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

	internal virtual Label lblProvince
	{
		[CompilerGenerated]
		get
		{
			return _lblProvince;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblProvince = value;
		}
	}

	protected virtual ComboBox cmbProvince
	{
		[CompilerGenerated]
		get
		{
			return _cmbProvince;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbProvince = value;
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

	public frmUTCity()
	{
		Activated += frmRFCity_Activated;
		Load += frmUTCity_Load;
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
		this._lblProvince = new System.Windows.Forms.Label();
		this._cmbProvince = new System.Windows.Forms.ComboBox();
		this._lblName = new System.Windows.Forms.Label();
		this._txtName = new Payroll_App.ccTextBox();
		this._lblCodeNumber = new System.Windows.Forms.Label();
		this._lblCode = new System.Windows.Forms.Label();
		this._pnlData.SuspendLayout();
		base.SuspendLayout();
		this.btnAdd.FlatAppearance.BorderSize = 0;
		this.btnAdd.Location = new System.Drawing.Point(311, 189);
		this.btnAdd.TabIndex = 1;
		this.btnUpdate.FlatAppearance.BorderSize = 0;
		this.btnUpdate.Location = new System.Drawing.Point(311, 189);
		this.btnUpdate.TabIndex = 2;
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(367, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(337, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(319, 25);
		this.btnTitle.Text = "UTILITY - CITY";
		this.btnDelete.FlatAppearance.BorderSize = 0;
		this.btnDelete.Location = new System.Drawing.Point(12, 189);
		this.btnDelete.TabIndex = 3;
		this.btnF2.FlatAppearance.BorderSize = 0;
		this.btnF2.Location = new System.Drawing.Point(252, 13);
		this.btnF5.FlatAppearance.BorderSize = 0;
		this.btnF5.Location = new System.Drawing.Point(159, 13);
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._lblProvince);
		this._pnlData.Controls.Add(this._cmbProvince);
		this._pnlData.Controls.Add(this._lblName);
		this._pnlData.Controls.Add(this._txtName);
		this._pnlData.Controls.Add(this._lblCodeNumber);
		this._pnlData.Controls.Add(this._lblCode);
		this._pnlData.Location = new System.Drawing.Point(12, 65);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(379, 118);
		this._pnlData.TabIndex = 0;
		this._lblProvince.AutoSize = true;
		this._lblProvince.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblProvince.Location = new System.Drawing.Point(16, 79);
		this._lblProvince.Name = "lblProvince";
		this._lblProvince.Size = new System.Drawing.Size(54, 15);
		this._lblProvince.TabIndex = 90;
		this._lblProvince.Text = "Province";
		this._cmbProvince.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbProvince.DisplayMember = "name";
		this._cmbProvince.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbProvince.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbProvince.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbProvince.ForeColor = System.Drawing.Color.Black;
		this._cmbProvince.FormattingEnabled = true;
		this._cmbProvince.Location = new System.Drawing.Point(76, 76);
		this._cmbProvince.Name = "cmbProvince";
		this._cmbProvince.Size = new System.Drawing.Size(286, 23);
		this._cmbProvince.TabIndex = 1;
		this._cmbProvince.ValueMember = "code";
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
		this._txtName.Location = new System.Drawing.Point(76, 44);
		this._txtName.MaxLength = 35;
		this._txtName.Name = "txtName";
		this._txtName.Size = new System.Drawing.Size(286, 23);
		this._txtName.TabIndex = 0;
		this._lblCodeNumber.BackColor = System.Drawing.Color.White;
		this._lblCodeNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblCodeNumber.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCodeNumber.Location = new System.Drawing.Point(76, 12);
		this._lblCodeNumber.Name = "lblCodeNumber";
		this._lblCodeNumber.Size = new System.Drawing.Size(84, 23);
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
		base.ClientSize = new System.Drawing.Size(403, 226);
		base.Controls.Add(this._pnlData);
		base.Name = "frmUTCity";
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
		base.ResumeLayout(false);
	}

	public override void ModeAdd()
	{
		btnAdd.Visible = true;
		btnUpdate.Visible = false;
		btnDelete.Visible = false;
		AcceptButton = btnAdd;
	}

	public override void ModeEdit()
	{
		btnAdd.Visible = false;
		btnUpdate.Visible = true;
		btnDelete.Visible = true;
		AcceptButton = btnUpdate;
	}

	private void ClearInfo()
	{
		pnlData.Enabled = true;
		lblCodeNumber.Text = "NEW";
		txtName.Clear();
		cmbProvince.SelectedIndex = 0;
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
		sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject("SELECT * FROM City WHERE name='" + txtName.Text + "' AND province_code = ", cmbProvince.SelectedValue));
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modMessages.ExistError("CITY");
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
			sqlCommand.CommandText = "INSERT INTO City (name, province_code) VALUES (@name, @province_code); SELECT SCOPE_IDENTITY()";
			sqlCommand.Parameters.AddWithValue("@name", txtName.Text);
			sqlCommand.Parameters.AddWithValue("@province_code", Strings.Trim(Conversions.ToString(cmbProvince.SelectedValue)));
			sqlCommand.Transaction = mySQLTransaction;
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
			SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
			sqlCommand.Parameters.AddWithValue("@code", lblCodeNumber.Text.Trim());
			sqlCommand.Transaction = mySQLTransaction;
			sqlCommand.CommandText = "DELETE FROM City WHERE code = @code";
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
		sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT * FROM City WHERE code <> " + lblCodeNumber.Text.Trim() + " AND province_code = ", cmbProvince.SelectedValue), " AND name ='"), txtName.Text), "'"));
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modMessages.ExistError("CITY");
			return;
		}
		sqlDataReader.Close();
		myConnection.Close();
		if (modMessages.UpdateMessage() == 1)
		{
			Enabled = false;
			myConnection.Open();
			SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
			sqlCommand.CommandText = "UPDATE City SET name = @name, province_code = @province_code WHERE code = @code";
			sqlCommand.Parameters.AddWithValue("@code", lblCodeNumber.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@name", txtName.Text);
			sqlCommand.Parameters.AddWithValue("@province_code", Strings.Trim(Conversions.ToString(cmbProvince.SelectedValue)));
			sqlCommand.Transaction = mySQLTransaction;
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

	private void frmRFCity_Activated(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		if (Operators.CompareString(modVariable.strShareSearchCodeNumber, "", TextCompare: false) != 0)
		{
			ModeEdit();
			ModeEnable();
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			sqlCommand.CommandText = "SELECT * FROM City WHERE code = " + modVariable.strShareSearchCodeNumber;
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				lblCodeNumber.Text = Conversions.ToString(sqlDataReader.GetValue(0));
				txtName.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1)));
				cmbProvince.SelectedValue = RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(2));
			}
			sqlDataReader.Close();
			string[] array = new string[1] { "Employee" };
			string[] array2 = new string[1] { " WHERE city = " + modVariable.strShareSearchCodeNumber };
			int num = 0;
			do
			{
				if (btnDelete.Enabled)
				{
					sqlCommand.CommandText = "SELECT code FROM " + array[num] + array2[num];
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
			while (num <= 0);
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

	private void frmUTCity_Load(object sender, EventArgs e)
	{
		txtName.lblAssign = lblName;
		ComboBox o = cmbProvince;
		modFunctions.FillGlobalCombo("Province", ref o, "", "", "");
		cmbProvince = o;
		cmbProvince.SelectedIndex = 0;
	}
}
