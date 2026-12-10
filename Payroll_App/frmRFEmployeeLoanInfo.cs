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
public class frmRFEmployeeLoanInfo : frmDialogOK
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("grdDetail")]
	private DataGridView _grdDetail;

	[CompilerGenerated]
	[AccessedThroughProperty("lblBalanceData")]
	private Label _lblBalanceData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblTotal")]
	private Label _lblTotal;

	[CompilerGenerated]
	[AccessedThroughProperty("colChildren")]
	private DataGridViewTextBoxColumn _colChildren;

	[CompilerGenerated]
	[AccessedThroughProperty("colFormNo")]
	private DataGridViewTextBoxColumn _colFormNo;

	[CompilerGenerated]
	[AccessedThroughProperty("colDate")]
	private DataGridViewTextBoxColumn _colDate;

	[CompilerGenerated]
	[AccessedThroughProperty("colType")]
	private DataGridViewTextBoxColumn _colType;

	[CompilerGenerated]
	[AccessedThroughProperty("colStart")]
	private DataGridViewTextBoxColumn _colStart;

	[CompilerGenerated]
	[AccessedThroughProperty("colEnd")]
	private DataGridViewTextBoxColumn _colEnd;

	[CompilerGenerated]
	[AccessedThroughProperty("colInterest")]
	private DataGridViewTextBoxColumn _colInterest;

	[CompilerGenerated]
	[AccessedThroughProperty("colAmountPaid")]
	private DataGridViewTextBoxColumn _colAmountPaid;

	[CompilerGenerated]
	[AccessedThroughProperty("colBalance")]
	private DataGridViewTextBoxColumn _colBalance;

	[CompilerGenerated]
	[AccessedThroughProperty("colPicturePath")]
	private DataGridViewTextBoxColumn _colPicturePath;

	[CompilerGenerated]
	[AccessedThroughProperty("colEmployeeCode")]
	private DataGridViewTextBoxColumn _colEmployeeCode;

	public int intPublicEmployeeCode;

	private SqlDataAdapter myDAGrid;

	private DataSet myDSGrid;

	private bool blnPass;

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
			DataGridViewCellEventHandler value2 = grdDetail_CellDoubleClick;
			DataGridView dataGridView = _grdDetail;
			if (dataGridView != null)
			{
				dataGridView.CellDoubleClick -= value2;
			}
			_grdDetail = value;
			dataGridView = _grdDetail;
			if (dataGridView != null)
			{
				dataGridView.CellDoubleClick += value2;
			}
		}
	}

	internal virtual Label lblBalanceData
	{
		[CompilerGenerated]
		get
		{
			return _lblBalanceData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblBalanceData = value;
		}
	}

	internal virtual Label lblTotal
	{
		[CompilerGenerated]
		get
		{
			return _lblTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblTotal = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colChildren
	{
		[CompilerGenerated]
		get
		{
			return _colChildren;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colChildren = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colFormNo
	{
		[CompilerGenerated]
		get
		{
			return _colFormNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colFormNo = value;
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

	internal virtual DataGridViewTextBoxColumn colType
	{
		[CompilerGenerated]
		get
		{
			return _colType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colType = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colStart
	{
		[CompilerGenerated]
		get
		{
			return _colStart;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colStart = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colEnd
	{
		[CompilerGenerated]
		get
		{
			return _colEnd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colEnd = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colInterest
	{
		[CompilerGenerated]
		get
		{
			return _colInterest;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colInterest = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colAmountPaid
	{
		[CompilerGenerated]
		get
		{
			return _colAmountPaid;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colAmountPaid = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colBalance
	{
		[CompilerGenerated]
		get
		{
			return _colBalance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colBalance = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colPicturePath
	{
		[CompilerGenerated]
		get
		{
			return _colPicturePath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colPicturePath = value;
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

	public frmRFEmployeeLoanInfo()
	{
		Load += frmRFEmployeeLoanInfo_Load;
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
		this._grdDetail = new System.Windows.Forms.DataGridView();
		this._lblBalanceData = new System.Windows.Forms.Label();
		this._lblTotal = new System.Windows.Forms.Label();
		this._colChildren = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colFormNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colType = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colStart = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEnd = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colInterest = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colAmountPaid = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colBalance = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colPicturePath = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEmployeeCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		((System.ComponentModel.ISupportInitialize)this._grdDetail).BeginInit();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(1032, 492);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(1094, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(1064, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(1046, 25);
		this.btnTitle.Text = " LOAN INFO";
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
		this._grdDetail.Columns.AddRange(this._colChildren, this._colFormNo, this._colDate, this._colType, this._colStart, this._colEnd, this._colInterest, this._colAmountPaid, this._colBalance, this._colPicturePath, this._colEmployeeCode);
		this._grdDetail.DataMember = "Employee_Loan";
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
		this._grdDetail.Location = new System.Drawing.Point(12, 65);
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
		this._grdDetail.Size = new System.Drawing.Size(1100, 376);
		this._grdDetail.TabIndex = 76;
		this._grdDetail.TabStop = false;
		this._lblBalanceData.BackColor = System.Drawing.Color.White;
		this._lblBalanceData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblBalanceData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblBalanceData.ForeColor = System.Drawing.Color.Black;
		this._lblBalanceData.Location = new System.Drawing.Point(981, 450);
		this._lblBalanceData.Name = "lblBalanceData";
		this._lblBalanceData.Size = new System.Drawing.Size(131, 23);
		this._lblBalanceData.TabIndex = 407;
		this._lblBalanceData.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this._lblTotal.BackColor = System.Drawing.Color.Transparent;
		this._lblTotal.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblTotal.ForeColor = System.Drawing.Color.Black;
		this._lblTotal.Location = new System.Drawing.Point(895, 450);
		this._lblTotal.Name = "lblTotal";
		this._lblTotal.Size = new System.Drawing.Size(80, 23);
		this._lblTotal.TabIndex = 408;
		this._lblTotal.Text = "Total Balance";
		this._lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._colChildren.DataPropertyName = "loan_type";
		this._colChildren.HeaderText = "LOAN TYPE";
		this._colChildren.Name = "colChildren";
		this._colChildren.ReadOnly = true;
		this._colChildren.Width = 150;
		this._colFormNo.DataPropertyName = "form_no";
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		this._colFormNo.DefaultCellStyle = dataGridViewCellStyle6;
		this._colFormNo.HeaderText = "FORM NO.";
		this._colFormNo.Name = "colFormNo";
		this._colFormNo.ReadOnly = true;
		this._colFormNo.Width = 90;
		this._colDate.DataPropertyName = "date_granted";
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle7.Format = "d";
		dataGridViewCellStyle7.NullValue = null;
		this._colDate.DefaultCellStyle = dataGridViewCellStyle7;
		this._colDate.HeaderText = "DATE GRANTED";
		this._colDate.Name = "colDate";
		this._colDate.ReadOnly = true;
		this._colDate.Width = 120;
		this._colType.DataPropertyName = "type";
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		this._colType.DefaultCellStyle = dataGridViewCellStyle8;
		this._colType.HeaderText = "TYPE";
		this._colType.Name = "colType";
		this._colType.ReadOnly = true;
		this._colStart.DataPropertyName = "reference_no";
		dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle9.NullValue = null;
		this._colStart.DefaultCellStyle = dataGridViewCellStyle9;
		this._colStart.HeaderText = "REMARK/REFERENCE";
		this._colStart.Name = "colStart";
		this._colStart.ReadOnly = true;
		this._colStart.Width = 150;
		this._colEnd.DataPropertyName = "amount_loan";
		dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle10.Format = "#,###.##";
		this._colEnd.DefaultCellStyle = dataGridViewCellStyle10;
		this._colEnd.HeaderText = "LOAN AMOUNT";
		this._colEnd.Name = "colEnd";
		this._colEnd.ReadOnly = true;
		this._colEnd.Width = 120;
		this._colInterest.DataPropertyName = "interest";
		dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle11.Format = "N2";
		dataGridViewCellStyle11.NullValue = null;
		this._colInterest.DefaultCellStyle = dataGridViewCellStyle11;
		this._colInterest.HeaderText = "INTEREST";
		this._colInterest.Name = "colInterest";
		this._colInterest.ReadOnly = true;
		this._colAmountPaid.DataPropertyName = "amount_paid";
		dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle12.Format = "#,##0.00";
		this._colAmountPaid.DefaultCellStyle = dataGridViewCellStyle12;
		this._colAmountPaid.HeaderText = "AMOUNT PAID";
		this._colAmountPaid.Name = "colAmountPaid";
		this._colAmountPaid.ReadOnly = true;
		this._colAmountPaid.Width = 120;
		this._colBalance.DataPropertyName = "balance";
		dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle13.Format = "#,##0.00";
		this._colBalance.DefaultCellStyle = dataGridViewCellStyle13;
		this._colBalance.HeaderText = "BALANCE";
		this._colBalance.Name = "colBalance";
		this._colBalance.ReadOnly = true;
		this._colBalance.Width = 120;
		this._colPicturePath.DataPropertyName = "picture_path";
		this._colPicturePath.HeaderText = "PICTURE PATH";
		this._colPicturePath.Name = "colPicturePath";
		this._colPicturePath.ReadOnly = true;
		this._colPicturePath.Visible = false;
		this._colEmployeeCode.DataPropertyName = "employee_code";
		this._colEmployeeCode.HeaderText = "CODE";
		this._colEmployeeCode.Name = "colEmployeeCode";
		this._colEmployeeCode.ReadOnly = true;
		this._colEmployeeCode.Visible = false;
		this._colEmployeeCode.Width = 5;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(1130, 530);
		base.Controls.Add(this._lblTotal);
		base.Controls.Add(this._grdDetail);
		base.Controls.Add(this._lblBalanceData);
		base.Name = "frmRFEmployeeLoanInfo";
		base.Controls.SetChildIndex(this._lblBalanceData, 0);
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this._grdDetail, 0);
		base.Controls.SetChildIndex(this._lblTotal, 0);
		((System.ComponentModel.ISupportInitialize)this._grdDetail).EndInit();
		base.ResumeLayout(false);
	}

	public void GridDelete()
	{
		myDSGrid.Clear();
	}

	public void GridFill()
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[3];
		string text = "";
		text = "SELECT employee_code, 'Company Loan' AS loan_type, form_no, date_granted, '' AS [type], RTRIM(remark) AS reference_no, amount_loan, 0 AS interest, amount_paid, amount_loan - amount_paid AS balance, '' AS picture_path FROM Company_Loan WHERE amount_loan <> amount_paid AND employee_code = " + Conversions.ToString(intPublicEmployeeCode) + " UNION SELECT employee_code, 'Pagibig Loan' AS loan_type, form_no, date_granted, CASE [type] WHEN 'C' THEN 'Calamity Loan' WHEN 'R' THEN 'Regular' WHEN 'P' THEN 'Special Loan' END AS [type], reference_no, amount_loan, interest, amount_paid, (amount_loan + interest) - amount_paid AS balance, RTRIM(picture_path) AS picture_path FROM Pagibig_Loan WHERE (amount_loan + interest) <> amount_paid AND employee_code = " + Conversions.ToString(intPublicEmployeeCode) + " UNION SELECT employee_code, 'SSS Loan' AS loan_type, form_no, date_granted, CASE [type] WHEN 'S' THEN 'Salary Loan' WHEN 'C' THEN 'Calamity Loan' WHEN 'E' THEN 'Educational Loan' WHEN 'M' THEN 'Emergency Loan' WHEN 'I' THEN 'Stock Investment Loan' END AS [type], reference_no, amount_loan, interest, amount_paid, (amount_loan + interest) - amount_paid AS balance, RTRIM(picture_path) AS picture_path FROM SSS_Loan WHERE (amount_loan + interest) <> amount_paid AND employee_code = " + Conversions.ToString(intPublicEmployeeCode);
		myDAGrid = new SqlDataAdapter(text, selectConnection);
		myDAGrid.Fill(myDSGrid, "Employee_Loan");
		array[0] = myDSGrid.Tables[0].Columns["employee_code"];
		array[1] = myDSGrid.Tables[0].Columns["loan_type"];
		array[2] = myDSGrid.Tables[0].Columns["form_no"];
		myDSGrid.Tables[0].PrimaryKey = array;
		grdDetail.DataSource = myDSGrid;
	}

	public override void ProcessOK()
	{
		Close();
	}

	private void frmRFEmployeeLoanInfo_Load(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		string text = "";
		GridDelete();
		GridFill();
		text = "SELECT amount_loan - amount_paid AS balance FROM Company_Loan WHERE amount_loan <> amount_paid AND employee_code = " + Conversions.ToString(intPublicEmployeeCode) + " UNION SELECT (amount_loan + interest) - amount_paid AS balance FROM Pagibig_Loan WHERE (amount_loan + interest) <> amount_paid AND employee_code = " + Conversions.ToString(intPublicEmployeeCode) + " UNION SELECT employee_code, 'SSS Loan' AS loan_type, form_no, entry_date, date_granted, CASE [type] WHEN 'S' THEN 'Salary Loan' WHEN 'C' THEN 'Calamity Loan' WHEN 'E' THEN 'Educational Loan' WHEN 'M' THEN 'Emergency Loan' WHEN 'I' THEN 'Stock Investment Loan' END AS [type], reference_no, amount_loan, interest, amount_paid, (amount_loan + interest) - amount_paid AS balance FROM SSS_Loan WHERE (amount_loan + interest) <> amount_paid AND employee_code = " + Conversions.ToString(intPublicEmployeeCode);
		text = "SELECT employee_code, SUM(balance) AS balance FROM (SELECT employee_code, SUM(amount_loan - amount_paid) AS balance FROM Company_Loan WHERE amount_loan <> amount_paid AND employee_code = " + Conversions.ToString(intPublicEmployeeCode) + " GROUP BY employee_code UNION SELECT employee_code, SUM(amount_loan + interest - amount_paid) AS balance FROM Pagibig_Loan WHERE amount_loan <> amount_paid AND employee_code = " + Conversions.ToString(intPublicEmployeeCode) + " GROUP BY employee_code UNION SELECT employee_code, SUM(amount_loan + interest - amount_paid) AS balance FROM SSS_Loan WHERE amount_loan <> amount_paid AND employee_code = " + Conversions.ToString(intPublicEmployeeCode) + " GROUP BY employee_code) AS Employee_Outstanding GROUP BY employee_code";
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = text;
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			lblBalanceData.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(1)), "#,##0.00");
		}
		else
		{
			lblBalanceData.Text = "0.00";
		}
		sqlDataReader.Close();
		sqlConnection.Close();
	}

	private void grdDetail_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		frmRFEmployeeFileInfo frmRFEmployeeFileInfo2 = new frmRFEmployeeFileInfo();
		if (Operators.CompareString(Strings.Trim(Conversions.ToString(grdDetail[10, e.RowIndex].Value)), "", TextCompare: false) != 0)
		{
			AddOwnedForm(frmRFEmployeeFileInfo2);
			frmRFEmployeeFileInfo2.strPicturePath = Strings.Trim(Conversions.ToString(grdDetail[10, e.RowIndex].Value));
			frmRFEmployeeFileInfo2.ShowDialog();
		}
	}
}
