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
public class frmRPEmployeeMissing : frmOK
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("grdEmployee")]
	private DataGridView _grdEmployee;

	[CompilerGenerated]
	[AccessedThroughProperty("colEmployeeCode")]
	private DataGridViewTextBoxColumn _colEmployeeCode;

	[CompilerGenerated]
	[AccessedThroughProperty("colEmployeeName")]
	private DataGridViewTextBoxColumn _colEmployeeName;

	public DateTime datGlobeBeginSelection;

	public DateTime datGlobeEndSelection;

	public int intGlobeYear;

	public int intGlobeMonth;

	public string strType;

	private SqlDataAdapter myDAGrid;

	private DataSet myDSGrid;

	public SqlDataAdapter myPayslipDAGrid;

	public DataSet myPayslipDSGrid;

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

	internal virtual DataGridViewTextBoxColumn colEmployeeCode
	{
		[CompilerGenerated]
		get
		{
			return _colEmployeeCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colEmployeeCode = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colEmployeeName
	{
		[CompilerGenerated]
		get
		{
			return _colEmployeeName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colEmployeeName = value;
		}
	}

	public frmRPEmployeeMissing()
	{
		Load += frmRPEmployeeLacking_Load;
		myDAGrid = new SqlDataAdapter();
		myDSGrid = new DataSet();
		myPayslipDAGrid = new SqlDataAdapter();
		myPayslipDSGrid = new DataSet();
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
		this._grdEmployee = new System.Windows.Forms.DataGridView();
		this._colEmployeeCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEmployeeName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		((System.ComponentModel.ISupportInitialize)this._grdEmployee).BeginInit();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(331, 413);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(389, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(359, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(341, 25);
		this.btnTitle.Text = " MISSING";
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
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdEmployee.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this._grdEmployee.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdEmployee.Columns.AddRange(this._colEmployeeCode, this._colEmployeeName);
		this._grdEmployee.DataMember = "EmployeeLacking";
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdEmployee.DefaultCellStyle = dataGridViewCellStyle3;
		this._grdEmployee.EnableHeadersVisualStyles = false;
		this._grdEmployee.GridColor = System.Drawing.Color.White;
		this._grdEmployee.Location = new System.Drawing.Point(12, 73);
		this._grdEmployee.Name = "grdEmployee";
		this._grdEmployee.ReadOnly = true;
		this._grdEmployee.RowHeadersVisible = false;
		dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
		this._grdEmployee.RowsDefaultCellStyle = dataGridViewCellStyle4;
		this._grdEmployee.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdEmployee.Size = new System.Drawing.Size(399, 334);
		this._grdEmployee.TabIndex = 0;
		this._grdEmployee.TabStop = false;
		this._colEmployeeCode.DataPropertyName = "employee_code";
		dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colEmployeeCode.DefaultCellStyle = dataGridViewCellStyle5;
		this._colEmployeeCode.HeaderText = "CODE";
		this._colEmployeeCode.Name = "colEmployeeCode";
		this._colEmployeeCode.ReadOnly = true;
		this._colEmployeeCode.Width = 60;
		this._colEmployeeName.DataPropertyName = "employee_name";
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		this._colEmployeeName.DefaultCellStyle = dataGridViewCellStyle6;
		this._colEmployeeName.HeaderText = "EMPLOYEE";
		this._colEmployeeName.Name = "colEmployeeName";
		this._colEmployeeName.ReadOnly = true;
		this._colEmployeeName.Width = 300;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(425, 450);
		base.Controls.Add(this._grdEmployee);
		base.Name = "frmRPEmployeeMissing";
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this._grdEmployee, 0);
		((System.ComponentModel.ISupportInitialize)this._grdEmployee).EndInit();
		base.ResumeLayout(false);
	}

	private void PayslipFill()
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[1];
		myDAGrid = new SqlDataAdapter("SELECT code AS employee_code, '' AS employee_name FROM Employee WHERE code = 0", selectConnection);
		myDAGrid.Fill(myDSGrid, "EmployeeLacking");
		array[0] = myDSGrid.Tables[0].Columns["employee_code"];
	}

	private void PayrollFill(string strStatus, string strTableName)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[1];
		myDAGrid = new SqlDataAdapter("SELECT code AS employee_code, RTRIM(last_name) + ', ' + RTRIM(first_name) + ' ' + RTRIM(middle_name) + ' ' + RTRIM(suffix) AS employee_name FROM Employee WHERE code IN (SELECT DISTINCT employee_code FROM Employee_Employment WHERE status = '" + strStatus + "' AND '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' <= end_date  AND '" + Strings.Format(datGlobeEndSelection, "MM/dd/yyyy") + "' >= [start_date] AND employee_code NOT IN (SELECT employee_code FROM " + strTableName + " WHERE period_year = " + Conversions.ToString(intGlobeYear) + " AND period_month = " + Conversions.ToString(intGlobeMonth) + " ))", selectConnection);
		myDAGrid.Fill(myDSGrid, "EmployeeLacking");
		array[0] = myDSGrid.Tables[0].Columns["employee_code"];
		grdEmployee.DataSource = myDSGrid;
	}

	private void PayslipFind(string strStatus)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		myDSGrid.Clear();
		DataTable dataTable = myDSGrid.Tables["EmployeeLacking"];
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT code, last_name, first_name, middle_name, suffix FROM Employee WHERE code IN (SELECT DISTINCT employee_code FROM Employee_Employment WHERE status = '" + strStatus + "' AND '" + Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + "' <= end_date  AND '" + Strings.Format(datGlobeEndSelection, "MM/dd/yyyy") + "' >= [start_date])";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			do
			{
				if (myPayslipDSGrid.Tables["Employee"].Select(Conversions.ToString(Operators.ConcatenateObject("code = ", sqlDataReader.GetValue(0))), "").Length == 0)
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow["employee_code"] = RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0));
					dataRow["employee_name"] = Strings.RTrim(Conversions.ToString(sqlDataReader.GetValue(1))) + ", " + Strings.RTrim(Conversions.ToString(sqlDataReader.GetValue(1))) + " " + Strings.RTrim(Conversions.ToString(sqlDataReader.GetValue(2))) + " " + Strings.RTrim(Conversions.ToString(sqlDataReader.GetValue(3)));
					dataTable.Rows.Add(dataRow);
				}
			}
			while (sqlDataReader.Read());
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		grdEmployee.DataSource = myDSGrid;
	}

	private void frmRPEmployeeLacking_Load(object sender, EventArgs e)
	{
		switch (strType)
		{
		case "Official Payroll":
			PayrollFill("O", "Payroll");
			break;
		case "Unofficial Payroll":
			PayrollFill("U", "Off_Payroll");
			break;
		case "Official Payslip":
			PayslipFill();
			PayslipFind("O");
			break;
		case "Unofficial Payslip":
			PayslipFill();
			PayslipFind("U");
			break;
		}
	}
}
