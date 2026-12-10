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
public class frmTSBatchAdjustmentDate : frmOK
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlMonthly")]
	private Panel _pnlMonthly;

	[CompilerGenerated]
	[AccessedThroughProperty("nudOtherYear")]
	private ccNumericUpDown _nudOtherYear;

	[CompilerGenerated]
	[AccessedThroughProperty("nudOtherMonth")]
	private ccNumericUpDown _nudOtherMonth;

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
	[AccessedThroughProperty("grpType")]
	private GroupBox _grpType;

	[CompilerGenerated]
	[AccessedThroughProperty("optUnofficial")]
	private RadioButton _optUnofficial;

	[CompilerGenerated]
	[AccessedThroughProperty("optOfficial")]
	private RadioButton _optOfficial;

	private bool blnPass;

	private DateTime datBegin;

	private DateTime datEnd;

	private int intTaxPeriodYear;

	private int intTaxPeriodMonth;

	private DateTime datTaxStartPeriod;

	private DateTime datTaxEndPeriod;

	private int intShareYear;

	private int intShareMonth;

	private DateTime datShareBeginCalendarYear;

	private string strPeriodSchedule;

	private int intPeriodMonth;

	private int intPeriodDay;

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

	internal virtual Panel pnlMonthly
	{
		[CompilerGenerated]
		get
		{
			return _pnlMonthly;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlMonthly = value;
		}
	}

	internal virtual ccNumericUpDown nudOtherYear
	{
		[CompilerGenerated]
		get
		{
			return _nudOtherYear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = nudOtherYear_ValueChanged;
			ccNumericUpDown ccNumericUpDown2 = _nudOtherYear;
			if (ccNumericUpDown2 != null)
			{
				ccNumericUpDown2.ValueChanged -= value2;
			}
			_nudOtherYear = value;
			ccNumericUpDown2 = _nudOtherYear;
			if (ccNumericUpDown2 != null)
			{
				ccNumericUpDown2.ValueChanged += value2;
			}
		}
	}

	internal virtual ccNumericUpDown nudOtherMonth
	{
		[CompilerGenerated]
		get
		{
			return _nudOtherMonth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = nudOtherMonth_ValueChanged;
			ccNumericUpDown ccNumericUpDown2 = _nudOtherMonth;
			if (ccNumericUpDown2 != null)
			{
				ccNumericUpDown2.ValueChanged -= value2;
			}
			_nudOtherMonth = value;
			ccNumericUpDown2 = _nudOtherMonth;
			if (ccNumericUpDown2 != null)
			{
				ccNumericUpDown2.ValueChanged += value2;
			}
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

	internal virtual GroupBox grpType
	{
		[CompilerGenerated]
		get
		{
			return _grpType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpType = value;
		}
	}

	internal virtual RadioButton optUnofficial
	{
		[CompilerGenerated]
		get
		{
			return _optUnofficial;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optUnofficial = value;
		}
	}

	internal virtual RadioButton optOfficial
	{
		[CompilerGenerated]
		get
		{
			return _optOfficial;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optOfficial = value;
		}
	}

	public frmTSBatchAdjustmentDate()
	{
		Load += frmTSBatchAdjustmentDate_Load;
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
		this._grpType = new System.Windows.Forms.GroupBox();
		this._optUnofficial = new System.Windows.Forms.RadioButton();
		this._optOfficial = new System.Windows.Forms.RadioButton();
		this._pnlMonthly = new System.Windows.Forms.Panel();
		this._nudOtherYear = new Payroll_App.ccNumericUpDown();
		this._nudOtherMonth = new Payroll_App.ccNumericUpDown();
		this._lblDeMinimisBenefit = new System.Windows.Forms.Label();
		this._lblDateRangeData = new System.Windows.Forms.Label();
		this._lblPeriod = new System.Windows.Forms.Label();
		this._lblYear = new System.Windows.Forms.Label();
		this._pnlData.SuspendLayout();
		this._grpType.SuspendLayout();
		this._pnlMonthly.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._nudOtherYear).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._nudOtherMonth).BeginInit();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(262, 248);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(318, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(288, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(270, 25);
		this.btnTitle.Text = "BATCH ADJUSTMENT";
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._grpType);
		this._pnlData.Controls.Add(this._pnlMonthly);
		this._pnlData.Location = new System.Drawing.Point(12, 62);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(330, 180);
		this._pnlData.TabIndex = 0;
		this._grpType.Controls.Add(this._optUnofficial);
		this._grpType.Controls.Add(this._optOfficial);
		this._grpType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpType.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpType.Location = new System.Drawing.Point(20, 12);
		this._grpType.Name = "grpType";
		this._grpType.Size = new System.Drawing.Size(295, 50);
		this._grpType.TabIndex = 0;
		this._grpType.TabStop = false;
		this._grpType.Text = "Type";
		this._optUnofficial.AutoSize = true;
		this._optUnofficial.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optUnofficial.ForeColor = System.Drawing.Color.Black;
		this._optUnofficial.Location = new System.Drawing.Point(156, 22);
		this._optUnofficial.Name = "optUnofficial";
		this._optUnofficial.Size = new System.Drawing.Size(75, 19);
		this._optUnofficial.TabIndex = 1;
		this._optUnofficial.Text = "Unofficial";
		this._optUnofficial.UseVisualStyleBackColor = true;
		this._optOfficial.AutoSize = true;
		this._optOfficial.Checked = true;
		this._optOfficial.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optOfficial.ForeColor = System.Drawing.Color.Black;
		this._optOfficial.Location = new System.Drawing.Point(63, 22);
		this._optOfficial.Name = "optOfficial";
		this._optOfficial.Size = new System.Drawing.Size(62, 19);
		this._optOfficial.TabIndex = 0;
		this._optOfficial.TabStop = true;
		this._optOfficial.Text = "Official";
		this._optOfficial.UseVisualStyleBackColor = true;
		this._pnlMonthly.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlMonthly.Controls.Add(this._nudOtherYear);
		this._pnlMonthly.Controls.Add(this._nudOtherMonth);
		this._pnlMonthly.Controls.Add(this._lblDeMinimisBenefit);
		this._pnlMonthly.Controls.Add(this._lblDateRangeData);
		this._pnlMonthly.Controls.Add(this._lblPeriod);
		this._pnlMonthly.Controls.Add(this._lblYear);
		this._pnlMonthly.Location = new System.Drawing.Point(20, 69);
		this._pnlMonthly.Name = "pnlMonthly";
		this._pnlMonthly.Size = new System.Drawing.Size(295, 95);
		this._pnlMonthly.TabIndex = 1;
		this._nudOtherYear.ForeColor = System.Drawing.Color.Black;
		this._nudOtherYear.Location = new System.Drawing.Point(92, 13);
		this._nudOtherYear.Maximum = new decimal(new int[4] { 2050, 0, 0, 0 });
		this._nudOtherYear.Minimum = new decimal(new int[4] { 2016, 0, 0, 0 });
		this._nudOtherYear.Name = "nudOtherYear";
		this._nudOtherYear.Size = new System.Drawing.Size(61, 20);
		this._nudOtherYear.TabIndex = 0;
		this._nudOtherYear.Value = new decimal(new int[4] { 2050, 0, 0, 0 });
		this._nudOtherMonth.ForeColor = System.Drawing.Color.Black;
		this._nudOtherMonth.Location = new System.Drawing.Point(248, 13);
		this._nudOtherMonth.Maximum = new decimal(new int[4] { 12, 0, 0, 0 });
		this._nudOtherMonth.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		this._nudOtherMonth.Name = "nudOtherMonth";
		this._nudOtherMonth.Size = new System.Drawing.Size(36, 20);
		this._nudOtherMonth.TabIndex = 1;
		this._nudOtherMonth.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		this._lblDeMinimisBenefit.BackColor = System.Drawing.Color.Transparent;
		this._lblDeMinimisBenefit.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDeMinimisBenefit.Location = new System.Drawing.Point(19, 39);
		this._lblDeMinimisBenefit.Name = "lblDeMinimisBenefit";
		this._lblDeMinimisBenefit.Size = new System.Drawing.Size(265, 16);
		this._lblDeMinimisBenefit.TabIndex = 102;
		this._lblDeMinimisBenefit.Text = "Date Range";
		this._lblDeMinimisBenefit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblDateRangeData.BackColor = System.Drawing.Color.White;
		this._lblDateRangeData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblDateRangeData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDateRangeData.Location = new System.Drawing.Point(19, 59);
		this._lblDateRangeData.Name = "lblDateRangeData";
		this._lblDateRangeData.Size = new System.Drawing.Size(265, 23);
		this._lblDateRangeData.TabIndex = 91;
		this._lblDateRangeData.Text = "NEW";
		this._lblDateRangeData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblPeriod.AutoSize = true;
		this._lblPeriod.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPeriod.ForeColor = System.Drawing.Color.Black;
		this._lblPeriod.Location = new System.Drawing.Point(159, 15);
		this._lblPeriod.Name = "lblPeriod";
		this._lblPeriod.Size = new System.Drawing.Size(83, 15);
		this._lblPeriod.TabIndex = 88;
		this._lblPeriod.Text = "Period Month";
		this._lblYear.AutoSize = true;
		this._lblYear.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblYear.Location = new System.Drawing.Point(16, 14);
		this._lblYear.Name = "lblYear";
		this._lblYear.Size = new System.Drawing.Size(70, 15);
		this._lblYear.TabIndex = 90;
		this._lblYear.Text = "Period Year";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(355, 285);
		base.Controls.Add(this._pnlData);
		base.Name = "frmTSBatchAdjustmentDate";
		base.Controls.SetChildIndex(this._pnlData, 0);
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		this._pnlData.ResumeLayout(false);
		this._grpType.ResumeLayout(false);
		this._grpType.PerformLayout();
		this._pnlMonthly.ResumeLayout(false);
		this._pnlMonthly.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._nudOtherYear).EndInit();
		((System.ComponentModel.ISupportInitialize)this._nudOtherMonth).EndInit();
		base.ResumeLayout(false);
	}

	private void CheckBatchAdjustmentPeriod()
	{
		int num = (Versioned.IsNumeric(nudOtherMonth.Value) ? Convert.ToInt32(nudOtherMonth.Value) : 0);
		int num2 = (Versioned.IsNumeric(nudOtherYear.Value) ? Convert.ToInt32(nudOtherYear.Value) : 0);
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
					DateTime dateTime = (datBegin = new DateTime(num2, intPeriodMonth, intPeriodDay).AddMonths(num - 1));
					datEnd = dateTime.AddMonths(1);
					datEnd = datEnd.AddDays(-1.0);
				}
			}
			else
			{
				DateTime dateTime = (datBegin = new DateTime(num2, num, 1));
				datEnd = Conversions.ToDate(Strings.Format(Conversions.ToDate(Conversions.ToString(dateTime.Month) + "/" + Conversions.ToString(DateTime.DaysInMonth(dateTime.Year, dateTime.Month)) + "/" + Conversions.ToString(dateTime.Year)), "MM/dd/yyyy"));
			}
			lblDateRangeData.Text = Strings.Format(datBegin, "MMMM dd, yyyy") + " - " + Strings.Format(datEnd, "MMMM dd, yyyy");
		}
	}

	private void CheckTaxPeriod(DateTime datFrom, DateTime datEnd)
	{
		bool flag = false;
		string left = strPeriodSchedule;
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
					num2++;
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
						intTaxPeriodYear = num2;
						intTaxPeriodMonth = num;
						datTaxStartPeriod = t;
						datTaxEndPeriod = t2;
						flag = true;
					}
					num++;
					t = t.AddMonths(1);
					t2 = t.AddMonths(1).AddDays(-1.0);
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
					intTaxPeriodYear = t.Year;
					intTaxPeriodMonth = t.Month;
					datTaxStartPeriod = t;
					datTaxEndPeriod = t2;
					flag = true;
				}
				t = t.AddMonths(1);
				t2 = t.AddMonths(1).AddDays(-1.0);
			}
			while (!flag);
		}
	}

	private void CheckYearPeriod(DateTime datFrom, DateTime datEnd)
	{
		bool flag = false;
		string left = strPeriodSchedule;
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
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		bool flag = true;
		int intGlobeFirstHalfDay = 0;
		int intGlobeSecondHalfDay = 0;
		CheckTaxPeriod(datBegin, datEnd);
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT first_half, second_half FROM Default_Attendance WHERE period_month = " + Conversions.ToString(intTaxPeriodMonth) + " AND period_year = " + Conversions.ToString(intTaxPeriodYear);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			intGlobeFirstHalfDay = Conversions.ToInteger(sqlDataReader.GetValue(0));
			intGlobeSecondHalfDay = Conversions.ToInteger(sqlDataReader.GetValue(1));
		}
		else
		{
			flag = false;
			modMessages.BlankError("Reference - Default Attendance for this period");
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		if (flag)
		{
			frmTSBatchAdjustment frmTSBatchAdjustment2 = new frmTSBatchAdjustment();
			frmTSBatchAdjustment2.strCurrentForm = "BATCH ADJUSTMENT";
			frmTSBatchAdjustment2.strAccessForm = "Transaction - Batch Adjustment";
			if (Operators.CompareString(strPeriodSchedule, "R", TextCompare: false) == 0)
			{
				_ = datBegin;
				_ = datEnd;
			}
			else
			{
				_ = datBegin;
				_ = datEnd;
			}
			frmTSBatchAdjustment2.intGlobeTaxPeriodYear = intTaxPeriodYear;
			frmTSBatchAdjustment2.intGlobeTaxPeriodMonth = intTaxPeriodMonth;
			frmTSBatchAdjustment2.datGlobeTaxStartPeriod = datTaxStartPeriod;
			frmTSBatchAdjustment2.datGlobeTaxEndPeriod = datTaxEndPeriod;
			frmTSBatchAdjustment2.intGlobeFirstHalfDay = intGlobeFirstHalfDay;
			frmTSBatchAdjustment2.intGlobeSecondHalfDay = intGlobeSecondHalfDay;
			frmTSBatchAdjustment2.datSetBegin = datBegin;
			frmTSBatchAdjustment2.datSetEnd = datEnd;
			frmTSBatchAdjustment2.strSalaryType = "";
			if (optOfficial.Checked)
			{
				frmTSBatchAdjustment2.strOUType = "O";
			}
			else
			{
				frmTSBatchAdjustment2.strOUType = "U";
			}
			Form Forms = frmTSBatchAdjustment2;
			ProcessForm(ref Forms, frmTSBatchAdjustment2.strAccessForm);
			frmTSBatchAdjustment2 = (frmTSBatchAdjustment)Forms;
		}
	}

	private void frmTSBatchAdjustmentDate_Load(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		nudOtherMonth.Value = new decimal(DateAndTime.Now.Month);
		if (DateAndTime.Now.Year > 2050)
		{
			nudOtherYear.Value = 2050m;
		}
		else
		{
			nudOtherYear.Value = new decimal(DateAndTime.Now.Year);
		}
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = "SELECT period_schedule, period_other_month, period_other_day FROM Company_Policy WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			strPeriodSchedule = Conversions.ToString(sqlDataReader.GetValue(0));
			intPeriodMonth = Conversions.ToInteger(sqlDataReader.GetValue(1));
			intPeriodDay = Conversions.ToInteger(sqlDataReader.GetValue(2));
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		CheckBatchAdjustmentPeriod();
	}

	private void nudOtherMonth_ValueChanged(object sender, EventArgs e)
	{
		CheckBatchAdjustmentPeriod();
	}

	private void nudOtherYear_ValueChanged(object sender, EventArgs e)
	{
		CheckBatchAdjustmentPeriod();
	}
}
