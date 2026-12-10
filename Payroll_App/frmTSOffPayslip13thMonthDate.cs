using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Payroll_App;

[DesignerGenerated]
public class frmTSOffPayslip13thMonthDate : frmOK
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDeMinimisBenefit")]
	private Label _lblDeMinimisBenefit;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDateRangeData")]
	private Label _lblDateRangeData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblPeriod")]
	private Label _lblPeriod;

	[CompilerGenerated]
	[AccessedThroughProperty("lblYear")]
	private Label _lblYear;

	[CompilerGenerated]
	[AccessedThroughProperty("nudFromOtherYear")]
	private ccNumericUpDown _nudFromOtherYear;

	[CompilerGenerated]
	[AccessedThroughProperty("nudFromOtherMonth")]
	private ccNumericUpDown _nudFromOtherMonth;

	[CompilerGenerated]
	[AccessedThroughProperty("nudToOtherYear")]
	private ccNumericUpDown _nudToOtherYear;

	[CompilerGenerated]
	[AccessedThroughProperty("nudToOtherMonth")]
	private ccNumericUpDown _nudToOtherMonth;

	[CompilerGenerated]
	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[CompilerGenerated]
	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	private bool blnPass;

	private DateTime datBegin;

	private DateTime datEnd;

	private string strCompanyPeriodSchedule;

	private int intCompanyPeriodMonth;

	private int intCompanyPeriodDay;

	private int intTaxPeriodYear;

	private int intTaxPeriodMonth;

	private DateTime datTaxStartPeriod;

	private DateTime datTaxEndPeriod;

	private int intTaxStartPeriodYear;

	private int intTaxStartPeriodMonth;

	private int intTaxEndPeriodYear;

	private int intTaxEndPeriodMonth;

	private int intShareYear;

	private int intShareMonth;

	private DateTime datShareBeginCalendarYear;

	private string strPeriodSchedule;

	private int intPeriodMonth;

	private int intPeriodDay;

	private DateTime datGlobeFromBeginSelection;

	private DateTime datGlobeFromEndSelection;

	private int intGlobeFromSelectedPeriodMonth;

	private int intGlobeFromSelectedPeriodYear;

	private DateTime datGlobeGetStartingYearFromCheckPeriod;

	private DateTime datGlobeToBeginSelection;

	private DateTime datGlobeToEndSelection;

	private int intGlobeToSelectedPeriodMonth;

	private int intGlobeToSelectedPeriodYear;

	private DateTime datGlobeToGetStartingYearFromCheckPeriod;

	internal virtual Panel pnlData
	{
		[CompilerGenerated]
		get
		{
			return _pnlData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlData = value;
		}
	}

	internal virtual Label lblDeMinimisBenefit
	{
		[CompilerGenerated]
		get
		{
			return _lblDeMinimisBenefit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDeMinimisBenefit = value;
		}
	}

	internal virtual Label lblDateRangeData
	{
		[CompilerGenerated]
		get
		{
			return _lblDateRangeData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDateRangeData = value;
		}
	}

	internal virtual Label lblPeriod
	{
		[CompilerGenerated]
		get
		{
			return _lblPeriod;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblPeriod = value;
		}
	}

	internal virtual Label lblYear
	{
		[CompilerGenerated]
		get
		{
			return _lblYear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblYear = value;
		}
	}

	internal virtual ccNumericUpDown nudFromOtherYear
	{
		[CompilerGenerated]
		get
		{
			return _nudFromOtherYear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = nudOtherYear_ValueChanged;
			ccNumericUpDown ccNumericUpDown2 = _nudFromOtherYear;
			if (ccNumericUpDown2 != null)
			{
				ccNumericUpDown2.ValueChanged -= value2;
			}
			_nudFromOtherYear = value;
			ccNumericUpDown2 = _nudFromOtherYear;
			if (ccNumericUpDown2 != null)
			{
				ccNumericUpDown2.ValueChanged += value2;
			}
		}
	}

	internal virtual ccNumericUpDown nudFromOtherMonth
	{
		[CompilerGenerated]
		get
		{
			return _nudFromOtherMonth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = nudOtherMonth_ValueChanged;
			ccNumericUpDown ccNumericUpDown2 = _nudFromOtherMonth;
			if (ccNumericUpDown2 != null)
			{
				ccNumericUpDown2.ValueChanged -= value2;
			}
			_nudFromOtherMonth = value;
			ccNumericUpDown2 = _nudFromOtherMonth;
			if (ccNumericUpDown2 != null)
			{
				ccNumericUpDown2.ValueChanged += value2;
			}
		}
	}

	internal virtual ccNumericUpDown nudToOtherYear
	{
		[CompilerGenerated]
		get
		{
			return _nudToOtherYear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = nudToOtherYear_ValueChanged;
			ccNumericUpDown ccNumericUpDown2 = _nudToOtherYear;
			if (ccNumericUpDown2 != null)
			{
				ccNumericUpDown2.ValueChanged -= value2;
			}
			_nudToOtherYear = value;
			ccNumericUpDown2 = _nudToOtherYear;
			if (ccNumericUpDown2 != null)
			{
				ccNumericUpDown2.ValueChanged += value2;
			}
		}
	}

	internal virtual ccNumericUpDown nudToOtherMonth
	{
		[CompilerGenerated]
		get
		{
			return _nudToOtherMonth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = nudToOtherMonth_ValueChanged;
			ccNumericUpDown ccNumericUpDown2 = _nudToOtherMonth;
			if (ccNumericUpDown2 != null)
			{
				ccNumericUpDown2.ValueChanged -= value2;
			}
			_nudToOtherMonth = value;
			ccNumericUpDown2 = _nudToOtherMonth;
			if (ccNumericUpDown2 != null)
			{
				ccNumericUpDown2.ValueChanged += value2;
			}
		}
	}

	internal virtual Label Label1
	{
		[CompilerGenerated]
		get
		{
			return _Label1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label1 = value;
		}
	}

	internal virtual Label Label2
	{
		[CompilerGenerated]
		get
		{
			return _Label2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label2 = value;
		}
	}

	public frmTSOffPayslip13thMonthDate()
	{
		Load += frmTSPayslipDate_Load;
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
		this._pnlData = new System.Windows.Forms.Panel();
		this._nudToOtherYear = new Payroll_App.ccNumericUpDown();
		this._nudToOtherMonth = new Payroll_App.ccNumericUpDown();
		this._nudFromOtherYear = new Payroll_App.ccNumericUpDown();
		this._Label1 = new System.Windows.Forms.Label();
		this._lblYear = new System.Windows.Forms.Label();
		this._Label2 = new System.Windows.Forms.Label();
		this._lblPeriod = new System.Windows.Forms.Label();
		this._lblDateRangeData = new System.Windows.Forms.Label();
		this._nudFromOtherMonth = new Payroll_App.ccNumericUpDown();
		this._lblDeMinimisBenefit = new System.Windows.Forms.Label();
		this._pnlData.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._nudToOtherYear).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._nudToOtherMonth).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._nudFromOtherYear).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._nudFromOtherMonth).BeginInit();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(226, 203);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(284, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(255, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Font = new System.Drawing.Font("Century Gothic", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnTitle.Size = new System.Drawing.Size(237, 25);
		this.btnTitle.Text = "UNOFFICIAL PAYSLIP [13TH MONTH]";
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._nudToOtherYear);
		this._pnlData.Controls.Add(this._nudToOtherMonth);
		this._pnlData.Controls.Add(this._nudFromOtherYear);
		this._pnlData.Controls.Add(this._Label1);
		this._pnlData.Controls.Add(this._lblYear);
		this._pnlData.Controls.Add(this._Label2);
		this._pnlData.Controls.Add(this._lblPeriod);
		this._pnlData.Controls.Add(this._lblDateRangeData);
		this._pnlData.Controls.Add(this._nudFromOtherMonth);
		this._pnlData.Controls.Add(this._lblDeMinimisBenefit);
		this._pnlData.Location = new System.Drawing.Point(12, 62);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(294, 135);
		this._pnlData.TabIndex = 0;
		this._nudToOtherYear.ForeColor = System.Drawing.Color.Black;
		this._nudToOtherYear.Location = new System.Drawing.Point(86, 38);
		this._nudToOtherYear.Maximum = new decimal(new int[4] { 2050, 0, 0, 0 });
		this._nudToOtherYear.Minimum = new decimal(new int[4] { 2016, 0, 0, 0 });
		this._nudToOtherYear.Name = "nudToOtherYear";
		this._nudToOtherYear.Size = new System.Drawing.Size(61, 20);
		this._nudToOtherYear.TabIndex = 2;
		this._nudToOtherYear.Value = new decimal(new int[4] { 2050, 0, 0, 0 });
		this._nudToOtherMonth.ForeColor = System.Drawing.Color.Black;
		this._nudToOtherMonth.Location = new System.Drawing.Point(242, 38);
		this._nudToOtherMonth.Maximum = new decimal(new int[4] { 12, 0, 0, 0 });
		this._nudToOtherMonth.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		this._nudToOtherMonth.Name = "nudToOtherMonth";
		this._nudToOtherMonth.Size = new System.Drawing.Size(36, 20);
		this._nudToOtherMonth.TabIndex = 3;
		this._nudToOtherMonth.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		this._nudFromOtherYear.ForeColor = System.Drawing.Color.Black;
		this._nudFromOtherYear.Location = new System.Drawing.Point(86, 12);
		this._nudFromOtherYear.Maximum = new decimal(new int[4] { 2050, 0, 0, 0 });
		this._nudFromOtherYear.Minimum = new decimal(new int[4] { 2016, 0, 0, 0 });
		this._nudFromOtherYear.Name = "nudFromOtherYear";
		this._nudFromOtherYear.Size = new System.Drawing.Size(61, 20);
		this._nudFromOtherYear.TabIndex = 0;
		this._nudFromOtherYear.Value = new decimal(new int[4] { 2050, 0, 0, 0 });
		this._Label1.AutoSize = true;
		this._Label1.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._Label1.ForeColor = System.Drawing.Color.Black;
		this._Label1.Location = new System.Drawing.Point(153, 40);
		this._Label1.Name = "Label1";
		this._Label1.Size = new System.Drawing.Size(67, 15);
		this._Label1.TabIndex = 105;
		this._Label1.Text = "End Month";
		this._lblYear.AutoSize = true;
		this._lblYear.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblYear.Location = new System.Drawing.Point(10, 13);
		this._lblYear.Name = "lblYear";
		this._lblYear.Size = new System.Drawing.Size(61, 15);
		this._lblYear.TabIndex = 90;
		this._lblYear.Text = "Start Year";
		this._Label2.AutoSize = true;
		this._Label2.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._Label2.Location = new System.Drawing.Point(10, 39);
		this._Label2.Name = "Label2";
		this._Label2.Size = new System.Drawing.Size(54, 15);
		this._Label2.TabIndex = 106;
		this._Label2.Text = "End Year";
		this._lblPeriod.AutoSize = true;
		this._lblPeriod.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPeriod.ForeColor = System.Drawing.Color.Black;
		this._lblPeriod.Location = new System.Drawing.Point(153, 14);
		this._lblPeriod.Name = "lblPeriod";
		this._lblPeriod.Size = new System.Drawing.Size(74, 15);
		this._lblPeriod.TabIndex = 88;
		this._lblPeriod.Text = "Start Month";
		this._lblDateRangeData.BackColor = System.Drawing.Color.White;
		this._lblDateRangeData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblDateRangeData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDateRangeData.Location = new System.Drawing.Point(13, 92);
		this._lblDateRangeData.Name = "lblDateRangeData";
		this._lblDateRangeData.Size = new System.Drawing.Size(265, 23);
		this._lblDateRangeData.TabIndex = 91;
		this._lblDateRangeData.Text = "NEW";
		this._lblDateRangeData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._nudFromOtherMonth.ForeColor = System.Drawing.Color.Black;
		this._nudFromOtherMonth.Location = new System.Drawing.Point(242, 12);
		this._nudFromOtherMonth.Maximum = new decimal(new int[4] { 12, 0, 0, 0 });
		this._nudFromOtherMonth.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		this._nudFromOtherMonth.Name = "nudFromOtherMonth";
		this._nudFromOtherMonth.Size = new System.Drawing.Size(36, 20);
		this._nudFromOtherMonth.TabIndex = 1;
		this._nudFromOtherMonth.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		this._lblDeMinimisBenefit.BackColor = System.Drawing.Color.Transparent;
		this._lblDeMinimisBenefit.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDeMinimisBenefit.Location = new System.Drawing.Point(13, 72);
		this._lblDeMinimisBenefit.Name = "lblDeMinimisBenefit";
		this._lblDeMinimisBenefit.Size = new System.Drawing.Size(265, 16);
		this._lblDeMinimisBenefit.TabIndex = 102;
		this._lblDeMinimisBenefit.Text = "Date Range";
		this._lblDeMinimisBenefit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(321, 240);
		base.Controls.Add(this._pnlData);
		base.Name = "frmTSOffPayslip13thMonthDate";
		base.Controls.SetChildIndex(this._pnlData, 0);
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		this._pnlData.ResumeLayout(false);
		this._pnlData.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._nudToOtherYear).EndInit();
		((System.ComponentModel.ISupportInitialize)this._nudToOtherMonth).EndInit();
		((System.ComponentModel.ISupportInitialize)this._nudFromOtherYear).EndInit();
		((System.ComponentModel.ISupportInitialize)this._nudFromOtherMonth).EndInit();
		base.ResumeLayout(false);
	}

	private void CheckFromPeriod()
	{
		int[] array = new int[12]
		{
			1, 2, 3, 4, 5, 6, 7, 8, 9, 10,
			11, 12
		};
		int[] array2 = new int[12]
		{
			1, 2, 3, 4, 5, 6, 7, 8, 9, 10,
			11, 12
		};
		int[] array3 = new int[12]
		{
			1, 2, 3, 4, 5, 6, 7, 8, 9, 10,
			11, 12
		};
		int num = (Versioned.IsNumeric(nudFromOtherMonth.Value) ? Convert.ToInt32(nudFromOtherMonth.Value) : 0);
		int num2 = (Versioned.IsNumeric(nudFromOtherYear.Value) ? Convert.ToInt32(nudFromOtherYear.Value) : 0);
		intGlobeFromSelectedPeriodMonth = num;
		intGlobeFromSelectedPeriodYear = num2;
		string left = strCompanyPeriodSchedule;
		checked
		{
			if (Operators.CompareString(left, "R", TextCompare: false) != 0)
			{
				if (Operators.CompareString(left, "I", TextCompare: false) != 0)
				{
					return;
				}
				int num3 = intCompanyPeriodMonth;
				int num4 = 0;
				int num5 = 0;
				int month = 0;
				int num6 = 0;
				do
				{
					array2[num6] = num3;
					num3 = ((num3 == 12) ? 1 : (num3 + 1));
					num6++;
				}
				while (num6 <= 11);
				num3 = intCompanyPeriodMonth;
				int num7 = 0;
				do
				{
					if ((num7 == 0) & (num3 == 12))
					{
						array3[num7] = -1;
						num3 = 1;
						num4 = 2;
					}
					else if ((num7 > 0) & (num3 == 12))
					{
						array3[num7] = 0;
						if (num4 != 2)
						{
							num4 = 1;
						}
						num3 = 1;
					}
					else
					{
						if ((num4 == 0) | (num4 == 2))
						{
							array3[num7] = 0;
						}
						else
						{
							array3[num7] = 1;
						}
						num3++;
					}
					num7++;
				}
				while (num7 <= 11);
				int num8 = 0;
				do
				{
					if (array[num8] == num)
					{
						month = array2[num8];
						num5 = array3[num8];
					}
					num8++;
				}
				while (num8 <= 11);
				DateTime dateTime = (datGlobeFromBeginSelection = new DateTime(num2 + num5, month, intCompanyPeriodDay));
				datGlobeFromEndSelection = dateTime.AddMonths(1);
				datGlobeFromEndSelection = datGlobeFromEndSelection.AddDays(-1.0);
				int num9 = Convert.ToInt32(nudFromOtherMonth.Value);
				datGlobeGetStartingYearFromCheckPeriod = datGlobeFromBeginSelection;
				if (num9 != 1)
				{
					do
					{
						datGlobeGetStartingYearFromCheckPeriod = datGlobeGetStartingYearFromCheckPeriod.AddMonths(-1);
						num9--;
					}
					while (num9 != 1);
				}
			}
			else
			{
				DateTime dateTime = (datGlobeFromBeginSelection = new DateTime(num2, num, 1));
				datGlobeFromEndSelection = dateTime.AddMonths(1);
				datGlobeFromEndSelection = datGlobeFromEndSelection.AddDays(-1.0);
			}
		}
	}

	private void CheckToPeriod()
	{
		int[] array = new int[12]
		{
			1, 2, 3, 4, 5, 6, 7, 8, 9, 10,
			11, 12
		};
		int[] array2 = new int[12]
		{
			1, 2, 3, 4, 5, 6, 7, 8, 9, 10,
			11, 12
		};
		int[] array3 = new int[12]
		{
			1, 2, 3, 4, 5, 6, 7, 8, 9, 10,
			11, 12
		};
		int num = (Versioned.IsNumeric(nudToOtherMonth.Value) ? Convert.ToInt32(nudToOtherMonth.Value) : 0);
		int num2 = (Versioned.IsNumeric(nudToOtherYear.Value) ? Convert.ToInt32(nudToOtherYear.Value) : 0);
		intGlobeToSelectedPeriodMonth = num;
		intGlobeToSelectedPeriodYear = num2;
		string left = strCompanyPeriodSchedule;
		checked
		{
			if (Operators.CompareString(left, "R", TextCompare: false) != 0)
			{
				if (Operators.CompareString(left, "I", TextCompare: false) != 0)
				{
					return;
				}
				int num3 = intCompanyPeriodMonth;
				int num4 = 0;
				int num5 = 0;
				int month = 0;
				int num6 = 0;
				do
				{
					array2[num6] = num3;
					num3 = ((num3 == 12) ? 1 : (num3 + 1));
					num6++;
				}
				while (num6 <= 11);
				num3 = intCompanyPeriodMonth;
				int num7 = 0;
				do
				{
					if ((num7 == 0) & (num3 == 12))
					{
						array3[num7] = -1;
						num3 = 1;
						num4 = 2;
					}
					else if ((num7 > 0) & (num3 == 12))
					{
						array3[num7] = 0;
						if (num4 != 2)
						{
							num4 = 1;
						}
						num3 = 1;
					}
					else
					{
						if ((num4 == 0) | (num4 == 2))
						{
							array3[num7] = 0;
						}
						else
						{
							array3[num7] = 1;
						}
						num3++;
					}
					num7++;
				}
				while (num7 <= 11);
				int num8 = 0;
				do
				{
					if (array[num8] == num)
					{
						month = array2[num8];
						num5 = array3[num8];
					}
					num8++;
				}
				while (num8 <= 11);
				DateTime dateTime = (datGlobeToBeginSelection = new DateTime(num2 + num5, month, intCompanyPeriodDay));
				datGlobeToEndSelection = dateTime.AddMonths(1);
				datGlobeToEndSelection = datGlobeToEndSelection.AddDays(-1.0);
				int num9 = Convert.ToInt32(nudFromOtherMonth.Value);
				datGlobeToGetStartingYearFromCheckPeriod = datGlobeToBeginSelection;
				if (num9 != 1)
				{
					do
					{
						datGlobeToGetStartingYearFromCheckPeriod = datGlobeToGetStartingYearFromCheckPeriod.AddMonths(-1);
						num9--;
					}
					while (num9 != 1);
				}
			}
			else
			{
				DateTime dateTime = (datGlobeToBeginSelection = new DateTime(num2, num, 1));
				datGlobeToEndSelection = dateTime.AddMonths(1);
				datGlobeToEndSelection = datGlobeToEndSelection.AddDays(-1.0);
			}
		}
	}

	private void CheckPayslipPeriod()
	{
		int num = (Versioned.IsNumeric(nudFromOtherMonth.Value) ? Convert.ToInt32(nudFromOtherMonth.Value) : 0);
		int num2 = (Versioned.IsNumeric(nudFromOtherYear.Value) ? Convert.ToInt32(nudFromOtherYear.Value) : 0);
		int num3 = (Versioned.IsNumeric(nudToOtherMonth.Value) ? Convert.ToInt32(nudToOtherMonth.Value) : 0);
		int year = (Versioned.IsNumeric(nudToOtherYear.Value) ? Convert.ToInt32(nudToOtherYear.Value) : 0);
		string left = strPeriodSchedule;
		checked
		{
			if (Operators.CompareString(left, "R", TextCompare: false) != 0)
			{
				if (Operators.CompareString(left, "I", TextCompare: false) == 0)
				{
					if (intPeriodMonth == 12)
					{
						num2--;
					}
					DateTime dateTime = new DateTime(num2, intPeriodMonth, intPeriodDay).AddMonths(num - 1);
					if (intPeriodMonth == 12)
					{
						num2--;
					}
					DateTime dateTime2 = new DateTime(year, intPeriodMonth, intPeriodDay).AddMonths(num3 - 1);
					datBegin = dateTime;
					datEnd = dateTime2.AddMonths(1);
					datEnd = datEnd.AddDays(-1.0);
				}
			}
			else
			{
				DateTime dateTime = new DateTime(num2, num, 1);
				DateTime dateTime2 = new DateTime(year, num3, 1);
				datBegin = dateTime;
				datEnd = Conversions.ToDate(Strings.Format(Conversions.ToDate(Conversions.ToString(dateTime2.Month) + "/" + Conversions.ToString(DateTime.DaysInMonth(dateTime2.Year, dateTime2.Month)) + "/" + Conversions.ToString(dateTime2.Year)), "MM/dd/yyyy"));
			}
			lblDateRangeData.Text = Strings.Format(datBegin, "MMMM dd, yyyy") + " - " + Strings.Format(datEnd, "MMMM dd, yyyy");
		}
	}

	private void CheckTaxPeriod(DateTime datFrom, DateTime datEnd)
	{
		bool flag = false;
		string left = strCompanyPeriodSchedule;
		checked
		{
			DateTime dateTime;
			DateTime t;
			if (Operators.CompareString(left, "R", TextCompare: false) != 0)
			{
				if (Operators.CompareString(left, "I", TextCompare: false) != 0)
				{
					return;
				}
				intPeriodDay = datFrom.Day;
				intPeriodMonth = datFrom.Month;
				dateTime = datFrom;
				dateTime = new DateTime(dateTime.Year, intPeriodMonth, intPeriodDay);
				t = dateTime.AddMonths(1).AddDays(-1.0);
				int num = 1;
				int num2 = dateTime.Year;
				if (intPeriodMonth == 12)
				{
					num2++;
				}
				do
				{
					if (num == 13)
					{
						num2++;
						num = 1;
					}
					if ((DateTime.Compare(dateTime, datEnd) <= 0) & (DateTime.Compare(t, datFrom) >= 0))
					{
						intTaxPeriodYear = num2;
						intTaxPeriodMonth = num;
						datTaxStartPeriod = dateTime;
						datTaxEndPeriod = t;
						flag = true;
					}
					num++;
					dateTime = dateTime.AddMonths(1);
					t = dateTime.AddMonths(1).AddDays(-1.0);
				}
				while (!flag);
				return;
			}
			dateTime = datFrom;
			dateTime = new DateTime(dateTime.Year, 1, 1);
			t = dateTime.AddMonths(1).AddDays(-1.0);
			do
			{
				if ((DateTime.Compare(dateTime, datEnd) <= 0) & (DateTime.Compare(t, datFrom) >= 0))
				{
					intTaxPeriodYear = dateTime.Year;
					intTaxPeriodMonth = dateTime.Month;
					datTaxStartPeriod = dateTime;
					datTaxEndPeriod = t;
					flag = true;
				}
				dateTime = dateTime.AddMonths(1);
				t = dateTime.AddMonths(1).AddDays(-1.0);
			}
			while (!flag);
		}
	}

	private void CheckYearPeriod(DateTime datFrom, DateTime datEnd)
	{
		bool flag = false;
		string left = strCompanyPeriodSchedule;
		checked
		{
			DateTime t;
			DateTime t2;
			if (Operators.CompareString(left, "R", TextCompare: false) != 0)
			{
				if (Operators.CompareString(left, "I", TextCompare: false) != 0)
				{
					return;
				}
				t = new DateTime(datFrom.AddYears(-1).Year, intPeriodMonth, intPeriodDay);
				t2 = t.AddMonths(1).AddDays(-1.0);
				int num = 1;
				int num2 = t.Year;
				if (intPeriodMonth == 12)
				{
					num2--;
				}
				do
				{
					if (num == 13)
					{
						num2++;
						num = 1;
					}
					if ((DateTime.Compare(t, datEnd) <= 0) & (DateTime.Compare(t2, datFrom) >= 0))
					{
						intShareYear = num2;
						intShareMonth = num;
						flag = true;
					}
					num++;
					t = t.AddMonths(1);
					t2 = t.AddMonths(1).AddDays(-1.0);
				}
				while (!flag);
				if (num == 13)
				{
					num2++;
					num = 1;
				}
				if ((DateTime.Compare(t, datEnd) <= 0) & (DateTime.Compare(t2, datFrom) >= 0))
				{
					intShareYear = num2;
					intShareMonth = num;
				}
				t = new DateTime(t.Year, intPeriodMonth, intPeriodDay).AddYears(-1);
				t2 = t.AddMonths(12).AddDays(-1.0);
				flag = false;
				do
				{
					if ((DateTime.Compare(t, datEnd) <= 0) & (DateTime.Compare(t2, datFrom) >= 0))
					{
						datShareBeginCalendarYear = t;
						flag = true;
					}
				}
				while (!flag);
				return;
			}
			t = datFrom;
			t = new DateTime(t.Year, 1, 1);
			t2 = t.AddMonths(1).AddDays(-1.0);
			do
			{
				if ((DateTime.Compare(t, datEnd) <= 0) & (DateTime.Compare(t2, datFrom) >= 0))
				{
					intShareYear = t.Year;
					intShareMonth = t.Month;
					flag = true;
				}
				t = t.AddMonths(1);
				t2 = t.AddMonths(1).AddDays(-1.0);
			}
			while (!flag);
		}
	}

	private void ProcessForm(ref Form Forms, string strAccessForm)
	{
		if ((Operators.CompareString(modCipher.FindAccess(modVariable.strShareCurrentPosition, strAccessForm, "ADD"), "Y", TextCompare: false) == 0) | (Operators.CompareString(modCipher.FindAccess(modVariable.strShareCurrentPosition, strAccessForm, "UPDATE"), "Y", TextCompare: false) == 0) | (Operators.CompareString(modCipher.FindAccess(modVariable.strShareCurrentPosition, strAccessForm, "DELETE"), "Y", TextCompare: false) == 0))
		{
			AddOwnedForm(Forms);
			Forms.Show();
			Hide();
			return;
		}
		frmPasswordAccess frmPasswordAccess2 = new frmPasswordAccess();
		modVariable.strShareOverwriteAccess = "";
		AddOwnedForm(Forms);
		Forms.AddOwnedForm(frmPasswordAccess2);
		frmPasswordAccess2.strForm = strAccessForm;
		frmPasswordAccess2.strAccess = "ADD";
		frmPasswordAccess2.Show();
		Hide();
	}

	public override void ProcessOK()
	{
		bool flag = true;
		if (intGlobeFromSelectedPeriodYear > intGlobeToSelectedPeriodYear)
		{
			modMessages.DateLaterError("TO", "FROM");
			nudFromOtherYear.Focus();
			flag = false;
		}
		else if ((intGlobeFromSelectedPeriodYear == intGlobeToSelectedPeriodYear) & (intGlobeFromSelectedPeriodMonth > intGlobeToSelectedPeriodMonth))
		{
			modMessages.DateLaterError("TO", "FROM");
			nudFromOtherYear.Focus();
			flag = false;
		}
		if (flag)
		{
			datBegin = Conversions.ToDate(Strings.Format(datGlobeFromBeginSelection, "MM/dd/yyyy"));
			datEnd = Conversions.ToDate(Strings.Format(datGlobeToEndSelection, "MM/dd/yyyy"));
		}
		if (flag)
		{
			if (DateTime.IsLeapYear(datBegin.Year))
			{
				if (DateAndTime.DateDiff(DateInterval.Day, datBegin, datEnd.AddDays(1.0)) > 366)
				{
					modMessages.PayslipRangeOtherError();
					flag = false;
					nudFromOtherYear.Focus();
				}
			}
			else if (DateAndTime.DateDiff(DateInterval.Day, datBegin, datEnd.AddDays(1.0)) > 365)
			{
				modMessages.PayslipRangeOtherError();
				flag = false;
				nudFromOtherYear.Focus();
			}
		}
		if (flag)
		{
			if (modFunctions.GetCountTaxPeriod(datBegin, datEnd) > 1)
			{
				CheckTaxPeriod(datGlobeFromBeginSelection, datGlobeFromEndSelection);
				intTaxStartPeriodMonth = intTaxPeriodMonth;
				intTaxStartPeriodYear = intTaxPeriodYear;
				DateTime dateTime = datTaxStartPeriod;
				CheckTaxPeriod(datGlobeToBeginSelection, datGlobeToEndSelection);
				datTaxStartPeriod = dateTime;
				intTaxPeriodMonth = intGlobeFromSelectedPeriodMonth;
				intTaxPeriodYear = intGlobeFromSelectedPeriodYear;
				intTaxStartPeriodMonth = intTaxPeriodMonth;
				intTaxStartPeriodYear = intTaxPeriodYear;
				intTaxPeriodMonth = intGlobeToSelectedPeriodMonth;
				intTaxPeriodYear = intGlobeToSelectedPeriodYear;
				intTaxEndPeriodMonth = intTaxPeriodMonth;
				intTaxEndPeriodYear = intTaxPeriodYear;
				datTaxStartPeriod = datBegin;
			}
			else
			{
				CheckTaxPeriod(datBegin, datEnd);
				intTaxPeriodMonth = intGlobeFromSelectedPeriodMonth;
				intTaxPeriodYear = intGlobeFromSelectedPeriodYear;
				intTaxStartPeriodMonth = intTaxPeriodMonth;
				intTaxStartPeriodYear = intTaxPeriodYear;
				intTaxEndPeriodMonth = intTaxPeriodMonth;
				intTaxEndPeriodYear = intTaxPeriodYear;
			}
			frmTSOffPayslip13thMonth frmTSOffPayslip13thMonth2 = new frmTSOffPayslip13thMonth();
			frmTSOffPayslip13thMonth2.strCurrentForm = "OFF PAYSLIP 13TH";
			frmTSOffPayslip13thMonth2.strAccessForm = "Transaction - Unofficial Payslip 13th";
			_ = datBegin;
			_ = datEnd;
			frmTSOffPayslip13thMonth2.intGlobeTaxPeriodYear = intTaxPeriodYear;
			frmTSOffPayslip13thMonth2.intGlobeTaxPeriodMonth = intTaxPeriodMonth;
			frmTSOffPayslip13thMonth2.datGlobeTaxStartPeriod = datTaxStartPeriod;
			frmTSOffPayslip13thMonth2.datGlobeTaxEndPeriod = datTaxEndPeriod;
			frmTSOffPayslip13thMonth2.intGlobeTaxPeriodStartYear = intTaxStartPeriodYear;
			frmTSOffPayslip13thMonth2.intGlobeTaxPeriodStartMonth = intTaxStartPeriodMonth;
			frmTSOffPayslip13thMonth2.intGlobeTaxPeriodEndYear = intTaxEndPeriodYear;
			frmTSOffPayslip13thMonth2.intGlobeTaxPeriodEndMonth = intTaxEndPeriodMonth;
			frmTSOffPayslip13thMonth2.datSetBegin = datBegin;
			frmTSOffPayslip13thMonth2.datSetEnd = datEnd;
			frmTSOffPayslip13thMonth2.strSalaryType = "";
			frmTSOffPayslip13thMonth2.strRangeType = "W";
			Form Forms = frmTSOffPayslip13thMonth2;
			ProcessForm(ref Forms, frmTSOffPayslip13thMonth2.strAccessForm);
			frmTSOffPayslip13thMonth2 = (frmTSOffPayslip13thMonth)Forms;
		}
	}

	private void frmTSPayslipDate_Load(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		nudFromOtherMonth.Value = new decimal(DateAndTime.Now.Month);
		if (DateAndTime.Now.Year > 2050)
		{
			nudFromOtherYear.Value = 2050m;
		}
		else
		{
			nudFromOtherYear.Value = new decimal(DateAndTime.Now.Year);
		}
		nudToOtherMonth.Value = new decimal(DateAndTime.Now.Month);
		if (DateAndTime.Now.Year > 2050)
		{
			nudToOtherYear.Value = 2050m;
		}
		else
		{
			nudToOtherYear.Value = new decimal(DateAndTime.Now.Year);
		}
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = "SELECT period_schedule, period_other_month, period_other_day FROM Company_Policy WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			strCompanyPeriodSchedule = Conversions.ToString(sqlDataReader.GetValue(0));
			intCompanyPeriodMonth = Conversions.ToInteger(sqlDataReader.GetValue(1));
			intCompanyPeriodDay = Conversions.ToInteger(sqlDataReader.GetValue(2));
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		CheckFromPeriod();
		CheckToPeriod();
		lblDateRangeData.Text = Strings.Format(datGlobeFromBeginSelection, "MMMM dd, yyyy") + " - " + Strings.Format(datGlobeToEndSelection, "MMMM dd, yyyy");
	}

	private void nudOtherMonth_ValueChanged(object sender, EventArgs e)
	{
		CheckFromPeriod();
		lblDateRangeData.Text = Strings.Format(datGlobeFromBeginSelection, "MMMM dd, yyyy") + " - " + Strings.Format(datGlobeToEndSelection, "MMMM dd, yyyy");
	}

	private void nudOtherYear_ValueChanged(object sender, EventArgs e)
	{
		CheckFromPeriod();
		lblDateRangeData.Text = Strings.Format(datGlobeFromBeginSelection, "MMMM dd, yyyy") + " - " + Strings.Format(datGlobeToEndSelection, "MMMM dd, yyyy");
	}

	private void nudToOtherYear_ValueChanged(object sender, EventArgs e)
	{
		CheckToPeriod();
		lblDateRangeData.Text = Strings.Format(datGlobeFromBeginSelection, "MMMM dd, yyyy") + " - " + Strings.Format(datGlobeToEndSelection, "MMMM dd, yyyy");
	}

	private void nudToOtherMonth_ValueChanged(object sender, EventArgs e)
	{
		CheckToPeriod();
		lblDateRangeData.Text = Strings.Format(datGlobeFromBeginSelection, "MMMM dd, yyyy") + " - " + Strings.Format(datGlobeToEndSelection, "MMMM dd, yyyy");
	}
}
