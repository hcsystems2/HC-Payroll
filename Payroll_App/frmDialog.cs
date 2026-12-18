using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Payroll_App;

[DesignerGenerated]
public class frmDialog : Form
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
	[AccessedThroughProperty("btnClose")]
	private Button _btnClose;

	[CompilerGenerated]
	[AccessedThroughProperty("btnTitle")]
	private Button _btnTitle;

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

	public frmDialog()
	{
		Closing += frmOK_Closing;
		EnabledChanged += frmOK_EnabledChanged;
		Load += frmDialog_Load;
		KeyDown += frmDialog_KeyDown;
		Paint += frmDialog_Paint;
		MouseDown += frmDialog_MouseDown;
		MouseMove += frmDialog_MouseMove;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Payroll_App.frmDialog));
		this._btnClose = new System.Windows.Forms.Button();
		this._btnTitle = new System.Windows.Forms.Button();
		base.SuspendLayout();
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
		this._btnTitle.Size = new System.Drawing.Size(557, 25);
		this._btnTitle.TabIndex = 75;
		this._btnTitle.TabStop = false;
		this._btnTitle.Text = " PAYROLL";
		this._btnTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._btnTitle.UseVisualStyleBackColor = false;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.White;
		base.ClientSize = new System.Drawing.Size(611, 329);
		base.Controls.Add(this._btnClose);
		base.Controls.Add(this._btnTitle);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.KeyPreview = true;
		base.Name = "frmDialog";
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

	public virtual void FormKeyDown(KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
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

	private void frmOK_Closing(object sender, CancelEventArgs e)
	{
		Owner.Show();
	}

	private void frmOK_EnabledChanged(object sender, EventArgs e)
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

	private void frmDialog_Load(object sender, EventArgs e)
	{
	}

	private void frmDialog_KeyDown(object sender, KeyEventArgs e)
	{
		FormKeyDown(e);
	}

	private void frmDialog_Paint(object sender, PaintEventArgs e)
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

	private void frmDialog_MouseDown(object sender, MouseEventArgs e)
	{
		if ((e.Button == MouseButtons.Left) & (WindowState != FormWindowState.Maximized))
		{
			ResizeForm(resizeDir);
		}
	}

	private void frmDialog_MouseMove(object sender, MouseEventArgs e)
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
