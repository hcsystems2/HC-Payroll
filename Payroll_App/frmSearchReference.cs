using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Payroll_App;

[DesignerGenerated]
public class frmSearchReference : frmSearch
{
	private IContainer components;

	public frmSearchReference()
	{
		Closing += frmSearchReference_Closing;
		Load += frmSearchReference_Load;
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
		base.SuspendLayout();
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnNext.FlatAppearance.BorderSize = 0;
		this.btnNext.TabIndex = 6;
		this.btnPrevious.FlatAppearance.BorderSize = 0;
		this.btnPrevious.TabIndex = 5;
		this.btnFind.FlatAppearance.BorderSize = 0;
		this.btnFind.Location = new System.Drawing.Point(378, 60);
		this.btnFind.TabIndex = 4;
		this.txtSearch.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtSearch.Location = new System.Drawing.Point(183, 60);
		this.txtSearch.Size = new System.Drawing.Size(189, 23);
		this.txtSearch.TabIndex = 1;
		this.txtSearch2.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtSearch2.Location = new System.Drawing.Point(183, 92);
		this.txtSearch2.Size = new System.Drawing.Size(189, 23);
		this.txtSearch2.TabIndex = 3;
		this.lblLike1.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblLike1.Size = new System.Drawing.Size(38, 15);
		this.lblLike2.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblLike2.Size = new System.Drawing.Size(38, 15);
		this.cmbColumn.TabIndex = 0;
		this.cmbColumn2.TabIndex = 2;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(744, 600);
		base.Name = "frmSearchReference";
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void DesignTable()
	{
		string[,,] array = new string[20, 21, 7]
		{
			{
				{
					"code",
					"CODE",
					Conversions.ToString(32),
					Conversions.ToString(60),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"name",
					"NAME",
					Conversions.ToString(16),
					Conversions.ToString(250),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"type",
					"TYPE",
					Conversions.ToString(16),
					Conversions.ToString(240),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				}
			},
			{
				{
					"code",
					"CODE",
					Conversions.ToString(32),
					Conversions.ToString(60),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"name",
					"NAME",
					Conversions.ToString(16),
					Conversions.ToString(250),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				}
			},
			{
				{
					"code",
					"CODE",
					Conversions.ToString(32),
					Conversions.ToString(60),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"date",
					"DATE",
					Conversions.ToString(32),
					Conversions.ToString(100),
					Conversions.ToString(Value: true),
					"MM/dd/yyyy",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				}
			},
			{
				{
					"code",
					"CODE",
					Conversions.ToString(32),
					Conversions.ToString(60),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"period_month",
					"PERIOD MONTH",
					Conversions.ToString(32),
					Conversions.ToString(120),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"period_year",
					"PERIOD YEAR",
					Conversions.ToString(32),
					Conversions.ToString(120),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"first_half",
					"FIRST HALF",
					Conversions.ToString(64),
					Conversions.ToString(120),
					Conversions.ToString(Value: true),
					"####.##",
					Conversions.ToString(Value: true)
				},
				{
					"second_half",
					"SECOND HALF",
					Conversions.ToString(64),
					Conversions.ToString(120),
					Conversions.ToString(Value: true),
					"####.##",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				}
			},
			{
				{
					"code",
					"CODE",
					Conversions.ToString(32),
					Conversions.ToString(60),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"name",
					"NAME",
					Conversions.ToString(16),
					Conversions.ToString(250),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"distance",
					"DISTANCE",
					Conversions.ToString(32),
					Conversions.ToString(150),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				}
			},
			{
				{
					"code",
					"CODE",
					Conversions.ToString(32),
					Conversions.ToString(60),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"company_id",
					"CO. ID",
					Conversions.ToString(32),
					Conversions.ToString(80),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"last_name",
					"LAST NAME",
					Conversions.ToString(16),
					Conversions.ToString(100),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"first_name",
					"FIRST NAME",
					Conversions.ToString(16),
					Conversions.ToString(100),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"middle_name",
					"MIDDLE NAME",
					Conversions.ToString(16),
					Conversions.ToString(120),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"suffix",
					"SUF",
					Conversions.ToString(32),
					Conversions.ToString(50),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"gender",
					"GENDER",
					Conversions.ToString(32),
					Conversions.ToString(60),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"birthdate",
					"BIRTHDATE",
					Conversions.ToString(32),
					Conversions.ToString(100),
					Conversions.ToString(Value: false),
					"MM/dd/yyyy",
					Conversions.ToString(Value: true)
				},
				{
					"civil_status",
					"STATUS",
					Conversions.ToString(32),
					Conversions.ToString(80),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"alias",
					"ALIAS",
					Conversions.ToString(32),
					Conversions.ToString(60),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"atm_no",
					"ATM NO.",
					Conversions.ToString(16),
					Conversions.ToString(90),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"tin",
					"TIN",
					Conversions.ToString(16),
					Conversions.ToString(90),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"sss",
					"SSS",
					Conversions.ToString(16),
					Conversions.ToString(90),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"philhealth",
					"PHILHEALTH",
					Conversions.ToString(16),
					Conversions.ToString(90),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"pagibig",
					"PAGIBIG",
					Conversions.ToString(16),
					Conversions.ToString(90),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"unifed",
					"UNIFIED",
					Conversions.ToString(16),
					Conversions.ToString(90),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"natioinal_ID",
					"NATIONAL ID",
					Conversions.ToString(16),
					Conversions.ToString(90),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"philhealth_lifetime",
					"LIFETIME",
					Conversions.ToString(32),
					Conversions.ToString(90),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"start_date",
					"START DATE",
					Conversions.ToString(32),
					Conversions.ToString(100),
					Conversions.ToString(Value: false),
					"MM/dd/yyyy",
					Conversions.ToString(Value: true)
				},
				{
					"end_date",
					"END DATE",
					Conversions.ToString(32),
					Conversions.ToString(100),
					Conversions.ToString(Value: false),
					"MM/dd/yyyy",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				}
			},
			{
				{
					"code",
					"CODE",
					Conversions.ToString(32),
					Conversions.ToString(60),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"name",
					"NAME",
					Conversions.ToString(16),
					Conversions.ToString(250),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"unit_measure",
					"UNIT MEASURE",
					Conversions.ToString(32),
					Conversions.ToString(120),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"cost",
					"COST",
					Conversions.ToString(64),
					Conversions.ToString(100),
					Conversions.ToString(Value: false),
					"#,###.##",
					Conversions.ToString(Value: true)
				},
				{
					"inactive",
					"INACTIVE",
					Conversions.ToString(32),
					Conversions.ToString(100),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				}
			},
			{
				{
					"code",
					"CODE",
					Conversions.ToString(32),
					Conversions.ToString(60),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"date",
					"DATE",
					Conversions.ToString(32),
					Conversions.ToString(100),
					Conversions.ToString(Value: true),
					"MM/dd/yyyy",
					Conversions.ToString(Value: true)
				},
				{
					"days",
					"DAYS",
					Conversions.ToString(32),
					Conversions.ToString(100),
					Conversions.ToString(Value: false),
					"###.##",
					Conversions.ToString(Value: true)
				},
				{
					"pro_rata",
					"PRO RATA",
					Conversions.ToString(32),
					Conversions.ToString(100),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				}
			},
			{
				{
					"code",
					"CODE",
					Conversions.ToString(32),
					Conversions.ToString(60),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"date",
					"DATE",
					Conversions.ToString(32),
					Conversions.ToString(100),
					Conversions.ToString(Value: true),
					"MM/dd/yyyy",
					Conversions.ToString(Value: true)
				},
				{
					"single",
					"SINGLE",
					Conversions.ToString(64),
					Conversions.ToString(100),
					Conversions.ToString(Value: false),
					"#,##0.00",
					Conversions.ToString(Value: true)
				},
				{
					"married",
					"MARRIED",
					Conversions.ToString(64),
					Conversions.ToString(100),
					Conversions.ToString(Value: false),
					"#,###.00",
					Conversions.ToString(Value: true)
				},
				{
					"per_children",
					"PER CHILDREN",
					Conversions.ToString(64),
					Conversions.ToString(120),
					Conversions.ToString(Value: false),
					"#,##0.00",
					Conversions.ToString(Value: true)
				},
				{
					"max_other_benefit",
					"OTHER BENEFIT",
					Conversions.ToString(64),
					Conversions.ToString(120),
					Conversions.ToString(Value: false),
					"#,##0.00",
					Conversions.ToString(Value: true)
				},
				{
					"max_health_insurance",
					"HEALTH & HOSPITAL INSURANCE",
					Conversions.ToString(64),
					Conversions.ToString(210),
					Conversions.ToString(Value: false),
					"#,##0.00",
					Conversions.ToString(Value: true)
				},
				{
					"max_annual_salary_nontaxable",
					"ANNUAL SALARY NON-TAXABLE",
					Conversions.ToString(64),
					Conversions.ToString(210),
					Conversions.ToString(Value: false),
					"#,##0.00",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				}
			},
			{
				{
					"code",
					"CODE",
					Conversions.ToString(32),
					Conversions.ToString(60),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"date",
					"DATE",
					Conversions.ToString(32),
					Conversions.ToString(100),
					Conversions.ToString(Value: true),
					"MM/dd/yyyy",
					Conversions.ToString(Value: true)
				},
				{
					"unused_vacation_leave",
					"UNUSED VACATION LEAVE",
					Conversions.ToString(64),
					Conversions.ToString(170),
					Conversions.ToString(Value: false),
					"#,##0",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				}
			},
			{
				{
					"code",
					"CODE",
					Conversions.ToString(32),
					Conversions.ToString(60),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"date",
					"DATE",
					Conversions.ToString(32),
					Conversions.ToString(100),
					Conversions.ToString(Value: true),
					"MM/dd/yyyy",
					Conversions.ToString(Value: true)
				},
				{
					"max_share",
					"MAX SHARE ER",
					Conversions.ToString(64),
					Conversions.ToString(100),
					Conversions.ToString(Value: false),
					"#,##0.00",
					Conversions.ToString(Value: true)
				},
				{
					"max_share_ee",
					"MAX SHARE EE",
					Conversions.ToString(64),
					Conversions.ToString(100),
					Conversions.ToString(Value: false),
					"#,##0.00",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				}
			},
			{
				{
					"code",
					"CODE",
					Conversions.ToString(32),
					Conversions.ToString(60),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"date",
					"DATE",
					Conversions.ToString(32),
					Conversions.ToString(100),
					Conversions.ToString(Value: true),
					"MM/dd/yyyy",
					Conversions.ToString(Value: true)
				},
				{
					"basic_salary",
					"BASIC SALARY",
					Conversions.ToString(32),
					Conversions.ToString(150),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"overtime_salary",
					"OVERTIME SALARY",
					Conversions.ToString(32),
					Conversions.ToString(150),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"cola",
					"COLA",
					Conversions.ToString(32),
					Conversions.ToString(100),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"deminimis_benefit",
					"DE MINIMIS BENEFIT",
					Conversions.ToString(32),
					Conversions.ToString(120),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"other_compensation",
					"OTHER COMPENSATION",
					Conversions.ToString(32),
					Conversions.ToString(120),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				}
			},
			{
				{
					"code",
					"CODE",
					Conversions.ToString(32),
					Conversions.ToString(60),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"name",
					"NAME",
					Conversions.ToString(16),
					Conversions.ToString(100),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"personal_exemption",
					"PERSONAL EXEMPTION",
					Conversions.ToString(32),
					Conversions.ToString(170),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"no_children",
					"NO. OF CHILDREN",
					Conversions.ToString(32),
					Conversions.ToString(140),
					Conversions.ToString(Value: false),
					"##0",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				}
			},
			{
				{
					"code",
					"CODE",
					Conversions.ToString(32),
					Conversions.ToString(60),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"date",
					"DATE",
					Conversions.ToString(32),
					Conversions.ToString(100),
					Conversions.ToString(Value: true),
					"MM/dd/yyyy",
					Conversions.ToString(Value: true)
				},
				{
					"name",
					"NAME",
					Conversions.ToString(16),
					Conversions.ToString(250),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				}
			},
			{
				{
					"code",
					"CODE",
					Conversions.ToString(32),
					Conversions.ToString(60),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"name",
					"NAME",
					Conversions.ToString(16),
					Conversions.ToString(250),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"province_name",
					"PROVINCE",
					Conversions.ToString(16),
					Conversions.ToString(250),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				}
			},
			{
				{
					"code",
					"CODE",
					Conversions.ToString(32),
					Conversions.ToString(60),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"name",
					"NAME",
					Conversions.ToString(16),
					Conversions.ToString(250),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"region_name",
					"REGION",
					Conversions.ToString(16),
					Conversions.ToString(250),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				}
			},
			{
				{
					"form_no",
					"FORM NO.",
					Conversions.ToString(32),
					Conversions.ToString(100),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"nte_form_no",
					"NTE FORM NO.",
					Conversions.ToString(16),
					Conversions.ToString(120),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"date",
					"DATE",
					Conversions.ToString(32),
					Conversions.ToString(100),
					Conversions.ToString(Value: false),
					"MM/dd/yyyy",
					Conversions.ToString(Value: true)
				},
				{
					"employee_name",
					"EMPLOYEE",
					Conversions.ToString(16),
					Conversions.ToString(150),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				}
			},
			{
				{
					"form_no",
					"FORM NO.",
					Conversions.ToString(32),
					Conversions.ToString(100),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"memo_no",
					"MEMO NO.",
					Conversions.ToString(16),
					Conversions.ToString(150),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"type",
					"TYPE",
					Conversions.ToString(16),
					Conversions.ToString(80),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"nte_form_no",
					"NTE FORM NO.",
					Conversions.ToString(16),
					Conversions.ToString(120),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"date",
					"DATE",
					Conversions.ToString(32),
					Conversions.ToString(100),
					Conversions.ToString(Value: false),
					"MM/dd/yyyy",
					Conversions.ToString(Value: true)
				},
				{
					"sender",
					"SENDER",
					Conversions.ToString(16),
					Conversions.ToString(150),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"subject",
					"SUBJECT",
					Conversions.ToString(16),
					Conversions.ToString(150),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				}
			},
			{
				{
					"code",
					"CODE",
					Conversions.ToString(32),
					Conversions.ToString(50),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"last_name",
					"LAST NAME",
					Conversions.ToString(16),
					Conversions.ToString(150),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"first_name",
					"FIRST NAME",
					Conversions.ToString(16),
					Conversions.ToString(150),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"middle_name",
					"MIDDLE NAME",
					Conversions.ToString(16),
					Conversions.ToString(150),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"alias",
					"ALIAS",
					Conversions.ToString(16),
					Conversions.ToString(90),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"active",
					"ACTIVE",
					Conversions.ToString(32),
					Conversions.ToString(60),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				}
			},
			{
				{
					"code",
					"CODE",
					Conversions.ToString(32),
					Conversions.ToString(50),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"last_name",
					"LAST NAME",
					Conversions.ToString(16),
					Conversions.ToString(150),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"first_name",
					"FIRST NAME",
					Conversions.ToString(16),
					Conversions.ToString(150),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"middle_name",
					"MIDDLE NAME",
					Conversions.ToString(16),
					Conversions.ToString(150),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"alias",
					"ALIAS",
					Conversions.ToString(16),
					Conversions.ToString(90),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"contact_number",
					"PHONE",
					Conversions.ToString(16),
					Conversions.ToString(80),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"email",
					"EMAIL",
					Conversions.ToString(16),
					Conversions.ToString(80),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"position",
					"POSITION",
					Conversions.ToString(32),
					Conversions.ToString(120),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"active",
					"ACTIVE",
					Conversions.ToString(32),
					Conversions.ToString(60),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"department",
					"DEPARTMENT",
					Conversions.ToString(16),
					Conversions.ToString(150),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"company_position",
					"COMPANY POSITION",
					Conversions.ToString(16),
					Conversions.ToString(150),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"all_department",
					"ALL DEPARTMENT",
					Conversions.ToString(32),
					Conversions.ToString(150),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				},
				{
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					Conversions.ToString(0),
					"",
					Conversions.ToString(Value: true)
				}
			}
		};
		DataGridViewTextBoxColumn[] array2 = new DataGridViewTextBoxColumn[1];
		int num = default;
		switch (strCurrentForm)
		{
		case "BENEFIT":
		case "ADJUSTMENT":
			array2 = new DataGridViewTextBoxColumn[3];
			num = 0;
			break;
		case "BENEFIT UO":
		case "OTHER COMPANY":
		case "DEPARTMENT":
		case "GROUPING":
		case "OTHER FORM COMPENSATION":
		case "DAY TYPE":
		case "MODULE":
		case "POSITION":
			array2 = new DataGridViewTextBoxColumn[2];
			num = 1;
			break;
		case "DAY TYPE RATE":
		case "DAY TYPE RATE UO":
		case "TABLE PHILHEALTH":
		case "TABLE WITHHOLDING TAX":
			array2 = new DataGridViewTextBoxColumn[2];
			num = 2;
			break;
		case "DEFAULT ATTENDANCE":
			array2 = new DataGridViewTextBoxColumn[5];
			num = 3;
			break;
		case "DESTINATION":
			array2 = new DataGridViewTextBoxColumn[3];
			num = 4;
			break;
		case "EMPLOYEE":
			array2 = new DataGridViewTextBoxColumn[20];
			num = 5;
			break;
		case "ITEM":
			array2 = new DataGridViewTextBoxColumn[5];
			num = 6;
			break;
		case "SERVICE INCENTIVE LEAVE":
			array2 = new DataGridViewTextBoxColumn[4];
			num = 7;
			break;
		case "TABLE ANNUAL INCOME TAX":
			array2 = new DataGridViewTextBoxColumn[8];
			num = 8;
			break;
		case "TABLE BENEFIT":
			array2 = new DataGridViewTextBoxColumn[3];
			num = 9;
			break;
		case "TABLE PAGIBIG":
			array2 = new DataGridViewTextBoxColumn[4];
			num = 10;
			break;
		case "TABLE SSS":
			array2 = new DataGridViewTextBoxColumn[7];
			num = 11;
			break;
		case "TAX STATUS":
			array2 = new DataGridViewTextBoxColumn[4];
			num = 12;
			break;
		case "TRIP TYPE RATE":
			array2 = new DataGridViewTextBoxColumn[3];
			num = 13;
			break;
		case "CITY":
			array2 = new DataGridViewTextBoxColumn[3];
			num = 14;
			break;
		case "PROVINCE":
			array2 = new DataGridViewTextBoxColumn[3];
			num = 15;
			break;
		case "EMPLOYEE EXPLANATION":
			array2 = new DataGridViewTextBoxColumn[4];
			num = 16;
			break;
		case "MEMO":
			array2 = new DataGridViewTextBoxColumn[7];
			num = 17;
			break;
		case "MEMO WRITER":
			array2 = new DataGridViewTextBoxColumn[6];
			num = 18;
			break;
		case "USER":
			array2 = new DataGridViewTextBoxColumn[12];
			num = 19;
			break;
		default:
			array2 = new DataGridViewTextBoxColumn[1];
			break;
		}
		int num2 = Information.UBound(array2);
		for (int i = 0; i <= num2; i = checked(i + 1))
		{
			array2[i] = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn obj = array2[i];
			obj.DataPropertyName = array[num, i, 0];
			obj.HeaderText = array[num, i, 1];
			obj.DefaultCellStyle.Alignment = (DataGridViewContentAlignment)Conversions.ToInteger(array[num, i, 2]);
			obj.Width = Conversions.ToInteger(array[num, i, 3]);
			obj.Frozen = Conversions.ToBoolean(array[num, i, 4]);
			obj.DefaultCellStyle.Format = array[num, i, 5];
			obj.Visible = Conversions.ToBoolean(array[num, i, 6]);
			grdView.Columns.Add(array2[i]);
		}
	}

	public override void GridDoubleClick(DataGridViewCellEventArgs e)
	{
		if ((e.RowIndex >= 0) & (decimal.Compare(new decimal(e.RowIndex), dblGridCount) < 0))
		{
			string left = strCurrentForm;
			if (Operators.CompareString(left, "EMPLOYEE", TextCompare: false) == 0)
			{
				modVariable.strShareSearchCodeNumber = Strings.Trim(Conversions.ToString(grdView[1, e.RowIndex].Value));
			}
			else
			{
				modVariable.strShareSearchCodeNumber = Strings.Trim(Conversions.ToString(grdView[0, e.RowIndex].Value));
			}
			Owner.Focus();
			Focus();
			blnShowClick = true;
			Close();
		}
	}

	public override void ResizeForm()
	{
		checked
		{
			switch (strCurrentForm)
			{
			case "BENEFIT UO":
			case "OTHER COMPANY":
			case "DEPARTMENT":
			case "GROUPING":
			case "OVERTIME RATE":
			case "SERVICE INCENTIVE LEAVE":
			case "TABLE PHILHEALTH":
			case "TABLE WITHHOLDING TAX":
			case "DAY TYPE":
			case "DAY TYPE RATE":
			case "DAY TYPE RATE UO":
			case "MODULE":
			case "POSITION":
				grdView.Width = 450;
				Width = 478;
				btnMinimize.Location = new Point(btnMinimize.Location.X - 266, btnMinimize.Location.Y);
				btnTitle.Width -= 266;
				break;
			case "BENEFIT":
			case "DEFAULT ATTENDANCE":
			case "DESTINATION":
			case "OTHER FORM COMPENSATION":
			case "ADJUSTMENT":
			case "TAX STATUS":
			case "CITY":
			case "PROVINCE":
			case "TRIP TYPE RATE":
				grdView.Width = 640;
				Width = 668;
				btnMinimize.Location = new Point(btnMinimize.Location.X - 76, btnMinimize.Location.Y);
				btnTitle.Width -= 76;
				break;
			case "ITEM":
			case "TABLE BENEFIT":
			case "EMPLOYEE EXPLANATION":
			case "MEMO WRITER":
				grdView.Width = 700;
				Width = 728;
				btnMinimize.Location = new Point(btnMinimize.Location.X - 76, btnMinimize.Location.Y);
				btnTitle.Width -= 76;
				break;
			case "TABLE PAGIBIG":
			case "TABLE SSS":
				grdView.Width = 840;
				Width = 868;
				btnMinimize.Location = new Point(btnMinimize.Location.X + 124, btnMinimize.Location.Y);
				btnTitle.Width += 124;
				break;
			case "EMPLOYEE":
				grdView.Width = 1320;
				Width = 1348;
				btnMinimize.Location = new Point(btnMinimize.Location.X + 604, btnMinimize.Location.Y);
				btnTitle.Width += 604;
				break;
			case "TABLE ANNUAL INCOME TAX":
			case "MEMO":
			case "USER":
				grdView.Width = 1120;
				Width = 1148;
				btnMinimize.Location = new Point(btnMinimize.Location.X + 704, btnMinimize.Location.Y);
				btnTitle.Width += 404;
				break;
			}
			btnNext.Left = grdView.Width - 68;
			Left = (int)Math.Round((double)(Screen.PrimaryScreen.WorkingArea.Width - Width) / 2.0);
			Top = (int)Math.Round((double)(Screen.PrimaryScreen.WorkingArea.Height - Height) / 2.0);
		}
	}

	public override void ProcessFind()
	{
		string text = "Convert(NVARCHAR, [date], 101)";
		string text2 = "Convert(NVARCHAR, birthdate, 101)";
		string text3 = "Convert(NVARCHAR, start_date, 101)";
		string text4 = "Convert(NVARCHAR, birth_date, 101)";
		string[] array = new string[3] { "code", "name", "CASE type WHEN 'D' THEN 'De Minimis Benefit' WHEN 'I' THEN 'Hospital & Health Insurance' WHEN 'L' THEN 'Leave' WHEN 'F' THEN 'Non-Taxable Other Form Compensation' WHEN 'O' THEN 'Other Benefit' END" };
		string[] array2 = new string[2] { "code", text };
		string[] array3 = new string[2] { "code", text };
		string[] array4 = new string[3] { "code", "name", "distance" };
		string[] array5 = new string[5] { "code", "period_month", "period_year", "first_half", "second_half" };
		string[] array6 = new string[20]
		{
			"Employee.code", "company_id", "last_name", "first_name", "middle_name", "suffix", "CASE gender WHEN 'M' THEN 'Male' WHEN 'F' THEN 'Female' END", text2, "CASE gender WHEN 'S' THEN 'Single' WHEN 'M' THEN 'Married' WHEN 'W' THEN 'Widowed' END", "alias",
			"atm_no", "tin", "sss", "philhealth", "pagibig", "unifed", "national_id", "CASE philhealth_lifetime WHEN 'Y' THEN 'Yes' WHEN 'N' THEN 'No' END", text3, text4
		};
		string[] array7 = new string[5] { "code", "name", "unit_measure", "cost", "CASE inactive WHEN 'N' THEN 'No' WHEN 'Y' THEN 'Yes' END" };
		string[] array8 = new string[2] { "code", "name" };
		string[] array9 = new string[3] { "code", "name", "CASE type WHEN 'O' THEN 'Other' WHEN 'D' THEN 'Advance Government Deduction' END" };
		string[] array10 = new string[4] { "code", text, "days", "CASE pro_rata WHEN 'N' THEN 'No' WHEN 'Y' THEN 'Yes (Annual)' WHEN 'I' THEN 'Yes (Individual)' END" };
		string[] array11 = new string[8] { "code", text, "single", "married", "per_children", "max_other_benefit", "max_health_insurance", "max_annual_salary_nontaxable" };
		string[] array12 = new string[2] { "code", "unused_vacation_leave" };
		string[] array13 = new string[4] { "code", text, "max_share", "max_share_ee" };
		string[] array14 = new string[7] { "code", text, "CASE basic_salary WHEN 'Y' THEN 'Yes' WHEN 'N' THEN 'No' END", "CASE overtime_salary WHEN 'Y' THEN 'Yes' WHEN 'N' THEN 'No' END", "CASE deminimis_benefit WHEN 'Y' THEN 'Yes' WHEN 'N' THEN 'No' END", "CASE cola WHEN 'Y' THEN 'Yes' WHEN 'N' THEN 'No' END", "CASE other_compensation WHEN 'Y' THEN 'Yes' WHEN 'N' THEN 'No' END" };
		string[] array15 = new string[4] { "code", "name", "personal_exemption", "no_children" };
		string[] array16 = new string[3] { "code", text, "Destination.name" };
		string[] array17 = new string[3] { "City.code", "City.name", "Province.name" };
		string[] array18 = new string[2] { "code", "name" };
		string[] array19 = new string[2] { "code", "name" };
		string[] array20 = new string[3] { "Province.code", "Province.name", "Region.name" };
		string[] array21 = new string[2] { "code", "name" };
		string[] array22 = new string[4] { "Employee_Explanation.form_no", "nte_form_no", text, "RTRIM(Employee.last_name) + ', ' + RTRIM(Employee.first_name) + ' ' + RTRIM(Employee.middle_name)" };
		string[] array23 = new string[7] { "Memo.form_no", "memo_no", "CASE type WHEN 'N' THEN 'NTE' WHEN 'E' THEN 'EE' WHEN 'D' THEN 'NOD' END", "nte_form_no", text, "sender", "subject" };
		string[] array24 = new string[6] { "Memo_Writer.code", "last_name", "first_name", "middle_name", "alias", "CASE active WHEN 'Y' THEN 'Yes' WHEN 'N' THEN 'No' END" };
		string[] array25 = new string[11]
		{
			"last_name", "first_name", "middle_name", "alias", "contact_number", "email", "position", "CASE active WHEN 'Y' THEN 'Yes' WHEN 'N' THEN 'No' END", "department", "company_position",
			"CASE all_department WHEN 'N' THEN 'No' WHEN 'Y' THEN 'Yes' END"
		};
		string text5 = "";
		Enabled = false;
		string text6 = Strings.Replace(txtSearch.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		text5 = Strings.Replace(txtSearch2.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		if (Operators.CompareString(text6, "", TextCompare: false) == 0)
		{
			text6 = "%";
		}
		if (Operators.CompareString(text5, "", TextCompare: false) == 0)
		{
			text5 = "%";
		}
		switch (strCurrentForm)
		{
		case "BENEFIT":
			strSearchSQL = "SELECT code, RTRIM(name) AS name, CASE type WHEN 'D' THEN 'De Minimis Benefit' WHEN 'I' THEN 'Hospital & Health Insurance' WHEN 'L' THEN 'Leave' WHEN 'F' THEN 'Non-Taxable Other Form Compensation' WHEN 'O' THEN 'Other Benefit' END AS type FROM Benefit WHERE " + array[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ORDER BY name";
			strSearchSQLCount = "SELECT COUNT(*) FROM Benefit WHERE " + array[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ";
			break;
		case "BENEFIT UO":
			strSearchSQL = "SELECT code, RTRIM(name) AS name FROM Benefit_UO WHERE " + array18[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array18[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ORDER BY name";
			strSearchSQLCount = "SELECT COUNT(*) FROM Benefit_UO WHERE " + array18[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array18[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ";
			break;
		case "DAY TYPE RATE":
			strSearchSQL = "SELECT code, [date] FROM Day_Type_Rate WHERE " + array2[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array2[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ORDER BY [date] DESC";
			strSearchSQLCount = "SELECT COUNT(*) FROM Day_Type_Rate WHERE " + array2[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array2[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ";
			break;
		case "DAY TYPE RATE UO":
			strSearchSQL = "SELECT code, [date] FROM Day_Type_Rate_UO WHERE " + array3[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array3[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ORDER BY [date] DESC";
			strSearchSQLCount = "SELECT COUNT(*) FROM Day_Type_Rate_UO WHERE " + array3[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array3[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ";
			break;
		case "DEFAULT ATTENDANCE":
			strSearchSQL = "SELECT code, period_month, period_year, first_half, second_half FROM Default_Attendance WHERE " + array5[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array5[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ORDER BY period_year, period_month";
			strSearchSQLCount = "SELECT COUNT(*) FROM Default_Attendance WHERE " + array5[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array5[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ";
			break;
		case "DEPARTMENT":
			strSearchSQL = "SELECT code, RTRIM(name) AS name FROM Department WHERE " + array18[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array18[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ORDER BY name";
			strSearchSQLCount = "SELECT COUNT(*) FROM Department WHERE " + array18[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array18[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ";
			break;
		case "DESTINATION":
			strSearchSQL = "SELECT code, RTRIM(name) AS name, distance FROM Destination WHERE " + array4[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array4[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ORDER BY name";
			strSearchSQLCount = "SELECT COUNT(*) FROM Destination WHERE " + array4[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array4[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ";
			break;
		case "EMPLOYEE":
			strSearchSQL = "SELECT * FROM (SELECT Employee.code, RTRIM(company_id) AS company_id, RTRIM(last_name) AS last_name, RTRIM(first_name) AS first_name, RTRIM(middle_name) AS middle_name, RTRIM(suffix) AS suffix, CASE gender WHEN 'M' THEN 'Male' WHEN 'F' THEN 'Female' END AS gender, birthdate, CASE civil_status WHEN 'S' THEN 'Single' WHEN 'M' THEN 'Married' WHEN 'W' THEN 'Widowed' END AS civil_status, RTRIM(alias) AS alias, RTRIM(atm_no) AS atm_no, RTRIM(tin) AS tin, RTRIM(sss) AS sss, RTRIM(philhealth) AS philhealth, RTRIM(pagibig) AS pagibig, RTRIM(unifed) AS unifed, RTRIM(national_id) AS national_id, CASE philhealth_lifetime WHEN 'Y' THEN 'Yes' WHEN 'N' THEN 'No' END AS philhealth_lifetime, (SELECT TOP 1 start_date FROM Employee_Employment where Employee_Employment.employee_code = Employee.code) AS start_date, (SELECT TOP 1 end_date FROM Employee_Employment where Employee_Employment.employee_code = Employee.code) AS end_date FROM Employee) AS Employee WHERE " + array6[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array6[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ORDER BY last_name, first_name, middle_name, suffix";
			strSearchSQLCount = "SELECT COUNT(*) FROM (SELECT * FROM (SELECT Employee.code, RTRIM(company_id) AS company_id, RTRIM(last_name) AS last_name, RTRIM(first_name) AS first_name, RTRIM(middle_name) AS middle_name, RTRIM(suffix) AS suffix, CASE gender WHEN 'M' THEN 'Male' WHEN 'F' THEN 'Female' END AS gender, birthdate, CASE civil_status WHEN 'S' THEN 'Single' WHEN 'M' THEN 'Married' WHEN 'W' THEN 'Widowed' END AS civil_status, RTRIM(alias) AS alias, RTRIM(atm_no) AS atm_no, RTRIM(tin) AS tin, RTRIM(sss) AS sss, RTRIM(philhealth) AS philhealth, RTRIM(pagibig) AS pagibig, RTRIM(unifed) AS unifed, RTRIM(national_id) AS national_id, CASE philhealth_lifetime WHEN 'Y' THEN 'Yes' WHEN 'N' THEN 'No' END AS philhealth_lifetime, CASE philhealth_lifetime WHEN 'Y' THEN philhealth_startdate WHEN 'N' THEN NULL END AS philhealth_startdate, (SELECT TOP 1 start_date FROM Employee_Employment where Employee_Employment.employee_code = Employee.code) AS start_date, (SELECT TOP 1 end_date FROM Employee_Employment where Employee_Employment.employee_code = Employee.code) AS end_date FROM Employee) AS Employee WHERE " + array6[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array6[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%') AS Employee";
			break;
		case "ITEM":
			strSearchSQL = "SELECT code, RTRIM(name) AS name, RTRIM(unit_measure) AS unit_measure, cost, CASE inactive WHEN 'N' THEN 'No' WHEN 'Y' THEN 'Yes' END AS inactive FROM Item WHERE " + array7[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array7[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ORDER BY name";
			strSearchSQLCount = "SELECT COUNT(*) FROM Item WHERE " + array7[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array7[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ";
			break;
		case "OTHER COMPANY":
			strSearchSQL = "SELECT code, RTRIM(name) AS name FROM Other_Company WHERE " + array18[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array18[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ORDER BY name";
			strSearchSQLCount = "SELECT COUNT(*) FROM Other_Company WHERE " + array18[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array18[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ";
			break;
		case "OTHER FORM COMPENSATION":
			strSearchSQL = "SELECT code, RTRIM(name) AS name FROM Other_Form_Compensation WHERE " + array8[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array8[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ORDER BY name";
			strSearchSQLCount = "SELECT COUNT(*) FROM Other_Form_Compensation WHERE " + array8[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array8[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ";
			break;
		case "GROUPING":
			strSearchSQL = "SELECT code, RTRIM(name) AS name FROM Grouping WHERE " + array18[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array18[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ORDER BY name";
			strSearchSQLCount = "SELECT COUNT(*) FROM Grouping WHERE " + array18[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array18[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ";
			break;
		case "ADJUSTMENT":
			strSearchSQL = "SELECT code, RTRIM(name) AS name, CASE type WHEN 'C' THEN 'Advance Contribution' WHEN 'O' THEN 'Other' WHEN 'D' THEN 'Advance Government Deduction' WHEN 'I' THEN 'Include in Basic Salary' END AS type FROM Adjustment WHERE " + array9[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array9[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ORDER BY name";
			strSearchSQLCount = "SELECT COUNT(*) FROM Adjustment WHERE " + array9[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array9[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ";
			break;
		case "SERVICE INCENTIVE LEAVE":
			strSearchSQL = "SELECT code, [date], days, CASE pro_rata WHEN 'N' THEN 'No' WHEN 'Y' THEN 'Yes (Annual)' WHEN 'I' THEN 'Yes (Individual)' END AS pro_rata FROM Service_Incentive_Leave WHERE " + array10[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array10[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ORDER BY [date] DESC";
			strSearchSQLCount = "SELECT COUNT(*) FROM Service_Incentive_Leave WHERE " + array10[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array10[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ";
			break;
		case "TABLE ANNUAL INCOME TAX":
			strSearchSQL = "SELECT code, [date], single, married, per_children, max_other_benefit, max_health_insurance, max_annual_salary_nontaxable FROM Table_Annual_Tax WHERE " + array11[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array11[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ORDER BY [date] DESC";
			strSearchSQLCount = "SELECT COUNT(*) FROM Table_Annual_Tax WHERE " + array11[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array11[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ";
			break;
		case "TABLE BENEFIT":
			strSearchSQL = "SELECT code, [date], unused_vacation_leave FROM Table_Benefit WHERE " + array12[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array12[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ORDER BY [date] DESC";
			strSearchSQLCount = "SELECT COUNT(*) FROM Table_Benefit WHERE " + array12[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array12[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ";
			break;
		case "TABLE PAGIBIG":
			strSearchSQL = "SELECT code, [date], max_share, max_share_ee FROM Table_Pagibig WHERE " + array13[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array13[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ORDER BY [date] DESC";
			strSearchSQLCount = "SELECT COUNT(*) FROM Table_Pagibig WHERE " + array13[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array13[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ";
			break;
		case "TABLE PHILHEALTH":
			strSearchSQL = "SELECT code, [date] FROM Table_Philhealth WHERE " + array14[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array14[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ORDER BY [date] DESC";
			strSearchSQLCount = "SELECT COUNT(*) FROM Table_Philhealth WHERE " + array14[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array14[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ";
			break;
		case "TABLE SSS":
			strSearchSQL = "SELECT code, [date], CASE basic_salary WHEN 'Y' THEN 'Yes' WHEN 'N' THEN 'No' END AS basic_salary, CASE overtime_salary WHEN 'Y' THEN 'Yes' WHEN 'N' THEN 'No' END AS overtime_salary, CASE cola WHEN 'Y' THEN 'Yes' WHEN 'N' THEN 'No' END AS cola, CASE deminimis_benefit WHEN 'Y' THEN 'Yes' WHEN 'N' THEN 'No' END AS deminimis_benefit, CASE other_compensation WHEN 'Y' THEN 'Yes' WHEN 'N' THEN 'No' END AS other_compensation FROM Table_SSS WHERE " + array14[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array14[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ORDER BY [date] DESC";
			strSearchSQLCount = "SELECT COUNT(*) FROM Table_SSS WHERE " + array14[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array14[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ";
			break;
		case "TABLE WITHHOLDING TAX":
			strSearchSQL = "SELECT code, [date] FROM " + strTableName + " WHERE " + array14[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array14[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ORDER BY [date] DESC";
			strSearchSQLCount = "SELECT COUNT(*) FROM " + strTableName + " WHERE " + array14[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array14[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ";
			break;
		case "TAX STATUS":
			strSearchSQL = "SELECT code, RTRIM(name) AS name, RTRIM(personal_exemption) AS personal_exemption, no_children FROM Tax_Status WHERE " + array15[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array15[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ORDER BY name";
			strSearchSQLCount = "SELECT COUNT(*) FROM Tax_Status WHERE " + array15[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array15[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ";
			break;
		case "TRIP TYPE RATE":
			strSearchSQL = "SELECT code, [date], RTRIM(name) AS name FROM Trip_Type_Rate WHERE " + array16[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array16[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ORDER BY [date] DESC";
			strSearchSQLCount = "SELECT COUNT(*) FROM Trip_Type_Rate WHERE " + array16[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array16[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ";
			break;
		case "CITY":
			strSearchSQL = "SELECT City.code, RTRIM(City.name) AS name, RTRIM(Province.name) AS province_name FROM City INNER JOIN Province ON City.province_code = Province.code WHERE " + array17[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array17[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ORDER BY City.name";
			strSearchSQLCount = "SELECT COUNT(*) FROM City INNER JOIN Province ON City.province_code = Province.code WHERE " + array17[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array17[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ";
			break;
		case "DAY TYPE":
			strSearchSQL = "SELECT code, RTRIM(name) AS name FROM Day_Type WHERE " + array21[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array21[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ORDER BY name";
			strSearchSQLCount = "SELECT COUNT(*) FROM Day_Type WHERE " + array21[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array21[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ";
			break;
		case "MODULE":
			strSearchSQL = "SELECT code, RTRIM(name) AS name FROM Module WHERE " + array18[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array18[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ORDER BY name";
			strSearchSQLCount = "SELECT COUNT(*) FROM Module WHERE " + array18[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array18[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ";
			break;
		case "POSITION":
			strSearchSQL = "SELECT code, RTRIM(name) AS name FROM Position WHERE " + array19[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array19[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ORDER BY name";
			strSearchSQLCount = "SELECT COUNT(*) FROM Position WHERE " + array19[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array19[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ";
			break;
		case "PROVINCE":
			strSearchSQL = "SELECT Province.code, RTRIM(Province.name) AS name, RTRIM(Region.name) AS region_name FROM Province INNER JOIN Region ON Province.region_code = Region.code WHERE " + array20[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array20[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ORDER BY Province.name";
			strSearchSQLCount = "SELECT COUNT(*) FROM Province INNER JOIN Region ON Province.region_code = Region.code WHERE " + array20[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array20[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ";
			break;
		case "EMPLOYEE EXPLANATION":
			strSearchSQL = "SELECT Employee_Explanation.form_no, nte_form_no, [date], RTRIM(Employee.last_name) + ', ' + RTRIM(Employee.first_name) + ' ' + RTRIM(Employee.middle_name) AS employee_name FROM Employee_Explanation INNER JOIN Employee ON Employee_Explanation.employee_code = Employee.code WHERE " + array22[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array22[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ORDER BY [date] DESC";
			strSearchSQLCount = "SELECT COUNT(*) FROM Employee_Explanation INNER JOIN Employee ON Employee_Explanation.employee_code = Employee.code WHERE " + array22[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array22[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ";
			break;
		case "MEMO":
			strSearchSQL = "SELECT Memo.form_no, RTRIM(memo_no) AS memo_no, CASE type WHEN 'N' THEN 'NTE' WHEN 'E' THEN 'EE' WHEN 'D' THEN 'NOD' END AS type, nte_form_no, [date], RTRIM(sender) AS sender, RTRIM(subject) AS subject FROM Memo WHERE " + array23[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array23[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ORDER BY [date] DESC, memo_no";
			strSearchSQLCount = "SELECT COUNT(*) FROM Memo WHERE " + array23[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array23[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ";
			break;
		case "MEMO WRITER":
			strSearchSQL = "SELECT Memo_Writer.code, RTRIM(last_name) AS last_name, RTRIM(first_name) AS first_name, RTRIM(middle_name) AS middle_name, RTRIM(alias) AS alias, RTRIM(CASE active WHEN 'Y' THEN 'Yes' WHEN 'N' THEN 'No' END) AS active FROM Memo_Writer WHERE " + array24[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array24[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ORDER BY last_name, first_name, middle_name";
			strSearchSQLCount = "SELECT COUNT(*) FROM Memo_Writer WHERE " + array24[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array24[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ";
			break;
		case "USER":
			strSearchSQL = "SELECT [User].code, RTRIM(last_name) AS last_name, RTRIM(first_name) AS first_name, RTRIM(middle_name) AS middle_name, RTRIM(alias) AS alias, RTRIM(contact_number) AS contact_number, RTRIM(email) AS email, RTRIM(Position.name) AS position, RTRIM(CASE active WHEN 'Y' THEN 'Yes' WHEN 'N' THEN 'No' END) AS active, RTRIM(department) AS department, RTRIM(company_position) AS company_position, CASE all_department WHEN 'N' THEN 'No' WHEN 'Y' THEN 'Yes' END AS all_department FROM [User] INNER JOIN Position ON [User].position_code = Position.code WHERE " + array25[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array25[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ORDER BY last_name, first_name, middle_name";
			strSearchSQLCount = "SELECT COUNT(*) FROM [User] INNER JOIN Position ON [User].position_code = Position.code WHERE " + array25[cmbColumn.SelectedIndex] + " LIKE '%" + text6 + "%' AND " + array25[cmbColumn2.SelectedIndex] + " LIKE '%" + text5 + "%' ";
			break;
		}
		GridFill();
		grdView.ScrollBars = ScrollBars.None;
		grdView.ScrollBars = ScrollBars.Both;
		Enabled = true;
	}

	private void frmSearchReference_Closing(object sender, CancelEventArgs e)
	{
		Enabled = false;
		if (!blnShowClick)
		{
			modVariable.strShareSearchCodeNumber = "";
		}
	}

	private void frmSearchReference_Load(object sender, EventArgs e)
	{
		blnShowClick = false;
		grdView.DataMember = strCurrentForm;
		grdView.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		grdView.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 8f, FontStyle.Bold);
		grdView.ScrollBars = ScrollBars.Both;
		switch (strCurrentForm)
		{
		case "BENEFIT":
		case "ADJUSTMENT":
			cmbColumn.Items.Add("Code");
			cmbColumn.Items.Add("Name");
			cmbColumn.Items.Add("Type");
			cmbColumn2.Items.Add("Code");
			cmbColumn2.Items.Add("Name");
			cmbColumn2.Items.Add("Type");
			break;
		case "DAY TYPE RATE":
		case "DAY TYPE RATE UO":
		case "TABLE PHILHEALTH":
		case "TABLE WITHHOLDING TAX":
			cmbColumn.Items.Add("Code");
			cmbColumn.Items.Add("Date");
			cmbColumn2.Items.Add("Code");
			cmbColumn2.Items.Add("Date");
			break;
		case "DESTINATION":
			cmbColumn.Items.Add("Code");
			cmbColumn.Items.Add("Name");
			cmbColumn.Items.Add("Distance");
			cmbColumn2.Items.Add("Code");
			cmbColumn2.Items.Add("Name");
			cmbColumn2.Items.Add("Distance");
			break;
		case "BENEFIT UO":
		case "OTHER COMPANY":
		case "DEPARTMENT":
		case "GROUPING":
		case "OTHER FORM COMPENSATION":
		case "DAY TYPE":
		case "MODULE":
		case "POSITION":
			cmbColumn.Items.Add("Code");
			cmbColumn.Items.Add("Name");
			cmbColumn2.Items.Add("Code");
			cmbColumn2.Items.Add("Name");
			break;
		case "DEFAULT ATTENDANCE":
			cmbColumn.Items.Add("Code");
			cmbColumn.Items.Add("Period Month");
			cmbColumn.Items.Add("Period Year");
			cmbColumn.Items.Add("First Half (Day)");
			cmbColumn.Items.Add("Second Half (Day)");
			cmbColumn2.Items.Add("Code");
			cmbColumn2.Items.Add("Period Month");
			cmbColumn2.Items.Add("Period Year");
			cmbColumn2.Items.Add("First Half (Day)");
			cmbColumn2.Items.Add("Second Half (Day)");
			break;
		case "EMPLOYEE":
			cmbColumn.Items.Add("Code");
			cmbColumn.Items.Add("Company ID");
			cmbColumn.Items.Add("Last Name");
			cmbColumn.Items.Add("First Name");
			cmbColumn.Items.Add("Middle Name");
			cmbColumn.Items.Add("Suffix");
			cmbColumn.Items.Add("Gender");
			cmbColumn.Items.Add("Birthdate");
			cmbColumn.Items.Add("Civil Status");
			cmbColumn.Items.Add("Alias");
			cmbColumn.Items.Add("ATM No.");
			cmbColumn.Items.Add("TIN");
			cmbColumn.Items.Add("SSS");
			cmbColumn.Items.Add("Philhealth");
			cmbColumn.Items.Add("Pagibig");
			cmbColumn.Items.Add("Unified ID");
			cmbColumn.Items.Add("National ID");
			cmbColumn.Items.Add("Life Time");
			cmbColumn.Items.Add("Start Date");
			cmbColumn.Items.Add("End Date");
			cmbColumn2.Items.Add("Code");
			cmbColumn2.Items.Add("Company ID");
			cmbColumn2.Items.Add("Last Name");
			cmbColumn2.Items.Add("First Name");
			cmbColumn2.Items.Add("Middle Name");
			cmbColumn2.Items.Add("Suffix");
			cmbColumn2.Items.Add("Gender");
			cmbColumn2.Items.Add("Birthdate");
			cmbColumn2.Items.Add("Civil Status");
			cmbColumn2.Items.Add("Alias");
			cmbColumn2.Items.Add("ATM No.");
			cmbColumn2.Items.Add("TIN");
			cmbColumn2.Items.Add("SSS");
			cmbColumn2.Items.Add("Philhealth");
			cmbColumn2.Items.Add("Pagibig");
			cmbColumn2.Items.Add("Unified ID");
			cmbColumn2.Items.Add("National ID");
			cmbColumn2.Items.Add("Life Time");
			cmbColumn2.Items.Add("Start Date");
			cmbColumn2.Items.Add("End Date");
			break;
		case "ITEM":
			cmbColumn.Items.Add("Code");
			cmbColumn.Items.Add("Name");
			cmbColumn.Items.Add("Unit Measure");
			cmbColumn.Items.Add("Cost");
			cmbColumn.Items.Add("Inactive");
			cmbColumn2.Items.Add("Code");
			cmbColumn2.Items.Add("Name");
			cmbColumn2.Items.Add("Unit Measure");
			cmbColumn2.Items.Add("Cost");
			cmbColumn2.Items.Add("Inactive");
			break;
		case "SERVICE INCENTIVE LEAVE":
			cmbColumn.Items.Add("Code");
			cmbColumn.Items.Add("Date");
			cmbColumn.Items.Add("Days");
			cmbColumn.Items.Add("Pro Rata");
			cmbColumn2.Items.Add("Code");
			cmbColumn2.Items.Add("Date");
			cmbColumn2.Items.Add("Days");
			cmbColumn2.Items.Add("Pro Rata");
			break;
		case "TABLE ANNUAL INCOME TAX":
			cmbColumn.Items.Add("Code");
			cmbColumn.Items.Add("Date");
			cmbColumn.Items.Add("Single");
			cmbColumn.Items.Add("Married");
			cmbColumn.Items.Add("Per Children");
			cmbColumn.Items.Add("Health & Hospital Insurance");
			cmbColumn.Items.Add("Annual Salary Non-Taxable");
			cmbColumn2.Items.Add("Code");
			cmbColumn2.Items.Add("Date");
			cmbColumn2.Items.Add("Single");
			cmbColumn2.Items.Add("Married");
			cmbColumn2.Items.Add("Per Children");
			cmbColumn2.Items.Add("Health & Hospital Insurance");
			cmbColumn2.Items.Add("Annual Salary Non-Taxable");
			break;
		case "TABLE BENEFIT":
			cmbColumn.Items.Add("Code");
			cmbColumn.Items.Add("Date");
			cmbColumn.Items.Add("Other Benefit");
			cmbColumn2.Items.Add("Code");
			cmbColumn2.Items.Add("Date");
			cmbColumn2.Items.Add("Other Benefit");
			break;
		case "TABLE PAGIBIG":
			cmbColumn.Items.Add("Code");
			cmbColumn.Items.Add("Date");
			cmbColumn.Items.Add("Max Share ER");
			cmbColumn.Items.Add("Max Share EE");
			cmbColumn2.Items.Add("Code");
			cmbColumn2.Items.Add("Date");
			cmbColumn2.Items.Add("Max Share ER");
			cmbColumn.Items.Add("Max Share EE");
			break;
		case "TABLE SSS":
			cmbColumn.Items.Add("Code");
			cmbColumn.Items.Add("Date");
			cmbColumn.Items.Add("Basic Salary");
			cmbColumn.Items.Add("Overtime Salary");
			cmbColumn.Items.Add("ECOLA");
			cmbColumn.Items.Add("De Minimis Benefit");
			cmbColumn.Items.Add("Other Compensation");
			cmbColumn2.Items.Add("Code");
			cmbColumn2.Items.Add("Date");
			cmbColumn2.Items.Add("Basic Salary");
			cmbColumn2.Items.Add("Overtime Salary");
			cmbColumn2.Items.Add("ECOLA");
			cmbColumn2.Items.Add("De Minimis Benefit");
			cmbColumn2.Items.Add("Other Compensation");
			break;
		case "TAX STATUS":
			cmbColumn.Items.Add("Code");
			cmbColumn.Items.Add("Name");
			cmbColumn.Items.Add("Personal Exemption");
			cmbColumn.Items.Add("No. of Children");
			cmbColumn2.Items.Add("Code");
			cmbColumn2.Items.Add("Name");
			cmbColumn2.Items.Add("Personal Exemption");
			cmbColumn2.Items.Add("No. of Children");
			break;
		case "TRIP TYPE RATE":
			cmbColumn.Items.Add("Code");
			cmbColumn.Items.Add("Date");
			cmbColumn.Items.Add("Name");
			cmbColumn2.Items.Add("Code");
			cmbColumn2.Items.Add("Date");
			cmbColumn2.Items.Add("Name");
			break;
		case "CITY":
			cmbColumn.Items.Add("Code");
			cmbColumn.Items.Add("Name");
			cmbColumn.Items.Add("Province");
			cmbColumn2.Items.Add("Code");
			cmbColumn2.Items.Add("Name");
			cmbColumn2.Items.Add("Province");
			break;
		case "PROVINCE":
			cmbColumn.Items.Add("Code");
			cmbColumn.Items.Add("Name");
			cmbColumn.Items.Add("Region");
			cmbColumn2.Items.Add("Code");
			cmbColumn2.Items.Add("Name");
			cmbColumn2.Items.Add("Region");
			break;
		case "EMPLOYEE EXPLANATION":
			cmbColumn.Items.Add("Form No.");
			cmbColumn.Items.Add("NTE Form No.");
			cmbColumn.Items.Add("Date");
			cmbColumn.Items.Add("Employee");
			cmbColumn2.Items.Add("Form No.");
			cmbColumn2.Items.Add("NTE Form No.");
			cmbColumn2.Items.Add("Date");
			cmbColumn2.Items.Add("Employee");
			break;
		case "MEMO":
			cmbColumn.Items.Add("Form No.");
			cmbColumn.Items.Add("Memo No.");
			cmbColumn.Items.Add("Type");
			cmbColumn.Items.Add("NTE Form No.");
			cmbColumn.Items.Add("Date");
			cmbColumn.Items.Add("Sender");
			cmbColumn.Items.Add("Subject");
			cmbColumn2.Items.Add("Form No.");
			cmbColumn2.Items.Add("Memo No.");
			cmbColumn2.Items.Add("Type");
			cmbColumn2.Items.Add("NTE Form No.");
			cmbColumn2.Items.Add("Date");
			cmbColumn2.Items.Add("Sender");
			cmbColumn2.Items.Add("Subject");
			break;
		case "MEMO WRITER":
			cmbColumn.Items.Add("Code");
			cmbColumn.Items.Add("Last Name");
			cmbColumn.Items.Add("First Name");
			cmbColumn.Items.Add("Middle Name");
			cmbColumn.Items.Add("Alias");
			cmbColumn.Items.Add("Active");
			cmbColumn2.Items.Add("Code");
			cmbColumn2.Items.Add("Last Name");
			cmbColumn2.Items.Add("First Name");
			cmbColumn2.Items.Add("Middle Name");
			cmbColumn2.Items.Add("Alias");
			cmbColumn2.Items.Add("Active");
			break;
		case "USER":
			cmbColumn.Items.Add("Last Name");
			cmbColumn.Items.Add("First Name");
			cmbColumn.Items.Add("Middle Name");
			cmbColumn.Items.Add("Alias");
			cmbColumn.Items.Add("Phone");
			cmbColumn.Items.Add("Email");
			cmbColumn.Items.Add("Position");
			cmbColumn.Items.Add("Active");
			cmbColumn.Items.Add("Department");
			cmbColumn.Items.Add("Company Position");
			cmbColumn.Items.Add("All Department");
			cmbColumn2.Items.Add("Last Name");
			cmbColumn2.Items.Add("First Name");
			cmbColumn2.Items.Add("Middle Name");
			cmbColumn2.Items.Add("Alias");
			cmbColumn2.Items.Add("Phone");
			cmbColumn2.Items.Add("Email");
			cmbColumn2.Items.Add("Position");
			cmbColumn2.Items.Add("Active");
			cmbColumn2.Items.Add("Department");
			cmbColumn2.Items.Add("Company Position");
			cmbColumn2.Items.Add("All Department");
			break;
		}
		string left = strCurrentForm;
		if (Operators.CompareString(left, "EMPLOYEE", TextCompare: false) == 0)
		{
			cmbColumn.SelectedIndex = 2;
			cmbColumn2.SelectedIndex = 3;
		}
		else
		{
			cmbColumn.SelectedIndex = 1;
			cmbColumn2.SelectedIndex = 1;
		}
		ResizeForm();
		DesignTable();
		grdView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
	}
}
