using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Net;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Payroll_App.My.Resources;

namespace Payroll_App;

[DesignerGenerated]
public class frmPassword : Form
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("btnMinimize")]
	private Button _btnMinimize;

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
	[AccessedThroughProperty("cmbConnection")]
	private ComboBox _cmbConnection;

	[CompilerGenerated]
	[AccessedThroughProperty("lblConnection")]
	private Label _lblConnection;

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
	[AccessedThroughProperty("cmbType")]
	private ComboBox _cmbType;

	[CompilerGenerated]
	[AccessedThroughProperty("lblType")]
	private Label _lblType;

	[CompilerGenerated]
	[AccessedThroughProperty("lblManual")]
	private Label _lblManual;

	[CompilerGenerated]
	[AccessedThroughProperty("txtManual")]
	private ccTextBox _txtManual;

	public string strCurrentForm;

	public string strAccessForm;

	private bool drag;

	private int mousex;

	private int mousey;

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

	protected virtual ComboBox cmbConnection
	{
		[CompilerGenerated]
		get
		{
			return _cmbConnection;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbConnection = value;
		}
	}

	internal virtual Label lblConnection
	{
		[CompilerGenerated]
		get
		{
			return _lblConnection;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblConnection = value;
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

	protected virtual ComboBox cmbType
	{
		[CompilerGenerated]
		get
		{
			return _cmbType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbType = value;
		}
	}

	internal virtual Label lblType
	{
		[CompilerGenerated]
		get
		{
			return _lblType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblType = value;
		}
	}

	internal virtual Label lblManual
	{
		[CompilerGenerated]
		get
		{
			return _lblManual;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblManual = value;
		}
	}

	internal virtual ccTextBox txtManual
	{
		[CompilerGenerated]
		get
		{
			return _txtManual;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtManual = value;
		}
	}

	public frmPassword()
	{
		FormClosed += frmPassword_FormClosed;
		EnabledChanged += frmPassword_EnabledChanged;
		Load += frmPassword_Load;
		KeyDown += frmPassword_KeyDown;
		Paint += frmPassword_Paint;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Payroll_App.frmPassword));
		this._btnTitle = new System.Windows.Forms.Button();
		this._btnOK = new System.Windows.Forms.Button();
		this._pnlData = new System.Windows.Forms.Panel();
		this._lblManual = new System.Windows.Forms.Label();
		this._txtManual = new Payroll_App.ccTextBox();
		this._cmbType = new System.Windows.Forms.ComboBox();
		this._lblType = new System.Windows.Forms.Label();
		this._cmbConnection = new System.Windows.Forms.ComboBox();
		this._lblConnection = new System.Windows.Forms.Label();
		this._txtUser = new Payroll_App.ccTextBox();
		this._lblPassword = new System.Windows.Forms.Label();
		this._txtPassword = new Payroll_App.ccTextBox();
		this._lblUser = new System.Windows.Forms.Label();
		this._btnClose = new System.Windows.Forms.Button();
		this._btnMinimize = new System.Windows.Forms.Button();
		this._pnlData.SuspendLayout();
		base.SuspendLayout();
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
		this._btnTitle.Text = "LOGIN";
		this._btnTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._btnTitle.UseVisualStyleBackColor = false;
		this._btnOK.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnOK.FlatAppearance.BorderSize = 0;
		this._btnOK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnOK.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnOK.ForeColor = System.Drawing.Color.Black;
		this._btnOK.Location = new System.Drawing.Point(311, 248);
		this._btnOK.Name = "btnOK";
		this._btnOK.Size = new System.Drawing.Size(80, 25);
		this._btnOK.TabIndex = 1;
		this._btnOK.Text = "&OK";
		this._btnOK.UseVisualStyleBackColor = false;
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._lblManual);
		this._pnlData.Controls.Add(this._txtManual);
		this._pnlData.Controls.Add(this._cmbType);
		this._pnlData.Controls.Add(this._lblType);
		this._pnlData.Controls.Add(this._cmbConnection);
		this._pnlData.Controls.Add(this._lblConnection);
		this._pnlData.Controls.Add(this._txtUser);
		this._pnlData.Controls.Add(this._lblPassword);
		this._pnlData.Controls.Add(this._txtPassword);
		this._pnlData.Controls.Add(this._lblUser);
		this._pnlData.Location = new System.Drawing.Point(12, 65);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(379, 177);
		this._pnlData.TabIndex = 0;
		this._lblManual.AutoSize = true;
		this._lblManual.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblManual.Location = new System.Drawing.Point(17, 145);
		this._lblManual.Name = "lblManual";
		this._lblManual.Size = new System.Drawing.Size(47, 15);
		this._lblManual.TabIndex = 90;
		this._lblManual.Text = "Manual";
		this._lblManual.Visible = false;
		this._txtManual.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtManual.ForeColor = System.Drawing.Color.Black;
		this._txtManual.Location = new System.Drawing.Point(91, 137);
		this._txtManual.MaxLength = 100;
		this._txtManual.Name = "txtManual";
		this._txtManual.Size = new System.Drawing.Size(271, 23);
		this._txtManual.TabIndex = 89;
		this._txtManual.Visible = false;
		this._cmbType.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbType.ForeColor = System.Drawing.Color.Black;
		this._cmbType.FormattingEnabled = true;
		this._cmbType.Items.AddRange(new object[3] { "Local", "Remote", "Manual" });
		this._cmbType.Location = new System.Drawing.Point(91, 108);
		this._cmbType.Name = "cmbType";
		this._cmbType.Size = new System.Drawing.Size(271, 23);
		this._cmbType.TabIndex = 3;
		this._lblType.AutoSize = true;
		this._lblType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblType.Location = new System.Drawing.Point(16, 111);
		this._lblType.Name = "lblType";
		this._lblType.Size = new System.Drawing.Size(33, 15);
		this._lblType.TabIndex = 88;
		this._lblType.Text = "Type";
		this._cmbConnection.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbConnection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbConnection.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbConnection.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbConnection.ForeColor = System.Drawing.Color.Black;
		this._cmbConnection.FormattingEnabled = true;
		this._cmbConnection.Items.AddRange(new object[1] { "HomeCartel" });
		this._cmbConnection.Location = new System.Drawing.Point(91, 79);
		this._cmbConnection.Name = "cmbConnection";
		this._cmbConnection.Size = new System.Drawing.Size(271, 23);
		this._cmbConnection.TabIndex = 2;
		this._lblConnection.AutoSize = true;
		this._lblConnection.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblConnection.Location = new System.Drawing.Point(16, 82);
		this._lblConnection.Name = "lblConnection";
		this._lblConnection.Size = new System.Drawing.Size(69, 15);
		this._lblConnection.TabIndex = 87;
		this._lblConnection.Text = "Connection";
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
		base.ClientSize = new System.Drawing.Size(403, 283);
		base.Controls.Add(this._pnlData);
		base.Controls.Add(this._btnMinimize);
		base.Controls.Add(this._btnClose);
		base.Controls.Add(this._btnTitle);
		base.Controls.Add(this._btnOK);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.KeyPreview = true;
		base.Name = "frmPassword";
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
		bool blnPass = true;
		string strShareCurrentPosition = Conversions.ToString(0);
		txtUser.Text = Strings.Replace(txtUser.Text, "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtPassword.Text = Strings.Replace(txtPassword.Text, "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		string left = modCipher.FindCipher(txtPassword.Text);
		modValidation.NotEmployeeNumber(txtUser.Text, ref blnPass, txtUser);
		if (!blnPass)
		{
			return;
		}
		string hostName = Dns.GetHostName();
		modVariable.strShareCompanyConnectionName = cmbConnection.Text;
		modVariable.strPrimary = "PayrollApp " + cmbConnection.Text.Trim();
		modVariable.strPrimaryDatabase = "[PayrollApp " + cmbConnection.Text.Trim() + "]";
		string left2 = cmbConnection.Text;
		if (Operators.CompareString(left2, "Kainitz", TextCompare: false) == 0 || Operators.CompareString(left2, "Signal", TextCompare: false) == 0)
		{
			if (Operators.CompareString(hostName, "Evil-O", TextCompare: false) == 0)
			{
				if (Operators.CompareString(cmbType.Text, "Local", TextCompare: false) == 0)
				{
					modVariable.strMasterConnection = "server=(local)\\SQL2014;database=master;integrated security=true;";
					modVariable.strConnection = "server=(local)\\SQL2014;database=" + modVariable.strPrimary + ";integrated security=true;";
					modVariable.strMode = "Local";
				}
				else
				{
					modVariable.strMasterConnection = "Data Source=" + modVariable.strSystemMachine + "\\SQL2014;Initial Catalog=master;User=kainitz;Password=blue;";
					modVariable.strConnection = "Data Source=" + modVariable.strSystemMachine + "\\SQL2014;Initial Catalog=" + modVariable.strPrimary + ";User=kainitz;Password=blue;";
					modVariable.strMode = "Remote";
				}
			}
			else
			{
				modVariable.strMasterConnection = "Data Source=" + modVariable.strSystemMachine + "\\SQL2014;Initial Catalog=master;User=kainitz;Password=blue;";
				modVariable.strConnection = "Data Source=" + modVariable.strSystemMachine + "\\SQL2014;Initial Catalog=" + modVariable.strPrimary + ";User=kainitz;Password=blue;";
			}
		}
		else
		{
			string text = hostName;
			if (Operators.CompareString(text, "Evil-O", TextCompare: false) == 0)
			{
				if (Operators.CompareString(cmbType.Text, "Local", TextCompare: false) == 0)
				{
					modVariable.strMasterConnection = "server=(local)\\SQL2014;database=master;integrated security=true;";
					modVariable.strConnection = "server=(local)\\SQL2014;database=" + modVariable.strPrimary + ";integrated security=true;";
				}
				else
				{
					switch (cmbConnection.Text)
					{
					case "Kainitz":
					case "Signal":
						modVariable.strMasterConnection = "Data Source=192.168.1.105\\" + modVariable.strSystemMachine + "\\SQL2014,1500;Initial Catalog=master;User=kainitz;Password=blue;";
						modVariable.strConnection = "Data Source=192.168.1.105\\" + modVariable.strSystemMachine + "\\SQL2014,1500;Initial Catalog=" + modVariable.strPrimary + ";User=kainitz;Password=blue;";
						break;
					case "JTGO":
					case "JTGOPotato":
						modVariable.strMasterConnection = "Data Source=100.69.195.50\\DESKTOP-R9R6QVQ,1433;Initial Catalog=master;User=kainitz;Password=blue;";
						modVariable.strConnection = "Data Source=100.69.195.50\\DESKTOP-R9R6QVQ,1433;Initial Catalog=" + modVariable.strPrimary + ";User=kainitz;Password=blue;";
						break;
					case "Unibest":
						modVariable.strMasterConnection = "Data Source=100.112.109.28\\Server-Admin-PC\\SQL2014,1500;Initial Catalog=master;User=kainitz;Password=blue;";
						modVariable.strConnection = "Data Source=100.112.109.28\\Server-Admin-PC\\SQL2014,1500;Initial Catalog=" + modVariable.strPrimary + ";User=kainitz;Password=blue;";
						break;
					case "HomeCartel":
						modVariable.strMasterConnection = "Data Source=Server-Admin-PC\\SQL2014;Initial Catalog=master;User=kainitz;Password=blue;";
						modVariable.strConnection = "Data Source=Server-Admin-PC\\SQL2014;Initial Catalog=" + modVariable.strPrimary + ";User=kainitz;Password=blue;";
						break;
					}
				}
			}
			else if (Operators.CompareString(text, modVariable.strSystemMachine, TextCompare: false) == 0)
			{
				if (Operators.CompareString(cmbType.Text, "Local", TextCompare: false) == 0)
				{
					switch (cmbConnection.Text)
					{
					case "HomeCartel":
						modVariable.strMasterConnection = "Data Source=(local)\\SQL2014;Initial Catalog=master;User=kainitz;Password=blue;";
						modVariable.strConnection = "Data Source=(local)\\SQL2014;Initial Catalog=" + modVariable.strPrimary + ";User=kainitz;Password=blue;";
						break;
					case "Kainitz":
					case "Signal":
						modVariable.strMasterConnection = "Data Source=" + modVariable.strSystemMachine + "\\SQL2014;Initial Catalog=master;User=kainitz;Password=blue;";
						modVariable.strConnection = "Data Source=" + modVariable.strSystemMachine + "\\SQL2014;Initial Catalog=" + modVariable.strPrimary + ";User=kainitz;Password=blue;";
						break;
					default:
						modVariable.strMasterConnection = "server=(local)\\SQL2014;database=master;integrated security=true;";
						modVariable.strConnection = "server=(local)\\SQL2014;database=" + modVariable.strPrimary + ";integrated security=true;";
						break;
					}
				}
				else if (Operators.CompareString(cmbType.Text, "Manual", TextCompare: false) == 0)
				{
					switch (cmbConnection.Text)
					{
					case "Kainitz":
					case "Signal":
						modVariable.strMasterConnection = "Data Source=" + txtManual.Text.Trim() + "\\" + modVariable.strSystemMachine + "\\SQL2014,1500;Initial Catalog=master;User=kainitz;Password=blue;";
						modVariable.strConnection = "Data Source=" + txtManual.Text.Trim() + "\\" + modVariable.strSystemMachine + "\\SQL2014,1500;Initial Catalog=" + modVariable.strPrimary + ";User=kainitz;Password=blue;";
						break;
					case "SCTEX":
					case "SCTEXAgency":
						Interaction.MsgBox("TEST");
						modVariable.strMasterConnection = "Data Source=" + txtManual.Text.Trim() + ";Initial Catalog=master;User=kainitz;Password=blue;";
						modVariable.strConnection = "Data Source=" + txtManual.Text.Trim() + ";Initial Catalog=" + modVariable.strPrimary + ";User=kainitz;Password=blue;";
						break;
					}
				}
				else
				{
					switch (cmbConnection.Text)
					{
					case "Kainitz":
					case "Signal":
						modVariable.strMasterConnection = "Data Source=192.168.1.47\\" + modVariable.strSystemMachine + "\\SQL2014,1500;Initial Catalog=master;User=kainitz;Password=blue;";
						modVariable.strConnection = "Data Source=192.168.1.47\\" + modVariable.strSystemMachine + "\\SQL2014,1500;Initial Catalog=" + modVariable.strPrimary + ";User=kainitz;Password=blue;";
						break;
					case "JTGO":
					case "JTGOPotato":
						modVariable.strMasterConnection = "Data Source=100.69.195.50\\DESKTOP-R9R6QVQ,1433;Initial Catalog=master;User=kainitz;Password=blue;";
						modVariable.strConnection = "Data Source=100.69.195.50\\DESKTOP-R9R6QVQ,1433;Initial Catalog=" + modVariable.strPrimary + ";User=kainitz;Password=blue;";
						break;
					case "Unibest":
						modVariable.strMasterConnection = "Data Source=100.112.109.28\\Server-Admin-PC\\SQL2014,1500;Initial Catalog=master;User=kainitz;Password=blue;";
						modVariable.strConnection = "Data Source=100.112.109.28\\Server-Admin-PC\\SQL2014,1500;Initial Catalog=" + modVariable.strPrimary + ";User=kainitz;Password=blue;";
						break;
					}
				}
			}
			else
			{
				switch (text)
				{
				case "DESKTOP-R9R6QVQ":
					modVariable.strMasterConnection = "server=(local);database=master;integrated security=true;";
					modVariable.strConnection = "server=(local);database=" + modVariable.strPrimary + ";integrated security=true;";
					break;
				case "SERVER":
				case "SERVER-PC":
				case "DuckPC":
					if (Operators.CompareString(cmbType.Text, "Local", TextCompare: false) == 0)
					{
						string left4 = cmbConnection.Text;
						if (Operators.CompareString(left4, "SCTEX", TextCompare: false) == 0 || Operators.CompareString(left4, "SCTEXAgency", TextCompare: false) == 0)
						{
							modVariable.strMasterConnection = "Data Source=SERVER-PC\\SQLSERVER;Initial Catalog=master;User=kainitz;Password=blue;";
							modVariable.strConnection = "Data Source=SERVER-PC\\SQLSERVER;Initial Catalog=" + modVariable.strPrimary + ";User=kainitz;Password=blue;";
						}
						else
						{
							modVariable.strMasterConnection = "server=(local);database=master;integrated security=true;";
							modVariable.strConnection = "server=(local);database=" + modVariable.strPrimary + ";integrated security=true;";
						}
					}
					else
					{
						string left5 = cmbConnection.Text;
						if (Operators.CompareString(left5, "SCTEX", TextCompare: false) == 0 || Operators.CompareString(left5, "SCTEXAgency", TextCompare: false) == 0)
						{
							modVariable.strMasterConnection = "Data Source=SERVER-PC\\SQLSERVER;Initial Catalog=master;User=kainitz;Password=blue;";
							modVariable.strConnection = "Data Source=SERVER-PC\\SQLSERVER;Initial Catalog=" + modVariable.strPrimary + ";User=kainitz;Password=blue;";
						}
						else
						{
							modVariable.strMasterConnection = "server=(local);database=master;integrated security=true;";
							modVariable.strConnection = "server=(local);database=" + modVariable.strPrimary + ";integrated security=true;";
						}
					}
					break;
				case "ACCTG-SERVER":
					if (Operators.CompareString(cmbType.Text, "Local", TextCompare: false) == 0)
					{
						modVariable.strMasterConnection = "server=(local)\\SQL2014;database=master;integrated security=true;";
						modVariable.strConnection = "server=(local)\\SQL2014;database=" + modVariable.strPrimary + ";integrated security=true;";
					}
					else
					{
						modVariable.strMasterConnection = "Data Source=ACCTG-SERVER\\SQL2014;Initial Catalog=master;User=kainitz;Password=blue;";
						modVariable.strConnection = "Data Source=ACCTG-SERVER\\SQL2014;Initial Catalog=" + modVariable.strPrimary + ";User=kainitz;Password=blue;";
					}
					break;
				case "Ellaine-IP":
					if (Operators.CompareString(cmbType.Text, "Local", TextCompare: false) == 0)
					{
						modVariable.strMasterConnection = "Data Source=ACCTG-SERVER\\SQL2014;Initial Catalog=master;User=kainitz;Password=blue;";
						modVariable.strConnection = "Data Source=ACCTG-SERVER\\SQL2014;Initial Catalog=" + modVariable.strPrimary + ";User=kainitz;Password=blue;";
					}
					else
					{
						modVariable.strMasterConnection = "server=(local);database=master;integrated security=true;";
						modVariable.strConnection = "server=(local);database=" + modVariable.strPrimary + ";integrated security=true;";
					}
					break;
				case "AUDIT-OIC-MDC":
					if (Operators.CompareString(cmbType.Text, "Local", TextCompare: false) == 0)
					{
						modVariable.strMasterConnection = "server=(local)\\SQL2014;database=master;integrated security=true;";
						modVariable.strConnection = "server=(local)\\SQL2014;database=" + modVariable.strPrimary + ";integrated security=true;";
					}
					else
					{
						modVariable.strMasterConnection = "Data Source=AUDIT-OIC-MDC\\SQL2014;Initial Catalog=master;User=kainitz;Password=blue;";
						modVariable.strConnection = "Data Source=AUDIT-OIC-MDC\\SQL2014;Initial Catalog=" + modVariable.strPrimary + ";User=kainitz;Password=blue;";
					}
					break;
				case "QNESERVER":
					if (Operators.CompareString(cmbType.Text, "Local", TextCompare: false) == 0)
					{
						switch (cmbConnection.Text)
						{
						case "Astron":
							modVariable.strMasterConnection = "Data Source=ACCTG-SERVER\\SQL2014;Initial Catalog=master;User=kainitz;Password=blue;";
							modVariable.strConnection = "Data Source=ACCTG-SERVER\\SQL2014;Initial Catalog=" + modVariable.strPrimary + ";User=kainitz;Password=blue;";
							break;
						case "Unibest":
							modVariable.strMasterConnection = "Data Source=QNESERVER\\SQL2014;Initial Catalog=master;User=kainitz;Password=blue;";
							modVariable.strConnection = "Data Source=QNESERVER\\SQL2014;Initial Catalog=" + modVariable.strPrimary + ";User=kainitz;Password=blue;";
							break;
						case "Potato":
							modVariable.strMasterConnection = "server=QNESERVER\\SQL2014;database=master;integrated security=true;";
							modVariable.strConnection = "server=QNESERVER\\SQL2014;database=" + modVariable.strPrimary + ";integrated security=true;";
							break;
						case "Kainitz":
						case "Signal":
						case "Origin":
						case "GoldenSun":
						case "Wellington":
						case "HighTension":
						case "OceanCoast":
							modVariable.strMasterConnection = "Data Source=" + modVariable.strSystemMachine + "\\SQL2014;Initial Catalog=master;User=kainitz;Password=blue;";
							modVariable.strConnection = "Data Source=" + modVariable.strSystemMachine + "\\SQL2014;Initial Catalog=" + modVariable.strPrimary + ";User=kainitz;Password=blue;";
							break;
						case "NCF":
							modVariable.strMasterConnection = "Data Source=AUDIT-OIC-MDC\\SQL2014;Initial Catalog=master;User=kainitz;Password=blue;";
							modVariable.strConnection = "Data Source=AUDIT-OIC-MDC\\SQL2014;Initial Catalog=" + modVariable.strPrimary + ";User=kainitz;Password=blue;";
							break;
						}
					}
					break;
				case "WIN-EB3BU70HO9M":
					if (Operators.CompareString(cmbType.Text, "Local", TextCompare: false) == 0)
					{
						string left6 = cmbConnection.Text;
						if (Operators.CompareString(left6, "SouthGlobalSteel", TextCompare: false) == 0 || Operators.CompareString(left6, "SouthGlobalSteelAgency", TextCompare: false) == 0)
						{
							modVariable.strMasterConnection = "server=WIN-EB3BU70HO9M\\SQL2014;database=master;integrated security=true;";
							modVariable.strConnection = "server=WIN-EB3BU70HO9M\\SQL2014;database=" + modVariable.strPrimary + ";integrated security=true;";
						}
					}
					break;
				default:
					if (Operators.CompareString(cmbType.Text, "Local", TextCompare: false) == 0)
					{
						switch (cmbConnection.Text)
						{
						case "Astron":
							modVariable.strMasterConnection = "Data Source=ACCTG-SERVER\\SQL2014;Initial Catalog=master;User=kainitz;Password=blue;";
							modVariable.strConnection = "Data Source=ACCTG-SERVER\\SQL2014;Initial Catalog=" + modVariable.strPrimary + ";User=kainitz;Password=blue;";
							break;
						case "Unibest":
							modVariable.strMasterConnection = "Data Source=QNESERVER\\SQL2014;Initial Catalog=master;User=kainitz;Password=blue;";
							modVariable.strConnection = "Data Source=QNESERVER\\SQL2014;Initial Catalog=" + modVariable.strPrimary + ";User=kainitz;Password=blue;";
							break;
						case "Potato":
						case "HomeCartel":
							modVariable.strMasterConnection = "server=(local)\\SQL2014;database=master;integrated security=true;";
							modVariable.strConnection = "server=(local)\\SQL2014;database=" + modVariable.strPrimary + ";integrated security=true;";
							break;
						case "SCTEX":
						case "SCTEXAgency":
							modVariable.strMasterConnection = "Data Source=SERVER-PC\\SQLSERVER;Initial Catalog=master;User=kainitz;Password=blue;";
							modVariable.strConnection = "Data Source=SERVER-PC\\SQLSERVER;Initial Catalog=" + modVariable.strPrimary + ";User=kainitz;Password=blue;";
							break;
						case "Kainitz":
						case "Signal":
							modVariable.strMasterConnection = "Data Source=" + modVariable.strSystemMachine + "\\SQL2014;Initial Catalog=master;User=kainitz;Password=blue;";
							modVariable.strConnection = "Data Source=" + modVariable.strSystemMachine + "\\SQL2014;Initial Catalog=" + modVariable.strPrimary + ";User=kainitz;Password=blue;";
							break;
						case "Origin":
						case "GoldenSun":
						case "Wellington":
						case "HighTension":
						case "OceanCoast":
						case "CenturySun":
							modVariable.strMasterConnection = "Data Source=" + modVariable.strSystemMachine + "\\SQL2014;Initial Catalog=master;User=kainitz;Password=blue;";
							modVariable.strConnection = "Data Source=" + modVariable.strSystemMachine + "\\SQL2014;Initial Catalog=" + modVariable.strPrimary + ";User=kainitz;Password=blue;";
							break;
						case "NCF":
							modVariable.strMasterConnection = "Data Source=AUDIT-OIC-MDC\\SQL2014;Initial Catalog=master;User=kainitz;Password=blue;";
							modVariable.strConnection = "Data Source=AUDIT-OIC-MDC\\SQL2014;Initial Catalog=" + modVariable.strPrimary + ";User=kainitz;Password=blue;";
							break;
						case "PhilNation":
							modVariable.strMasterConnection = "Data Source=SERVER;Initial Catalog=master;User=kainitz;Password=blue;";
							modVariable.strConnection = "Data Source=SERVER;Initial Catalog=" + modVariable.strPrimary + ";User=kainitz;Password=blue;";
							break;
						case "SouthGlobalSteel":
						case "SouthGlobalSteelAgency":
							modVariable.strMasterConnection = "Data Source=WIN-EB3BU70HO9M\\SQL2014;Initial Catalog=master;User=kainitz;Password=blue;";
							modVariable.strConnection = "Data Source=WIN-EB3BU70HO9M\\SQL2014;Initial Catalog=" + modVariable.strPrimary + ";User=kainitz;Password=blue;";
							break;
						case "Laguna":
						case "LagunaAgency":
							modVariable.strMasterConnection = "Data Source=SERVER-PC;Initial Catalog=master;User=kainitz;Password=blue;";
							modVariable.strConnection = "Data Source=SERVER-PC;Initial Catalog=" + modVariable.strPrimary + ";User=kainitz;Password=blue;";
							break;
						case "JTGO":
						case "JTGOPotato":
							modVariable.strMasterConnection = "Data Source=192.168.254.102\\DESKTOP-R9R6QVQ,1433;Initial Catalog=master;User=kainitz;Password=blue;";
							modVariable.strConnection = "Data Source=192.168.254.102\\DESKTOP-R9R6QVQ,1433;Initial Catalog=" + modVariable.strPrimary + ";User=kainitz;Password=blue;";
							break;
						}
					}
					else if (Operators.CompareString(cmbType.Text, "Manual", TextCompare: false) == 0)
					{
						string left3 = cmbConnection.Text;
						if (Operators.CompareString(left3, "Kainitz", TextCompare: false) == 0 || Operators.CompareString(left3, "Signal", TextCompare: false) == 0)
						{
							modVariable.strMasterConnection = "Data Source=" + txtManual.Text.Trim() + "\\SQL2014,1500;Initial Catalog=master;User=kainitz;Password=blue;";
							modVariable.strConnection = "Data Source=" + txtManual.Text.Trim() + "\\SQL2014,1500;Initial Catalog=" + modVariable.strPrimary + ";User=kainitz;Password=blue;";
						}
					}
					else
					{
						switch (cmbConnection.Text)
						{
						case "Astron":
						case "Potato":
						case "Unibest":
							modVariable.strMasterConnection = "server=(local);database=master;integrated security=true;";
							modVariable.strConnection = "server=(local);database=" + modVariable.strPrimary + ";integrated security=true;";
							break;
						case "Kainitz":
						case "Signal":
							modVariable.strMasterConnection = "Data Source=" + modVariable.strSystemMachine + "\\SQL2014,1500;Initial Catalog=master;User=kainitz;Password=blue;";
							modVariable.strConnection = "Data Source=" + modVariable.strSystemMachine + "\\SQL2014,1500;Initial Catalog=" + modVariable.strPrimary + ";User=kainitz;Password=blue;";
							break;
						case "JTGO":
						case "JTGOPotato":
							modVariable.strMasterConnection = "Data Source=100.69.195.50\\DESKTOP-R9R6QVQ,1433;Initial Catalog=master;User=kainitz;Password=blue;";
							modVariable.strConnection = "Data Source=100.69.195.50\\DESKTOP-R9R6QVQ,1433;Initial Catalog=" + modVariable.strPrimary + ";User=kainitz;Password=blue;";
							break;
						case "Northlandia":
							modVariable.strMasterConnection = "Data Source=100.93.69.110\\DuckPC,1433;Initial Catalog=master;User=kainitz;Password=blue;";
							modVariable.strConnection = "Data Source=100.93.69.110\\DuckPC,1433;Initial Catalog=" + modVariable.strPrimary + ";User=kainitz;Password=blue;";
							break;
						case "HomeCartel":
							modVariable.strMasterConnection = "Data Source=Server-Admin-PC\\SQL2014;Initial Catalog=master;User=kainitz;Password=blue;";
							modVariable.strConnection = "Data Source=Server-Admin-PC\\SQL2014;Initial Catalog=" + modVariable.strPrimary + ";User=kainitz;Password=blue;";
							break;
						}
					}
					break;
				}
			}
		}
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection,
			CommandText = "Select code, position_code, password FROM [User] WHERE active = 'Y' AND code =" + txtUser.Text
		};
		sqlConnection.Open();
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			if (Operators.CompareString(left, sqlDataReader.GetString(2).Trim(), TextCompare: false) != 0)
			{
				blnPass = false;
				modMessages.AccessInfo();
				txtUser.Focus();
			}
			modVariable.strShareCurrentEmployee = Conversions.ToString(sqlDataReader.GetValue(0));
			strShareCurrentPosition = sqlDataReader.GetInt32(1).ToString();
		}
		else
		{
			modVariable.strShareCurrentEmployee = "";
			blnPass = false;
			modMessages.AccessInfo();
			txtUser.Focus();
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		if (blnPass)
		{
			modVariable.strShareCompanyName = modFunctions.GetCompanyName();
			modFunctions.GetUserAccessDepartment();
			modVariable.strShareCurrentPosition = strShareCurrentPosition;
			Close();
		}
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

	private void frmPassword_FormClosed(object sender, FormClosedEventArgs e)
	{
		if (Operators.CompareString(modVariable.strShareCurrentPosition, "", TextCompare: false) == 0)
		{
			modVariable.blnShareFirstPasswordClose = true;
		}
		Owner.Show();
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
		cmbConnection.SelectedIndex = 0;
		cmbType.SelectedIndex = 0;
	}

	private void frmPassword_KeyDown(object sender, KeyEventArgs e)
	{
		FormKeyDown(e);
	}

	private void frmPassword_Paint(object sender, PaintEventArgs e)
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
