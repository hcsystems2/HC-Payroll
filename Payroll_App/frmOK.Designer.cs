using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Payroll_App;

public partial class frmOK
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("btnOK")]
	private Button _btnOK;

	[CompilerGenerated]
	[AccessedThroughProperty("btnClose")]
	private Button _btnClose;

	[CompilerGenerated]
	[AccessedThroughProperty("btnMinimize")]
	private Button _btnMinimize;

	[CompilerGenerated]
	[AccessedThroughProperty("btnTitle")]
	private Button _btnTitle;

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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Payroll_App.frmOK));
		this._btnOK = new System.Windows.Forms.Button();
		this._btnMinimize = new System.Windows.Forms.Button();
		this._btnClose = new System.Windows.Forms.Button();
		this._btnTitle = new System.Windows.Forms.Button();
		base.SuspendLayout();
		this._btnOK.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnOK.FlatAppearance.BorderSize = 0;
		this._btnOK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnOK.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnOK.ForeColor = System.Drawing.Color.Black;
		this._btnOK.Location = new System.Drawing.Point(519, 292);
		this._btnOK.Name = "btnOK";
		this._btnOK.Size = new System.Drawing.Size(80, 25);
		this._btnOK.TabIndex = 1;
		this._btnOK.Text = "&OK";
		this._btnOK.UseVisualStyleBackColor = false;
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
		base.AcceptButton = this._btnOK;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.White;
		base.ClientSize = new System.Drawing.Size(611, 329);
		base.Controls.Add(this._btnMinimize);
		base.Controls.Add(this._btnClose);
		base.Controls.Add(this._btnTitle);
		base.Controls.Add(this._btnOK);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.KeyPreview = true;
		base.Name = "frmOK";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "PAYROLL";
		base.ResumeLayout(false);
	}
}
