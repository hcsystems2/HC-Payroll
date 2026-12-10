using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Payroll_App;

[DesignerGenerated]
public class frmUTDatabaseRestore : frmOK
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("btnFile")]
	private Button _btnFile;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFileName")]
	private Label _lblFileName;

	[CompilerGenerated]
	[AccessedThroughProperty("txtFilename")]
	private ccTextBox _txtFilename;

	[CompilerGenerated]
	[AccessedThroughProperty("OpenFileDialog")]
	private OpenFileDialog _OpenFileDialog;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlWarning")]
	private Panel _pnlWarning;

	[CompilerGenerated]
	[AccessedThroughProperty("lblWarning")]
	private Label _lblWarning;

	[CompilerGenerated]
	[AccessedThroughProperty("lblWarningDetail")]
	private Label _lblWarningDetail;

	private bool blnClose;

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

	protected virtual Button btnFile
	{
		[CompilerGenerated]
		get
		{
			return _btnFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnFile_Click;
			Button button = _btnFile;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnFile = value;
			button = _btnFile;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Label lblFileName
	{
		[CompilerGenerated]
		get
		{
			return _lblFileName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblFileName = value;
		}
	}

	internal virtual ccTextBox txtFilename
	{
		[CompilerGenerated]
		get
		{
			return _txtFilename;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtFilename = value;
		}
	}

	internal virtual OpenFileDialog OpenFileDialog
	{
		[CompilerGenerated]
		get
		{
			return _OpenFileDialog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_OpenFileDialog = value;
		}
	}

	internal virtual Panel pnlWarning
	{
		[CompilerGenerated]
		get
		{
			return _pnlWarning;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlWarning = value;
		}
	}

	internal virtual Label lblWarning
	{
		[CompilerGenerated]
		get
		{
			return _lblWarning;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblWarning = value;
		}
	}

	internal virtual Label lblWarningDetail
	{
		[CompilerGenerated]
		get
		{
			return _lblWarningDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblWarningDetail = value;
		}
	}

	protected override Button btnOK
	{
		[CompilerGenerated]
		get
		{
			return base.btnOK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnOK_Click;
			Button button = base.btnOK;
			if (button != null)
			{
				button.Click -= value2;
			}
			base.btnOK = value;
			button = base.btnOK;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	public frmUTDatabaseRestore()
	{
		Load += frmUTRestore_Load;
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
		this._btnFile = new System.Windows.Forms.Button();
		this._lblFileName = new System.Windows.Forms.Label();
		this._txtFilename = new Payroll_App.ccTextBox();
		this._OpenFileDialog = new System.Windows.Forms.OpenFileDialog();
		this._pnlWarning = new System.Windows.Forms.Panel();
		this._lblWarning = new System.Windows.Forms.Label();
		this._lblWarningDetail = new System.Windows.Forms.Label();
		this._pnlData.SuspendLayout();
		this._pnlWarning.SuspendLayout();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(354, 192);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(410, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(380, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(362, 25);
		this.btnTitle.Text = "UTILITY - DATABASE RESTORE";
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._btnFile);
		this._pnlData.Controls.Add(this._lblFileName);
		this._pnlData.Controls.Add(this._txtFilename);
		this._pnlData.Location = new System.Drawing.Point(12, 139);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(421, 47);
		this._pnlData.TabIndex = 0;
		this._btnFile.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnFile.FlatAppearance.BorderSize = 0;
		this._btnFile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnFile.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnFile.ForeColor = System.Drawing.Color.Black;
		this._btnFile.Location = new System.Drawing.Point(363, 12);
		this._btnFile.Name = "btnFile";
		this._btnFile.Size = new System.Drawing.Size(40, 23);
		this._btnFile.TabIndex = 1;
		this._btnFile.Text = "...";
		this._btnFile.UseVisualStyleBackColor = false;
		this._lblFileName.AutoSize = true;
		this._lblFileName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFileName.Location = new System.Drawing.Point(11, 15);
		this._lblFileName.Name = "lblFileName";
		this._lblFileName.Size = new System.Drawing.Size(57, 15);
		this._lblFileName.TabIndex = 83;
		this._lblFileName.Text = "Filename";
		this._txtFilename.BackColor = System.Drawing.Color.White;
		this._txtFilename.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtFilename.ForeColor = System.Drawing.Color.Black;
		this._txtFilename.Location = new System.Drawing.Point(74, 12);
		this._txtFilename.MaxLength = 500;
		this._txtFilename.Name = "txtFilename";
		this._txtFilename.Size = new System.Drawing.Size(283, 23);
		this._txtFilename.TabIndex = 0;
		this._OpenFileDialog.Filter = "Bak File|*.BAK";
		this._pnlWarning.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlWarning.Controls.Add(this._lblWarning);
		this._pnlWarning.Controls.Add(this._lblWarningDetail);
		this._pnlWarning.Location = new System.Drawing.Point(12, 65);
		this._pnlWarning.Name = "pnlWarning";
		this._pnlWarning.Size = new System.Drawing.Size(422, 50);
		this._pnlWarning.TabIndex = 83;
		this._lblWarning.BackColor = System.Drawing.Color.White;
		this._lblWarning.Font = new System.Drawing.Font("Calibri", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblWarning.ForeColor = System.Drawing.Color.Red;
		this._lblWarning.Location = new System.Drawing.Point(0, 0);
		this._lblWarning.Name = "lblWarning";
		this._lblWarning.Size = new System.Drawing.Size(420, 26);
		this._lblWarning.TabIndex = 80;
		this._lblWarning.Text = "WARNING!";
		this._lblWarning.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblWarningDetail.BackColor = System.Drawing.Color.White;
		this._lblWarningDetail.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblWarningDetail.ForeColor = System.Drawing.Color.Firebrick;
		this._lblWarningDetail.Location = new System.Drawing.Point(0, 14);
		this._lblWarningDetail.Name = "lblWarningDetail";
		this._lblWarningDetail.Size = new System.Drawing.Size(421, 34);
		this._lblWarningDetail.TabIndex = 60;
		this._lblWarningDetail.Text = "OTHER SOFTWARE PROGRAMS THAT USE SQL SERVER MUST BE TURN OFF.";
		this._lblWarningDetail.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(446, 229);
		base.Controls.Add(this._pnlWarning);
		base.Controls.Add(this._pnlData);
		base.Name = "frmUTDatabaseRestore";
		base.Controls.SetChildIndex(this._pnlData, 0);
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this._pnlWarning, 0);
		this._pnlData.ResumeLayout(false);
		this._pnlData.PerformLayout();
		this._pnlWarning.ResumeLayout(false);
		base.ResumeLayout(false);
	}

	public override void FormKeyDown(KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void btnFile_Click(object sender, EventArgs e)
	{
		if (OpenFileDialog.ShowDialog() == DialogResult.OK)
		{
			txtFilename.Text = OpenFileDialog.FileName;
		}
	}

	private void btnOK_Click(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strMasterConnection);
		SqlCommand sqlCommand = new SqlCommand();
		bool flag = true;
		txtFilename.Text = txtFilename.Text.Trim();
		if (txtFilename.Text.Length == 0)
		{
			flag = false;
			modMessages.BlankError("FILE NAME");
			txtFilename.Focus();
		}
		else if (!File.Exists(txtFilename.Text))
		{
			flag = false;
			modMessages.FileNotExistError("File");
			txtFilename.Focus();
		}
		else if (Operators.CompareString(Strings.UCase(Strings.Right(txtFilename.Text, 4)), ".BAK", TextCompare: false) != 0)
		{
			flag = false;
			modMessages.ExtensionError("BAK");
			txtFilename.Focus();
		}
		if (!flag || modMessages.RestoreMessage() != 1)
		{
			return;
		}
		modMessages.RestoreWarningInfo();
		Enabled = false;
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		try
		{
			sqlCommand.CommandText = "Alter Database [" + modVariable.strPrimary + "]  SET SINGLE_USER With ROLLBACK IMMEDIATE";
			sqlCommand.ExecuteNonQuery();
			sqlCommand.CommandText = "RESTORE DATABASE [" + modVariable.strPrimary + "] FROM DISK = '" + txtFilename.Text + "' WITH REPLACE";
			sqlCommand.ExecuteNonQuery();
			sqlCommand.CommandText = "Alter Database [" + modVariable.strPrimary + "] SET MULTI_USER";
			sqlCommand.ExecuteNonQuery();
			modMessages.DoneRestoreInfo();
			Application.Exit();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			sqlConnection.Close();
			Enabled = true;
		}
	}

	private void frmUTRestore_Load(object sender, EventArgs e)
	{
		blnClose = true;
		SqlConnection.ClearAllPools();
	}
}
