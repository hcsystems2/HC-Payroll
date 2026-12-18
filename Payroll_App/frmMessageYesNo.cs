using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Payroll_App.My.Resources;

namespace Payroll_App;

[DesignerGenerated]
public class frmMessageYesNo : Form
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
	[AccessedThroughProperty("btnNo")]
	private Button _btnNo;

	[CompilerGenerated]
	[AccessedThroughProperty("lblMessage")]
	private Label _lblMessage;

	[CompilerGenerated]
	[AccessedThroughProperty("picConfirm")]
	private PictureBox _picConfirm;

	[CompilerGenerated]
	[AccessedThroughProperty("btnYes")]
	private Button _btnYes;

	public string strMessage;

	public string strType;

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

	protected virtual Button btnNo
	{
		[CompilerGenerated]
		get
		{
			return _btnNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnNo_Click;
			Button button = _btnNo;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnNo = value;
			button = _btnNo;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Label lblMessage
	{
		[CompilerGenerated]
		get
		{
			return _lblMessage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblMessage = value;
		}
	}

	internal virtual PictureBox picConfirm
	{
		[CompilerGenerated]
		get
		{
			return _picConfirm;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_picConfirm = value;
		}
	}

	protected virtual Button btnYes
	{
		[CompilerGenerated]
		get
		{
			return _btnYes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnYes_Click;
			Button button = _btnYes;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnYes = value;
			button = _btnYes;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	public frmMessageYesNo()
	{
		Load += frmMessageYesNo_Load;
		Paint += frmMessageYesNo_Paint;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Payroll_App.frmMessageYesNo));
		this._btnTitle = new System.Windows.Forms.Button();
		this._btnNo = new System.Windows.Forms.Button();
		this._lblMessage = new System.Windows.Forms.Label();
		this._btnYes = new System.Windows.Forms.Button();
		this._picConfirm = new System.Windows.Forms.PictureBox();
		this._btnMinimize = new System.Windows.Forms.Button();
		this._btnClose = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this._picConfirm).BeginInit();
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
		this._btnTitle.Size = new System.Drawing.Size(272, 25);
		this._btnTitle.TabIndex = 79;
		this._btnTitle.TabStop = false;
		this._btnTitle.Text = "Confirmation Message";
		this._btnTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._btnTitle.UseVisualStyleBackColor = false;
		this._btnNo.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnNo.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btnNo.FlatAppearance.BorderSize = 0;
		this._btnNo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnNo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnNo.ForeColor = System.Drawing.Color.Black;
		this._btnNo.Location = new System.Drawing.Point(264, 123);
		this._btnNo.Name = "btnNo";
		this._btnNo.Size = new System.Drawing.Size(80, 25);
		this._btnNo.TabIndex = 1;
		this._btnNo.Text = "&No";
		this._btnNo.UseVisualStyleBackColor = false;
		this._lblMessage.BackColor = System.Drawing.Color.Transparent;
		this._lblMessage.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblMessage.ForeColor = System.Drawing.Color.Black;
		this._lblMessage.Location = new System.Drawing.Point(68, 43);
		this._lblMessage.Name = "lblMessage";
		this._lblMessage.Size = new System.Drawing.Size(276, 77);
		this._lblMessage.TabIndex = 144;
		this._lblMessage.Text = "The war is over and the people are dead. The night is alive.";
		this._lblMessage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._btnYes.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnYes.FlatAppearance.BorderSize = 0;
		this._btnYes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnYes.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnYes.ForeColor = System.Drawing.Color.Black;
		this._btnYes.Location = new System.Drawing.Point(178, 123);
		this._btnYes.Name = "btnYes";
		this._btnYes.Size = new System.Drawing.Size(80, 25);
		this._btnYes.TabIndex = 0;
		this._btnYes.Text = "&Yes";
		this._btnYes.UseVisualStyleBackColor = false;
		this._picConfirm.BackgroundImage = Payroll_App.My.Resources.Resources.Warning;
		this._picConfirm.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._picConfirm.Location = new System.Drawing.Point(12, 56);
		this._picConfirm.Name = "picConfirm";
		this._picConfirm.Size = new System.Drawing.Size(50, 50);
		this._picConfirm.TabIndex = 145;
		this._picConfirm.TabStop = false;
		this._btnMinimize.BackgroundImage = Payroll_App.My.Resources.Resources.Minimize;
		this._btnMinimize.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this._btnMinimize.FlatAppearance.BorderSize = 0;
		this._btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this._btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this._btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnMinimize.Location = new System.Drawing.Point(290, 12);
		this._btnMinimize.Name = "btnMinimize";
		this._btnMinimize.Size = new System.Drawing.Size(24, 24);
		this._btnMinimize.TabIndex = 77;
		this._btnMinimize.TabStop = false;
		this._btnMinimize.UseVisualStyleBackColor = true;
		this._btnClose.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this._btnClose.AutoSize = true;
		this._btnClose.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnClose.BackgroundImage");
		this._btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this._btnClose.FlatAppearance.BorderSize = 0;
		this._btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this._btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this._btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnClose.Location = new System.Drawing.Point(320, 12);
		this._btnClose.Name = "btnClose";
		this._btnClose.Size = new System.Drawing.Size(24, 24);
		this._btnClose.TabIndex = 76;
		this._btnClose.TabStop = false;
		this._btnClose.UseVisualStyleBackColor = true;
		base.AcceptButton = this._btnYes;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.White;
		base.CancelButton = this._btnNo;
		base.ClientSize = new System.Drawing.Size(356, 160);
		base.Controls.Add(this._btnYes);
		base.Controls.Add(this._lblMessage);
		base.Controls.Add(this._btnNo);
		base.Controls.Add(this._btnMinimize);
		base.Controls.Add(this._btnClose);
		base.Controls.Add(this._btnTitle);
		base.Controls.Add(this._picConfirm);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.KeyPreview = true;
		base.Name = "frmMessageYesNo";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "frmMessageError";
		((System.ComponentModel.ISupportInitialize)this._picConfirm).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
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

	private void btnNo_Click(object sender, EventArgs e)
	{
		modVariable.intShareMessageReply = 0;
		Close();
	}

	private void btnYes_Click(object sender, EventArgs e)
	{
		modVariable.intShareMessageReply = 1;
		Close();
	}

	private void frmMessageYesNo_Load(object sender, EventArgs e)
	{
		modVariable.intShareMessageReply = 0;
		lblMessage.Text = strMessage;
		Interaction.Beep();
		btnYes.Focus();
	}

	private void frmMessageYesNo_Paint(object sender, PaintEventArgs e)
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
