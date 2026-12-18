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
public class frmRFEmployeeIssuedItemInfo : frmDialogOK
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
	[AccessedThroughProperty("colFormNo")]
	private DataGridViewTextBoxColumn _colFormNo;

	[CompilerGenerated]
	[AccessedThroughProperty("colDate")]
	private DataGridViewTextBoxColumn _colDate;

	[CompilerGenerated]
	[AccessedThroughProperty("colType")]
	private DataGridViewTextBoxColumn _colType;

	[CompilerGenerated]
	[AccessedThroughProperty("colUnit")]
	private DataGridViewTextBoxColumn _colUnit;

	[CompilerGenerated]
	[AccessedThroughProperty("colQty")]
	private DataGridViewTextBoxColumn _colQty;

	[CompilerGenerated]
	[AccessedThroughProperty("colCost")]
	private DataGridViewTextBoxColumn _colCost;

	[CompilerGenerated]
	[AccessedThroughProperty("colAmount")]
	private DataGridViewTextBoxColumn _colAmount;

	[CompilerGenerated]
	[AccessedThroughProperty("colRemark")]
	private DataGridViewTextBoxColumn _colRemark;

	[CompilerGenerated]
	[AccessedThroughProperty("colItemCode")]
	private DataGridViewTextBoxColumn _colItemCode;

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

	internal virtual DataGridViewTextBoxColumn colUnit
	{
		[CompilerGenerated]
		get
		{
			return _colUnit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colUnit = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colQty
	{
		[CompilerGenerated]
		get
		{
			return _colQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colQty = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colCost
	{
		[CompilerGenerated]
		get
		{
			return _colCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colCost = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colAmount
	{
		[CompilerGenerated]
		get
		{
			return _colAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colAmount = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colRemark
	{
		[CompilerGenerated]
		get
		{
			return _colRemark;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colRemark = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colItemCode
	{
		[CompilerGenerated]
		get
		{
			return _colItemCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colItemCode = value;
		}
	}

	public frmRFEmployeeIssuedItemInfo()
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
		this._colFormNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colType = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colRemark = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colItemCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		((System.ComponentModel.ISupportInitialize)this._grdDetail).BeginInit();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(928, 493);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(984, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(954, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(936, 25);
		this.btnTitle.Text = " ISSUED ITEM INFO";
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
		this._grdDetail.Columns.AddRange(this._colFormNo, this._colDate, this._colType, this._colUnit, this._colQty, this._colCost, this._colAmount, this._colRemark, this._colItemCode);
		this._grdDetail.DataMember = "Employee_Issued_Item";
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
		this._grdDetail.Size = new System.Drawing.Size(996, 376);
		this._grdDetail.TabIndex = 76;
		this._grdDetail.TabStop = false;
		this._lblBalanceData.BackColor = System.Drawing.Color.White;
		this._lblBalanceData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblBalanceData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblBalanceData.ForeColor = System.Drawing.Color.Black;
		this._lblBalanceData.Location = new System.Drawing.Point(637, 454);
		this._lblBalanceData.Name = "lblBalanceData";
		this._lblBalanceData.Size = new System.Drawing.Size(131, 23);
		this._lblBalanceData.TabIndex = 407;
		this._lblBalanceData.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this._lblTotal.BackColor = System.Drawing.Color.Transparent;
		this._lblTotal.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblTotal.ForeColor = System.Drawing.Color.Black;
		this._lblTotal.Location = new System.Drawing.Point(551, 454);
		this._lblTotal.Name = "lblTotal";
		this._lblTotal.Size = new System.Drawing.Size(80, 23);
		this._lblTotal.TabIndex = 408;
		this._lblTotal.Text = "Total Balance";
		this._lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._colFormNo.DataPropertyName = "form_no";
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		this._colFormNo.DefaultCellStyle = dataGridViewCellStyle6;
		this._colFormNo.HeaderText = "FORM NO.";
		this._colFormNo.Name = "colFormNo";
		this._colFormNo.ReadOnly = true;
		this._colFormNo.Width = 90;
		this._colDate.DataPropertyName = "date";
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle7.Format = "d";
		dataGridViewCellStyle7.NullValue = null;
		this._colDate.DefaultCellStyle = dataGridViewCellStyle7;
		this._colDate.HeaderText = "DATE";
		this._colDate.Name = "colDate";
		this._colDate.ReadOnly = true;
		this._colDate.Width = 90;
		this._colType.DataPropertyName = "item_name";
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		this._colType.DefaultCellStyle = dataGridViewCellStyle8;
		this._colType.HeaderText = "ITEM";
		this._colType.Name = "colType";
		this._colType.ReadOnly = true;
		this._colType.Width = 220;
		this._colUnit.DataPropertyName = "unit_measure";
		dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colUnit.DefaultCellStyle = dataGridViewCellStyle9;
		this._colUnit.HeaderText = "UNIT";
		this._colUnit.Name = "colUnit";
		this._colUnit.ReadOnly = true;
		this._colUnit.Width = 60;
		this._colQty.DataPropertyName = "qty";
		dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle10.Format = "N2";
		dataGridViewCellStyle10.NullValue = null;
		this._colQty.DefaultCellStyle = dataGridViewCellStyle10;
		this._colQty.HeaderText = "QTY";
		this._colQty.Name = "colQty";
		this._colQty.ReadOnly = true;
		this._colCost.DataPropertyName = "cost";
		dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle11.Format = "#,##0.00";
		this._colCost.DefaultCellStyle = dataGridViewCellStyle11;
		this._colCost.HeaderText = "COST";
		this._colCost.Name = "colCost";
		this._colCost.ReadOnly = true;
		this._colAmount.DataPropertyName = "amount";
		dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle12.Format = "N2";
		dataGridViewCellStyle12.NullValue = null;
		this._colAmount.DefaultCellStyle = dataGridViewCellStyle12;
		this._colAmount.HeaderText = "AMOUNT";
		this._colAmount.Name = "colAmount";
		this._colAmount.ReadOnly = true;
		this._colRemark.DataPropertyName = "remark";
		dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle13.NullValue = null;
		this._colRemark.DefaultCellStyle = dataGridViewCellStyle13;
		this._colRemark.HeaderText = "REMARK";
		this._colRemark.Name = "colRemark";
		this._colRemark.ReadOnly = true;
		this._colRemark.Width = 200;
		this._colItemCode.DataPropertyName = "item_code";
		this._colItemCode.HeaderText = "CODE";
		this._colItemCode.Name = "colItemCode";
		this._colItemCode.ReadOnly = true;
		this._colItemCode.Visible = false;
		this._colItemCode.Width = 5;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(1024, 530);
		base.Controls.Add(this._lblTotal);
		base.Controls.Add(this._grdDetail);
		base.Controls.Add(this._lblBalanceData);
		base.Name = "frmRFEmployeeIssuedItemInfo";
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
		DataColumn[] array = new DataColumn[2];
		string text = "";
		text = "SELECT Issue_Item.form_no, [date], item_code, Item.name AS item_name, Item.unit_measure, Issue_Item_Detail.qty, Issue_Item_Detail.cost, Issue_Item_Detail.amount, Issue_Item_Detail.remark  FROM Issue_Item INNER JOIN Issue_Item_Detail ON Issue_Item.form_no = Issue_Item_Detail.form_no INNER JOIN Item ON Issue_Item_Detail.item_code = Item.code WHERE state = 0 AND employee_code = " + Conversions.ToString(intPublicEmployeeCode);
		myDAGrid = new SqlDataAdapter(text, selectConnection);
		myDAGrid.Fill(myDSGrid, "Employee_Issued_Item");
		array[0] = myDSGrid.Tables[0].Columns["form_no"];
		array[1] = myDSGrid.Tables[0].Columns["item_code"];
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
		text = "SELECT SUM(amount) FROM Issue_Item INNER JOIN Issue_Item_Detail ON Issue_Item.form_no = Issue_Item_Detail.form_no WHERE state = 0 AND employee_code = " + Conversions.ToString(intPublicEmployeeCode) + " GROUP BY employee_code";
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = text;
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			lblBalanceData.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)), "#,##0.00");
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
		frmRPViewerForm frmRPViewerForm2 = new frmRPViewerForm();
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		blnPass = true;
		Enabled = false;
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = Conversions.ToString(Operators.ConcatenateObject("SELECT state FROM Issue_Item WHERE form_no = ", grdDetail[0, e.RowIndex].Value));
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (!sqlDataReader.Read())
		{
			blnPass = false;
		}
		else
		{
			if (Operators.ConditionalCompareObjectEqual(sqlDataReader.GetValue(0), 1, TextCompare: false))
			{
				frmRPViewerForm2.strReportVoid = "VOID";
			}
			else
			{
				frmRPViewerForm2.strReportVoid = "";
			}
			blnPass = true;
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		if (blnPass)
		{
			AddOwnedForm(frmRPViewerForm2);
			frmRPViewerForm2.strReportArraySql[0] = Conversions.ToString(Operators.ConcatenateObject("SELECT form_no, date, RTRIM(Employee.last_name) + ', ' + RTRIM(Employee.first_name) + ' ' + RTRIM(Employee.middle_name) + ' ' + RTRIM(Employee.suffix) AS employee_name, RTRIM(remark) AS remark, total_amount, CASE state WHEN 0 THEN '' WHEN 1 THEN '' END AS state, RTRIM([User].alias) AS encoded_by FROM Issue_Item INNER JOIN Employee ON Issue_Item.employee_code = Employee.code INNER JOIN [User] ON Issue_Item.encoded_by = [User].code WHERE form_no = ", grdDetail[0, e.RowIndex].Value));
			frmRPViewerForm2.strReportArrayTable[0] = "Issue_Item";
			frmRPViewerForm2.strReportArraySql[1] = Conversions.ToString(Operators.ConcatenateObject("SELECT form_no, item_code, Item.name AS item_name, unit_measure, qty, Issue_Item_Detail.cost, amount, remark FROM Item INNER JOIN Issue_Item_Detail ON Item.code = Issue_Item_Detail.item_code WHERE form_no = ", grdDetail[0, e.RowIndex].Value));
			frmRPViewerForm2.strReportArrayTable[1] = "Issue_Item_Detail";
			frmRPViewerForm2.dblReportArrayNumber = 1m;
			frmRPViewerForm2.strReportForm = "FormIssueItem";
			frmRPViewerForm2.blnNeedRunSQL = true;
			frmRPViewerForm2.ProcessReport();
			frmRPViewerForm2.ShowDialog();
			Enabled = true;
		}
		else
		{
			Enabled = true;
			modMessages.NoRecordInfo();
		}
	}
}
