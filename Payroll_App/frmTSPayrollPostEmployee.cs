using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Payroll_App;

[DesignerGenerated]
public class frmTSPayrollPostEmployee : frmDialogOK
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("grdEmployee")]
	private DataGridView _grdEmployee;

	[CompilerGenerated]
	[AccessedThroughProperty("lblYearData")]
	private Label _lblYearData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblPeriod")]
	private Label _lblPeriod;

	[CompilerGenerated]
	[AccessedThroughProperty("lblYear")]
	private Label _lblYear;

	[CompilerGenerated]
	[AccessedThroughProperty("lblMonthData")]
	private Label _lblMonthData;

	[CompilerGenerated]
	[AccessedThroughProperty("colCode")]
	private DataGridViewTextBoxColumn _colCode;

	[CompilerGenerated]
	[AccessedThroughProperty("colName")]
	private DataGridViewTextBoxColumn _colName;

	private SqlDataAdapter myMonthDAGrid;

	private DataSet myMonthDSGrid;

	public DateTime datGlobeBeginSelection;

	public DateTime datGlobeEndSelection;

	public int intGlobeSelectedPeriodMonth;

	public int intGlobeSelectedPeriodYear;

	public string strEmploymentStatus;

	protected virtual DataGridView grdEmployee
	{
		[CompilerGenerated]
		get
		{
			return _grdEmployee;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grdEmployee = value;
		}
	}

	internal virtual Label lblYearData
	{
		[CompilerGenerated]
		get
		{
			return _lblYearData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblYearData = value;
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

	internal virtual Label lblMonthData
	{
		[CompilerGenerated]
		get
		{
			return _lblMonthData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblMonthData = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colCode
	{
		[CompilerGenerated]
		get
		{
			return _colCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colCode = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colName
	{
		[CompilerGenerated]
		get
		{
			return _colName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colName = value;
		}
	}

	public frmTSPayrollPostEmployee()
	{
		Load += frmTSPayrollPostingEmployee_Load;
		myMonthDAGrid = new SqlDataAdapter();
		myMonthDSGrid = new DataSet();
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
		this._grdEmployee = new System.Windows.Forms.DataGridView();
		this._lblYearData = new System.Windows.Forms.Label();
		this._lblPeriod = new System.Windows.Forms.Label();
		this._lblYear = new System.Windows.Forms.Label();
		this._lblMonthData = new System.Windows.Forms.Label();
		this._colCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		((System.ComponentModel.ISupportInitialize)this._grdEmployee).BeginInit();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(363, 494);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(419, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(389, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(371, 25);
		this.btnTitle.Text = " NO PAYSLIP EMPLOYEE";
		this._grdEmployee.AllowUserToAddRows = false;
		this._grdEmployee.AllowUserToDeleteRows = false;
		dataGridViewCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.Color.White;
		this._grdEmployee.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
		this._grdEmployee.BackgroundColor = System.Drawing.Color.White;
		this._grdEmployee.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdEmployee.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this._grdEmployee.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdEmployee.Columns.AddRange(this._colCode, this._colName);
		this._grdEmployee.DataMember = "Employee";
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdEmployee.DefaultCellStyle = dataGridViewCellStyle3;
		this._grdEmployee.EnableHeadersVisualStyles = false;
		this._grdEmployee.GridColor = System.Drawing.Color.White;
		this._grdEmployee.Location = new System.Drawing.Point(15, 96);
		this._grdEmployee.Name = "grdEmployee";
		this._grdEmployee.ReadOnly = true;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdEmployee.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
		this._grdEmployee.RowHeadersVisible = false;
		dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle5.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
		this._grdEmployee.RowsDefaultCellStyle = dataGridViewCellStyle5;
		this._grdEmployee.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdEmployee.Size = new System.Drawing.Size(428, 392);
		this._grdEmployee.TabIndex = 0;
		this._grdEmployee.TabStop = false;
		this._lblYearData.BackColor = System.Drawing.Color.White;
		this._lblYearData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblYearData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblYearData.ForeColor = System.Drawing.Color.Black;
		this._lblYearData.Location = new System.Drawing.Point(88, 65);
		this._lblYearData.Name = "lblYearData";
		this._lblYearData.Size = new System.Drawing.Size(121, 23);
		this._lblYearData.TabIndex = 109;
		this._lblYearData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblPeriod.AutoSize = true;
		this._lblPeriod.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPeriod.ForeColor = System.Drawing.Color.Black;
		this._lblPeriod.Location = new System.Drawing.Point(215, 69);
		this._lblPeriod.Name = "lblPeriod";
		this._lblPeriod.Size = new System.Drawing.Size(83, 15);
		this._lblPeriod.TabIndex = 110;
		this._lblPeriod.Text = "Period Month";
		this._lblYear.AutoSize = true;
		this._lblYear.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblYear.ForeColor = System.Drawing.Color.Black;
		this._lblYear.Location = new System.Drawing.Point(12, 68);
		this._lblYear.Name = "lblYear";
		this._lblYear.Size = new System.Drawing.Size(70, 15);
		this._lblYear.TabIndex = 111;
		this._lblYear.Text = "Period Year";
		this._lblMonthData.BackColor = System.Drawing.Color.White;
		this._lblMonthData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblMonthData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblMonthData.ForeColor = System.Drawing.Color.Black;
		this._lblMonthData.Location = new System.Drawing.Point(304, 65);
		this._lblMonthData.Name = "lblMonthData";
		this._lblMonthData.Size = new System.Drawing.Size(139, 23);
		this._lblMonthData.TabIndex = 112;
		this._lblMonthData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._colCode.DataPropertyName = "code";
		this._colCode.HeaderText = "CODE";
		this._colCode.Name = "colCode";
		this._colCode.ReadOnly = true;
		this._colCode.Width = 50;
		this._colName.DataPropertyName = "name";
		this._colName.HeaderText = "EMPLOYEE";
		this._colName.Name = "colName";
		this._colName.ReadOnly = true;
		this._colName.Width = 350;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(455, 530);
		base.Controls.Add(this._lblMonthData);
		base.Controls.Add(this._lblPeriod);
		base.Controls.Add(this._lblYear);
		base.Controls.Add(this._lblYearData);
		base.Controls.Add(this._grdEmployee);
		base.Name = "frmTSPayrollPostEmployee";
		base.Controls.SetChildIndex(this._grdEmployee, 0);
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this._lblYearData, 0);
		base.Controls.SetChildIndex(this._lblYear, 0);
		base.Controls.SetChildIndex(this._lblPeriod, 0);
		base.Controls.SetChildIndex(this._lblMonthData, 0);
		((System.ComponentModel.ISupportInitialize)this._grdEmployee).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void MonthFill(double dblCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[1];
		myMonthDAGrid = new SqlDataAdapter("SELECT 0 AS code, '' AS name FROM Employee WHERE code = 0", selectConnection);
		myMonthDAGrid.Fill(myMonthDSGrid, "Employee");
		array[0] = myMonthDSGrid.Tables[0].Columns["code"];
		myMonthDSGrid.Tables[0].PrimaryKey = array;
	}

	private void MonthGridDelete()
	{
		myMonthDSGrid.Clear();
	}

	private void ProcessNoPayslip()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		SqlConnection sqlConnection2 = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand2 = new SqlCommand();
		SqlConnection sqlConnection3 = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand3 = new SqlCommand();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		_ = new object[1];
		checked
		{
			num2 = (int)DateAndTime.DateDiff(DateInterval.Day, datGlobeBeginSelection, datGlobeEndSelection.AddDays(1.0));
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			sqlConnection2.Open();
			sqlCommand2.Connection = sqlConnection2;
			sqlConnection3.Open();
			sqlCommand3.Connection = sqlConnection3;
			num5 = 0;
			if (Operators.CompareString(strEmploymentStatus, "O", TextCompare: false) == 0)
			{
				sqlCommand.CommandText = "SELECT code, last_name, first_name, middle_name, suffix FROM Employee WHERE code IN (SELECT DISTINCT employee_code FROM Employee_Employment WHERE status = 'O' AND '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' <= end_date  AND '" + Strings.Format(datGlobeEndSelection, "MM/dd/yyyy") + "' >= [start_date]) ORDER BY last_name, first_name, middle_name, suffix";
			}
			else
			{
				sqlCommand.CommandText = "SELECT code, last_name, first_name, middle_name, suffix FROM Employee WHERE code IN (SELECT DISTINCT employee_code FROM Employee_Employment WHERE status = 'U' AND '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' <= end_date  AND '" + Strings.Format(datGlobeEndSelection, "MM/dd/yyyy") + "' >= [start_date]) ORDER BY last_name, first_name, middle_name, suffix";
			}
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				DateTime dateTime = default;
				DateTime t = default;
				do
				{
					if (Operators.CompareString(strEmploymentStatus, "O", TextCompare: false) == 0)
					{
						sqlCommand3.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT start_date, end_date FROM Employee_Employment WHERE status = 'O' AND employee_code = ", sqlDataReader.GetValue(0)), " AND '"), Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy")), "' <= end_date  AND '"), Strings.Format(datGlobeEndSelection, "MM/dd/yyyy")), "' >= [start_date]"));
					}
					else
					{
						sqlCommand3.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT start_date, end_date FROM Employee_Employment WHERE status = 'U' AND employee_code = ", sqlDataReader.GetValue(0)), " AND '"), Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy")), "' <= end_date  AND '"), Strings.Format(datGlobeEndSelection, "MM/dd/yyyy")), "' >= [start_date]"));
					}
					SqlDataReader sqlDataReader2 = sqlCommand3.ExecuteReader();
					if (sqlDataReader2.Read())
					{
						dateTime = Conversions.ToDate(sqlDataReader2.GetValue(0));
						do
						{
							t = Conversions.ToDate(sqlDataReader2.GetValue(1));
						}
						while (sqlDataReader2.Read());
					}
					sqlDataReader2.Close();
					if (DateTime.Compare(dateTime, datGlobeBeginSelection) < 0)
					{
						dateTime = datGlobeBeginSelection;
					}
					if (DateTime.Compare(t, datGlobeEndSelection) > 0)
					{
						t = datGlobeEndSelection;
					}
					num = (int)DateAndTime.DateDiff(DateInterval.Day, dateTime, t.AddDays(1.0));
					num3 = 0;
					if (Operators.CompareString(strEmploymentStatus, "O", TextCompare: false) == 0)
					{
						sqlCommand2.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT from_date, to_date FROM Payslip WHERE '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' <= to_date  AND '" + Strings.Format(datGlobeEndSelection, "MM/dd/yyyy") + "' >= from_date AND payslip_no IN (SELECT payslip_no FROM PaySlip_Detail WHERE employee_code = ", sqlDataReader.GetValue(0)), ")"));
					}
					else
					{
						sqlCommand2.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT from_date, to_date FROM Off_Payslip WHERE '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' <= to_date  AND '" + Strings.Format(datGlobeEndSelection, "MM/dd/yyyy") + "' >= from_date AND payslip_no IN (SELECT payslip_no FROM Off_PaySlip_Detail WHERE employee_code = ", sqlDataReader.GetValue(0)), ")"));
					}
					SqlDataReader sqlDataReader3 = sqlCommand2.ExecuteReader();
					if (sqlDataReader3.Read())
					{
						do
						{
							DateTime date = ((!Operators.ConditionalCompareObjectLess(sqlDataReader3.GetValue(0), datGlobeBeginSelection, TextCompare: false)) ? Conversions.ToDate(sqlDataReader3.GetValue(0)) : datGlobeBeginSelection);
							num4 = (int)DateAndTime.DateDiff(DateInterval.Day, date, ((!Operators.ConditionalCompareObjectGreater(sqlDataReader3.GetValue(1), datGlobeEndSelection, TextCompare: false)) ? Conversions.ToDate(sqlDataReader3.GetValue(1)) : datGlobeEndSelection).AddDays(1.0));
							num3 += num4;
						}
						while (sqlDataReader3.Read());
						if (num2 != num)
						{
							if (num <= num3)
							{
								num5++;
							}
							else
							{
								DataTable dataTable = myMonthDSGrid.Tables["Employee"];
								DataRow dataRow = dataTable.NewRow();
								dataRow["code"] = RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0));
								dataRow["name"] = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4)));
								dataTable.Rows.Add(dataRow);
							}
						}
						else if (num2 == num3)
						{
							num5++;
						}
						else
						{
							DataTable dataTable = myMonthDSGrid.Tables["Employee"];
							DataRow dataRow = dataTable.NewRow();
							dataRow["code"] = RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0));
							dataRow["name"] = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4)));
							dataTable.Rows.Add(dataRow);
						}
					}
					else
					{
						DataTable dataTable = myMonthDSGrid.Tables["Employee"];
						DataRow dataRow = dataTable.NewRow();
						dataRow["code"] = RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0));
						dataRow["name"] = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4)));
						dataTable.Rows.Add(dataRow);
					}
					sqlDataReader3.Close();
				}
				while (sqlDataReader.Read());
			}
			sqlDataReader.Close();
			sqlConnection3.Close();
			sqlConnection2.Close();
			sqlConnection.Close();
		}
	}

	public override void ProcessOK()
	{
		Close();
	}

	private void frmTSPayrollPostingEmployee_Load(object sender, EventArgs e)
	{
		lblYearData.Text = Conversions.ToString(intGlobeSelectedPeriodYear);
		lblMonthData.Text = Conversions.ToString(intGlobeSelectedPeriodMonth);
		MonthGridDelete();
		MonthFill(0.0);
		grdEmployee.DataSource = myMonthDSGrid;
		ProcessNoPayslip();
	}
}
