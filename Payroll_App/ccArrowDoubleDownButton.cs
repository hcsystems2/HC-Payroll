using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Payroll_App.My.Resources;

namespace Payroll_App;

[DesignerGenerated]
public class ccArrowDoubleDownButton : Button
{
	private IContainer components;

	public ccArrowDoubleDownButton()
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
		this.components = new System.ComponentModel.Container();
	}

	private void ccArrowDoubleDownButton_EnabledChanged(object sender, EventArgs e)
	{
		if (Enabled)
		{
			BackgroundImage = Resources.Double_Arrow_Down;
		}
		else
		{
			BackgroundImage = Resources.Double_Arrow_Down_Disabled;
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
