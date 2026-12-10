using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Payroll_App.My;
using Payroll_App.My.Resources;

namespace Payroll_App;

[DesignerGenerated]
public class frmPasswordAccess : Form
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("btnClose")]
	private Button _btnClose;

	[CompilerGenerated]
	[AccessedThroughProperty("btnTitle")]
	private Button _btnTitle;

	[CompilerGenerated]
	[AccessedThroughProperty("btnOK")]
	private Button _btnOK;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("txtUser")]
	private ccTextBox _txtUser;

	[CompilerGenerated]
	[AccessedThroughProperty("lblPassword")]
	private Label _lblPassword;

	[CompilerGenerated]
	[AccessedThroughProperty("txtPassword")]
	private ccTextBox _txtPassword;

	[CompilerGenerated]
	[AccessedThroughProperty("lblUser")]
	private Label _lblUser;

	[CompilerGenerated]
	[AccessedThroughProperty("btnMinimize")]
	private Button _btnMinimize;

	public string strForm;

	public string strAccess;

	private bool blnOK;

	private bool drag;

	private int mousex;

	private int mousey;

	protected virtual Button btnClose
	{
		[CompilerGenerated]
		get
		{
			return _btnClose;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnClose_Click;
			Button button = _btnClose;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnClose = value;
			button = _btnClose;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	protected virtual Button btnTitle
	{
		[CompilerGenerated]
		get
		{
			return _btnTitle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			MouseEventHandler value2 = btnTitle_MouseDown;
			MouseEventHandler value3 = btnTitle_MouseMove;
			MouseEventHandler value4 = btnTitle_MouseUp;
			Button button = _btnTitle;
			if (button != null)
			{
				button.MouseDown -= value2;
				button.MouseMove -= value3;
				button.MouseUp -= value4;
			}
			_btnTitle = value;
			button = _btnTitle;
			if (button != null)
			{
				button.MouseDown += value2;
				button.MouseMove += value3;
				button.MouseUp += value4;
			}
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

	internal virtual ccTextBox txtUser
	{
		[CompilerGenerated]
		get
		{
			return _txtUser;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtUser = value;
		}
	}

	internal virtual Label lblPassword
	{
		[CompilerGenerated]
		get
		{
			return _lblPassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblPassword = value;
		}
	}

	internal virtual ccTextBox txtPassword
	{
		[CompilerGenerated]
		get
		{
			return _txtPassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtPassword = value;
		}
	}

	internal virtual Label lblUser
	{
		[CompilerGenerated]
		get
		{
			return _lblUser;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblUser = value;
		}
	}

	protected virtual Button btnMinimize
	{
		[CompilerGenerated]
		get
		{
			return _btnMinimize;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnMinimize_Click;
			Button button = _btnMinimize;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnMinimize = value;
			button = _btnMinimize;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	public frmPasswordAccess()
	{
		EnabledChanged += frmPassword_EnabledChanged;
		Load += frmPassword_Load;
		KeyDown += frmPassword_KeyDown;
		FormClosing += frmPasswordAccess_FormClosing;
		Paint += frmPasswordAccess_Paint;
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Payroll_App.frmPasswordAccess));
		this._btnClose = new System.Windows.Forms.Button();
		this._btnTitle = new System.Windows.Forms.Button();
		this._btnOK = new System.Windows.Forms.Button();
		this._pnlData = new System.Windows.Forms.Panel();
		this._txtUser = new Payroll_App.ccTextBox();
		this._lblPassword = new System.Windows.Forms.Label();
		this._txtPassword = new Payroll_App.ccTextBox();
		this._lblUser = new System.Windows.Forms.Label();
		this._btnMinimize = new System.Windows.Forms.Button();
		this._pnlData.SuspendLayout();
		base.SuspendLayout();
		this._btnClose.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnClose.BackgroundImage");
		this._btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this._btnClose.FlatAppearance.BorderSize = 0;
		this._btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this._btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this._btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnClose.Location = new System.Drawing.Point(367, 12);
		this._btnClose.Name = "btnClose";
		this._btnClose.Size = new System.Drawing.Size(24, 24);
		this._btnClose.TabIndex = 77;
		this._btnClose.TabStop = false;
		this._btnClose.UseVisualStyleBackColor = true;
		this._btnTitle.BackColor = System.Drawing.Color.White;
		this._btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this._btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this._btnTitle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnTitle.Font = new System.Drawing.Font("Century Gothic", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnTitle.ForeColor = System.Drawing.Color.Black;
		this._btnTitle.Location = new System.Drawing.Point(12, 12);
		this._btnTitle.Name = "btnTitle";
		this._btnTitle.Size = new System.Drawing.Size(319, 25);
		this._btnTitle.TabIndex = 80;
		this._btnTitle.TabStop = false;
		this._btnTitle.Text = "ACCESS";
		this._btnTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._btnTitle.UseVisualStyleBackColor = false;
		this._btnOK.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnOK.FlatAppearance.BorderSize = 0;
		this._btnOK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnOK.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnOK.ForeColor = System.Drawing.Color.Black;
		this._btnOK.Location = new System.Drawing.Point(311, 155);
		this._btnOK.Name = "btnOK";
		this._btnOK.Size = new System.Drawing.Size(80, 25);
		this._btnOK.TabIndex = 1;
		this._btnOK.Text = "&OK";
		this._btnOK.UseVisualStyleBackColor = false;
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._txtUser);
		this._pnlData.Controls.Add(this._lblPassword);
		this._pnlData.Controls.Add(this._txtPassword);
		this._pnlData.Controls.Add(this._lblUser);
		this._pnlData.Location = new System.Drawing.Point(12, 65);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(379, 84);
		this._pnlData.TabIndex = 0;
		this._txtUser.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtUser.ForeColor = System.Drawing.Color.Black;
		this._txtUser.Location = new System.Drawing.Point(91, 12);
		this._txtUser.MaxLength = 30;
		this._txtUser.Name = "txtUser";
		this._txtUser.Size = new System.Drawing.Size(271, 23);
		this._txtUser.TabIndex = 0;
		this._lblPassword.AutoSize = true;
		this._lblPassword.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPassword.Location = new System.Drawing.Point(16, 48);
		this._lblPassword.Name = "lblPassword";
		this._lblPassword.Size = new System.Drawing.Size(59, 15);
		this._lblPassword.TabIndex = 83;
		this._lblPassword.Text = "Password";
		this._txtPassword.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtPassword.ForeColor = System.Drawing.Color.Black;
		this._txtPassword.Location = new System.Drawing.Point(91, 44);
		this._txtPassword.MaxLength = 30;
		this._txtPassword.Name = "txtPassword";
		this._txtPassword.PasswordChar = '*';
		this._txtPassword.Size = new System.Drawing.Size(271, 23);
		this._txtPassword.TabIndex = 1;
		this._lblUser.AutoSize = true;
		this._lblUser.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblUser.Location = new System.Drawing.Point(16, 15);
		this._lblUser.Name = "lblUser";
		this._lblUser.Size = new System.Drawing.Size(32, 15);
		this._lblUser.TabIndex = 85;
		this._lblUser.Text = "User";
		this._btnMinimize.BackgroundImage = Payroll_App.My.Resources.Resources.Minimize;
		this._btnMinimize.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this._btnMinimize.FlatAppearance.BorderSize = 0;
		this._btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this._btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this._btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnMinimize.Location = new System.Drawing.Point(337, 12);
		this._btnMinimize.Name = "btnMinimize";
		this._btnMinimize.Size = new System.Drawing.Size(24, 24);
		this._btnMinimize.TabIndex = 78;
		this._btnMinimize.TabStop = false;
		this._btnMinimize.UseVisualStyleBackColor = true;
		base.AcceptButton = this._btnOK;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.White;
		base.CancelButton = this._btnClose;
		base.ClientSize = new System.Drawing.Size(403, 190);
		base.Controls.Add(this._pnlData);
		base.Controls.Add(this._btnMinimize);
		base.Controls.Add(this._btnClose);
		base.Controls.Add(this._btnTitle);
		base.Controls.Add(this._btnOK);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.KeyPreview = true;
		base.Name = "frmPasswordAccess";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "LOGIN";
		this._pnlData.ResumeLayout(false);
		this._pnlData.PerformLayout();
		base.ResumeLayout(false);
	}

	public virtual void FormKeyDown(KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void ProcessOK()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		bool blnPass = true;
		string strPosition = Conversions.ToString(0);
		txtUser.Text = Strings.Replace(txtUser.Text, "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtPassword.Text = Strings.Replace(txtPassword.Text, "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		string text = modCipher.FindCipher(txtPassword.Text);
		modValidation.NotEmployeeNumber(lblUser.Text, ref blnPass, txtUser);
		if (!blnPass)
		{
			return;
		}
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = "SELECT code, position_code, password FROM [User] WHERE active = 'Y' AND code =" + txtUser.Text + " AND password = '" + text + "'";
		sqlConnection.Open();
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			if (Operators.CompareString(text, sqlDataReader.GetString(2).Trim(), TextCompare: false) != 0)
			{
				blnPass = false;
				modMessages.AccessInfo();
				txtUser.Focus();
			}
			strPosition = sqlDataReader.GetInt32(1).ToString();
		}
		else
		{
			blnPass = false;
			modMessages.AccessInfo();
			txtUser.Focus();
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		if (blnPass)
		{
			modVariable.strShareOverwriteAccess = modCipher.FindAccess(strPosition, strForm, strAccess);
			if (Operators.CompareString(modVariable.strShareOverwriteAccess, "N", TextCompare: false) == 0)
			{
				modMessages.AccessInfo();
				blnOK = false;
			}
			else
			{
				Owner.Show();
				blnOK = true;
			}
		}
		Close();
	}

	private void btnOK_Click(object sender, EventArgs e)
	{
		ProcessOK();
	}

	private void btnClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnTitle_MouseDown(object sender, MouseEventArgs e)
	{
		checked
		{
			if (e.Button == MouseButtons.Left)
			{
				drag = true;
				mousex = Cursor.Position.X - Left;
				mousey = Cursor.Position.Y - Top;
			}
		}
	}

	private void btnTitle_MouseMove(object sender, MouseEventArgs e)
	{
		checked
		{
			if (e.Button == MouseButtons.Left)
			{
				Top = Cursor.Position.Y - mousey;
				Left = Cursor.Position.X - mousex;
			}
		}
	}

	private void btnTitle_MouseUp(object sender, MouseEventArgs e)
	{
		drag = false;
	}

	private void btnMinimize_Click(object sender, EventArgs e)
	{
		WindowState = FormWindowState.Minimized;
	}

	private void frmPassword_EnabledChanged(object sender, EventArgs e)
	{
		if (!Enabled)
		{
			Cursor = Cursors.WaitCursor;
		}
		else
		{
			Cursor = Cursors.Default;
		}
	}

	private void frmPassword_Load(object sender, EventArgs e)
	{
		txtUser.lblAssign = lblUser;
		txtPassword.lblAssign = lblPassword;
	}

	private void frmPassword_KeyDown(object sender, KeyEventArgs e)
	{
		FormKeyDown(e);
	}

	private void frmPasswordAccess_FormClosing(object sender, FormClosingEventArgs e)
	{
		if (!blnOK)
		{
			MyProject.Forms.frmMain.Show();
		}
	}

	private void frmPasswordAccess_Paint(object sender, PaintEventArgs e)
	{
		Pen pen = new Pen(Color.Black, 1f);
		int num = Size.Width;
		int num2 = Size.Height;
		checked
		{
			CreateGraphics().DrawRectangle(pen, 0, 0, num - 1, num2 - 1);
		}
	}
}
