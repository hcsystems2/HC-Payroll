using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Payroll_App.My.Resources;

namespace Payroll_App;

[DesignerGenerated]
public class ccArrowUpButton : Button
{
	private IContainer components;

	public ccArrowUpButton()
	{
		EnabledChanged += ccArrowUpButton_EnabledChanged;
		MouseEnter += ccArrowUpButton_MouseEnter;
		MouseLeave += ccArrowUpButton_MouseLeave;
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
		this.components = new System.ComponentModel.Container();
	}

	private void ccArrowUpButton_EnabledChanged(object sender, EventArgs e)
	{
		if (Enabled)
		{
			BackgroundImage = Resources.Arrow_Up;
		}
		else
		{
			BackgroundImage = Resources.Arrow_Up_Disabled;
		}
	}

	private void ccArrowUpButton_MouseEnter(object sender, EventArgs e)
	{
		Cursor = Cursors.Hand;
	}

	private void ccArrowUpButton_MouseLeave(object sender, EventArgs e)
	{
		Cursor = Cursors.Default;
	}
}
