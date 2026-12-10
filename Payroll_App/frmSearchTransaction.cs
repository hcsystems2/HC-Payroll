using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Payroll_App;

[DesignerGenerated]
public class frmSearchTransaction : frmSearch
{
	private IContainer components;

	public frmSearchTransaction()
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
		this.btnFind.Location = new System.Drawing.Point(419, 60);
		this.btnFind.TabIndex = 4;
		this.txtSearch.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtSearch.Location = new System.Drawing.Point(224, 60);
		this.txtSearch.Size = new System.Drawing.Size(189, 23);
		this.txtSearch.TabIndex = 1;
		this.txtSearch2.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtSearch2.Location = new System.Drawing.Point(224, 92);
		this.txtSearch2.Size = new System.Drawing.Size(189, 23);
		this.txtSearch2.TabIndex = 3;
		this.lblLike1.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblLike1.Location = new System.Drawing.Point(180, 66);
		this.lblLike1.Size = new System.Drawing.Size(38, 15);
		this.lblLike2.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblLike2.Location = new System.Drawing.Point(180, 94);
		this.lblLike2.Size = new System.Drawing.Size(38, 15);
		this.cmbColumn.Size = new System.Drawing.Size(160, 23);
		this.cmbColumn.TabIndex = 0;
		this.cmbColumn2.Size = new System.Drawing.Size(160, 23);
		this.cmbColumn2.TabIndex = 2;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(744, 600);
		base.Name = "frmSearchTransaction";
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void DesignTable()
	{
		string[,,] array = new string[11, 17, 7]
		{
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
					"date",
					"DATE",
					Conversions.ToString(32),
					Conversions.ToString(80),
					Conversions.ToString(Value: true),
					"MM/dd/yyyy",
					Conversions.ToString(Value: true)
				},
				{
					"employee_name",
					"ENPLOYEE",
					Conversions.ToString(16),
					Conversions.ToString(200),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"remark",
					"REMARK",
					Conversions.ToString(16),
					Conversions.ToString(200),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"total_amount",
					"TOTAL AMOUNT",
					Conversions.ToString(64),
					Conversions.ToString(120),
					Conversions.ToString(Value: false),
					"#,##0.00",
					Conversions.ToString(Value: true)
				},
				{
					"state",
					"STATE",
					Conversions.ToString(32),
					Conversions.ToString(70),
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
					"entry_date",
					"ENTRY DATE",
					Conversions.ToString(32),
					Conversions.ToString(80),
					Conversions.ToString(Value: true),
					"MM/dd/yyyy",
					Conversions.ToString(Value: true)
				},
				{
					"last_name",
					"LAST NAME",
					Conversions.ToString(16),
					Conversions.ToString(120),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"first_name",
					"FIRST NAME",
					Conversions.ToString(16),
					Conversions.ToString(120),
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
					"SFX",
					Conversions.ToString(16),
					Conversions.ToString(50),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"date_granted",
					"DATE GRANTED",
					Conversions.ToString(32),
					Conversions.ToString(80),
					Conversions.ToString(Value: true),
					"MM/dd/yyyy",
					Conversions.ToString(Value: true)
				},
				{
					"remark",
					"REMARK",
					Conversions.ToString(16),
					Conversions.ToString(120),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"start_deduction",
					"START DATE",
					Conversions.ToString(32),
					Conversions.ToString(80),
					Conversions.ToString(Value: true),
					"MM/dd/yyyy",
					Conversions.ToString(Value: true)
				},
				{
					"amount_loan",
					"AMT LOAN",
					Conversions.ToString(64),
					Conversions.ToString(100),
					Conversions.ToString(Value: false),
					"#,##0.00",
					Conversions.ToString(Value: true)
				},
				{
					"amortization",
					"AMORTIZATION",
					Conversions.ToString(64),
					Conversions.ToString(110),
					Conversions.ToString(Value: false),
					"#,##0.00",
					Conversions.ToString(Value: true)
				},
				{
					"status",
					"STATUS",
					Conversions.ToString(32),
					Conversions.ToString(80),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"approved_by",
					"APPROVED BY",
					Conversions.ToString(16),
					Conversions.ToString(130),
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
				}
			},
			{
				{
					"form_no",
					"FORM NO.",
					Conversions.ToString(32),
					Conversions.ToString(90),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"entry_date",
					"ENTRY DATE",
					Conversions.ToString(32),
					Conversions.ToString(80),
					Conversions.ToString(Value: true),
					"MM/dd/yyyy",
					Conversions.ToString(Value: true)
				},
				{
					"last_name",
					"LAST NAME",
					Conversions.ToString(16),
					Conversions.ToString(120),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"first_name",
					"FIRST NAME",
					Conversions.ToString(16),
					Conversions.ToString(120),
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
					"SFX",
					Conversions.ToString(16),
					Conversions.ToString(50),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"date_granted",
					"DATE GRANTED",
					Conversions.ToString(32),
					Conversions.ToString(80),
					Conversions.ToString(Value: true),
					"MM/dd/yyyy",
					Conversions.ToString(Value: true)
				},
				{
					"type",
					"TYPE",
					Conversions.ToString(16),
					Conversions.ToString(130),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"reference_no",
					"REFERENCE NO.",
					Conversions.ToString(16),
					Conversions.ToString(120),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"start_deduction",
					"START DATE",
					Conversions.ToString(32),
					Conversions.ToString(80),
					Conversions.ToString(Value: true),
					"MM/dd/yyyy",
					Conversions.ToString(Value: true)
				},
				{
					"amount_loan",
					"AMT LOAN",
					Conversions.ToString(64),
					Conversions.ToString(90),
					Conversions.ToString(Value: false),
					"#,##0.00",
					Conversions.ToString(Value: true)
				},
				{
					"prior_deduction",
					"PRIOR DEDUCTION",
					Conversions.ToString(64),
					Conversions.ToString(120),
					Conversions.ToString(Value: false),
					"#,##0.00",
					Conversions.ToString(Value: true)
				},
				{
					"interest",
					"INTEREST",
					Conversions.ToString(64),
					Conversions.ToString(80),
					Conversions.ToString(Value: false),
					"#,##0.00",
					Conversions.ToString(Value: true)
				},
				{
					"amortization",
					"AMORTIZATION",
					Conversions.ToString(64),
					Conversions.ToString(100),
					Conversions.ToString(Value: false),
					"#,##0.00",
					Conversions.ToString(Value: true)
				},
				{
					"status",
					"STATUS",
					Conversions.ToString(32),
					Conversions.ToString(80),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"approved_by",
					"APPROVED BY",
					Conversions.ToString(16),
					Conversions.ToString(130),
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
				}
			},
			{
				{
					"form_no",
					"FORM NO.",
					Conversions.ToString(32),
					Conversions.ToString(90),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"entry_date",
					"ENTRY DATE",
					Conversions.ToString(32),
					Conversions.ToString(80),
					Conversions.ToString(Value: true),
					"MM/dd/yyyy",
					Conversions.ToString(Value: true)
				},
				{
					"last_name",
					"LAST NAME",
					Conversions.ToString(16),
					Conversions.ToString(120),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"first_name",
					"FIRST NAME",
					Conversions.ToString(16),
					Conversions.ToString(120),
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
					"SFX",
					Conversions.ToString(16),
					Conversions.ToString(50),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"date_granted",
					"DATE GRANTED",
					Conversions.ToString(32),
					Conversions.ToString(80),
					Conversions.ToString(Value: true),
					"MM/dd/yyyy",
					Conversions.ToString(Value: true)
				},
				{
					"type",
					"TYPE",
					Conversions.ToString(16),
					Conversions.ToString(130),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"reference_no",
					"REFERENCE NO.",
					Conversions.ToString(16),
					Conversions.ToString(120),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"start_deduction",
					"START DATE",
					Conversions.ToString(32),
					Conversions.ToString(80),
					Conversions.ToString(Value: true),
					"MM/dd/yyyy",
					Conversions.ToString(Value: true)
				},
				{
					"amount_loan",
					"AMT LOAN",
					Conversions.ToString(64),
					Conversions.ToString(90),
					Conversions.ToString(Value: false),
					"#,##0.00",
					Conversions.ToString(Value: true)
				},
				{
					"prior_deduction",
					"PRIOR DEDUCTION",
					Conversions.ToString(64),
					Conversions.ToString(120),
					Conversions.ToString(Value: false),
					"#,##0.00",
					Conversions.ToString(Value: true)
				},
				{
					"interest",
					"INTEREST",
					Conversions.ToString(64),
					Conversions.ToString(80),
					Conversions.ToString(Value: false),
					"#,##0.00",
					Conversions.ToString(Value: true)
				},
				{
					"amortization",
					"AMORTIZATION",
					Conversions.ToString(64),
					Conversions.ToString(100),
					Conversions.ToString(Value: false),
					"#,##0.00",
					Conversions.ToString(Value: true)
				},
				{
					"status",
					"STATUS",
					Conversions.ToString(32),
					Conversions.ToString(80),
					Conversions.ToString(Value: false),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"approved_by",
					"APPROVED BY",
					Conversions.ToString(16),
					Conversions.ToString(130),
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
				}
			},
			{
				{
					"ref_code",
					"REF. CODE",
					Conversions.ToString(32),
					Conversions.ToString(100),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"from_date",
					"DATE",
					Conversions.ToString(32),
					Conversions.ToString(100),
					Conversions.ToString(Value: true),
					"MM/dd/yyyy",
					Conversions.ToString(Value: true)
				},
				{
					"last_name",
					"LAST NAME",
					Conversions.ToString(16),
					Conversions.ToString(120),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"first_name",
					"FIRST NAME",
					Conversions.ToString(16),
					Conversions.ToString(120),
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
					"SFX",
					Conversions.ToString(16),
					Conversions.ToString(50),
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
				}
			},
			{
				{
					"payslip_no",
					"PAYSLIP NO.",
					Conversions.ToString(32),
					Conversions.ToString(100),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"claim_date",
					"CLAIM DATE",
					Conversions.ToString(32),
					Conversions.ToString(100),
					Conversions.ToString(Value: true),
					"MM/dd/yyyy",
					Conversions.ToString(Value: true)
				},
				{
					"from_date",
					"FROM",
					Conversions.ToString(32),
					Conversions.ToString(120),
					Conversions.ToString(Value: true),
					"MM/dd/yyyy",
					Conversions.ToString(Value: true)
				},
				{
					"to_date",
					"TO",
					Conversions.ToString(32),
					Conversions.ToString(120),
					Conversions.ToString(Value: true),
					"MM/dd/yyyy",
					Conversions.ToString(Value: true)
				},
				{
					"salary_type",
					"RATE TYPE",
					Conversions.ToString(32),
					Conversions.ToString(100),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"range_type",
					"RANGE",
					Conversions.ToString(16),
					Conversions.ToString(120),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"upper_remark",
					"UPPER REMARK",
					Conversions.ToString(16),
					Conversions.ToString(120),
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
					"entry_date",
					"ENTRY DATE",
					Conversions.ToString(32),
					Conversions.ToString(120),
					Conversions.ToString(Value: true),
					"MM/dd/yyyy",
					Conversions.ToString(Value: true)
				},
				{
					"employee_name",
					"EMPLOYEE",
					Conversions.ToString(16),
					Conversions.ToString(250),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"period_year",
					"PERIOD YEAR",
					Conversions.ToString(32),
					Conversions.ToString(140),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"period_month",
					"PERIOD MONTH",
					Conversions.ToString(32),
					Conversions.ToString(140),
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
				}
			},
			{
				{
					"form_no",
					"FORM NO.",
					Conversions.ToString(32),
					Conversions.ToString(90),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"entry_date",
					"ENTRY DATE",
					Conversions.ToString(32),
					Conversions.ToString(120),
					Conversions.ToString(Value: true),
					"MM/dd/yyyy",
					Conversions.ToString(Value: true)
				},
				{
					"type",
					"TYPE",
					Conversions.ToString(32),
					Conversions.ToString(70),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"sbr_no",
					"REFERENCE NO.",
					Conversions.ToString(16),
					Conversions.ToString(120),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"pagibig_period",
					"PAGIBIG PERIOD",
					Conversions.ToString(32),
					Conversions.ToString(120),
					Conversions.ToString(Value: true),
					"MMMM, yyyy",
					Conversions.ToString(Value: true)
				},
				{
					"agency",
					"AGENCY",
					Conversions.ToString(16),
					Conversions.ToString(120),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"date_paid",
					"DATE PAID",
					Conversions.ToString(32),
					Conversions.ToString(120),
					Conversions.ToString(Value: true),
					"MM/dd/yyyy",
					Conversions.ToString(Value: true)
				},
				{
					"amount",
					"AMOUNT",
					Conversions.ToString(64),
					Conversions.ToString(90),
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
				}
			},
			{
				{
					"form_no",
					"FORM NO.",
					Conversions.ToString(32),
					Conversions.ToString(90),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"entry_date",
					"ENTRY DATE",
					Conversions.ToString(32),
					Conversions.ToString(120),
					Conversions.ToString(Value: true),
					"MM/dd/yyyy",
					Conversions.ToString(Value: true)
				},
				{
					"acknowledgement_no",
					"ACKNOWLEDGEMENT NO.",
					Conversions.ToString(16),
					Conversions.ToString(120),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"philhealth_period",
					"PHILHEALTH PERIOD",
					Conversions.ToString(32),
					Conversions.ToString(120),
					Conversions.ToString(Value: true),
					"MMMM, yyyy",
					Conversions.ToString(Value: true)
				},
				{
					"date_paid",
					"DATE PAID",
					Conversions.ToString(32),
					Conversions.ToString(120),
					Conversions.ToString(Value: true),
					"MM/dd/yyyy",
					Conversions.ToString(Value: true)
				},
				{
					"amount",
					"AMOUNT",
					Conversions.ToString(64),
					Conversions.ToString(90),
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
				}
			},
			{
				{
					"form_no",
					"FORM NO.",
					Conversions.ToString(32),
					Conversions.ToString(90),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"entry_date",
					"ENTRY DATE",
					Conversions.ToString(32),
					Conversions.ToString(120),
					Conversions.ToString(Value: true),
					"MM/dd/yyyy",
					Conversions.ToString(Value: true)
				},
				{
					"type",
					"TYPE",
					Conversions.ToString(32),
					Conversions.ToString(70),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"sbr_no",
					"SBR NO.",
					Conversions.ToString(16),
					Conversions.ToString(120),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"sss_period",
					"SSS PERIOD",
					Conversions.ToString(32),
					Conversions.ToString(120),
					Conversions.ToString(Value: true),
					"MMMM, yyyy",
					Conversions.ToString(Value: true)
				},
				{
					"agency",
					"AGENCY",
					Conversions.ToString(16),
					Conversions.ToString(120),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"date_paid",
					"DATE PAID",
					Conversions.ToString(32),
					Conversions.ToString(120),
					Conversions.ToString(Value: true),
					"MM/dd/yyyy",
					Conversions.ToString(Value: true)
				},
				{
					"amount",
					"AMOUNT",
					Conversions.ToString(64),
					Conversions.ToString(90),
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
				}
			},
			{
				{
					"form_no",
					"FORM NO.",
					Conversions.ToString(32),
					Conversions.ToString(90),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"entry_date",
					"ENTRY DATE",
					Conversions.ToString(32),
					Conversions.ToString(120),
					Conversions.ToString(Value: true),
					"MM/dd/yyyy",
					Conversions.ToString(Value: true)
				},
				{
					"sbr_no",
					"REFERENCE NO.",
					Conversions.ToString(16),
					Conversions.ToString(120),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"withholding_tax_period",
					"WITHHOLDING TAX PERIOD",
					Conversions.ToString(32),
					Conversions.ToString(120),
					Conversions.ToString(Value: true),
					"MMMM, yyyy",
					Conversions.ToString(Value: true)
				},
				{
					"agency",
					"AGENCY",
					Conversions.ToString(16),
					Conversions.ToString(120),
					Conversions.ToString(Value: true),
					"",
					Conversions.ToString(Value: true)
				},
				{
					"date_paid",
					"DATE PAID",
					Conversions.ToString(32),
					Conversions.ToString(120),
					Conversions.ToString(Value: true),
					"MM/dd/yyyy",
					Conversions.ToString(Value: true)
				},
				{
					"amount",
					"AMOUNT",
					Conversions.ToString(64),
					Conversions.ToString(90),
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
				}
			}
		};
		DataGridViewTextBoxColumn[] array2 = new DataGridViewTextBoxColumn[1];
		int num = default;
		switch (strCurrentForm)
		{
		case "ISSUE ITEM":
			array2 = new DataGridViewTextBoxColumn[6];
			num = 0;
			break;
		case "COMPANY LOAN":
			array2 = new DataGridViewTextBoxColumn[13];
			num = 1;
			break;
		case "PAGIBIG LOAN":
			array2 = new DataGridViewTextBoxColumn[16];
			num = 2;
			break;
		case "SSS LOAN":
			array2 = new DataGridViewTextBoxColumn[16];
			num = 3;
			break;
		case "OFF PAYROLL":
		case "PAYROLL":
			array2 = new DataGridViewTextBoxColumn[6];
			num = 4;
			break;
		case "OFF PAYSLIP":
		case "OFF PAYSLIP 13TH":
		case "OFF PAYSLIP SIL":
		case "PAYSLIP":
		case "PAYSLIP 13TH":
		case "PAYSLIP SIL":
			array2 = new DataGridViewTextBoxColumn[7];
			num = 5;
			break;
		case "CURRENT EMPLOYMENT":
		case "PREVIOUS EMPLOYMENT":
			array2 = new DataGridViewTextBoxColumn[5];
			num = 6;
			break;
		case "PAGIBIG PAYMENT":
			array2 = new DataGridViewTextBoxColumn[8];
			num = 7;
			break;
		case "PHILHEALTH PAYMENT":
			array2 = new DataGridViewTextBoxColumn[6];
			num = 8;
			break;
		case "SSS PAYMENT":
			array2 = new DataGridViewTextBoxColumn[8];
			num = 9;
			break;
		case "WITHHOLDING TAX PAYMENT":
			array2 = new DataGridViewTextBoxColumn[7];
			num = 10;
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
			string text = strCurrentForm;
			modVariable.strShareSearchCodeNumber = Strings.Trim(Conversions.ToString(grdView[0, e.RowIndex].Value));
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
			case null:
			case "":
				grdView.Width = 450;
				Width = 478;
				btnMinimize.Location = new Point(btnMinimize.Location.X - 276, btnMinimize.Location.Y);
				btnTitle.Width -= 276;
				break;
			case "PHILHEALTH PAYMENT":
				grdView.Width = 700;
				Width = 728;
				btnMinimize.Location = new Point(btnMinimize.Location.X - 16, btnMinimize.Location.Y);
				btnTitle.Width -= 16;
				break;
			case "CURRENT EMPLOYMENT":
			case "ISSUE ITEM":
			case "OFF PAYROLL":
			case "OFF PAYSLIP":
			case "OFF PAYSLIP 13TH":
			case "OFF PAYSLIP SIL":
			case "PAYROLL":
			case "PAYSLIP":
			case "PAYSLIP 13TH":
			case "PAYSLIP SIL":
			case "PHILHEALTH":
			case "PREVIOUS EMPLOYMENT":
				grdView.Width = 850;
				Width = 878;
				btnMinimize.Location = new Point(btnMinimize.Location.X + 132, btnMinimize.Location.Y);
				btnTitle.Width += 132;
				break;
			case "PAGIBIG PAYMENT":
			case "SSS PAYMENT":
			case "WITHHOLDING TAX PAYMENT":
				grdView.Width = 970;
				Width = 998;
				btnMinimize.Location = new Point(btnMinimize.Location.X + 255, btnMinimize.Location.Y);
				btnTitle.Width += 255;
				break;
			case "COMPANY LOAN":
			case "PAGIBIG LOAN":
			case "SSS LOAN":
				grdView.Width = 1330;
				Width = 1358;
				btnMinimize.Location = new Point(btnMinimize.Location.X + 614, btnMinimize.Location.Y);
				btnTitle.Width += 614;
				break;
			}
			btnNext.Left = grdView.Width - 68;
			Left = (int)Math.Round((double)(Screen.PrimaryScreen.WorkingArea.Width - Width) / 2.0);
			Top = (int)Math.Round((double)(Screen.PrimaryScreen.WorkingArea.Height - Height) / 2.0);
		}
	}

	public override void ProcessFind()
	{
		string text = "Convert(NVARCHAR, date_granted, 101)";
		string text2 = "Convert(NVARCHAR, claim_date, 101)";
		string text3 = "Convert(NVARCHAR, from_date, 101)";
		string text4 = "Convert(NVARCHAR, to_date, 101)";
		string text5 = "Convert(NVARCHAR, from_date, 101)";
		string text6 = "Convert(NVARCHAR, pagibig_period, 101)";
		string text7 = "Convert(NVARCHAR, philhealth_period, 101)";
		string text8 = "Convert(NVARCHAR, sss_period, 101)";
		string text9 = "Convert(NVARCHAR, withholding_tax_period, 101)";
		string text10 = "Convert(NVARCHAR, date_paid, 101)";
		string[] array = new string[9] { "form_no", "date", "RTRIM(Employee.last_name) + ', ' + RTRIM(Employee.first_name) + ' ' + RTRIM(Employee.middle_name) + ' ' + RTRIM(Employee.suffix)", "remark", "total_amount", text, "amount_loan", "amortization", "CASE state WHEN 0 THEN '' WHEN 1 THEN 'Void' END" };
		string[] array2 = new string[13]
		{
			"form_no", "entry_date", "Employee.last_name", "Employee.first_name", "Employee.middle_name", "Employee.suffix", text, "remark", text, "amount_loan",
			"amortization", "CASE status WHEN 0 THEN 'Pending' WHEN 1 THEN 'Approved' WHEN -1 THEN 'Rejected' END", "RTRIM([User].alias)"
		};
		string[] array3 = new string[16]
		{
			"form_no", "entry_date", "Employee.last_name", "Employee.first_name", "Employee.middle_name", "Employee.suffix", text, "CASE type WHEN 'C' THEN 'CALAMITY LOAN - CAL2' WHEN 'R' THEN 'REGULAR MPL - MP3' WHEN 'P' THEN 'SPECIAL LOAN - SPL' END", "reference_no", text,
			"amount_loan", "prior_deduction", "interest", "amortization", "CASE status WHEN 0 THEN 'Pending' WHEN 1 THEN 'Approved' WHEN -1 THEN 'Rejected' END", "RTRIM([User].alias)"
		};
		string[] array4 = new string[16]
		{
			"form_no", "entry_date", "Employee.last_name", "Employee.first_name", "Employee.middle_name", "Employee.suffix", text, "CASE type WHEN 'S' THEN 'SALARY LOAN' WHEN 'C' THEN 'CALAMITY LOAN' WHEN 'E' THEN 'EDUTATIONAL LOAN' WHEN 'M' THEN 'EMERGENCY LOAN' WHEN 'I' THEN 'STOCK INVESTMENT LOAN' END", "reference_no", text,
			"amount_loan", "prior_deduction", "interest", "amortization", "CASE status WHEN 0 THEN 'Pending' WHEN 1 THEN 'Approved' WHEN -1 THEN 'Rejected' END", "RTRIM([User].alias)"
		};
		string[] array5 = new string[6] { "ref_code", text5, "last_name", "first_name", "middle_name", "suffix" };
		string[] array6 = new string[6] { "payslip_no", text2, text3, text4, "CASE salary_type WHEN 'M' THEN 'Monthly' WHEN 'D' THEN 'Per Day' END", "CASE range_type WHEN 'N' THEN '' WHEN '1' THEN '1st Half Month' WHEN '2' THEN '2nd Half Month' WHEN 'W' THEN 'Whole Month' END" };
		string[] array7 = new string[5] { "form_no", "entry_date", "RTRIM(RTRIM(Employee.last_name) + ', ' + RTRIM(Employee.first_name) + ' ' + RTRIM(Employee.middle_name) + ' ' + RTRIM(Employee.suffix))", "period_year", "period_month" };
		string[] array8 = new string[5] { "form_no", "entry_date", "RTRIM(RTRIM(Employee.last_name) + ', ' + RTRIM(Employee.first_name) + ' ' + RTRIM(Employee.middle_name) + ' ' + RTRIM(Employee.suffix))", "period_year", "period_month" };
		string[] array9 = new string[8] { "form_no", "entry_date", "CASE [type] WHEN 'R' THEN 'Regular' WHEN 'L' THEN 'Loan' END", "sbr_no", text6, "agency", text10, "amount" };
		string[] array10 = new string[6] { "form_no", "entry_date", "acknowledgement_no", text7, text10, "amount" };
		string[] array11 = new string[8] { "form_no", "entry_date", "CASE [type] WHEN 'R' THEN 'Regular' WHEN 'L' THEN 'Loan' END", "sbr_no", text8, "agency", text10, "amount" };
		string[] array12 = new string[7] { "form_no", "entry_date", "sbr_no", text9, "agency", text10, "amount" };
		string text11 = "";
		string text12 = "";
		Enabled = false;
		string text13 = Strings.Replace(txtSearch.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		text11 = Strings.Replace(txtSearch2.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		if (Operators.CompareString(text13, "", TextCompare: false) == 0)
		{
			text13 = "%";
		}
		if (Operators.CompareString(text11, "", TextCompare: false) == 0)
		{
			text11 = "%";
		}
		switch (strCurrentForm)
		{
		case "CURRENT EMPLOYMENT":
			strSearchSQL = "SELECT form_no, entry_date, RTRIM(RTRIM(Employee.last_name) + ', ' + RTRIM(Employee.first_name) + ' ' + RTRIM(Employee.middle_name) + ' ' + RTRIM(Employee.suffix)) AS employee_name,  period_year, period_month FROM Current_Employment INNER JOIN Employee ON Current_Employment.employee_code = Employee.code WHERE " + array7[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array7[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ORDER BY  form_no DESC";
			strSearchSQLCount = "SELECT COUNT(*) FROM Current_Employment INNER JOIN Employee ON Current_Employment.employee_code = Employee.code WHERE " + array7[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array7[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ";
			break;
		case "ISSUE ITEM":
			strSearchSQL = "SELECT form_no, date, RTRIM(last_name) + ', ' + RTRIM(first_name) + ' ' + RTRIM(middle_name) + ' ' + RTRIM(suffix) AS employee_name, RTRIM(remark) AS remark, total_amount, CASE state WHEN 0 THEN '' WHEN 1 THEN '' END AS state FROM Issue_Item INNER JOIN Employee ON Issue_Item.employee_code = Employee.code WHERE " + array[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ORDER BY  form_no DESC";
			strSearchSQLCount = "SELECT COUNT(*) FROM Issue_Item INNER JOIN Employee ON Issue_Item.employee_code = Employee.code WHERE " + array[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ";
			break;
		case "COMPANY LOAN":
			if (Operators.CompareString(modVariable.strShareUserAccessAllDepartment, "Y", TextCompare: false) == 0)
			{
				strSearchSQL = "SELECT form_no, entry_date, RTRIM(Employee.last_name) AS last_name, RTRIM(Employee.first_name) AS first_name, RTRIM(Employee.middle_name) AS middle_name, RTRIM(Employee.suffix) AS suffix, date_granted, RTRIM(remark) AS remark, start_deduction, amount_loan, amortization, CASE status WHEN 0 THEN 'Pending' WHEN 1 THEN 'Approved' WHEN -1 THEN 'Rejected' WHEN 3 THEN 'Cleared ' + CONVERT(varchar(25), updated_date, 101)  END AS status, RTRIM([User].alias) AS approved_by FROM Company_Loan INNER JOIN Employee ON Company_Loan.employee_code = Employee.code LEFT JOIN [User] ON Company_Loan.approved_by = [User].code WHERE " + array2[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array2[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ORDER BY last_name, first_name, middle_name, suffix";
				strSearchSQLCount = "SELECT COUNT(*) FROM Company_Loan INNER JOIN Employee ON Company_Loan.employee_code = Employee.code LEFT JOIN [User] ON Company_Loan.approved_by = [User].code WHERE " + array2[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array2[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ";
			}
			else
			{
				strSearchSQL = "SELECT form_no, entry_date, RTRIM(last_name) AS last_name, RTRIM(first_name) AS first_name, RTRIM(middle_name) AS middle_name, RTRIM(suffix) AS suffix, date_granted, RTRIM(remark) AS remark, start_deduction, amount_loan, amortization, RTRIM(status) AS status, RTRIM(approved_by) AS approved_by FROM ( SELECT form_no, entry_date, Employee.last_name, Employee.first_name, Employee.middle_name, Employee.suffix, date_granted, remark, start_deduction, amount_loan, amortization,  (SELECT TOP 1 department_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND Employee_Salary_Rate.[date] <= Company_Loan.date_granted ORDER BY [date] DESC) AS department_code , CASE status WHEN 0 THEN 'Pending' WHEN 1 THEN 'Approved' WHEN -1 THEN 'Rejected' END AS status, RTRIM([User].alias) AS approved_by FROM Company_Loan INNER JOIN Employee ON Company_Loan.employee_code = Employee.code LEFT JOIN [User] ON Company_Loan.approved_by = [User].code WHERE " + array2[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array2[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ) AS Company_Loan WHERE department_code IN " + modVariable.strShareUserAccessDepartmentCode + " ORDER BY last_name, first_name, middle_name, suffix";
				strSearchSQLCount = "SELECT COUNT(*) FROM ( SELECT form_no,  (SELECT TOP 1 department_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND Employee_Salary_Rate.[date] <= Company_Loan.date_granted ORDER BY [date] DESC) AS department_code  FROM Company_Loan INNER JOIN Employee ON Company_Loan.employee_code = Employee.code LEFT JOIN [User] ON Company_Loan.approved_by = [User].code WHERE " + array2[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array2[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%'  ) AS Company_Loan WHERE department_code IN " + modVariable.strShareUserAccessDepartmentCode;
			}
			break;
		case "PAGIBIG LOAN":
			if (Operators.CompareString(modVariable.strShareUserAccessAllDepartment, "Y", TextCompare: false) == 0)
			{
				strSearchSQL = "SELECT form_no, entry_date, RTRIM(Employee.last_name) AS last_name, RTRIM(Employee.first_name) AS first_name, RTRIM(Employee.middle_name) AS middle_name, RTRIM(Employee.suffix) AS suffix, date_granted, CASE type WHEN 'C' THEN 'CALAMITY LOAN - CAL2' WHEN 'R' THEN 'REGULAR MPL - MP3' WHEN 'P' THEN 'SPECIAL LOAN - SPL' END AS type, RTRIM(reference_no) AS reference_no, start_deduction, amount_loan, prior_deduction, interest, amortization, CASE status WHEN 0 THEN 'Pending' WHEN 1 THEN 'Approved' WHEN -1 THEN 'Rejected' WHEN 3 THEN 'Cleared' + CONVERT(varchar(25), updated_date, 101)  END AS status, RTRIM([User].alias) AS approved_by FROM Pagibig_Loan INNER JOIN Employee ON Pagibig_Loan.employee_code = Employee.code LEFT JOIN [User] ON Pagibig_Loan.approved_by = [User].code WHERE " + array3[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array3[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ORDER BY last_name, first_name, middle_name, suffix";
				strSearchSQLCount = "SELECT COUNT(*) FROM Pagibig_Loan INNER JOIN Employee ON Pagibig_Loan.employee_code = Employee.code LEFT JOIN [User] ON Pagibig_Loan.approved_by = [User].code WHERE " + array3[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array3[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ";
			}
			else
			{
				strSearchSQL = "SELECT form_no, entry_date, RTRIM(last_name) AS last_name, RTRIM(first_name) AS first_name, RTRIM(middle_name) AS middle_name, RTRIM(suffix) AS suffix, date_granted, RTRIM(type) AS type, RTRIM(reference_no) AS reference_no, start_deduction, amount_loan, prior_deduction, interest, amortization, RTRIM(status) AS status, RTRIM(approved_by) AS approved_by FROM ( SELECT form_no, entry_date, Employee.last_name, Employee.first_name, Employee.middle_name, Employee.suffix, date_granted, CASE type WHEN 'C' THEN 'CALAMITY LOAN - CAL2' WHEN 'R' THEN 'REGULAR MPL - MP3' WHEN 'P' THEN 'SPECIAL LOAN - SPL' END AS type, reference_no, start_deduction, amount_loan, prior_deduction, interest, amortization,  (SELECT TOP 1 department_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND Employee_Salary_Rate.[date] <= Pagibig_Loan.date_granted ORDER BY [date] DESC) AS department_code , CASE status WHEN 0 THEN 'Pending' WHEN 1 THEN 'Approved' WHEN -1 THEN 'Rejected' END AS status, RTRIM([User].alias) AS approved_by  FROM Pagibig_Loan INNER JOIN Employee ON Pagibig_Loan.employee_code = Employee.code LEFT JOIN [User] ON Pagibig_Loan.approved_by = [User].code WHERE " + array3[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array3[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ) AS Pagibig_Loan WHERE department_code IN " + modVariable.strShareUserAccessDepartmentCode + " ORDER BY last_name, first_name, middle_name, suffix";
				strSearchSQLCount = "SELECT COUNT(*) FROM ( SELECT form_no,  (SELECT TOP 1 department_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND Employee_Salary_Rate.[date] <= Pagibig_Loan.date_granted ORDER BY [date] DESC) AS department_code  FROM Pagibig_Loan INNER JOIN Employee ON Pagibig_Loan.employee_code = Employee.code LEFT JOIN [User] ON Pagibig_Loan.approved_by = [User].code WHERE " + array3[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array3[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%'  ) AS Pagibig_Loan WHERE department_code IN " + modVariable.strShareUserAccessDepartmentCode;
			}
			break;
		case "SSS LOAN":
			if (Operators.CompareString(modVariable.strShareUserAccessAllDepartment, "Y", TextCompare: false) == 0)
			{
				strSearchSQL = "SELECT form_no, entry_date, RTRIM(Employee.last_name) AS last_name, RTRIM(Employee.first_name) AS first_name, RTRIM(Employee.middle_name) AS middle_name, RTRIM(Employee.suffix) AS suffix, date_granted, Case Type When 'S' THEN 'SALARY LOAN' WHEN 'C' THEN 'CALAMITY LOAN' WHEN 'E' THEN 'EDUTATIONAL LOAN' WHEN 'M' THEN 'EMERGENCY LOAN' WHEN 'I' THEN 'STOCK INVESTMENT LOAN' END AS type, RTRIM(reference_no) AS reference_no, start_deduction, amount_loan, prior_deduction, interest, amortization, CASE status WHEN 0 THEN 'Pending' WHEN 1 THEN 'Approved' WHEN -1 THEN 'Rejected' WHEN 3 THEN 'Cleared ' + CONVERT(varchar(25), updated_date, 101)  END AS status, RTRIM([User].alias) AS approved_by FROM SSS_Loan INNER JOIN Employee ON SSS_Loan.employee_code = Employee.code LEFT JOIN [User] ON SSS_Loan.approved_by = [User].code WHERE " + array3[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array3[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ORDER BY last_name, first_name, middle_name, suffix";
				strSearchSQLCount = "SELECT COUNT(*) FROM SSS_Loan INNER JOIN Employee ON SSS_Loan.employee_code = Employee.code LEFT JOIN [User] ON SSS_Loan.approved_by = [User].code WHERE " + array3[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array3[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ";
			}
			else
			{
				strSearchSQL = "SELECT form_no, entry_date, RTRIM(last_name) AS last_name, RTRIM(first_name) AS first_name, RTRIM(middle_name) AS middle_name, RTRIM(suffix) AS suffix, date_granted, RTRIM(type) AS type, RTRIM(reference_no) AS reference_no, start_deduction, amount_loan, prior_deduction, interest, amortization, RTRIM(status) AS status, RTRIM(approved_by) AS approved_by FROM ( SELECT form_no, entry_date, Employee.last_name, Employee.first_name, Employee.middle_name, Employee.suffix, date_granted, CASE type WHEN 'C' THEN 'CALAMITY LOAN - CAL2' WHEN 'R' THEN 'REGULAR MPL - MP3' WHEN 'P' THEN 'SPECIAL LOAN - SPL' END AS type, reference_no, start_deduction, amount_loan, prior_deduction, interest, amortization,  (SELECT TOP 1 department_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND Employee_Salary_Rate.[date] <= SSS_Loan.date_granted ORDER BY [date] DESC) AS department_code , CASE status WHEN 0 THEN 'Pending' WHEN 1 THEN 'Approved' WHEN -1 THEN 'Rejected' END AS status, RTRIM([User].alias) AS approved_by  FROM SSS_Loan INNER JOIN Employee ON SSS_Loan.employee_code = Employee.code LEFT JOIN [User] ON SSS_Loan.approved_by = [User].code WHERE " + array4[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array4[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ) AS SSS_Loan WHERE department_code IN " + modVariable.strShareUserAccessDepartmentCode + " ORDER BY last_name, first_name, middle_name, suffix";
				strSearchSQLCount = "SELECT COUNT(*) FROM ( SELECT form_no,  (SELECT TOP 1 department_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND Employee_Salary_Rate.[date] <= SSS_Loan.date_granted ORDER BY [date] DESC) AS department_code  FROM SSS_Loan INNER JOIN Employee ON SSS_Loan.employee_code = Employee.code LEFT JOIN [User] ON SSS_Loan.approved_by = [User].code WHERE " + array4[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array4[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%'  ) AS SSS_Loan WHERE department_code IN " + modVariable.strShareUserAccessDepartmentCode;
			}
			break;
		case "OFF PAYROLL":
			if (Operators.CompareString(modVariable.strShareUserAccessAllDepartment, "Y", TextCompare: false) == 0)
			{
				strSearchSQL = "SELECT ref_code, from_date, RTRIM(last_name) AS last_name, RTRIM(first_name) AS first_name, RTRIM(middle_name) AS middle_name, RTRIM(suffix) AS suffix FROM Off_Payroll INNER JOIN Employee ON Off_Payroll.employee_code = Employee.code WHERE " + array5[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array5[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ORDER BY from_date DESC, last_name, first_name, middle_name, suffix";
				strSearchSQLCount = "SELECT COUNT(*) FROM Off_Payroll INNER JOIN Employee ON Off_Payroll.employee_code = Employee.code  WHERE " + array5[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array5[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ";
			}
			else
			{
				strSearchSQL = "SELECT ref_code, from_date, RTRIM(last_name) AS last_name, RTRIM(first_name) AS first_name, RTRIM(middle_name) AS middle_name, RTRIM(suffix) AS suffix FROM (SELECT ref_code, from_date, RTRIM(last_name) AS last_name, RTRIM(first_name) AS first_name, RTRIM(middle_name) AS middle_name, RTRIM(suffix) AS suffix,  (SELECT TOP 1 department_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND Employee_Salary_Rate.[date] <= Off_Payroll.end_date ORDER BY [date] DESC) AS department_code  FROM Off_Payroll INNER JOIN Employee ON Off_Payroll.employee_code = Employee.code WHERE " + array5[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array5[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ) AS Employee WHERE department_code IN " + modVariable.strShareUserAccessDepartmentCode + " ORDER BY from_date DESC, last_name, first_name, middle_name, suffix";
				strSearchSQLCount = "SELECT COUNT(*) FROM ( SELECT ref_code,  (SELECT TOP 1 department_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND Employee_Salary_Rate.[date] <= Off_Payroll.end_date ORDER BY [date] DESC) AS department_code  FROM Off_Payroll INNER JOIN Employee ON Off_Payroll.employee_code = Employee.code  WHERE " + array5[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array5[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%'  ) AS Employee WHERE department_code IN " + modVariable.strShareUserAccessDepartmentCode;
			}
			break;
		case "OFF PAYSLIP":
			if (Operators.CompareString(modVariable.strShareUserAccessAllDepartment, "Y", TextCompare: false) == 0)
			{
				strSearchSQL = "SELECT payslip_no, claim_date, from_date, to_date, CASE salary_type WHEN 'M' THEN 'Monthly' WHEN 'D' THEN 'Per Day' WHEN 'B' THEN 'Both' END AS salary_type, CASE range_type WHEN 'N' THEN '' WHEN '1' THEN '1st Half Month' WHEN '2' THEN '2nd Half Month' WHEN 'W' THEN 'Whole Month' END AS range_type, RTRIM(upper_remark) AS upper_remark FROM Off_PaySlip WHERE " + array6[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array6[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ORDER BY payslip_no DESC, claim_date DESC";
				strSearchSQLCount = "SELECT COUNT(*) FROM Off_PaySlip WHERE " + array6[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array6[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%'";
			}
			else
			{
				text12 = " SELECT payslip_no FROM (SELECT Off_Payslip.payslip_no, (SELECT TOP 1 department_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Off_Payslip_Detail.employee_code AND Employee_Salary_Rate.[date] <= Off_Payslip.to_date ORDER BY [date] DESC) AS department_code FROM Off_PaySlip INNER JOIN Off_Payslip_Detail ON Off_PaySlip.payslip_no = Off_Payslip_Detail.payslip_no) AS PayslipDepartment WHERE department_code NOT IN " + modVariable.strShareUserAccessDepartmentCode;
				strSearchSQL = "SELECT payslip_no, claim_date, from_date, to_date, CASE salary_type WHEN 'M' THEN 'Monthly' WHEN 'D' THEN 'Per Day' WHEN 'B' THEN 'Both' END AS salary_type, CASE range_type WHEN 'N' THEN '' WHEN '1' THEN '1st Half Month' WHEN '2' THEN '2nd Half Month' WHEN 'W' THEN 'Whole Month' END AS range_type, RTRIM(upper_remark) AS upper_remark FROM Off_PaySlip WHERE " + array6[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array6[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' AND payslip_no NOT IN (" + text12 + ") ORDER BY payslip_no DESC, claim_date DESC";
				strSearchSQLCount = "SELECT COUNT(*) FROM Off_PaySlip WHERE " + array6[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array6[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' AND payslip_no NOT IN (" + text12 + ")";
			}
			break;
		case "OFF PAYSLIP 13TH":
			if (Operators.CompareString(modVariable.strShareUserAccessAllDepartment, "Y", TextCompare: false) == 0)
			{
				strSearchSQL = "SELECT payslip_no, claim_date, from_date, to_date, CASE salary_type WHEN 'M' THEN 'Monthly' WHEN 'D' THEN 'Per Day' WHEN 'B' THEN 'Both' END AS salary_type, CASE range_type WHEN 'N' THEN '' WHEN '1' THEN '1st Half Month' WHEN '2' THEN '2nd Half Month' WHEN 'W' THEN 'Whole Month' END AS range_type, RTRIM(upper_remark) AS upper_remark FROM Off_PaySlip_13th WHERE " + array6[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array6[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ORDER BY payslip_no DESC, claim_date DESC";
				strSearchSQLCount = "SELECT COUNT(*) FROM Off_PaySlip_13th WHERE " + array6[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array6[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ";
			}
			else
			{
				text12 = " SELECT payslip_no FROM (SELECT Off_Payslip.payslip_no, (SELECT TOP 1 department_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Off_PaySlip_13th_Detail.employee_code AND Employee_Salary_Rate.[date] <= Off_Payslip.to_date ORDER BY [date] DESC) AS department_code FROM Off_Payslip INNER JOIN Off_Payslip_Detail ON Payslip.payslip_no = Payslip_detail.payslip_no) AS PayslipDepartment WHERE department_code NOT IN " + modVariable.strShareUserAccessDepartmentCode;
				strSearchSQL = "SELECT payslip_no, claim_date, from_date, to_date, CASE salary_type WHEN 'M' THEN 'Monthly' WHEN 'D' THEN 'Per Day' WHEN 'B' THEN 'Both' END AS salary_type, CASE range_type WHEN 'N' THEN '' WHEN '1' THEN '1st Half Month' WHEN '2' THEN '2nd Half Month' WHEN 'W' THEN 'Whole Month' END AS range_type, RTRIM(upper_remark) AS upper_remark FROM Off_PaySlip_13th WHERE " + array6[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array6[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' AND payslip_no NOT IN (" + text12 + ") ORDER BY payslip_no DESC, claim_date DESC";
				strSearchSQLCount = "SELECT COUNT(*) FROM Off_PaySlip_13th WHERE " + array6[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array6[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' AND payslip_no NOT IN (" + text12 + ")";
			}
			break;
		case "OFF PAYSLIP SIL":
			if (Operators.CompareString(modVariable.strShareUserAccessAllDepartment, "Y", TextCompare: false) == 0)
			{
				strSearchSQL = "SELECT payslip_no, claim_date, from_date, to_date, CASE salary_type WHEN 'M' THEN 'Monthly' WHEN 'D' THEN 'Per Day' WHEN 'B' THEN 'Both' END AS salary_type, CASE range_type WHEN 'N' THEN '' WHEN '1' THEN '1st Half Month' WHEN '2' THEN '2nd Half Month' WHEN 'W' THEN 'Whole Month' END AS range_type, RTRIM(upper_remark) AS upper_remark FROM Off_PaySlip_SIL WHERE " + array6[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array6[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ORDER BY payslip_no DESC, claim_date DESC";
				strSearchSQLCount = "SELECT COUNT(*) FROM Off_PaySlip_SIL WHERE " + array6[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array6[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ";
			}
			else
			{
				text12 = " SELECT payslip_no FROM (SELECT Off_Payslip.payslip_no, (SELECT TOP 1 department_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Off_PaySlip_SIL_Detail.employee_code AND Employee_Salary_Rate.[date] <= Off_Payslip.to_date ORDER BY [date] DESC) AS department_code FROM Off_Payslip INNER JOIN Off_Payslip_Detail ON Off_Payslip.payslip_no = Off_Payslip_Detail.payslip_no) AS PayslipDepartment WHERE department_code NOT IN " + modVariable.strShareUserAccessDepartmentCode;
				strSearchSQL = "SELECT payslip_no, claim_date, from_date, to_date, CASE salary_type WHEN 'M' THEN 'Monthly' WHEN 'D' THEN 'Per Day' WHEN 'B' THEN 'Both' END AS salary_type, CASE range_type WHEN 'N' THEN '' WHEN '1' THEN '1st Half Month' WHEN '2' THEN '2nd Half Month' WHEN 'W' THEN 'Whole Month' END AS range_type, RTRIM(upper_remark) AS upper_remark FROM Off_PaySlip_SIL WHERE " + array6[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array6[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' AND payslip_no NOT IN (" + text12 + ") ORDER BY payslip_no DESC, claim_date DESC";
				strSearchSQLCount = "SELECT COUNT(*) FROM Off_PaySlip_SIL WHERE " + array6[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array6[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' AND payslip_no NOT IN (" + text12 + ")";
			}
			break;
		case "PAYROLL":
			if (Operators.CompareString(modVariable.strShareUserAccessAllDepartment, "Y", TextCompare: false) == 0)
			{
				strSearchSQL = "SELECT ref_code, from_date, RTRIM(last_name) AS last_name, RTRIM(first_name) AS first_name, RTRIM(middle_name) AS middle_name, RTRIM(suffix) AS suffix FROM Payroll INNER JOIN Employee ON Payroll.employee_code = Employee.code WHERE " + array5[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array5[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ORDER BY from_date DESC, last_name, first_name, middle_name, suffix";
				strSearchSQLCount = "SELECT COUNT(*) FROM Payroll INNER JOIN Employee ON Payroll.employee_code = Employee.code  WHERE " + array5[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array5[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ";
			}
			else
			{
				strSearchSQL = "SELECT ref_code, from_date, RTRIM(last_name) AS last_name, RTRIM(first_name) AS first_name, RTRIM(middle_name) AS middle_name, RTRIM(suffix) AS suffix FROM (SELECT ref_code, from_date, RTRIM(last_name) AS last_name, RTRIM(first_name) AS first_name, RTRIM(middle_name) AS middle_name, RTRIM(suffix) AS suffix,  (SELECT TOP 1 department_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND Employee_Salary_Rate.[date] <= Payroll.end_date ORDER BY [date] DESC) AS department_code  FROM Payroll INNER JOIN Employee ON Payroll.employee_code = Employee.code WHERE " + array5[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array5[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ) AS Employee WHERE department_code IN " + modVariable.strShareUserAccessDepartmentCode + " ORDER BY from_date DESC, last_name, first_name, middle_name, suffix";
				strSearchSQLCount = "SELECT COUNT(*) FROM ( SELECT ref_code,  (SELECT TOP 1 department_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND Employee_Salary_Rate.[date] <= Payroll.end_date ORDER BY [date] DESC) AS department_code  FROM Payroll INNER JOIN Employee ON Payroll.employee_code = Employee.code  WHERE " + array5[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array5[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%'  ) AS Employee WHERE department_code IN " + modVariable.strShareUserAccessDepartmentCode;
			}
			break;
		case "PAYSLIP":
			if (Operators.CompareString(modVariable.strShareUserAccessAllDepartment, "Y", TextCompare: false) == 0)
			{
				strSearchSQL = "SELECT payslip_no, claim_date, from_date, to_date, CASE salary_type WHEN 'M' THEN 'Monthly' WHEN 'D' THEN 'Per Day' WHEN 'B' THEN 'Both' END AS salary_type, CASE range_type WHEN 'N' THEN '' WHEN '1' THEN '1st Half Month' WHEN '2' THEN '2nd Half Month' WHEN 'W' THEN 'Whole Month' END AS range_type, RTRIM(upper_remark) AS upper_remark FROM PaySlip WHERE " + array6[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array6[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ORDER BY payslip_no DESC, claim_date DESC";
				strSearchSQLCount = "SELECT COUNT(*) FROM PaySlip WHERE " + array6[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array6[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ";
			}
			else
			{
				text12 = " SELECT payslip_no FROM (SELECT Payslip.payslip_no, (SELECT TOP 1 department_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = PaySlip_Detail.employee_code AND Employee_Salary_Rate.[date] <= Payslip.to_date ORDER BY [date] DESC) AS department_code FROM Payslip INNER JOIN Payslip_Detail ON Payslip.payslip_no = Payslip_detail.payslip_no) AS PayslipDepartment WHERE department_code NOT IN " + modVariable.strShareUserAccessDepartmentCode;
				strSearchSQL = "SELECT payslip_no, claim_date, from_date, to_date, CASE salary_type WHEN 'M' THEN 'Monthly' WHEN 'D' THEN 'Per Day' WHEN 'B' THEN 'Both' END AS salary_type, CASE range_type WHEN 'N' THEN '' WHEN '1' THEN '1st Half Month' WHEN '2' THEN '2nd Half Month' WHEN 'W' THEN 'Whole Month' END AS range_type, RTRIM(upper_remark) AS upper_remark FROM PaySlip WHERE " + array6[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array6[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' AND payslip_no NOT IN (" + text12 + ") ORDER BY payslip_no DESC, claim_date DESC";
				strSearchSQLCount = "SELECT COUNT(*) FROM PaySlip WHERE " + array6[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array6[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' AND payslip_no NOT IN (" + text12 + ")";
			}
			break;
		case "PAYSLIP 13TH":
			if (Operators.CompareString(modVariable.strShareUserAccessAllDepartment, "Y", TextCompare: false) == 0)
			{
				strSearchSQL = "SELECT payslip_no, claim_date, from_date, to_date, CASE salary_type WHEN 'M' THEN 'Monthly' WHEN 'D' THEN 'Per Day' WHEN 'B' THEN 'Both' END AS salary_type, CASE range_type WHEN 'N' THEN '' WHEN '1' THEN '1st Half Month' WHEN '2' THEN '2nd Half Month' WHEN 'W' THEN 'Whole Month' END AS range_type, RTRIM(upper_remark) AS upper_remark FROM PaySlip_13th WHERE " + array6[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array6[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ORDER BY payslip_no DESC, claim_date DESC";
				strSearchSQLCount = "SELECT COUNT(*) FROM PaySlip_13th WHERE " + array6[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array6[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ";
			}
			else
			{
				text12 = " SELECT payslip_no FROM (SELECT Payslip.payslip_no, (SELECT TOP 1 department_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = PaySlip_13th_Detail.employee_code AND Employee_Salary_Rate.[date] <= Payslip.to_date ORDER BY [date] DESC) AS department_code FROM Payslip INNER JOIN Payslip_Detail ON Payslip.payslip_no = Payslip_detail.payslip_no) AS PayslipDepartment WHERE department_code NOT IN " + modVariable.strShareUserAccessDepartmentCode;
				strSearchSQL = "SELECT payslip_no, claim_date, from_date, to_date, CASE salary_type WHEN 'M' THEN 'Monthly' WHEN 'D' THEN 'Per Day' WHEN 'B' THEN 'Both' END AS salary_type, CASE range_type WHEN 'N' THEN '' WHEN '1' THEN '1st Half Month' WHEN '2' THEN '2nd Half Month' WHEN 'W' THEN 'Whole Month' END AS range_type, RTRIM(upper_remark) AS upper_remark FROM PaySlip_13th WHERE " + array6[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array6[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' AND payslip_no NOT IN (" + text12 + ") ORDER BY payslip_no DESC, claim_date DESC";
				strSearchSQLCount = "SELECT COUNT(*) FROM PaySlip_13th WHERE " + array6[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array6[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' AND payslip_no NOT IN (" + text12 + ")";
			}
			break;
		case "PAYSLIP SIL":
			if (Operators.CompareString(modVariable.strShareUserAccessAllDepartment, "Y", TextCompare: false) == 0)
			{
				strSearchSQL = "SELECT payslip_no, claim_date, from_date, to_date, CASE salary_type WHEN 'M' THEN 'Monthly' WHEN 'D' THEN 'Per Day' WHEN 'B' THEN 'Both' END AS salary_type, CASE range_type WHEN 'N' THEN '' WHEN '1' THEN '1st Half Month' WHEN '2' THEN '2nd Half Month' WHEN 'W' THEN 'Whole Month' END AS range_type, RTRIM(upper_remark) AS upper_remark FROM PaySlip_SIL WHERE " + array6[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array6[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ORDER BY payslip_no DESC, claim_date DESC";
				strSearchSQLCount = "SELECT COUNT(*) FROM PaySlip_SIL WHERE " + array6[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array6[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ";
			}
			else
			{
				text12 = " SELECT payslip_no FROM (SELECT Payslip.payslip_no, (SELECT TOP 1 department_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = PaySlip_SIL_Detail.employee_code AND Employee_Salary_Rate.[date] <= Payslip.to_date ORDER BY [date] DESC) AS department_code FROM Payslip INNER JOIN Payslip_Detail ON Payslip.payslip_no = Payslip_detail.payslip_no) AS PayslipDepartment WHERE department_code NOT IN " + modVariable.strShareUserAccessDepartmentCode;
				strSearchSQL = "SELECT payslip_no, claim_date, from_date, to_date, CASE salary_type WHEN 'M' THEN 'Monthly' WHEN 'D' THEN 'Per Day' WHEN 'B' THEN 'Both' END AS salary_type, CASE range_type WHEN 'N' THEN '' WHEN '1' THEN '1st Half Month' WHEN '2' THEN '2nd Half Month' WHEN 'W' THEN 'Whole Month' END AS range_type, RTRIM(upper_remark) AS upper_remark FROM PaySlip_SIL WHERE " + array6[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array6[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' AND payslip_no NOT IN (" + text12 + ") ORDER BY payslip_no DESC, claim_date DESC";
				strSearchSQLCount = "SELECT COUNT(*) FROM PaySlip_SIL WHERE " + array6[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array6[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' AND payslip_no NOT IN (" + text12 + ")";
			}
			break;
		case "PREVIOUS EMPLOYMENT":
			strSearchSQL = "SELECT form_no, entry_date, RTRIM(RTRIM(Employee.last_name) + ', ' + RTRIM(Employee.first_name) + ' ' + RTRIM(Employee.middle_name) + ' ' + RTRIM(Employee.suffix)) AS employee_name,  period_year, period_month FROM Previous_Employment INNER JOIN Employee ON Previous_Employment.employee_code = Employee.code WHERE " + array8[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array8[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ORDER BY  form_no DESC";
			strSearchSQLCount = "SELECT COUNT(*) FROM Previous_Employment INNER JOIN Employee ON Previous_Employment.employee_code = Employee.code WHERE " + array8[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array8[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ";
			break;
		case "PAGIBIG PAYMENT":
			strSearchSQL = "SELECT form_no, entry_date, CASE [type] WHEN 'R' THEN 'Regular' WHEN 'L' THEN 'Loan' END AS [type], sbr_no, pagibig_period, agency, date_paid, amount FROM Pagibig_Payment WHERE " + array9[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array9[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ORDER BY  form_no DESC";
			strSearchSQLCount = "SELECT COUNT(*) FROM Pagibig_Payment WHERE " + array9[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array9[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ";
			break;
		case "PHILHEALTH PAYMENT":
			strSearchSQL = "SELECT form_no, entry_date, acknowledgement_no, philhealth_period, date_paid, amount FROM Philhealth_Payment WHERE " + array10[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array10[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ORDER BY  form_no DESC";
			strSearchSQLCount = "SELECT COUNT(*) FROM Philhealth_Payment WHERE " + array10[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array10[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ";
			break;
		case "SSS PAYMENT":
			strSearchSQL = "SELECT form_no, entry_date, CASE [type] WHEN 'R' THEN 'Regular' WHEN 'L' THEN 'Loan' END AS [type], sbr_no, sss_period, agency, date_paid, amount FROM SSS_Payment WHERE " + array11[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array11[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ORDER BY  form_no DESC";
			strSearchSQLCount = "SELECT COUNT(*) FROM SSS_Payment WHERE " + array11[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array11[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ";
			break;
		case "WITHHOLDING TAX PAYMENT":
			strSearchSQL = "SELECT form_no, entry_date, sbr_no, withholding_tax_period, agency, date_paid, amount FROM Withholding_Tax_Payment WHERE " + array12[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array12[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ORDER BY  form_no DESC";
			strSearchSQLCount = "SELECT COUNT(*) FROM Withholding_Tax_Payment WHERE " + array12[cmbColumn.SelectedIndex] + " LIKE '%" + text13 + "%' AND " + array12[cmbColumn2.SelectedIndex] + " LIKE '%" + text11 + "%' ";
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
		case "ISSUE ITEM":
			cmbColumn.Items.Add("Form No.");
			cmbColumn.Items.Add("Date");
			cmbColumn.Items.Add("Employee Name");
			cmbColumn.Items.Add("Remark");
			cmbColumn.Items.Add("Total Amount");
			cmbColumn.Items.Add("State");
			cmbColumn2.Items.Add("Form No.");
			cmbColumn2.Items.Add("Date");
			cmbColumn2.Items.Add("Employee Name");
			cmbColumn2.Items.Add("Remark");
			cmbColumn2.Items.Add("Total Amount");
			cmbColumn2.Items.Add("State");
			break;
		case "COMPANY LOAN":
			cmbColumn.Items.Add("Form No.");
			cmbColumn.Items.Add("Entry Date");
			cmbColumn.Items.Add("Last Name");
			cmbColumn.Items.Add("First Name");
			cmbColumn.Items.Add("Middle Name");
			cmbColumn.Items.Add("Suffix");
			cmbColumn.Items.Add("Date Granted");
			cmbColumn.Items.Add("Remark");
			cmbColumn.Items.Add("Start Deduction");
			cmbColumn.Items.Add("Amount Loan");
			cmbColumn.Items.Add("Amortization");
			cmbColumn.Items.Add("Status");
			cmbColumn.Items.Add("Approved By");
			cmbColumn2.Items.Add("Form No.");
			cmbColumn2.Items.Add("Entry Date");
			cmbColumn2.Items.Add("Last Name");
			cmbColumn2.Items.Add("First Name");
			cmbColumn2.Items.Add("Middle Name");
			cmbColumn2.Items.Add("Suffix");
			cmbColumn2.Items.Add("Date Granted");
			cmbColumn2.Items.Add("Remark");
			cmbColumn2.Items.Add("Start Deduction");
			cmbColumn2.Items.Add("Amount Loan");
			cmbColumn2.Items.Add("Amortization");
			cmbColumn2.Items.Add("Status");
			cmbColumn2.Items.Add("Approved By");
			break;
		case "PAGIBIG LOAN":
		case "SSS LOAN":
			cmbColumn.Items.Add("Form No.");
			cmbColumn.Items.Add("Entry Date");
			cmbColumn.Items.Add("Last Name");
			cmbColumn.Items.Add("First Name");
			cmbColumn.Items.Add("Middle Name");
			cmbColumn.Items.Add("Suffix");
			cmbColumn.Items.Add("Date Granted");
			cmbColumn.Items.Add("Type");
			cmbColumn.Items.Add("Reference No.");
			cmbColumn.Items.Add("Start Deduction");
			cmbColumn.Items.Add("Amount Loan");
			cmbColumn.Items.Add("Prior Deduction");
			cmbColumn.Items.Add("Interest");
			cmbColumn.Items.Add("Amortization");
			cmbColumn.Items.Add("Status");
			cmbColumn.Items.Add("Approved By");
			cmbColumn2.Items.Add("Form No.");
			cmbColumn2.Items.Add("Entry Date");
			cmbColumn2.Items.Add("Last Name");
			cmbColumn2.Items.Add("First Name");
			cmbColumn2.Items.Add("Middle Name");
			cmbColumn2.Items.Add("Suffix");
			cmbColumn2.Items.Add("Date Granted");
			cmbColumn2.Items.Add("Type");
			cmbColumn2.Items.Add("Reference No.");
			cmbColumn2.Items.Add("Start Deduction");
			cmbColumn2.Items.Add("Amount Loan");
			cmbColumn2.Items.Add("Prior Deduction");
			cmbColumn2.Items.Add("Interest");
			cmbColumn2.Items.Add("Amortization");
			cmbColumn2.Items.Add("Status");
			cmbColumn2.Items.Add("Approved By");
			break;
		case "OFF PAYROLL":
		case "PAYROLL":
			cmbColumn.Items.Add("Ref. Code");
			cmbColumn.Items.Add("Date");
			cmbColumn.Items.Add("Last Name");
			cmbColumn.Items.Add("First Name");
			cmbColumn.Items.Add("Middle Name");
			cmbColumn.Items.Add("Suffix");
			cmbColumn2.Items.Add("Ref. Code");
			cmbColumn2.Items.Add("Date");
			cmbColumn2.Items.Add("Last Name");
			cmbColumn2.Items.Add("First Name");
			cmbColumn2.Items.Add("Middle Name");
			cmbColumn2.Items.Add("Suffix");
			break;
		case "OFF PAYSLIP":
		case "OFF PAYSLIP 13TH":
		case "OFF PAYSLIP SIL":
		case "PAYSLIP":
		case "PAYSLIP 13TH":
		case "PAYSLIP SIL":
			cmbColumn.Items.Add("PaySlip No.");
			cmbColumn.Items.Add("Claim Date");
			cmbColumn.Items.Add("From");
			cmbColumn.Items.Add("To");
			cmbColumn.Items.Add("Rate Type");
			cmbColumn.Items.Add("Range");
			cmbColumn2.Items.Add("PaySlip No.");
			cmbColumn2.Items.Add("Claim Date");
			cmbColumn2.Items.Add("From");
			cmbColumn2.Items.Add("To");
			cmbColumn2.Items.Add("Rate Type");
			cmbColumn2.Items.Add("Range");
			break;
		case "CURRENT EMPLOYMENT":
		case "PREVIOUS EMPLOYMENT":
			cmbColumn.Items.Add("Form No.");
			cmbColumn.Items.Add("Entry Date");
			cmbColumn.Items.Add("Employee");
			cmbColumn.Items.Add("Period Year");
			cmbColumn.Items.Add("Period Month");
			cmbColumn2.Items.Add("Form No.");
			cmbColumn2.Items.Add("Entry Date");
			cmbColumn2.Items.Add("Employee");
			cmbColumn2.Items.Add("Period Year");
			cmbColumn2.Items.Add("Period Month");
			break;
		case "PAGIBIG PAYMENT":
			cmbColumn.Items.Add("Form No.");
			cmbColumn.Items.Add("Entry Date");
			cmbColumn.Items.Add("Type");
			cmbColumn.Items.Add("Reference No.");
			cmbColumn.Items.Add("Pagibig Period");
			cmbColumn.Items.Add("Agency");
			cmbColumn.Items.Add("Date Paid");
			cmbColumn.Items.Add("Amount");
			cmbColumn2.Items.Add("Form No.");
			cmbColumn2.Items.Add("Entry Date");
			cmbColumn2.Items.Add("Type");
			cmbColumn2.Items.Add("Reference No.");
			cmbColumn2.Items.Add("Pagibig Period");
			cmbColumn2.Items.Add("Agency");
			cmbColumn2.Items.Add("Date Paid");
			cmbColumn2.Items.Add("Amount");
			break;
		case "PHILHEALTH PAYMENT":
			cmbColumn.Items.Add("Form No.");
			cmbColumn.Items.Add("Entry Date");
			cmbColumn.Items.Add("Acknowledgement No.");
			cmbColumn.Items.Add("Philheath Period");
			cmbColumn.Items.Add("Date Paid");
			cmbColumn.Items.Add("Amount");
			cmbColumn2.Items.Add("Form No.");
			cmbColumn2.Items.Add("Entry Date");
			cmbColumn2.Items.Add("Acknowledgement No.");
			cmbColumn2.Items.Add("Philheath Period");
			cmbColumn2.Items.Add("Date Paid");
			cmbColumn2.Items.Add("Amount");
			break;
		case "SSS PAYMENT":
			cmbColumn.Items.Add("Form No.");
			cmbColumn.Items.Add("Entry Date");
			cmbColumn.Items.Add("Type");
			cmbColumn.Items.Add("SBR No.");
			cmbColumn.Items.Add("SSS Period");
			cmbColumn.Items.Add("Agency");
			cmbColumn.Items.Add("Date Paid");
			cmbColumn.Items.Add("Amount");
			cmbColumn2.Items.Add("Form No.");
			cmbColumn2.Items.Add("Entry Date");
			cmbColumn2.Items.Add("Type");
			cmbColumn2.Items.Add("SBR No.");
			cmbColumn2.Items.Add("SSS Period");
			cmbColumn2.Items.Add("Agency");
			cmbColumn2.Items.Add("Date Paid");
			cmbColumn2.Items.Add("Amount");
			break;
		case "WITHHOLDING TAX PAYMENT":
			cmbColumn.Items.Add("Form No.");
			cmbColumn.Items.Add("Entry Date");
			cmbColumn.Items.Add("Reference No.");
			cmbColumn.Items.Add("Withholding Tax Period");
			cmbColumn.Items.Add("Agency");
			cmbColumn.Items.Add("Date Paid");
			cmbColumn.Items.Add("Amount");
			cmbColumn2.Items.Add("Form No.");
			cmbColumn2.Items.Add("Entry Date");
			cmbColumn2.Items.Add("Reference No.");
			cmbColumn2.Items.Add("Withholding Tax Period");
			cmbColumn2.Items.Add("Agency");
			cmbColumn2.Items.Add("Date Paid");
			cmbColumn2.Items.Add("Amount");
			break;
		}
		switch (strCurrentForm)
		{
		case "COMPANY LOAN":
		case "PAGIBIG LOAN":
		case "SSS LOAN":
			cmbColumn.SelectedIndex = 2;
			break;
		default:
			cmbColumn.SelectedIndex = 0;
			break;
		}
		switch (strCurrentForm)
		{
		case "COMPANY LOAN":
		case "PAGIBIG LOAN":
		case "SSS LOAN":
			cmbColumn2.SelectedIndex = 3;
			break;
		default:
			cmbColumn2.SelectedIndex = 1;
			break;
		}
		ResizeForm();
		DesignTable();
		grdView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
	}
}
