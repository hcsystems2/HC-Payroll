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
public class frmTSPayrollPostCalendarPeriod : frmDialogOK
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("grdCalendarPeriod")]
	private DataGridView _grdCalendarPeriod;

	[CompilerGenerated]
	[AccessedThroughProperty("colPeriodMonth")]
	private DataGridViewTextBoxColumn _colPeriodMonth;

	[CompilerGenerated]
	[AccessedThroughProperty("colPost")]
	private DataGridViewTextBoxColumn _colPost;

	[CompilerGenerated]
	[AccessedThroughProperty("lblYearData")]
	private Label _lblYearData;

	private SqlDataAdapter myMonthDAGrid;

	private DataSet myMonthDSGrid;

	public DateTime datGlobeBeginSelection;

	public DateTime datGlobeEndSelection;

	public int intGlobeSelectedPeriodMonth;

	public int intGlobeSelectedPeriodYear;

	public string strEmploymentStatus;

	protected virtual DataGridView grdCalendarPeriod
	{
		[CompilerGenerated]
		get
		{
			return _grdCalendarPeriod;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grdCalendarPeriod = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colPeriodMonth
	{
		[CompilerGenerated]
		get
		{
			return _colPeriodMonth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colPeriodMonth = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colPost
	{
		[CompilerGenerated]
		get
		{
			return _colPost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colPost = value;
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

	public frmTSPayrollPostCalendarPeriod()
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
		this._grdCalendarPeriod = new System.Windows.Forms.DataGridView();
		this._colPeriodMonth = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colPost = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._lblYearData = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this._grdCalendarPeriod).BeginInit();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(268, 395);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(324, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(294, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(276, 25);
		this.btnTitle.Text = " CALENDAR PERIOD";
		this._grdCalendarPeriod.AllowUserToAddRows = false;
		this._grdCalendarPeriod.AllowUserToDeleteRows = false;
		dataGridViewCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.Color.White;
		this._grdCalendarPeriod.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
		this._grdCalendarPeriod.BackgroundColor = System.Drawing.Color.White;
		this._grdCalendarPeriod.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdCalendarPeriod.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this._grdCalendarPeriod.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdCalendarPeriod.Columns.AddRange(this._colPeriodMonth, this._colPost);
		this._grdCalendarPeriod.DataMember = "Calendar_Period";
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdCalendarPeriod.DefaultCellStyle = dataGridViewCellStyle3;
		this._grdCalendarPeriod.EnableHeadersVisualStyles = false;
		this._grdCalendarPeriod.GridColor = System.Drawing.Color.White;
		this._grdCalendarPeriod.Location = new System.Drawing.Point(12, 96);
		this._grdCalendarPeriod.Name = "grdCalendarPeriod";
		this._grdCalendarPeriod.ReadOnly = true;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdCalendarPeriod.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
		this._grdCalendarPeriod.RowHeadersVisible = false;
		dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle5.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
		this._grdCalendarPeriod.RowsDefaultCellStyle = dataGridViewCellStyle5;
		this._grdCalendarPeriod.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdCalendarPeriod.Size = new System.Drawing.Size(336, 293);
		this._grdCalendarPeriod.TabIndex = 0;
		this._grdCalendarPeriod.TabStop = false;
		this._colPeriodMonth.DataPropertyName = "period_month";
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colPeriodMonth.DefaultCellStyle = dataGridViewCellStyle6;
		this._colPeriodMonth.HeaderText = "MONTH";
		this._colPeriodMonth.Name = "colPeriodMonth";
		this._colPeriodMonth.ReadOnly = true;
		this._colPeriodMonth.Width = 200;
		this._colPost.DataPropertyName = "post";
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colPost.DefaultCellStyle = dataGridViewCellStyle7;
		this._colPost.HeaderText = "POST";
		this._colPost.Name = "colPost";
		this._colPost.ReadOnly = true;
		this._lblYearData.BackColor = System.Drawing.Color.White;
		this._lblYearData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblYearData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblYearData.ForeColor = System.Drawing.Color.Black;
		this._lblYearData.Location = new System.Drawing.Point(12, 65);
		this._lblYearData.Name = "lblYearData";
		this._lblYearData.Size = new System.Drawing.Size(336, 23);
		this._lblYearData.TabIndex = 108;
		this._lblYearData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(360, 430);
		base.Controls.Add(this._lblYearData);
		base.Controls.Add(this._grdCalendarPeriod);
		base.Name = "frmTSPayrollPostCalendarPeriod";
		base.Controls.SetChildIndex(this._grdCalendarPeriod, 0);
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this._lblYearData, 0);
		((System.ComponentModel.ISupportInitialize)this._grdCalendarPeriod).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void MonthFill(double dblCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[1];
		myMonthDAGrid = new SqlDataAdapter("SELECT '' AS period_month, '' AS post FROM Employee WHERE code = 0", selectConnection);
		myMonthDAGrid.Fill(myMonthDSGrid, "Calendar_Period");
		array[0] = myMonthDSGrid.Tables[0].Columns["period_month"];
		myMonthDSGrid.Tables[0].PrimaryKey = array;
	}

	private void MonthGridDelete()
	{
		myMonthDSGrid.Clear();
	}

	private void ProcessCalendarPeriod()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		_ = new object[1];
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		int num = 1;
		do
		{
			if (Operators.CompareString(strEmploymentStatus, "O", TextCompare: false) == 0)
			{
				sqlCommand.CommandText = "SELECT DateName( month , DateAdd( month , period_month , -1 )) FROM Payroll_Posting WHERE period_year = " + Conversions.ToString(intGlobeSelectedPeriodYear) + " AND period_month = " + Conversions.ToString(num);
			}
			else
			{
				sqlCommand.CommandText = "SELECT DateName( month , DateAdd( month , period_month , -1 )) FROM Off_Payroll_Posting WHERE period_year = " + Conversions.ToString(intGlobeSelectedPeriodYear) + " AND period_month = " + Conversions.ToString(num);
			}
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				DataTable dataTable = myMonthDSGrid.Tables["Calendar_Period"];
				DataRow dataRow = dataTable.NewRow();
				dataRow["period_month"] = RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0));
				dataRow["post"] = "Yes";
				dataTable.Rows.Add(dataRow);
			}
			else
			{
				DataTable dataTable2 = myMonthDSGrid.Tables["Calendar_Period"];
				DataRow dataRow = dataTable2.NewRow();
				dataRow["period_month"] = DateAndTime.MonthName(num);
				dataRow["post"] = "No";
				dataTable2.Rows.Add(dataRow);
			}
			sqlDataReader.Close();
			num = checked(num + 1);
		}
		while (num <= 12);
		sqlConnection.Close();
	}

	public override void ProcessOK()
	{
		Close();
	}

	private void frmTSPayrollPostingEmployee_Load(object sender, EventArgs e)
	{
		lblYearData.Text = Conversions.ToString(intGlobeSelectedPeriodYear);
		MonthGridDelete();
		MonthFill(0.0);
		grdCalendarPeriod.DataSource = myMonthDSGrid;
		ProcessCalendarPeriod();
	}
}
