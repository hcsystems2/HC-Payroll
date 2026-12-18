using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Payroll_App.My.Resources;

namespace Payroll_App;

[DesignerGenerated]
public class frmUTChangePassword : Form
{
	public enum ResizeDirection
	{
		None,
		Left,
		TopLeft,
		Top,
		TopRight,
		Right,
		BottomRight,
		Bottom,
		BottomLeft
	}

	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCode")]
	private Label _lblCode;

	[CompilerGenerated]
	[AccessedThroughProperty("grpAccount")]
	private GroupBox _grpAccount;

	[CompilerGenerated]
	[AccessedThroughProperty("txtPassword")]
	private ccTextBox _txtPassword;

	[CompilerGenerated]
	[AccessedThroughProperty("lblRetypePassword")]
	private Label _lblRetypePassword;

	[CompilerGenerated]
	[AccessedThroughProperty("txtRetypePassword")]
	private ccTextBox _txtRetypePassword;

	[CompilerGenerated]
	[AccessedThroughProperty("lblPassword")]
	private Label _lblPassword;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCodeNumber")]
	private Label _lblCodeNumber;

	[CompilerGenerated]
	[AccessedThroughProperty("btnTitle")]
	private Button _btnTitle;

	[CompilerGenerated]
	[AccessedThroughProperty("btnMinimize")]
	private Button _btnMinimize;

	[CompilerGenerated]
	[AccessedThroughProperty("btnClose")]
	private Button _btnClose;

	[CompilerGenerated]
	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	public string strCurrentForm;

	public string strAccessForm;

	private bool drag;

	private int mousex;

	private int mousey;

	private const int BorderWidth = 6;

	private ResizeDirection _resizeDir;

	private bool blnPass;

	private const int WM_NCLBUTTONDOWN = 161;

	private const int HTBORDER = 18;

	private const int HTBOTTOM = 15;

	private const int HTBOTTOMLEFT = 16;

	private const int HTBOTTOMRIGHT = 17;

	private const int HTCAPTION = 2;

	private const int HTLEFT = 10;

	private const int HTRIGHT = 11;

	private const int HTTOP = 12;

	private const int HTTOPLEFT = 13;

	private const int HTTOPRIGHT = 14;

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

	internal virtual Label lblRetypePassword
	{
		[CompilerGenerated]
		get
		{
			return _lblRetypePassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblRetypePassword = value;
		}
	}

