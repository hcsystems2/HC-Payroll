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
public class frmRFEmployeeTaxStatus : frmDetail
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpDate")]
	private DateTimePicker _dtpDate;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDate")]
	private Label _lblDate;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbTaxStatus")]
	private ComboBox _cmbTaxStatus;

	[CompilerGenerated]
	[AccessedThroughProperty("lblTaxStatus")]
	private Label _lblTaxStatus;

	[CompilerGenerated]
	[AccessedThroughProperty("grdDetail")]
	private DataGridView _grdDetail;

	[CompilerGenerated]
	[AccessedThroughProperty("colDate")]
	private DataGridViewTextBoxColumn _colDate;

	[CompilerGenerated]
	[AccessedThroughProperty("colTaxStatusCode")]
	private DataGridViewTextBoxColumn _colTaxStatusCode;

	[CompilerGenerated]
	[AccessedThroughProperty("colTaxStatusName")]
	private DataGridViewTextBoxColumn _colTaxStatusName;

	[CompilerGenerated]
	[AccessedThroughProperty("colEmployeeCode")]
	private DataGridViewTextBoxColumn _colEmployeeCode;

	public int intPublicEmployeeCode;

	public SqlDataAdapter myDAGrid;

	public DataSet myDSGrid;

	private bool blnPass;

	internal virtual DateTimePicker dtpDate
	{
		[CompilerGenerated]
		get
		{
			return _dtpDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_dtpDate = value;
		}
	}

	internal virtual Label lblDate
	{
		[CompilerGenerated]
		get
		{
			return _lblDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDate = value;
		}
	}

	internal virtual ComboBox cmbTaxStatus
	{
		[CompilerGenerated]
		get
		{
			return _cmbTaxStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbTaxStatus = value;
		}
	}

	internal virtual Label lblTaxStatus
	{
		[CompilerGenerated]
		get
		{
			return _lblTaxStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblTaxStatus = value;
		}
	}

	protected virtual DataGridView grdDetail
	{
		[CompilerGenerated]
		get
		{
			return _grdDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grdDetail = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colDate
	{
		[CompilerGenerated]
		get
		{
			return _colDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colDate = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colTaxStatusCode
	{
		[CompilerGenerated]
		get
		{
			return _colTaxStatusCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colTaxStatusCode = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colTaxStatusName
	{
		[CompilerGenerated]
		get
		{
			return _colTaxStatusName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colTaxStatusName = value;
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

	public frmRFEmployeeTaxStatus()
	{
		Load += frmRFEmployeeSalaryDetail_Load;
		myDAGrid = new SqlDataAdapter();
		myDSGrid = new DataSet();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Payroll_App.frmRFEmployeeTaxStatus));
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
		this._dtpDate = new System.Windows.Forms.DateTimePicker();
		this._lblDate = new System.Windows.Forms.Label();
		this._cmbTaxStatus = new System.Windows.Forms.ComboBox();
		this._lblTaxStatus = new System.Windows.Forms.Label();
		this._grdDetail = new System.Windows.Forms.DataGridView();
		this._colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colTaxStatusCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colTaxStatusName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEmployeeCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		((System.ComponentModel.ISupportInitialize)this._grdDetail).BeginInit();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(217, 463);
		this.btnOK.TabIndex = 4;
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(303, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(273, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(255, 25);
		this.btnTitle.Text = "TAX STATUS";
		this.btnArrowDown.FlatAppearance.BorderSize = 0;
		this.btnArrowDown.Location = new System.Drawing.Point(303, 285);
		this.btnArrowDown.TabIndex = 3;
		this.btnArrowUp.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnArrowUp.BackgroundImage");
		this.btnArrowUp.FlatAppearance.BorderSize = 0;
		this.btnArrowUp.Location = new System.Drawing.Point(303, 255);
		this.btnArrowUp.TabIndex = 2;
		this._dtpDate.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpDate.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpDate.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpDate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpDate.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpDate.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpDate.CustomFormat = "";
		this._dtpDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpDate.Location = new System.Drawing.Point(15, 92);
		this._dtpDate.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
		this._dtpDate.Name = "dtpDate";
		this._dtpDate.Size = new System.Drawing.Size(130, 23);
		this._dtpDate.TabIndex = 0;
		this._lblDate.BackColor = System.Drawing.Color.Transparent;
		this._lblDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDate.Location = new System.Drawing.Point(15, 73);
		this._lblDate.Name = "lblDate";
		this._lblDate.Size = new System.Drawing.Size(130, 16);
		this._lblDate.TabIndex = 95;
		this._lblDate.Text = "Date";
		this._lblDate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._cmbTaxStatus.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbTaxStatus.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbTaxStatus.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbTaxStatus.DisplayMember = "name";
		this._cmbTaxStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbTaxStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbTaxStatus.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbTaxStatus.ForeColor = System.Drawing.Color.Black;
		this._cmbTaxStatus.Location = new System.Drawing.Point(151, 92);
		this._cmbTaxStatus.Name = "cmbTaxStatus";
		this._cmbTaxStatus.Size = new System.Drawing.Size(116, 23);
		this._cmbTaxStatus.TabIndex = 1;
		this._cmbTaxStatus.ValueMember = "code";
		this._lblTaxStatus.BackColor = System.Drawing.Color.Transparent;
		this._lblTaxStatus.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblTaxStatus.Location = new System.Drawing.Point(151, 73);
		this._lblTaxStatus.Name = "lblTaxStatus";
		this._lblTaxStatus.Size = new System.Drawing.Size(116, 16);
		this._lblTaxStatus.TabIndex = 98;
		this._lblTaxStatus.Text = "Tax Status";
		this._lblTaxStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._grdDetail.AllowUserToAddRows = false;
		this._grdDetail.AllowUserToDeleteRows = false;
		dataGridViewCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.Color.White;
		this._grdDetail.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
		this._grdDetail.BackgroundColor = System.Drawing.Color.White;
		this._grdDetail.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdDetail.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this._grdDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdDetail.Columns.AddRange(this._colDate, this._colTaxStatusCode, this._colTaxStatusName, this._colEmployeeCode);
		this._grdDetail.DataMember = "Employee_Tax_Status";
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdDetail.DefaultCellStyle = dataGridViewCellStyle3;
		this._grdDetail.EnableHeadersVisualStyles = false;
		this._grdDetail.GridColor = System.Drawing.Color.White;
		this._grdDetail.Location = new System.Drawing.Point(12, 121);
		this._grdDetail.Name = "grdDetail";
		this._grdDetail.ReadOnly = true;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdDetail.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
		this._grdDetail.RowHeadersVisible = false;
		dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle5.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
		this._grdDetail.RowsDefaultCellStyle = dataGridViewCellStyle5;
		this._grdDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdDetail.Size = new System.Drawing.Size(285, 336);
		this._grdDetail.TabIndex = 3;
		this._grdDetail.TabStop = false;
		this._colDate.DataPropertyName = "date";
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle6.Format = "MM/dd/yyyy";
		dataGridViewCellStyle6.NullValue = null;
		this._colDate.DefaultCellStyle = dataGridViewCellStyle6;
		this._colDate.HeaderText = "DATE";
		this._colDate.Name = "colDate";
		this._colDate.ReadOnly = true;
		this._colDate.Width = 135;
		this._colTaxStatusCode.DataPropertyName = "tax_status_code";
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colTaxStatusCode.DefaultCellStyle = dataGridViewCellStyle7;
		this._colTaxStatusCode.HeaderText = "TAX STATUS CODE";
		this._colTaxStatusCode.Name = "colTaxStatusCode";
		this._colTaxStatusCode.ReadOnly = true;
		this._colTaxStatusCode.Visible = false;
		this._colTaxStatusName.DataPropertyName = "tax_status_name";
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colTaxStatusName.DefaultCellStyle = dataGridViewCellStyle8;
		this._colTaxStatusName.HeaderText = "TAX STATUS";
		this._colTaxStatusName.Name = "colTaxStatusName";
		this._colTaxStatusName.ReadOnly = true;
		this._colTaxStatusName.Width = 120;
		this._colEmployeeCode.DataPropertyName = "employee_code";
		this._colEmployeeCode.HeaderText = "CODE";
		this._colEmployeeCode.Name = "colEmployeeCode";
		this._colEmployeeCode.ReadOnly = true;
		this._colEmployeeCode.Visible = false;
		this._colEmployeeCode.Width = 5;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(339, 500);
		base.Controls.Add(this._grdDetail);
		base.Controls.Add(this._lblTaxStatus);
		base.Controls.Add(this._cmbTaxStatus);
		base.Controls.Add(this._lblDate);
		base.Controls.Add(this._dtpDate);
		base.Name = "frmRFEmployeeTaxStatus";
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this.btnArrowUp, 0);
		base.Controls.SetChildIndex(this.btnArrowDown, 0);
		base.Controls.SetChildIndex(this._dtpDate, 0);
		base.Controls.SetChildIndex(this._lblDate, 0);
		base.Controls.SetChildIndex(this._cmbTaxStatus, 0);
		base.Controls.SetChildIndex(this._lblTaxStatus, 0);
		base.Controls.SetChildIndex(this._grdDetail, 0);
		((System.ComponentModel.ISupportInitialize)this._grdDetail).EndInit();
		base.ResumeLayout(false);
	}

	public void ClearInfo()
	{
		dtpDate.Value = DateAndTime.Now;
		GridDelete();
		GridFill(0m);
	}

	public void GridDelete()
	{
		myDSGrid.Clear();
	}

	public void GridFill(decimal intCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[2];
		myDAGrid = new SqlDataAdapter("SELECT employee_code, date, tax_status_code, RTRIM(Tax_Status.name) AS tax_status_name FROM Employee_Tax_Status INNER JOIN Tax_Status ON Employee_Tax_Status.tax_status_code = Tax_Status.code WHERE employee_code = " + Conversions.ToString(intCodeNumber) + " ORDER BY date", selectConnection);
		myDAGrid.Fill(myDSGrid, "Employee_Tax_Status");
		array[0] = myDSGrid.Tables[0].Columns["employee_code"];
		array[1] = myDSGrid.Tables[0].Columns["date"];
		myDSGrid.Tables[0].PrimaryKey = array;
		grdDetail.DataSource = myDSGrid;
		RefreshButton();
	}

	public void GridUpdatePrimaryKey(int intCode)
	{
		checked
		{
			int num = myDSGrid.Tables["Employee_Tax_Status"].Rows.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				myDSGrid.Tables["Employee_Tax_Status"].Rows[i][0] = intCode;
			}
		}
	}

	public void FillDatabaseRecord(ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		string[] array = new string[3] { "INSERT INTO Employee_Tax_Status (employee_code, date, tax_status_code) VALUES (@employee_code, @date, @tax_status_code)", "UPDATE Employee_Tax_Status SET tax_status_code = @tax_status_code WHERE employee_code = @employee_code AND date = @date", "DELETE Employee_Tax_Status WHERE employee_code = @employee_code AND date = @date" };
		int num = 0;
		do
		{
			SqlCommand sqlCommand = new SqlCommand(array[num], myConnection, mySQLTransaction);
			sqlCommand.Parameters.Add("@employee_code", SqlDbType.Int, 4, "employee_code");
			sqlCommand.Parameters.Add("@date", SqlDbType.Date, 8, "date");
			sqlCommand.Parameters.Add("@tax_status_code", SqlDbType.Int, 4, "tax_status_code");
			switch (num)
			{
			case 0:
				myDAGrid.InsertCommand = sqlCommand;
				myDAGrid.InsertCommand.Transaction = mySQLTransaction;
				break;
			case 1:
				myDAGrid.UpdateCommand = sqlCommand;
				myDAGrid.UpdateCommand.Transaction = mySQLTransaction;
				break;
			case 2:
				myDAGrid.DeleteCommand = sqlCommand;
				myDAGrid.DeleteCommand.Transaction = mySQLTransaction;
				break;
			}
			num = checked(num + 1);
		}
		while (num <= 2);
		myDAGrid.AcceptChangesDuringUpdate = false;
		myDAGrid.ContinueUpdateOnError = false;
		if (myDSGrid.HasChanges(DataRowState.Added) | myDSGrid.HasChanges(DataRowState.Modified) | myDSGrid.HasChanges(DataRowState.Deleted))
		{
			myDAGrid.Update(myDSGrid.GetChanges(), "Employee_Tax_Status");
		}
	}

	public override void RecordIn()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		object[] array = new object[2];
		bool flag = true;
		DataTable dataTable = myDSGrid.Tables["Employee_Tax_Status"];
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = "SELECT * FROM PaySlip INNER JOIN PaySlip_Detail ON PaySlip.payslip_no = PaySlip_Detail.payslip_no WHERE employee_code = " + Conversions.ToString(intPublicEmployeeCode) + " AND ' " + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' BETWEEN from_date AND to_date";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modMessages.IssuedError("Payslip for this employee");
			flag = false;
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		if (flag)
		{
			array[0] = intPublicEmployeeCode;
			array[1] = Strings.Format(dtpDate.Value, "MM/dd/yyyy");
			DataRow dataRow = dataTable.Rows.Find(array);
			if (dataRow != null)
			{
				modMessages.ItemInError();
				dtpDate.Focus();
				return;
			}
			dataRow = dataTable.NewRow();
			dataRow["employee_code"] = intPublicEmployeeCode;
			dataRow["date"] = Strings.Format(dtpDate.Value, "MM/dd/yyyy");
			dataRow["tax_status_code"] = RuntimeHelpers.GetObjectValue(cmbTaxStatus.SelectedValue);
			dataRow["tax_status_name"] = cmbTaxStatus.Text.Trim();
			dataTable.Rows.Add(dataRow);
			RefreshButton();
			dtpDate.Value = DateAndTime.Now;
			cmbTaxStatus.SelectedIndex = 0;
			dtpDate.Focus();
		}
	}

	public override void RecordOut()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		object[] array = new object[2];
		DateTime dateTime = Conversions.ToDate(grdDetail[1, grdDetail.CurrentCell.RowIndex].Value);
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = "SELECT * FROM PaySlip INNER JOIN PaySlip_Detail ON PaySlip.payslip_no = PaySlip_Detail.payslip_no WHERE employee_code = " + Conversions.ToString(intPublicEmployeeCode) + " AND '" + Strings.Format(dateTime, "MM/dd/yyyy") + "' BETWEEN from_date AND to_date";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modMessages.IssuedError("Payslip for this employee");
			return;
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		DataTable dataTable = myDSGrid.Tables["Employee_Tax_Status"];
		array[0] = RuntimeHelpers.GetObjectValue(grdDetail[0, grdDetail.CurrentCell.RowIndex].Value);
		array[1] = RuntimeHelpers.GetObjectValue(grdDetail[1, grdDetail.CurrentCell.RowIndex].Value);
		dtpDate.Value = Conversions.ToDate(grdDetail[1, grdDetail.CurrentCell.RowIndex].Value);
		cmbTaxStatus.SelectedValue = RuntimeHelpers.GetObjectValue(grdDetail[2, grdDetail.CurrentCell.RowIndex].Value);
		dataTable.Rows.Find(array)?.Delete();
		RefreshButton();
		dtpDate.Focus();
	}

	public void RefreshButton()
	{
		if (grdDetail.RowCount > 0)
		{
			btnArrowUp.Enabled = true;
		}
		else
		{
			btnArrowUp.Enabled = false;
		}
	}

	public void ValidateData(ref bool blnPass)
	{
		if (grdDetail.RowCount == 0)
		{
			modMessages.BlankItemError("TAX STATUS");
			blnPass = false;
			dtpDate.Focus();
		}
	}

	private void frmRFEmployeeSalaryDetail_Load(object sender, EventArgs e)
	{
		ComboBox o = cmbTaxStatus;
		modFunctions.FillGlobalCombo("Tax Status", ref o, "", "", "");
		cmbTaxStatus = o;
		cmbTaxStatus.SelectedIndex = 0;
	}
}
