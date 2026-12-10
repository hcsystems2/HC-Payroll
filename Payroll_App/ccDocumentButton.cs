using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Payroll_App.My.Resources;

namespace Payroll_App;

[DesignerGenerated]
public class ccDocumentButton : Button
{
	private IContainer components;

	public ccDocumentButton()
	{
		EnabledChanged += ccDocumentButton_EnabledChanged;
		MouseEnter += ccDocumentButton_MouseEnter;
		MouseLeave += ccDocumentButton_MouseLeave;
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
		this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		base.FlatAppearance.BorderSize = 0;
		base.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		base.Size = new System.Drawing.Size(48, 48);
		base.ResumeLayout(false);
	}

	private void ccDocumentButton_EnabledChanged(object sender, EventArgs e)
	{
		if (Enabled)
		{
			BackgroundImage = Resources.Document;
		}
		else
		{
			BackgroundImage = Resources.Document_Disabled;
		}
	}

	private void ccDocumentButton_MouseEnter(object sender, EventArgs e)
	{
		Cursor = Cursors.Hand;
	}

	private void ccDocumentButton_MouseLeave(object sender, EventArgs e)
	{
		Cursor = Cursors.Default;
	}
}
