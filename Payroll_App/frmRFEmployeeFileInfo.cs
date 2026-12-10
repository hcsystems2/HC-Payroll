using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Payroll_App;

[DesignerGenerated]
public class frmRFEmployeeFileInfo : frmDialogOK
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("picDefault")]
	private PictureBox _picDefault;

	[CompilerGenerated]
	[AccessedThroughProperty("picPhoto")]
	private PictureBox _picPhoto;

	[CompilerGenerated]
	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	public string strPicturePath;

	private Bitmap PrintPicture;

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

	internal virtual PictureBox picPhoto
	{
		[CompilerGenerated]
		get
		{
			return _picPhoto;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_picPhoto = value;
		}
	}

	protected virtual Button btnPrint
	{
		[CompilerGenerated]
		get
		{
			return _btnPrint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnPrint_Click;
			Button button = _btnPrint;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnPrint = value;
			button = _btnPrint;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	public frmRFEmployeeFileInfo()
	{
		Load += frmRFEmployeeFileShowPicture_Load;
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
		this._picDefault = new System.Windows.Forms.PictureBox();
		this._picPhoto = new System.Windows.Forms.PictureBox();
		this._btnPrint = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this._picDefault).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._picPhoto).BeginInit();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(558, 663);
		this.btnOK.TabIndex = 0;
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(614, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(584, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(566, 25);
		this.btnTitle.Text = " PHOTO";
		this._picDefault.BackColor = System.Drawing.Color.White;
		this._picDefault.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._picDefault.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._picDefault.Location = new System.Drawing.Point(12, 53);
		this._picDefault.Name = "picDefault";
		this._picDefault.Size = new System.Drawing.Size(626, 604);
		this._picDefault.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this._picDefault.TabIndex = 304;
		this._picDefault.TabStop = false;
		this._picPhoto.BackColor = System.Drawing.Color.White;
		this._picPhoto.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._picPhoto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._picPhoto.Location = new System.Drawing.Point(12, 53);
		this._picPhoto.Name = "picPhoto";
		this._picPhoto.Size = new System.Drawing.Size(626, 604);
		this._picPhoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this._picPhoto.TabIndex = 305;
		this._picPhoto.TabStop = false;
		this._btnPrint.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnPrint.FlatAppearance.BorderSize = 0;
		this._btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnPrint.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnPrint.ForeColor = System.Drawing.Color.Black;
		this._btnPrint.Location = new System.Drawing.Point(12, 663);
		this._btnPrint.Name = "btnPrint";
		this._btnPrint.Size = new System.Drawing.Size(80, 25);
		this._btnPrint.TabIndex = 306;
		this._btnPrint.Text = "&PRINT";
		this._btnPrint.UseVisualStyleBackColor = false;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(650, 700);
		base.Controls.Add(this._btnPrint);
		base.Controls.Add(this._picDefault);
		base.Controls.Add(this._picPhoto);
		base.Name = "frmRFEmployeeFileInfo";
		base.Controls.SetChildIndex(this._picPhoto, 0);
		base.Controls.SetChildIndex(this._picDefault, 0);
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this._btnPrint, 0);
		((System.ComponentModel.ISupportInitialize)this._picDefault).EndInit();
		((System.ComponentModel.ISupportInitialize)this._picPhoto).EndInit();
		base.ResumeLayout(false);
	}

	public override void ProcessOK()
	{
		Close();
	}

	private void frmRFEmployeeFileShowPicture_Load(object sender, EventArgs e)
	{
		if (modFileProperty.IsExistFilename(strPicturePath))
		{
			FileInfo fileInfo = new FileInfo(strPicturePath);
			if (!((Operators.CompareString(fileInfo.Extension.ToUpper(), ".PNG", TextCompare: false) == 0) | (Operators.CompareString(fileInfo.Extension.ToUpper(), ".BMP", TextCompare: false) == 0) | (Operators.CompareString(fileInfo.Extension.ToUpper(), ".JPG", TextCompare: false) == 0)))
			{
				picDefault.Visible = true;
				return;
			}
			picDefault.Visible = false;
			picPhoto.Image = Image.FromFile(strPicturePath);
		}
		else
		{
			picDefault.Visible = true;
		}
	}

	private void btnPrint_Click(object sender, EventArgs e)
	{
		try
		{
			PrintPicture = (Bitmap)picPhoto.Image;
			PrintDocument printDocument = new PrintDocument();
			printDocument.PrintPage += OnPrintPage;
			printDocument.Print();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox("Printing Problem\r" + ex2.Message, MsgBoxStyle.Exclamation);
			ProjectData.ClearProjectError();
		}
	}

	private void OnPrintPage(object sender, PrintPageEventArgs e)
	{
		float num = (float)((double)PrintPicture.Width / (double)PrintPicture.Height);
		float num2 = e.Graphics.VisibleClipBounds.Width / e.Graphics.VisibleClipBounds.Height;
		checked
		{
			int num3;
			int num4;
			int num5 = default;
			int num6 = default;
			if (num > num2)
			{
				num3 = (int)Math.Round(e.Graphics.VisibleClipBounds.Width);
				num4 = (int)Math.Round((float)num3 / num);
				num5 = (int)Math.Round((double)(e.Graphics.VisibleClipBounds.Height / 2f) - (double)num4 / 2.0);
				_ = e.PageBounds.Height;
			}
			else
			{
				num4 = (int)Math.Round(e.Graphics.VisibleClipBounds.Height);
				num3 = (int)Math.Round((float)num4 * num);
				num6 = (int)Math.Round((double)(e.Graphics.VisibleClipBounds.Width / 2f) - (double)num3 / 2.0);
			}
			e.Graphics.DrawImage(PrintPicture, num6, num5, num3, num4);
		}
	}
}
