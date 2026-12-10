using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Payroll_App;

[DesignerGenerated]
public class ccCombo : ComboBox
{
	private IContainer components;

	public Label lblAssign;

	public ccCombo()
	{
		EnabledChanged += ccComboBox_EnabledChanged;
		GotFocus += ccComboBox_GotFocus;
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
		this.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ForeColor = System.Drawing.Color.Black;
		base.ResumeLayout(false);
	}

	private void ccComboBox_EnabledChanged(object sender, EventArgs e)
	{
		if (Enabled)
		{
			lblAssign.ForeColor = Color.Black;
		}
		else
		{
			lblAssign.ForeColor = Color.Gray;
		}
	}

	private void ccComboBox_GotFocus(object sender, EventArgs e)
	{
		ForeColor = Color.Black;
	}
}
