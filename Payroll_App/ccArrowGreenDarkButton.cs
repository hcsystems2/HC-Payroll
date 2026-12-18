using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Payroll_App.My.Resources;

namespace Payroll_App;

[DesignerGenerated]
public class ccArrowGreenDarkButton : Button
{
	private IContainer components;

	public ccArrowGreenDarkButton()
	{
		EnabledChanged += ccArrowDoubleDownButton_EnabledChanged;
		MouseEnter += ccArrowDownButton_MouseEnter;
		MouseLeave += ccArrowDownButton_MouseLeave;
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
		this.BackgroundImage = Payroll_App.My.Resources.Resources.Arrow_Green2;
		base.ResumeLayout(false);
	}

	private void ccArrowDoubleDownButton_EnabledChanged(object sender, EventArgs e)
	{
		if (Enabled)
		{
			BackgroundImage = Resources.Arrow_Green2;
		}
		else
		{
			BackgroundImage = Resources.Arrow_Green2;
		}
	}

	private void ccArrowDownButton_MouseEnter(object sender, EventArgs e)
	{
		Cursor = Cursors.Hand;
	}

	private void ccArrowDownButton_MouseLeave(object sender, EventArgs e)
	{
		Cursor = Cursors.Default;
	}
}
