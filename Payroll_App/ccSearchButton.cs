using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Payroll_App.My.Resources;

namespace Payroll_App;

[DesignerGenerated]
public class ccSearchButton : Button
{
	private IContainer components;

	public ccSearchButton()
	{
		EnabledChanged += ccSearchButton_EnabledChanged;
		MouseEnter += ccSearchButton_MouseEnter;
		MouseLeave += ccSearchButton_MouseLeave;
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
		base.SuspendLayout();
		this.BackColor = System.Drawing.Color.Transparent;
		this.BackgroundImage = Payroll_App.My.Resources.Resources.Search;
		this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		base.FlatAppearance.BorderSize = 0;
		base.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.ForeColor = System.Drawing.Color.Black;
		base.Size = new System.Drawing.Size(24, 24);
		base.UseVisualStyleBackColor = false;
		base.ResumeLayout(false);
	}

	private void ccSearchButton_EnabledChanged(object sender, EventArgs e)
	{
		if (Enabled)
		{
			BackgroundImage = Resources.Search;
		}
		else
		{
			BackgroundImage = Resources.Search_Disabled;
		}
	}

	private void ccSearchButton_MouseEnter(object sender, EventArgs e)
	{
		Cursor = Cursors.Hand;
	}

	private void ccSearchButton_MouseLeave(object sender, EventArgs e)
	{
		Cursor = Cursors.Default;
	}
}