	internal virtual ccTextBox txtRetypePassword
	{
		[CompilerGenerated]
		get
		{
			return _txtRetypePassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtRetypePassword = value;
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

	protected virtual Button btnUpdate
	{
		[CompilerGenerated]
		get
		{
			return _btnUpdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnUpdate_Click;
			Button button = _btnUpdate;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnUpdate = value;
			button = _btnUpdate;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	public ResizeDirection resizeDir
	{
		get
		{
			return _resizeDir;
		}
		set
		{
			_resizeDir = value;
			switch (value)
			{
			case ResizeDirection.Left:
				Cursor = Cursors.SizeWE;
				break;
			case ResizeDirection.Right:
				Cursor = Cursors.SizeWE;
				break;
			case ResizeDirection.Top:
				Cursor = Cursors.SizeNS;
				break;
			case ResizeDirection.Bottom:
				Cursor = Cursors.SizeNS;
				break;
			case ResizeDirection.BottomLeft:
				Cursor = Cursors.SizeNESW;
				break;
			case ResizeDirection.TopRight:
				Cursor = Cursors.SizeNESW;
				break;
			case ResizeDirection.BottomRight:
				Cursor = Cursors.SizeNWSE;
				break;
			case ResizeDirection.TopLeft:
				Cursor = Cursors.SizeNWSE;
				break;
			default:
				Cursor = Cursors.Default;
				break;
			}
		}
	}

	public frmUTChangePassword()
	{
		Load += frmUTUtilityChangePassword_Load;
		Closing += frmUTUtilityChangePassword_Closing;
		EnabledChanged += frmUTUtilityChangePassword_EnabledChanged;
		KeyDown += frmUTUtilityChangePassword_KeyDown;
		Paint += frmUTUtilityChangePassword_Paint;
		MouseDown += frmUTUtilityChangePassword_MouseDown;
		MouseMove += frmUTUtilityChangePassword_MouseMove;
		_resizeDir = ResizeDirection.None;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Payroll_App.frmUTChangePassword));
		this._pnlData = new System.Windows.Forms.Panel();
		this._lblCode = new System.Windows.Forms.Label();
		this._grpAccount = new System.Windows.Forms.GroupBox();
		this._lblPassword = new System.Windows.Forms.Label();
		this._txtPassword = new Payroll_App.ccTextBox();
		this._lblRetypePassword = new System.Windows.Forms.Label();
		this._txtRetypePassword = new Payroll_App.ccTextBox();
		this._lblCodeNumber = new System.Windows.Forms.Label();
		this._btnTitle = new System.Windows.Forms.Button();
		this._btnMinimize = new System.Windows.Forms.Button();
		this._btnClose = new System.Windows.Forms.Button();
		this._btnUpdate = new System.Windows.Forms.Button();
		this._pnlData.SuspendLayout();
		this._grpAccount.SuspendLayout();
		base.SuspendLayout();
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._lblCode);
		this._pnlData.Controls.Add(this._grpAccount);
		this._pnlData.Controls.Add(this._lblCodeNumber);
		this._pnlData.Location = new System.Drawing.Point(12, 65);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(392, 154);
		this._pnlData.TabIndex = 0;
		this._lblCode.AutoSize = true;
		this._lblCode.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCode.Location = new System.Drawing.Point(27, 15);
		this._lblCode.Name = "lblCode";
		this._lblCode.Size = new System.Drawing.Size(35, 15);
		this._lblCode.TabIndex = 85;
		this._lblCode.Text = "Code";
		this._grpAccount.Controls.Add(this._lblPassword);
		this._grpAccount.Controls.Add(this._txtPassword);
		this._grpAccount.Controls.Add(this._lblRetypePassword);
		this._grpAccount.Controls.Add(this._txtRetypePassword);
		this._grpAccount.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpAccount.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpAccount.Location = new System.Drawing.Point(19, 44);
		this._grpAccount.Name = "grpAccount";
		this._grpAccount.Size = new System.Drawing.Size(355, 92);
		this._grpAccount.TabIndex = 0;
		this._grpAccount.TabStop = false;
		this._grpAccount.Text = "Change Password";
		this._lblPassword.AutoSize = true;
		this._lblPassword.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPassword.ForeColor = System.Drawing.Color.Black;
		this._lblPassword.Location = new System.Drawing.Point(6, 28);
		this._lblPassword.Name = "lblPassword";
		this._lblPassword.Size = new System.Drawing.Size(59, 15);
		this._lblPassword.TabIndex = 87;
		this._lblPassword.Text = "Password";
		this._txtPassword.BackColor = System.Drawing.Color.White;
		this._txtPassword.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtPassword.ForeColor = System.Drawing.Color.Black;
		this._txtPassword.Location = new System.Drawing.Point(125, 25);
		this._txtPassword.MaxLength = 20;
		this._txtPassword.Name = "txtPassword";
		this._txtPassword.PasswordChar = '*';
		this._txtPassword.Size = new System.Drawing.Size(218, 23);
		this._txtPassword.TabIndex = 0;
		this._lblRetypePassword.AutoSize = true;
		this._lblRetypePassword.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblRetypePassword.ForeColor = System.Drawing.Color.Black;
		this._lblRetypePassword.Location = new System.Drawing.Point(6, 59);
		this._lblRetypePassword.Name = "lblRetypePassword";
		this._lblRetypePassword.Size = new System.Drawing.Size(101, 15);
		this._lblRetypePassword.TabIndex = 85;
		this._lblRetypePassword.Text = "Retype Password";
		this._txtRetypePassword.BackColor = System.Drawing.Color.White;
		this._txtRetypePassword.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtRetypePassword.ForeColor = System.Drawing.Color.Black;
		this._txtRetypePassword.Location = new System.Drawing.Point(125, 56);
		this._txtRetypePassword.MaxLength = 20;
		this._txtRetypePassword.Name = "txtRetypePassword";
		this._txtRetypePassword.PasswordChar = '*';
		this._txtRetypePassword.Size = new System.Drawing.Size(218, 23);
		this._txtRetypePassword.TabIndex = 1;
		this._lblCodeNumber.BackColor = System.Drawing.Color.White;
		this._lblCodeNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblCodeNumber.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCodeNumber.Location = new System.Drawing.Point(111, 12);
		this._lblCodeNumber.Name = "lblCodeNumber";
		this._lblCodeNumber.Size = new System.Drawing.Size(106, 22);
		this._lblCodeNumber.TabIndex = 86;
		this._lblCodeNumber.Text = "NEW";
		this._lblCodeNumber.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._btnTitle.BackColor = System.Drawing.Color.White;
		this._btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this._btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this._btnTitle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnTitle.Font = new System.Drawing.Font("Century Gothic", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnTitle.ForeColor = System.Drawing.Color.Black;
		this._btnTitle.Location = new System.Drawing.Point(12, 12);
		this._btnTitle.Name = "btnTitle";
		this._btnTitle.Size = new System.Drawing.Size(333, 25);
		this._btnTitle.TabIndex = 76;
		this._btnTitle.TabStop = false;
		this._btnTitle.Text = " UTILITY - CHANGE PASSWORD";
		this._btnTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._btnTitle.UseVisualStyleBackColor = false;
		this._btnMinimize.BackgroundImage = Payroll_App.My.Resources.Resources.Minimize;
		this._btnMinimize.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this._btnMinimize.FlatAppearance.BorderSize = 0;
		this._btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this._btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this._btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnMinimize.Location = new System.Drawing.Point(351, 13);
		this._btnMinimize.Name = "btnMinimize";
		this._btnMinimize.Size = new System.Drawing.Size(24, 24);
		this._btnMinimize.TabIndex = 78;
		this._btnMinimize.TabStop = false;
		this._btnMinimize.UseVisualStyleBackColor = true;
		this._btnClose.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnClose.BackgroundImage");
		this._btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this._btnClose.FlatAppearance.BorderSize = 0;
		this._btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this._btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this._btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnClose.Location = new System.Drawing.Point(381, 13);
		this._btnClose.Name = "btnClose";
		this._btnClose.Size = new System.Drawing.Size(24, 24);
		this._btnClose.TabIndex = 77;
		this._btnClose.TabStop = false;
		this._btnClose.UseVisualStyleBackColor = true;
		this._btnUpdate.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnUpdate.FlatAppearance.BorderSize = 0;
		this._btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnUpdate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnUpdate.ForeColor = System.Drawing.Color.Black;
		this._btnUpdate.Location = new System.Drawing.Point(324, 225);
		this._btnUpdate.Name = "btnUpdate";
		this._btnUpdate.Size = new System.Drawing.Size(80, 25);
		this._btnUpdate.TabIndex = 1;
		this._btnUpdate.Text = "&UPDATE";
		this._btnUpdate.UseVisualStyleBackColor = false;
		base.AcceptButton = this._btnUpdate;
		this.BackColor = System.Drawing.Color.White;
		base.ClientSize = new System.Drawing.Size(416, 261);
		base.Controls.Add(this._btnUpdate);
		base.Controls.Add(this._btnMinimize);
		base.Controls.Add(this._btnClose);
		base.Controls.Add(this._pnlData);
		base.Controls.Add(this._btnTitle);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.KeyPreview = true;
		base.Margin = new System.Windows.Forms.Padding(4);
		base.Name = "frmUTChangePassword";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this._pnlData.ResumeLayout(false);
		this._pnlData.PerformLayout();
		this._grpAccount.ResumeLayout(false);
		this._grpAccount.PerformLayout();
		base.ResumeLayout(false);
	}

	[DllImport("user32.dll")]
	public static extern bool ReleaseCapture();

	[DllImport("user32.dll")]
	public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

	private void MoveForm()
	{
		ReleaseCapture();
		SendMessage(Handle, 161, 2, 0);
	}

	private void ResizeForm(ResizeDirection direction)
	{
		int num = -1;
		switch (direction)
		{
		case ResizeDirection.Left:
			num = 10;
			break;
		case ResizeDirection.TopLeft:
			num = 13;
			break;
		case ResizeDirection.Top:
			num = 12;
			break;
		case ResizeDirection.TopRight:
			num = 14;
			break;
		case ResizeDirection.Right:
			num = 11;
			break;
		case ResizeDirection.BottomRight:
			num = 17;
			break;
		case ResizeDirection.Bottom:
			num = 15;
			break;
		case ResizeDirection.BottomLeft:
			num = 16;
			break;
		}
		if (num != -1)
		{
			ReleaseCapture();
			SendMessage(Handle, 161, num, 0);
		}
	}

	private void ProcessUpdate()
	{
		SqlConnection myConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.Text;
		sqlCommand.Connection = myConnection;
		blnPass = true;
		ValidateData();
		if (blnPass && modMessages.UpdateMessage() == 1)
		{
			string value = modCipher.FindCipher(txtPassword.Text);
			Enabled = false;
			myConnection.Open();
			SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
			sqlCommand.CommandText = "UPDATE [User] SET password = @password WHERE code = @code";
			sqlCommand.Parameters.AddWithValue("@code", lblCodeNumber.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@password", value);
			sqlCommand.ExecuteNonQuery();
			modFunctions.AddProcess(strAccessForm, 3, Conversions.ToDecimal(lblCodeNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneUpdateInfo();
			txtPassword.Focus();
		}
	}

	private void ValidateData()
	{
		txtPassword.Text = Strings.Replace(txtPassword.Text, "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtRetypePassword.Text = Strings.Replace(txtRetypePassword.Text, "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		string strFieldName = lblPassword.Text;
		ref bool reference = ref blnPass;
		TextBox o = txtPassword;
		modValidation.NotBlank(strFieldName, ref reference, ref o);
		txtPassword = (ccTextBox)o;
		string strFieldName2 = lblRetypePassword.Text;
		ref bool reference2 = ref blnPass;
		o = txtRetypePassword;
		modValidation.NotBlank(strFieldName2, ref reference2, ref o);
		txtRetypePassword = (ccTextBox)o;
		if (((txtPassword.Text.Length != 0) & (txtRetypePassword.Text.Length != 0)) && Operators.CompareString(txtPassword.Text, txtRetypePassword.Text, TextCompare: false) != 0)
		{
			blnPass = false;
			modMessages.PasswordError();
			txtPassword.Focus();
		}
	}

	private void btnClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnMinimize_Click(object sender, EventArgs e)
	{
		WindowState = FormWindowState.Minimized;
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

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		ProcessUpdate();
	}

	private void frmUTUtilityChangePassword_Load(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		modVariable.strShareOverwriteAccess = "";
		txtPassword.lblAssign = lblPassword;
		txtRetypePassword.lblAssign = lblRetypePassword;
		lblCodeNumber.Text = modVariable.strShareCurrentEmployee;
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = "SELECT * FROM [User] WHERE code=" + lblCodeNumber.Text;
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			lblCodeNumber.Text = Conversions.ToString(sqlDataReader.GetValue(0));
			txtPassword.Text = modCipher.FindUncipher(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(8))));
			txtRetypePassword.Text = modCipher.FindUncipher(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(8))));
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		modVariable.strShareSearchCodeNumber = "";
		txtPassword.Focus();
	}

	private void frmUTUtilityChangePassword_Closing(object sender, CancelEventArgs e)
	{
		Owner.Show();
	}

	private void frmUTUtilityChangePassword_EnabledChanged(object sender, EventArgs e)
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

	private void frmUTUtilityChangePassword_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmUTUtilityChangePassword_Paint(object sender, PaintEventArgs e)
	{
		Pen pen = new Pen(Color.Black, 1f);
		Graphics graphics = CreateGraphics();
		int num = Size.Width;
		int num2 = Size.Height;
		graphics.Clear(Color.White);
		checked
		{
			graphics.DrawRectangle(pen, 0, 0, num - 1, num2 - 1);
		}
	}

	private void frmUTUtilityChangePassword_MouseDown(object sender, MouseEventArgs e)
	{
		if ((e.Button == MouseButtons.Left) & (WindowState != FormWindowState.Maximized))
		{
			ResizeForm(resizeDir);
		}
	}

	private void frmUTUtilityChangePassword_MouseMove(object sender, MouseEventArgs e)
	{
		checked
		{
			if ((e.Location.X < 6) & (e.Location.Y < 6))
			{
				resizeDir = ResizeDirection.TopLeft;
			}
			else if ((e.Location.X < 6) & (e.Location.Y > Height - 6))
			{
				resizeDir = ResizeDirection.BottomLeft;
			}
			else if ((e.Location.X > Width - 6) & (e.Location.Y > Height - 6))
			{
				resizeDir = ResizeDirection.BottomRight;
			}
			else if ((e.Location.X > Width - 6) & (e.Location.Y < 6))
			{
				resizeDir = ResizeDirection.TopRight;
			}
			else if (e.Location.X < 6)
			{
				resizeDir = ResizeDirection.Left;
			}
			else if (e.Location.X > Width - 6)
			{
				resizeDir = ResizeDirection.Right;
			}
			else if (e.Location.Y < 6)
			{
				resizeDir = ResizeDirection.Top;
			}
			else if (e.Location.Y > Height - 6)
			{
				resizeDir = ResizeDirection.Bottom;
			}
			else
			{
				resizeDir = ResizeDirection.None;
			}
		}
	}
}
