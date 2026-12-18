using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Payroll_App.My.Resources;

namespace Payroll_App;

[DesignerGenerated]
public class frmAUV : Form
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
	[AccessedThroughProperty("btnAdd")]
	private Button _btnAdd;

	[CompilerGenerated]
	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[CompilerGenerated]
	[AccessedThroughProperty("btnClose")]
	private Button _btnClose;

	[CompilerGenerated]
	[AccessedThroughProperty("btnMinimize")]
	private Button _btnMinimize;

	[CompilerGenerated]
	[AccessedThroughProperty("btnTitle")]
	private Button _btnTitle;

	[CompilerGenerated]
	[AccessedThroughProperty("btnVoid")]
	private Button _btnVoid;

	[CompilerGenerated]
	[AccessedThroughProperty("btnArrowDown")]
	private ccArrowDownButton _btnArrowDown;

	[CompilerGenerated]
	[AccessedThroughProperty("btnArrowUp")]
	private ccArrowUpButton _btnArrowUp;

	[CompilerGenerated]
	[AccessedThroughProperty("btnF5")]
	private Button _btnF5;

	[CompilerGenerated]
	[AccessedThroughProperty("btnF2")]
	private Button _btnF2;

	public string strCurrentForm;

	public string strAccessForm;

	private bool drag;

	private int mousex;

	private int mousey;

	private const int BorderWidth = 6;

	private ResizeDirection _resizeDir;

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

	protected virtual Button btnAdd
	{
		[CompilerGenerated]
		get
		{
			return _btnAdd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnAdd_Click;
			Button button = _btnAdd;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnAdd = value;
			button = _btnAdd;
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

	protected virtual Button btnVoid
	{
		[CompilerGenerated]
		get
		{
			return _btnVoid;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnVoid_Click;
			Button button = _btnVoid;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnVoid = value;
			button = _btnVoid;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	protected virtual ccArrowDownButton btnArrowDown
	{
		[CompilerGenerated]
		get
		{
			return _btnArrowDown;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnArrowDown_Click;
			ccArrowDownButton ccArrowDownButton2 = _btnArrowDown;
			if (ccArrowDownButton2 != null)
			{
				ccArrowDownButton2.Click -= value2;
			}
			_btnArrowDown = value;
			ccArrowDownButton2 = _btnArrowDown;
			if (ccArrowDownButton2 != null)
			{
				ccArrowDownButton2.Click += value2;
			}
		}
	}

	protected virtual ccArrowUpButton btnArrowUp
	{
		[CompilerGenerated]
		get
		{
			return _btnArrowUp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnArrowUp_Click;
			ccArrowUpButton ccArrowUpButton2 = _btnArrowUp;
			if (ccArrowUpButton2 != null)
			{
				ccArrowUpButton2.Click -= value2;
			}
			_btnArrowUp = value;
			ccArrowUpButton2 = _btnArrowUp;
			if (ccArrowUpButton2 != null)
			{
				ccArrowUpButton2.Click += value2;
			}
		}
	}

	protected virtual Button btnF5
	{
		[CompilerGenerated]
		get
		{
			return _btnF5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnF5_Click;
			Button button = _btnF5;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnF5 = value;
			button = _btnF5;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	protected virtual Button btnF2
	{
		[CompilerGenerated]
		get
		{
			return _btnF2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnF2_Click;
			Button button = _btnF2;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnF2 = value;
			button = _btnF2;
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

	public frmAUV()
	{
		Closing += frmAUD_Closing;
		EnabledChanged += frmAUD_EnabledChanged;
		Load += frmAUD_Load;
		KeyDown += frmAUD_KeyDown;
		Paint += frmAUD_Paint;
		MouseDown += frmAUD_MouseDown;
		MouseMove += frmAUD_MouseMove;
		_resizeDir = ResizeDirection.None;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Payroll_App.frmAUV));
		this._btnAdd = new System.Windows.Forms.Button();
		this._btnUpdate = new System.Windows.Forms.Button();
		this._btnVoid = new System.Windows.Forms.Button();
		this._btnMinimize = new System.Windows.Forms.Button();
		this._btnClose = new System.Windows.Forms.Button();
		this._btnTitle = new System.Windows.Forms.Button();
		this._btnArrowDown = new Payroll_App.ccArrowDownButton();
		this._btnArrowUp = new Payroll_App.ccArrowUpButton();
		this._btnF5 = new System.Windows.Forms.Button();
		this._btnF2 = new System.Windows.Forms.Button();
		base.SuspendLayout();
		this._btnAdd.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnAdd.FlatAppearance.BorderSize = 0;
		this._btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnAdd.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnAdd.ForeColor = System.Drawing.Color.Black;
		this._btnAdd.Location = new System.Drawing.Point(506, 292);
		this._btnAdd.Name = "btnAdd";
		this._btnAdd.Size = new System.Drawing.Size(80, 25);
		this._btnAdd.TabIndex = 2;
		this._btnAdd.Text = "&ADD";
		this._btnAdd.UseVisualStyleBackColor = false;
		this._btnUpdate.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnUpdate.FlatAppearance.BorderSize = 0;
		this._btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnUpdate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnUpdate.ForeColor = System.Drawing.Color.Black;
		this._btnUpdate.Location = new System.Drawing.Point(506, 292);
		this._btnUpdate.Name = "btnUpdate";
		this._btnUpdate.Size = new System.Drawing.Size(80, 25);
		this._btnUpdate.TabIndex = 3;
		this._btnUpdate.Text = "&UPDATE";
		this._btnUpdate.UseVisualStyleBackColor = false;
		this._btnUpdate.Visible = false;
		this._btnVoid.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnVoid.FlatAppearance.BorderSize = 0;
		this._btnVoid.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnVoid.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnVoid.ForeColor = System.Drawing.Color.Black;
		this._btnVoid.Location = new System.Drawing.Point(12, 292);
		this._btnVoid.Name = "btnVoid";
		this._btnVoid.Size = new System.Drawing.Size(80, 25);
		this._btnVoid.TabIndex = 4;
		this._btnVoid.Text = "&VOID";
		this._btnVoid.UseVisualStyleBackColor = false;
		this._btnVoid.Visible = false;
		this._btnMinimize.BackgroundImage = Payroll_App.My.Resources.Resources.Minimize;
		this._btnMinimize.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this._btnMinimize.FlatAppearance.BorderSize = 0;
		this._btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this._btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this._btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnMinimize.Location = new System.Drawing.Point(545, 12);
		this._btnMinimize.Name = "btnMinimize";
		this._btnMinimize.Size = new System.Drawing.Size(24, 24);
		this._btnMinimize.TabIndex = 6;
		this._btnMinimize.TabStop = false;
		this._btnMinimize.UseVisualStyleBackColor = true;
		this._btnClose.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnClose.BackgroundImage");
		this._btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this._btnClose.FlatAppearance.BorderSize = 0;
		this._btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this._btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this._btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnClose.Location = new System.Drawing.Point(575, 12);
		this._btnClose.Name = "btnClose";
		this._btnClose.Size = new System.Drawing.Size(24, 24);
		this._btnClose.TabIndex = 5;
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
		this._btnTitle.Size = new System.Drawing.Size(527, 25);
		this._btnTitle.TabIndex = 75;
		this._btnTitle.TabStop = false;
		this._btnTitle.Text = " PAYROLL";
		this._btnTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._btnTitle.UseVisualStyleBackColor = false;
		this._btnArrowDown.BackgroundImage = Payroll_App.My.Resources.Resources.Arrow_Down;
		this._btnArrowDown.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnArrowDown.FlatAppearance.BorderSize = 0;
		this._btnArrowDown.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnArrowDown.Location = new System.Drawing.Point(575, 169);
		this._btnArrowDown.Name = "btnArrowDown";
		this._btnArrowDown.Size = new System.Drawing.Size(24, 24);
		this._btnArrowDown.TabIndex = 79;
		this._btnArrowDown.UseVisualStyleBackColor = true;
		this._btnArrowUp.BackgroundImage = Payroll_App.My.Resources.Resources.Arrow_Up_Disabled;
		this._btnArrowUp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnArrowUp.Enabled = false;
		this._btnArrowUp.FlatAppearance.BorderSize = 0;
		this._btnArrowUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnArrowUp.Location = new System.Drawing.Point(575, 139);
		this._btnArrowUp.Name = "btnArrowUp";
		this._btnArrowUp.Size = new System.Drawing.Size(24, 24);
		this._btnArrowUp.TabIndex = 78;
		this._btnArrowUp.UseVisualStyleBackColor = true;
		this._btnF5.BackColor = System.Drawing.Color.Transparent;
		this._btnF5.FlatAppearance.BorderSize = 0;
		this._btnF5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnF5.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btnF5.ForeColor = System.Drawing.Color.Red;
		this._btnF5.Location = new System.Drawing.Point(374, 14);
		this._btnF5.Name = "btnF5";
		this._btnF5.Size = new System.Drawing.Size(87, 20);
		this._btnF5.TabIndex = 80;
		this._btnF5.TabStop = false;
		this._btnF5.Text = "F5 - New Entry";
		this._btnF5.UseVisualStyleBackColor = false;
		this._btnF2.BackColor = System.Drawing.Color.Transparent;
		this._btnF2.FlatAppearance.BorderSize = 0;
		this._btnF2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnF2.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btnF2.ForeColor = System.Drawing.Color.Red;
		this._btnF2.Location = new System.Drawing.Point(467, 14);
		this._btnF2.Name = "btnF2";
		this._btnF2.Size = new System.Drawing.Size(72, 20);
		this._btnF2.TabIndex = 81;
		this._btnF2.TabStop = false;
		this._btnF2.Text = "F2 - Search";
		this._btnF2.UseVisualStyleBackColor = false;
		base.AcceptButton = this._btnAdd;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.White;
		base.ClientSize = new System.Drawing.Size(611, 329);
		base.Controls.Add(this._btnF2);
		base.Controls.Add(this._btnF5);
		base.Controls.Add(this._btnArrowDown);
		base.Controls.Add(this._btnArrowUp);
		base.Controls.Add(this._btnVoid);
		base.Controls.Add(this._btnMinimize);
		base.Controls.Add(this._btnClose);
		base.Controls.Add(this._btnTitle);
		base.Controls.Add(this._btnAdd);
		base.Controls.Add(this._btnUpdate);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.KeyPreview = true;
		base.Name = "frmAUV";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "PAYROLL";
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

	public virtual void RecordIn()
	{
	}

	public virtual void RecordOut()
	{
	}

	public virtual void FormKeyDown(KeyEventArgs e)
	{
		if (e.Alt & (e.KeyCode == Keys.E) & btnArrowDown.Enabled)
		{
			RecordIn();
		}
		else if (e.Alt & (e.KeyCode == Keys.R) & btnArrowUp.Enabled)
		{
			RecordOut();
		}
		else if (e.KeyCode == Keys.F2)
		{
			frmSearchTransaction frmSearchTransaction2 = new frmSearchTransaction();
			AddOwnedForm(frmSearchTransaction2);
			frmSearchTransaction2.strCurrentForm = strCurrentForm;
			frmSearchTransaction2.Show();
		}
		else if (e.KeyCode == Keys.F5)
		{
			PressF5();
		}
		else if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	public virtual void ModeAdd()
	{
		btnAdd.Visible = true;
		btnUpdate.Visible = false;
		btnVoid.Visible = false;
		AcceptButton = btnAdd;
		AdditionalAdd();
	}

	public virtual void AdditionalAdd()
	{
	}

	public virtual void ModeEdit()
	{
		btnAdd.Visible = false;
		btnUpdate.Visible = true;
		btnVoid.Visible = true;
		AcceptButton = btnUpdate;
		AdditionalEdit();
	}

	public virtual void AdditionalEdit()
	{
	}

	public virtual void ModeEnable()
	{
		btnVoid.Enabled = true;
		btnUpdate.Enabled = true;
	}

	public virtual void PressF5()
	{
	}

	public virtual void ProcessAdd()
	{
	}

	public virtual void ProcessVoid()
	{
	}

	public virtual void ProcessUpdate()
	{
	}

	public virtual void btnArrowDown_Click(object sender, EventArgs e)
	{
		RecordIn();
	}

	public virtual void btnArrowUp_Click(object sender, EventArgs e)
	{
		RecordOut();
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

	private void btnAdd_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(modCipher.FindAccess(modVariable.strShareCurrentPosition, strAccessForm, "ADD"), "Y", TextCompare: false) == 0)
		{
			ProcessAdd();
			return;
		}
		frmPasswordAUD frmPasswordAUD2 = new frmPasswordAUD();
		Hide();
		modVariable.strShareOverwriteAccess = "";
		AddOwnedForm(frmPasswordAUD2);
		frmPasswordAUD2.strForm = strAccessForm;
		frmPasswordAUD2.strAccess = "ADD";
		frmPasswordAUD2.ShowDialog();
	}

	private void btnVoid_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(modCipher.FindAccess(modVariable.strShareCurrentPosition, strAccessForm, "DELETE"), "Y", TextCompare: false) == 0)
		{
			ProcessVoid();
			return;
		}
		frmPasswordAUD frmPasswordAUD2 = new frmPasswordAUD();
		Hide();
		modVariable.strShareOverwriteAccess = "";
		AddOwnedForm(frmPasswordAUD2);
		frmPasswordAUD2.strForm = strAccessForm;
		frmPasswordAUD2.strAccess = "DELETE";
		frmPasswordAUD2.ShowDialog();
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(modCipher.FindAccess(modVariable.strShareCurrentPosition, strAccessForm, "UPDATE"), "Y", TextCompare: false) == 0)
		{
			ProcessUpdate();
			return;
		}
		frmPasswordAUD frmPasswordAUD2 = new frmPasswordAUD();
		Hide();
		modVariable.strShareOverwriteAccess = "";
		AddOwnedForm(frmPasswordAUD2);
		frmPasswordAUD2.strForm = strAccessForm;
		frmPasswordAUD2.strAccess = "UPDATE";
		frmPasswordAUD2.ShowDialog();
	}

	private void frmAUD_Closing(object sender, CancelEventArgs e)
	{
		Owner.Show();
	}

	private void frmAUD_EnabledChanged(object sender, EventArgs e)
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

	private void frmAUD_Load(object sender, EventArgs e)
	{
		modVariable.strShareOverwriteAccess = "";
	}

	private void frmAUD_KeyDown(object sender, KeyEventArgs e)
	{
		FormKeyDown(e);
	}

	private void frmAUD_Paint(object sender, PaintEventArgs e)
	{
		Pen pen = new Pen(Color.Black, 1f);
		int num = Size.Width;
		int num2 = Size.Height;
		Graphics graphics = CreateGraphics();
		graphics.Clear(Color.White);
		checked
		{
			graphics.DrawRectangle(pen, 0, 0, num - 1, num2 - 1);
		}
	}

	private void frmAUD_MouseDown(object sender, MouseEventArgs e)
	{
		if ((e.Button == MouseButtons.Left) & (WindowState != FormWindowState.Maximized))
		{
			ResizeForm(resizeDir);
		}
	}

	private void frmAUD_MouseMove(object sender, MouseEventArgs e)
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

	private void btnF5_Click(object sender, EventArgs e)
	{
		PressF5();
	}

	private void btnF2_Click(object sender, EventArgs e)
	{
		frmSearchTransaction frmSearchTransaction2 = new frmSearchTransaction();
		AddOwnedForm(frmSearchTransaction2);
		frmSearchTransaction2.strCurrentForm = strCurrentForm;
		frmSearchTransaction2.ShowDialog();
	}
}
