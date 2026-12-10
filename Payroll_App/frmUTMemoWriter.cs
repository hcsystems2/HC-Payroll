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
public class frmUTMemoWriter : frmAUD
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("grpName")]
	private GroupBox _grpName;

	[CompilerGenerated]
	[AccessedThroughProperty("lblAlias")]
	private Label _lblAlias;

	[CompilerGenerated]
	[AccessedThroughProperty("txtAlias")]
	private ccTextBox _txtAlias;

	[CompilerGenerated]
	[AccessedThroughProperty("lblLastName")]
	private Label _lblLastName;

	[CompilerGenerated]
	[AccessedThroughProperty("txtLastName")]
	private ccTextBox _txtLastName;

	[CompilerGenerated]
	[AccessedThroughProperty("lblMiddleName")]
	private Label _lblMiddleName;

	[CompilerGenerated]
	[AccessedThroughProperty("txtMiddleName")]
	private ccTextBox _txtMiddleName;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFirstName")]
	private Label _lblFirstName;

	[CompilerGenerated]
	[AccessedThroughProperty("txtFirstName")]
	private ccTextBox _txtFirstName;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCode")]
	private Label _lblCode;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCodeNumber")]
	private Label _lblCodeNumber;

	[CompilerGenerated]
	[AccessedThroughProperty("grpIncludeComputation")]
	private GroupBox _grpIncludeComputation;

	[CompilerGenerated]
	[AccessedThroughProperty("chkNoted")]
	private CheckBox _chkNoted;

	[CompilerGenerated]
	[AccessedThroughProperty("chkPrepared")]
	private CheckBox _chkPrepared;

	[CompilerGenerated]
	[AccessedThroughProperty("lblActive")]
	private Label _lblActive;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlActive")]
	private Panel _pnlActive;

	[CompilerGenerated]
	[AccessedThroughProperty("optNo")]
	private RadioButton _optNo;

	[CompilerGenerated]
	[AccessedThroughProperty("optYes")]
	private RadioButton _optYes;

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

	internal virtual GroupBox grpName
	{
		[CompilerGenerated]
		get
		{
			return _grpName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpName = value;
		}
	}

	internal virtual Label lblAlias
	{
		[CompilerGenerated]
		get
		{
			return _lblAlias;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblAlias = value;
		}
	}

	internal virtual ccTextBox txtAlias
	{
		[CompilerGenerated]
		get
		{
			return _txtAlias;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtAlias = value;
		}
	}

	internal virtual Label lblLastName
	{
		[CompilerGenerated]
		get
		{
			return _lblLastName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblLastName = value;
		}
	}

	internal virtual ccTextBox txtLastName
	{
		[CompilerGenerated]
		get
		{
			return _txtLastName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtLastName = value;
		}
	}

	internal virtual Label lblMiddleName
	{
		[CompilerGenerated]
		get
		{
			return _lblMiddleName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblMiddleName = value;
		}
	}

	internal virtual ccTextBox txtMiddleName
	{
		[CompilerGenerated]
		get
		{
			return _txtMiddleName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtMiddleName = value;
		}
	}

	internal virtual Label lblFirstName
	{
		[CompilerGenerated]
		get
		{
			return _lblFirstName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblFirstName = value;
		}
	}

	internal virtual ccTextBox txtFirstName
	{
		[CompilerGenerated]
		get
		{
			return _txtFirstName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtFirstName = value;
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

	internal virtual GroupBox grpIncludeComputation
	{
		[CompilerGenerated]
		get
		{
			return _grpIncludeComputation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpIncludeComputation = value;
		}
	}

	internal virtual CheckBox chkNoted
	{
		[CompilerGenerated]
		get
		{
			return _chkNoted;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkNoted = value;
		}
	}

	internal virtual CheckBox chkPrepared
	{
		[CompilerGenerated]
		get
		{
			return _chkPrepared;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkPrepared = value;
		}
	}

	internal virtual Label lblActive
	{
		[CompilerGenerated]
		get
		{
			return _lblActive;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblActive = value;
		}
	}

	internal virtual Panel pnlActive
	{
		[CompilerGenerated]
		get
		{
			return _pnlActive;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlActive = value;
		}
	}

	internal virtual RadioButton optNo
	{
		[CompilerGenerated]
		get
		{
			return _optNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optNo = value;
		}
	}

	internal virtual RadioButton optYes
	{
		[CompilerGenerated]
		get
		{
			return _optYes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optYes = value;
		}
	}

	public frmUTMemoWriter()
	{
		Activated += frmUTUser_Activated;
		Load += frmUTUser_Load;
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
		this._lblActive = new System.Windows.Forms.Label();
		this._pnlActive = new System.Windows.Forms.Panel();
		this._optNo = new System.Windows.Forms.RadioButton();
		this._optYes = new System.Windows.Forms.RadioButton();
		this._grpIncludeComputation = new System.Windows.Forms.GroupBox();
		this._chkNoted = new System.Windows.Forms.CheckBox();
		this._chkPrepared = new System.Windows.Forms.CheckBox();
		this._grpName = new System.Windows.Forms.GroupBox();
		this._lblAlias = new System.Windows.Forms.Label();
		this._txtAlias = new Payroll_App.ccTextBox();
		this._lblLastName = new System.Windows.Forms.Label();
		this._txtLastName = new Payroll_App.ccTextBox();
		this._lblMiddleName = new System.Windows.Forms.Label();
		this._txtMiddleName = new Payroll_App.ccTextBox();
		this._lblFirstName = new System.Windows.Forms.Label();
		this._txtFirstName = new Payroll_App.ccTextBox();
		this._lblCode = new System.Windows.Forms.Label();
		this._lblCodeNumber = new System.Windows.Forms.Label();
		this._pnlData.SuspendLayout();
		this._pnlActive.SuspendLayout();
		this._grpIncludeComputation.SuspendLayout();
		this._grpName.SuspendLayout();
		base.SuspendLayout();
		this.btnAdd.FlatAppearance.BorderSize = 0;
		this.btnAdd.Location = new System.Drawing.Point(476, 300);
		this.btnAdd.TabIndex = 1;
		this.btnUpdate.FlatAppearance.BorderSize = 0;
		this.btnUpdate.Location = new System.Drawing.Point(476, 300);
		this.btnUpdate.TabIndex = 2;
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(534, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(504, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(484, 25);
		this.btnTitle.Text = " UTILITY - MEMO WRITER";
		this.btnDelete.FlatAppearance.BorderSize = 0;
		this.btnDelete.Location = new System.Drawing.Point(12, 300);
		this.btnDelete.TabIndex = 3;
		this.btnF2.FlatAppearance.BorderSize = 0;
		this.btnF2.Location = new System.Drawing.Point(419, 14);
		this.btnF5.FlatAppearance.BorderSize = 0;
		this.btnF5.Location = new System.Drawing.Point(326, 14);
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._lblActive);
		this._pnlData.Controls.Add(this._pnlActive);
		this._pnlData.Controls.Add(this._grpIncludeComputation);
		this._pnlData.Controls.Add(this._grpName);
		this._pnlData.Controls.Add(this._lblCode);
		this._pnlData.Controls.Add(this._lblCodeNumber);
		this._pnlData.Location = new System.Drawing.Point(12, 65);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(544, 229);
		this._pnlData.TabIndex = 0;
		this._lblActive.AutoSize = true;
		this._lblActive.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblActive.ForeColor = System.Drawing.Color.Black;
		this._lblActive.Location = new System.Drawing.Point(442, 47);
		this._lblActive.Name = "lblActive";
		this._lblActive.Size = new System.Drawing.Size(41, 15);
		this._lblActive.TabIndex = 93;
		this._lblActive.Text = "Active";
		this._pnlActive.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlActive.Controls.Add(this._optNo);
		this._pnlActive.Controls.Add(this._optYes);
		this._pnlActive.Location = new System.Drawing.Point(406, 65);
		this._pnlActive.Name = "pnlActive";
		this._pnlActive.Size = new System.Drawing.Size(108, 30);
		this._pnlActive.TabIndex = 1;
		this._optNo.AutoSize = true;
		this._optNo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optNo.ForeColor = System.Drawing.Color.Black;
		this._optNo.Location = new System.Drawing.Point(59, 5);
		this._optNo.Name = "optNo";
		this._optNo.Size = new System.Drawing.Size(41, 19);
		this._optNo.TabIndex = 1;
		this._optNo.Text = "No";
		this._optNo.UseVisualStyleBackColor = true;
		this._optYes.AutoSize = true;
		this._optYes.Checked = true;
		this._optYes.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optYes.ForeColor = System.Drawing.Color.Black;
		this._optYes.Location = new System.Drawing.Point(10, 5);
		this._optYes.Name = "optYes";
		this._optYes.Size = new System.Drawing.Size(43, 19);
		this._optYes.TabIndex = 0;
		this._optYes.TabStop = true;
		this._optYes.Text = "Yes";
		this._optYes.UseVisualStyleBackColor = true;
		this._grpIncludeComputation.Controls.Add(this._chkNoted);
		this._grpIncludeComputation.Controls.Add(this._chkPrepared);
		this._grpIncludeComputation.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpIncludeComputation.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpIncludeComputation.Location = new System.Drawing.Point(392, 118);
		this._grpIncludeComputation.Name = "grpIncludeComputation";
		this._grpIncludeComputation.Size = new System.Drawing.Size(134, 87);
		this._grpIncludeComputation.TabIndex = 2;
		this._grpIncludeComputation.TabStop = false;
		this._grpIncludeComputation.Text = "Appear In Memo";
		this._chkNoted.AutoSize = true;
		this._chkNoted.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkNoted.ForeColor = System.Drawing.Color.Black;
		this._chkNoted.Location = new System.Drawing.Point(20, 54);
		this._chkNoted.Name = "chkNoted";
		this._chkNoted.Size = new System.Drawing.Size(77, 19);
		this._chkNoted.TabIndex = 1;
		this._chkNoted.Text = "Noted By";
		this._chkNoted.UseVisualStyleBackColor = true;
		this._chkPrepared.AutoSize = true;
		this._chkPrepared.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkPrepared.ForeColor = System.Drawing.Color.Black;
		this._chkPrepared.Location = new System.Drawing.Point(20, 29);
		this._chkPrepared.Name = "chkPrepared";
		this._chkPrepared.Size = new System.Drawing.Size(93, 19);
		this._chkPrepared.TabIndex = 0;
		this._chkPrepared.Text = "Prepared By";
		this._chkPrepared.UseVisualStyleBackColor = true;
		this._grpName.Controls.Add(this._lblAlias);
		this._grpName.Controls.Add(this._txtAlias);
		this._grpName.Controls.Add(this._lblLastName);
		this._grpName.Controls.Add(this._txtLastName);
		this._grpName.Controls.Add(this._lblMiddleName);
		this._grpName.Controls.Add(this._txtMiddleName);
		this._grpName.Controls.Add(this._lblFirstName);
		this._grpName.Controls.Add(this._txtFirstName);
		this._grpName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpName.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpName.Location = new System.Drawing.Point(19, 44);
		this._grpName.Name = "grpName";
		this._grpName.Size = new System.Drawing.Size(355, 161);
		this._grpName.TabIndex = 0;
		this._grpName.TabStop = false;
		this._grpName.Text = "Name Detail";
		this._lblAlias.AutoSize = true;
		this._lblAlias.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAlias.ForeColor = System.Drawing.Color.Black;
		this._lblAlias.Location = new System.Drawing.Point(8, 123);
		this._lblAlias.Name = "lblAlias";
		this._lblAlias.Size = new System.Drawing.Size(32, 15);
		this._lblAlias.TabIndex = 91;
		this._lblAlias.Text = "Alias";
		this._txtAlias.BackColor = System.Drawing.Color.White;
		this._txtAlias.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtAlias.ForeColor = System.Drawing.Color.Black;
		this._txtAlias.Location = new System.Drawing.Point(93, 120);
		this._txtAlias.MaxLength = 30;
		this._txtAlias.Name = "txtAlias";
		this._txtAlias.Size = new System.Drawing.Size(250, 23);
		this._txtAlias.TabIndex = 3;
		this._lblLastName.AutoSize = true;
		this._lblLastName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblLastName.ForeColor = System.Drawing.Color.Black;
		this._lblLastName.Location = new System.Drawing.Point(6, 91);
		this._lblLastName.Name = "lblLastName";
		this._lblLastName.Size = new System.Drawing.Size(65, 15);
		this._lblLastName.TabIndex = 89;
		this._lblLastName.Text = "Last Name";
		this._txtLastName.BackColor = System.Drawing.Color.White;
		this._txtLastName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtLastName.ForeColor = System.Drawing.Color.Black;
		this._txtLastName.Location = new System.Drawing.Point(93, 88);
		this._txtLastName.MaxLength = 30;
		this._txtLastName.Name = "txtLastName";
		this._txtLastName.Size = new System.Drawing.Size(250, 23);
		this._txtLastName.TabIndex = 2;
		this._lblMiddleName.AutoSize = true;
		this._lblMiddleName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblMiddleName.ForeColor = System.Drawing.Color.Black;
		this._lblMiddleName.Location = new System.Drawing.Point(6, 59);
		this._lblMiddleName.Name = "lblMiddleName";
		this._lblMiddleName.Size = new System.Drawing.Size(81, 15);
		this._lblMiddleName.TabIndex = 87;
		this._lblMiddleName.Text = "Middle Name";
		this._txtMiddleName.BackColor = System.Drawing.Color.White;
		this._txtMiddleName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtMiddleName.ForeColor = System.Drawing.Color.Black;
		this._txtMiddleName.Location = new System.Drawing.Point(93, 56);
		this._txtMiddleName.MaxLength = 30;
		this._txtMiddleName.Name = "txtMiddleName";
		this._txtMiddleName.Size = new System.Drawing.Size(250, 23);
		this._txtMiddleName.TabIndex = 1;
		this._lblFirstName.AutoSize = true;
		this._lblFirstName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFirstName.ForeColor = System.Drawing.Color.Black;
		this._lblFirstName.Location = new System.Drawing.Point(6, 25);
		this._lblFirstName.Name = "lblFirstName";
		this._lblFirstName.Size = new System.Drawing.Size(67, 15);
		this._lblFirstName.TabIndex = 85;
		this._lblFirstName.Text = "First Name";
		this._txtFirstName.BackColor = System.Drawing.Color.White;
		this._txtFirstName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtFirstName.ForeColor = System.Drawing.Color.Black;
		this._txtFirstName.Location = new System.Drawing.Point(93, 24);
		this._txtFirstName.MaxLength = 30;
		this._txtFirstName.Name = "txtFirstName";
		this._txtFirstName.Size = new System.Drawing.Size(250, 23);
		this._txtFirstName.TabIndex = 0;
		this._lblCode.AutoSize = true;
		this._lblCode.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCode.Location = new System.Drawing.Point(27, 15);
		this._lblCode.Name = "lblCode";
		this._lblCode.Size = new System.Drawing.Size(35, 15);
		this._lblCode.TabIndex = 85;
		this._lblCode.Text = "Code";
		this._lblCodeNumber.BackColor = System.Drawing.Color.White;
		this._lblCodeNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblCodeNumber.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCodeNumber.Location = new System.Drawing.Point(111, 12);
		this._lblCodeNumber.Name = "lblCodeNumber";
		this._lblCodeNumber.Size = new System.Drawing.Size(106, 22);
		this._lblCodeNumber.TabIndex = 86;
		this._lblCodeNumber.Text = "NEW";
		this._lblCodeNumber.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(575, 342);
		base.Controls.Add(this._pnlData);
		base.Name = "frmUTMemoWriter";
		base.Controls.SetChildIndex(this.btnUpdate, 0);
		base.Controls.SetChildIndex(this.btnAdd, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this.btnDelete, 0);
		base.Controls.SetChildIndex(this.btnF5, 0);
		base.Controls.SetChildIndex(this.btnF2, 0);
		base.Controls.SetChildIndex(this._pnlData, 0);
		this._pnlData.ResumeLayout(false);
		this._pnlData.PerformLayout();
		this._pnlActive.ResumeLayout(false);
		this._pnlActive.PerformLayout();
		this._grpIncludeComputation.ResumeLayout(false);
		this._grpIncludeComputation.PerformLayout();
		this._grpName.ResumeLayout(false);
		this._grpName.PerformLayout();
		base.ResumeLayout(false);
	}

	private void ClearInfo()
	{
		lblCodeNumber.Text = "NEW";
		txtLastName.Clear();
		txtFirstName.Clear();
		txtMiddleName.Clear();
		txtAlias.Clear();
		optYes.Checked = true;
		chkPrepared.Checked = false;
		chkNoted.Checked = false;
		chkPrepared.Enabled = true;
		chkNoted.Enabled = true;
		txtLastName.Focus();
	}

	public override void PressF5()
	{
		ClearInfo();
		ModeAdd();
		txtLastName.Focus();
	}

	public override void ProcessAdd()
	{
		SqlConnection myConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		string text = "";
		blnPass = true;
		ValidateData();
		if (!blnPass)
		{
			return;
		}
		myConnection.Open();
		sqlCommand.Connection = myConnection;
		sqlCommand.CommandText = "SELECT * FROM Memo_Writer WHERE last_name = '" + txtLastName.Text.Trim() + "' AND first_name='" + txtFirstName.Text.Trim() + "' AND middle_name='" + txtMiddleName.Text.Trim() + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modMessages.ExistError("NAME");
			txtLastName.Focus();
			sqlDataReader.Close();
			myConnection.Close();
			return;
		}
		sqlDataReader.Close();
		sqlCommand.CommandText = "SELECT * FROM Memo_Writer WHERE alias = '" + txtAlias.Text.Trim() + "'";
		sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modMessages.ExistError("ALIAS");
			txtAlias.Focus();
			sqlDataReader.Close();
			myConnection.Close();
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
			sqlCommand.CommandText = "INSERT INTO Memo_Writer (last_name, first_name, middle_name, alias, appear, active) VALUES (@last_name, @first_name, @middle_name, @alias, @appear, @active); SELECT SCOPE_IDENTITY()";
			sqlCommand.Parameters.AddWithValue("@last_name", txtLastName.Text);
			sqlCommand.Parameters.AddWithValue("@first_name", txtFirstName.Text);
			sqlCommand.Parameters.AddWithValue("@middle_name", txtMiddleName.Text);
			sqlCommand.Parameters.AddWithValue("@alias", txtAlias.Text.Trim());
			if (chkPrepared.Checked)
			{
				text = "P";
			}
			if (chkNoted.Checked)
			{
				text += "N";
			}
			sqlCommand.Parameters.AddWithValue("@appear", text);
			if (optYes.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@active", "Y");
			}
			else
			{
				sqlCommand.Parameters.AddWithValue("@active", "N");
			}
			sqlCommand.Transaction = mySQLTransaction;
			lblCodeNumber.Text = Conversions.ToString(sqlCommand.ExecuteScalar());
			modFunctions.AddProcess(strAccessForm, 1, Conversions.ToDecimal(lblCodeNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneAddInfo();
			ModeEnable();
			ModeEdit();
			txtLastName.Focus();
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
			sqlCommand.CommandText = "DELETE FROM Memo_Writer WHERE code = @code";
			sqlCommand.ExecuteNonQuery();
			modFunctions.AddProcess(strAccessForm, 2, Conversions.ToDecimal(lblCodeNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneDeleteInfo();
			ClearInfo();
			ModeAdd();
			txtLastName.Focus();
		}
	}

	public override void ProcessUpdate()
	{
		SqlConnection myConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		string text = "";
		sqlCommand.CommandType = CommandType.Text;
		sqlCommand.Connection = myConnection;
		blnPass = true;
		ValidateData();
		if (!blnPass)
		{
			return;
		}
		myConnection.Open();
		sqlCommand.CommandText = "SELECT * FROM Memo_Writer WHERE code <> " + lblCodeNumber.Text.Trim() + " AND alias ='" + txtAlias.Text.Trim() + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modMessages.ExistError("ALIAS");
			txtAlias.Focus();
			sqlDataReader.Close();
			myConnection.Close();
			return;
		}
		sqlDataReader.Close();
		myConnection.Close();
		if (modMessages.UpdateMessage() == 1)
		{
			Enabled = false;
			myConnection.Open();
			SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
			sqlCommand.CommandText = "UPDATE Memo_Writer SET last_name = @last_name, first_name = @first_name, middle_name = @middle_name, alias = @alias, appear = @appear, active = @active WHERE code = @code";
			sqlCommand.Parameters.AddWithValue("@code", lblCodeNumber.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@last_name", txtLastName.Text);
			sqlCommand.Parameters.AddWithValue("@first_name", txtFirstName.Text);
			sqlCommand.Parameters.AddWithValue("@middle_name", txtMiddleName.Text);
			sqlCommand.Parameters.AddWithValue("@alias", txtAlias.Text.Trim());
			if (chkPrepared.Checked)
			{
				text = "P";
			}
			if (chkNoted.Checked)
			{
				text += "N";
			}
			sqlCommand.Parameters.AddWithValue("@appear", text);
			if (optYes.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@active", "Y");
			}
			else
			{
				sqlCommand.Parameters.AddWithValue("@active", "N");
			}
			sqlCommand.ExecuteNonQuery();
			modFunctions.AddProcess(strAccessForm, 3, Conversions.ToDecimal(lblCodeNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneUpdateInfo();
			txtLastName.Focus();
		}
	}

	private void ValidateData()
	{
		txtLastName.Text = Strings.Replace(txtLastName.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtFirstName.Text = Strings.Replace(txtFirstName.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtMiddleName.Text = Strings.Replace(txtMiddleName.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtAlias.Text = Strings.Replace(txtAlias.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		string strFieldName = lblFirstName.Text;
		ref bool reference = ref blnPass;
		TextBox o = txtFirstName;
		modValidation.NotBlank(strFieldName, ref reference, ref o);
		txtFirstName = (ccTextBox)o;
		string strFieldName2 = lblLastName.Text;
		ref bool reference2 = ref blnPass;
		o = txtLastName;
		modValidation.NotBlank(strFieldName2, ref reference2, ref o);
		txtLastName = (ccTextBox)o;
		string strFieldName3 = lblAlias.Text;
		ref bool reference3 = ref blnPass;
		o = txtAlias;
		modValidation.NotBlank(strFieldName3, ref reference3, ref o);
		txtAlias = (ccTextBox)o;
		if (!chkNoted.Checked & !chkPrepared.Checked)
		{
			modMessages.VariableError("Choice 1 Appear in Memo");
			chkPrepared.Focus();
			blnPass = false;
		}
	}

	private void frmUTUser_Activated(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		if (Operators.CompareString(modVariable.strShareSearchCodeNumber, "", TextCompare: false) != 0)
		{
			ModeEdit();
			ModeEnable();
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			sqlCommand.CommandText = "SELECT * FROM Memo_Writer WHERE code=" + modVariable.strShareSearchCodeNumber;
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				lblCodeNumber.Text = Conversions.ToString(sqlDataReader.GetValue(0));
				txtLastName.Text = sqlDataReader.GetString(1).Trim();
				txtFirstName.Text = sqlDataReader.GetString(2).Trim();
				txtMiddleName.Text = sqlDataReader.GetString(3).Trim();
				txtAlias.Text = sqlDataReader.GetString(4).Trim();
				if (Operators.CompareString(sqlDataReader.GetString(5).Trim(), "Y", TextCompare: false) == 0)
				{
					optYes.Checked = true;
				}
				else
				{
					optNo.Checked = true;
				}
				string text = sqlDataReader.GetString(6).Trim();
				if (text.Contains("P"))
				{
					chkPrepared.Checked = true;
				}
				if (text.Contains("N"))
				{
					chkNoted.Checked = true;
				}
			}
			sqlDataReader.Close();
			string[] array = new string[2] { "Memo", "Memo" };
			string[] array2 = new string[2]
			{
				" WHERE prepared_by = " + modVariable.strShareSearchCodeNumber,
				" WHERE noted_by = " + modVariable.strShareSearchCodeNumber
			};
			int num = 0;
			do
			{
				if (btnDelete.Enabled)
				{
					sqlCommand.CommandText = "SELECT * FROM " + array[num] + array2[num];
					sqlDataReader = sqlCommand.ExecuteReader();
					if (sqlDataReader.Read())
					{
						switch (num)
						{
						case 0:
							chkPrepared.Enabled = false;
							break;
						case 1:
							chkNoted.Enabled = false;
							break;
						}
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
			txtFirstName.Focus();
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

	private void frmUTUser_Load(object sender, EventArgs e)
	{
		txtFirstName.lblAssign = lblFirstName;
		txtMiddleName.lblAssign = lblMiddleName;
		txtLastName.lblAssign = lblLastName;
		txtAlias.lblAssign = lblAlias;
	}
}
