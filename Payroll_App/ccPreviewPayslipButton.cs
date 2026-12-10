using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Payroll_App.My.Resources;

namespace Payroll_App;

[DesignerGenerated]
public class ccPreviewPayslipButton : Button
{
	private IContainer components;

	public ccPreviewPayslipButton()
	{
		EnabledChanged += ccAddScheduleButton_EnabledChanged;
		MouseEnter += ccAddScheduleButton_MouseEnter;
		MouseLeave += ccAddScheduleButton_MouseLeave;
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
		base.Name = "ccPreviewPayslipButton";
		base.ResumeLayout(false);
	}

	private void ccAddScheduleButton_EnabledChanged(object sender, EventArgs e)
	{
		if (Enabled)
		{
			BackgroundImage = Resources.Preview;
			FlatAppearance.BorderColor = Color.Gold;
			FlatAppearance.MouseOverBackColor = Color.Gold;
		}
		else
		{
			BackgroundImage = Resources.Preview_Disabled;
			FlatAppearance.BorderColor = Color.Gainsboro;
			FlatAppearance.MouseOverBackColor = Color.White;
		}
	}

	private void ccAddScheduleButton_MouseEnter(object sender, EventArgs e)
	{
		Cursor = Cursors.Hand;
	}

	private void ccAddScheduleButton_MouseLeave(object sender, EventArgs e)
	{
		Cursor = Cursors.Default;
	}
}
