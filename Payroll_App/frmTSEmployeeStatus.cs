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
public class frmTSEmployeeStatus : frmAUD
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblEmployee")]
	private Label _lblEmployee;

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
	[AccessedThroughProperty("lblStatus")]
	private Label _lblStatus;

	[CompilerGenerated]
	[AccessedThroughProperty("lblStatusData")]
	private Label _lblStatusData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblRemark")]
	private Label _lblRemark;

	[CompilerGenerated]
	[AccessedThroughProperty("txtRemark")]
	private ccTextBox _txtRemark;

	[CompilerGenerated]
	[AccessedThroughProperty("btnList")]
	private Button _btnList;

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

	internal virtual Label lblStatusData
	{
		[CompilerGenerated]
		get
		{
			return _lblStatusData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblStatusData = value;
		}
	}

	internal virtual Label lblRemark
	{
		[CompilerGenerated]
		get
		{
			return _lblRemark;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblRemark = value;
		}
	}

	internal virtual ccTextBox txtRemark
	{
		[CompilerGenerated]
		get
		{
			return _txtRemark;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtRemark = value;
		}
	}

	internal virtual Button btnList
	{
		[CompilerGenerated]
		get
		{
			return _btnList;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnList_Click;
			Button button = _btnList;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnList = value;
			button = _btnList;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	public frmTSEmployeeStatus()
	{
		Load += frmTSEmployeeStatus_Load;
		Activated += frmTSEmployeeStatus_Activated;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Payroll_App.frmTSEmployeeStatus));
		this._pnlData = new System.Windows.Forms.Panel();
		this._btnList = new System.Windows.Forms.Button();
		this._txtRemark = new Payroll_App.ccTextBox();
		this._lblRemark = new System.Windows.Forms.Label();
		this._lblStatus = new System.Windows.Forms.Label();
		this._lblStatusData = new System.Windows.Forms.Label();
		this._btnSearchEmployee = new Payroll_App.ccSearchButton();
		this._picProfile = new System.Windows.Forms.PictureBox();
		this._picDefault = new System.Windows.Forms.PictureBox();
		this._cmbEmployee = new System.Windows.Forms.ComboBox();
		this._lblEmployee = new System.Windows.Forms.Label();
		this._pnlData.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._picProfile).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._picDefault).BeginInit();
		base.SuspendLayout();
		this.btnAdd.FlatAppearance.BorderSize = 0;
		this.btnAdd.Location = new System.Drawing.Point(463, 206);
		this.btnAdd.Margin = new System.Windows.Forms.Padding(4);
		this.btnAdd.TabIndex = 1;
		this.btnAdd.Text = "&FREEZE";
		this.btnUpdate.FlatAppearance.BorderSize = 0;
		this.btnUpdate.Location = new System.Drawing.Point(10, 205);
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.TabStop = false;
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
		this.btnTitle.Text = "EMPLOYEE STATUS";
		this.btnDelete.Enabled = false;
		this.btnDelete.FlatAppearance.BorderSize = 0;
		this.btnDelete.Location = new System.Drawing.Point(12, 205);
		this.btnDelete.TabIndex = 2;
		this.btnDelete.Text = "&UNFREEZE";
		this.btnDelete.Visible = true;
		this.btnF2.FlatAppearance.BorderSize = 0;
		this.btnF2.Location = new System.Drawing.Point(400, 13);
		this.btnF2.Visible = false;
		this.btnF5.FlatAppearance.BorderSize = 0;
		this.btnF5.Location = new System.Drawing.Point(307, 13);
		this.btnF5.Visible = false;
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._btnList);
		this._pnlData.Controls.Add(this._txtRemark);
		this._pnlData.Controls.Add(this._lblRemark);
		this._pnlData.Controls.Add(this._lblStatus);
		this._pnlData.Controls.Add(this._lblStatusData);
		this._pnlData.Controls.Add(this._btnSearchEmployee);
		this._pnlData.Controls.Add(this._picProfile);
		this._pnlData.Controls.Add(this._picDefault);
		this._pnlData.Controls.Add(this._cmbEmployee);
		this._pnlData.Controls.Add(this._lblEmployee);
		this._pnlData.Location = new System.Drawing.Point(12, 65);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(533, 134);
		this._pnlData.TabIndex = 0;
		this._btnList.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnList.FlatAppearance.BorderSize = 0;
		this._btnList.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnList.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnList.Location = new System.Drawing.Point(453, 86);
		this._btnList.Name = "btnList";
		this._btnList.Size = new System.Drawing.Size(58, 23);
		this._btnList.TabIndex = 3;
		this._btnList.Text = "&LIST";
		this._btnList.UseVisualStyleBackColor = false;
		this._txtRemark.BackColor = System.Drawing.Color.White;
		this._txtRemark.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtRemark.ForeColor = System.Drawing.Color.Black;
		this._txtRemark.Location = new System.Drawing.Point(132, 86);
		this._txtRemark.MaxLength = 20;
		this._txtRemark.Name = "txtRemark";
		this._txtRemark.Size = new System.Drawing.Size(156, 23);
		this._txtRemark.TabIndex = 2;
		this._lblRemark.AutoSize = true;
		this._lblRemark.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblRemark.ForeColor = System.Drawing.Color.Black;
		this._lblRemark.Location = new System.Drawing.Point(20, 92);
		this._lblRemark.Name = "lblRemark";
		this._lblRemark.Size = new System.Drawing.Size(49, 15);
		this._lblRemark.TabIndex = 391;
		this._lblRemark.Text = "Remark";
		this._lblStatus.AutoSize = true;
		this._lblStatus.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblStatus.ForeColor = System.Drawing.Color.Black;
		this._lblStatus.Location = new System.Drawing.Point(20, 59);
		this._lblStatus.Name = "lblStatus";
		this._lblStatus.Size = new System.Drawing.Size(41, 15);
		this._lblStatus.TabIndex = 389;
		this._lblStatus.Text = "Status";
		this._lblStatusData.BackColor = System.Drawing.Color.White;
		this._lblStatusData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblStatusData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblStatusData.ForeColor = System.Drawing.Color.Black;
		this._lblStatusData.Location = new System.Drawing.Point(132, 54);
		this._lblStatusData.Name = "lblStatusData";
		this._lblStatusData.Size = new System.Drawing.Size(156, 23);
		this._lblStatusData.TabIndex = 388;
		this._lblStatusData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._btnSearchEmployee.BackColor = System.Drawing.Color.Transparent;
		this._btnSearchEmployee.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnSearchEmployee.BackgroundImage");
		this._btnSearchEmployee.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnSearchEmployee.FlatAppearance.BorderSize = 0;
		this._btnSearchEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnSearchEmployee.ForeColor = System.Drawing.Color.Black;
		this._btnSearchEmployee.Location = new System.Drawing.Point(102, 22);
		this._btnSearchEmployee.Name = "btnSearchEmployee";
		this._btnSearchEmployee.Size = new System.Drawing.Size(24, 24);
		this._btnSearchEmployee.TabIndex = 0;
		this._btnSearchEmployee.Text = "                                       &S";
		this._btnSearchEmployee.UseVisualStyleBackColor = false;
		this._picProfile.BackColor = System.Drawing.Color.White;
		this._picProfile.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._picProfile.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._picProfile.Location = new System.Drawing.Point(453, 22);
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
		this._picDefault.Location = new System.Drawing.Point(453, 22);
		this._picDefault.Name = "picDefault";
		this._picDefault.Size = new System.Drawing.Size(58, 58);
		this._picDefault.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this._picDefault.TabIndex = 386;
		this._picDefault.TabStop = false;
		this._cmbEmployee.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbEmployee.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbEmployee.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbEmployee.DisplayMember = "name";
		this._cmbEmployee.DropDownHeight = 200;
		this._cmbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbEmployee.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbEmployee.ForeColor = System.Drawing.Color.Black;
		this._cmbEmployee.IntegralHeight = false;
		this._cmbEmployee.Location = new System.Drawing.Point(132, 22);
		this._cmbEmployee.Name = "cmbEmployee";
		this._cmbEmployee.Size = new System.Drawing.Size(315, 23);
		this._cmbEmployee.TabIndex = 1;
		this._cmbEmployee.ValueMember = "code";
		this._lblEmployee.AutoSize = true;
		this._lblEmployee.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblEmployee.ForeColor = System.Drawing.Color.Black;
		this._lblEmployee.Location = new System.Drawing.Point(20, 24);
		this._lblEmployee.Name = "lblEmployee";
		this._lblEmployee.Size = new System.Drawing.Size(61, 15);
		this._lblEmployee.TabIndex = 83;
		this._lblEmployee.Text = "Employee";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(558, 240);
		base.Controls.Add(this._pnlData);
		base.Margin = new System.Windows.Forms.Padding(4);
		base.Name = "frmTSEmployeeStatus";
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnF5, 0);
		base.Controls.SetChildIndex(this.btnF2, 0);
		base.Controls.SetChildIndex(this.btnUpdate, 0);
		base.Controls.SetChildIndex(this.btnDelete, 0);
		base.Controls.SetChildIndex(this.btnAdd, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this._pnlData, 0);
		this._pnlData.ResumeLayout(false);
		this._pnlData.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._picProfile).EndInit();
		((System.ComponentModel.ISupportInitialize)this._picDefault).EndInit();
		base.ResumeLayout(false);
	}

	public override void ProcessAdd()
	{
		SqlConnection myConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		blnPass = true;
		txtRemark.Text = Strings.Replace(txtRemark.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		if (blnPass && modMessages.FreezeMessage() == 1)
		{
			Enabled = false;
			myConnection.Open();
			sqlCommand.Connection = myConnection;
			SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
			sqlCommand.CommandText = "INSERT Employee_Status (employee_code, status, remark) VALUES (@employee_code, @status, @remark)";
			sqlCommand.Parameters.AddWithValue("@employee_code", RuntimeHelpers.GetObjectValue(cmbEmployee.SelectedValue));
			sqlCommand.Parameters.AddWithValue("@status", 1);
			sqlCommand.Parameters.AddWithValue("@remark", txtRemark.Text.Trim());
			sqlCommand.ExecuteNonQuery();
			modFunctions.AddProcess(strAccessForm, 14, Conversions.ToDecimal(cmbEmployee.SelectedValue), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneFreezeInfo();
			lblStatusData.Text = "FREEZE";
			btnDelete.Enabled = true;
			btnAdd.Enabled = false;
			cmbEmployee.Focus();
		}
	}

	public override void ProcessDelete()
	{
		SqlConnection myConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		blnPass = true;
		if (blnPass && modMessages.UnFreezeMessage() == 1)
		{
			Enabled = false;
			myConnection.Open();
			sqlCommand.Connection = myConnection;
			SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
			sqlCommand.CommandText = "DELETE Employee_Status WHERE employee_code = @employee_code";
			sqlCommand.Parameters.AddWithValue("@employee_code", RuntimeHelpers.GetObjectValue(cmbEmployee.SelectedValue));
			sqlCommand.ExecuteNonQuery();
			modFunctions.AddProcess(strAccessForm, 15, Conversions.ToDecimal(cmbEmployee.SelectedValue), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneUnfreezeInfo();
			lblStatusData.Text = "";
			txtRemark.Clear();
			btnDelete.Enabled = false;
			btnAdd.Enabled = true;
			cmbEmployee.Focus();
		}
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

	private void cmbEmployee_SelectedValueChanged(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		int intEmployeeCode = Conversions.ToInteger(cmbEmployee.SelectedValue);
		PictureBox pictureBox = picProfile;
		PictureBox pictureBox2 = picDefault;
		modFunctions.SetEmployeePicture(intEmployeeCode, ref pictureBox, ref pictureBox2);
		picDefault = pictureBox2;
		picProfile = pictureBox;
		blnPass = true;
		if (cmbEmployee.Items.Count > 0)
		{
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject("SELECT * FROM Employee_Status WHERE employee_code = ", cmbEmployee.SelectedValue));
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				lblStatusData.Text = "FREEZE";
				txtRemark.Text = Strings.RTrim(Conversions.ToString(sqlDataReader.GetValue(2)));
				btnAdd.Enabled = false;
				btnDelete.Enabled = true;
			}
			else
			{
				lblStatusData.Text = "";
				txtRemark.Clear();
				btnAdd.Enabled = true;
				btnDelete.Enabled = false;
			}
			sqlDataReader.Close();
			sqlConnection.Close();
		}
	}

	public override void FormKeyDown(KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmTSEmployeeStatus_Load(object sender, EventArgs e)
	{
		ComboBox o = cmbEmployee;
		modFunctions.FillGlobalCombo("Employee", ref o, "", "", "");
		cmbEmployee = o;
		cmbEmployee.SelectedIndex = 0;
	}

	private void frmTSEmployeeStatus_Activated(object sender, EventArgs e)
	{
		if (Operators.CompareString(modVariable.strShareSearchCodeNumber, "", TextCompare: false) != 0)
		{
			cmbEmployee.SelectedValue = modVariable.strShareSearchCodeNumber;
		}
	}

	private void btnList_Click(object sender, EventArgs e)
	{
		frmTSEmployeeStatusList frmTSEmployeeStatusList2 = new frmTSEmployeeStatusList();
		AddOwnedForm(frmTSEmployeeStatusList2);
		frmTSEmployeeStatusList2.ShowDialog();
	}
}
