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
public class frmTSPayrollIssuedPayslipInfo : frmDialogOK
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("grdIssuedPayslip")]
	private DataGridView _grdIssuedPayslip;

	[CompilerGenerated]
	[AccessedThroughProperty("lblYearData")]
	private Label _lblYearData;

	[CompilerGenerated]
	[AccessedThroughProperty("colType")]
	private DataGridViewTextBoxColumn _colType;

	[CompilerGenerated]
	[AccessedThroughProperty("colPayslipNo")]
	private DataGridViewTextBoxColumn _colPayslipNo;

	[CompilerGenerated]
	[AccessedThroughProperty("colFromDate")]
	private DataGridViewTextBoxColumn _colFromDate;

	[CompilerGenerated]
	[AccessedThroughProperty("colToDate")]
	private DataGridViewTextBoxColumn _colToDate;

	private SqlDataAdapter myMonthDAGrid;

	private DataSet myMonthDSGrid;

	public string strEmploymentStatus;

	public int intPublicEmployeeCode;

	public DateTime datGlobeBeginSelection;

	public DateTime datGlobeEndSelection;

	protected virtual DataGridView grdIssuedPayslip
	{
		[CompilerGenerated]
		get
		{
			return _grdIssuedPayslip;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grdIssuedPayslip = value;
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

	internal virtual DataGridViewTextBoxColumn colPayslipNo
	{
		[CompilerGenerated]
		get
		{
			return _colPayslipNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colPayslipNo = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colFromDate
	{
		[CompilerGenerated]
		get
		{
			return _colFromDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colFromDate = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colToDate
	{
		[CompilerGenerated]
		get
		{
			return _colToDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colToDate = value;
		}
	}

	public frmTSPayrollIssuedPayslipInfo()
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
		this._grdIssuedPayslip = new System.Windows.Forms.DataGridView();
		this._lblYearData = new System.Windows.Forms.Label();
		this._colType = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colPayslipNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colFromDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colToDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
		((System.ComponentModel.ISupportInitialize)this._grdIssuedPayslip).BeginInit();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(346, 393);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(402, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(372, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(354, 25);
		this.btnTitle.Text = " ISSUED PAYSLIP INFO";
		this._grdIssuedPayslip.AllowUserToAddRows = false;
		this._grdIssuedPayslip.AllowUserToDeleteRows = false;
		dataGridViewCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.Color.White;
		this._grdIssuedPayslip.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
		this._grdIssuedPayslip.BackgroundColor = System.Drawing.Color.White;
		this._grdIssuedPayslip.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdIssuedPayslip.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this._grdIssuedPayslip.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdIssuedPayslip.Columns.AddRange(this._colType, this._colPayslipNo, this._colFromDate, this._colToDate);
		this._grdIssuedPayslip.DataMember = "Issued_Payslip";
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdIssuedPayslip.DefaultCellStyle = dataGridViewCellStyle3;
		this._grdIssuedPayslip.EnableHeadersVisualStyles = false;
		this._grdIssuedPayslip.GridColor = System.Drawing.Color.White;
		this._grdIssuedPayslip.Location = new System.Drawing.Point(12, 96);
		this._grdIssuedPayslip.Name = "grdIssuedPayslip";
		this._grdIssuedPayslip.ReadOnly = true;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdIssuedPayslip.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
		this._grdIssuedPayslip.RowHeadersVisible = false;
		dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle5.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
		this._grdIssuedPayslip.RowsDefaultCellStyle = dataGridViewCellStyle5;
		this._grdIssuedPayslip.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdIssuedPayslip.Size = new System.Drawing.Size(414, 293);
		this._grdIssuedPayslip.TabIndex = 0;
		this._grdIssuedPayslip.TabStop = false;
		this._lblYearData.BackColor = System.Drawing.Color.White;
		this._lblYearData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblYearData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblYearData.ForeColor = System.Drawing.Color.Black;
		this._lblYearData.Location = new System.Drawing.Point(12, 65);
		this._lblYearData.Name = "lblYearData";
		this._lblYearData.Size = new System.Drawing.Size(414, 23);
		this._lblYearData.TabIndex = 108;
		this._lblYearData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._colType.DataPropertyName = "type";
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colType.DefaultCellStyle = dataGridViewCellStyle6;
		this._colType.HeaderText = "TYPE";
		this._colType.Name = "colType";
		this._colType.ReadOnly = true;
		this._colPayslipNo.DataPropertyName = "payslip_no";
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		this._colPayslipNo.DefaultCellStyle = dataGridViewCellStyle7;
		this._colPayslipNo.HeaderText = "PAYSLIP NO";
		this._colPayslipNo.Name = "colPayslipNo";
		this._colPayslipNo.ReadOnly = true;
		this._colPayslipNo.Width = 110;
		this._colFromDate.DataPropertyName = "from_date";
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle8.Format = "d";
		dataGridViewCellStyle8.NullValue = null;
		this._colFromDate.DefaultCellStyle = dataGridViewCellStyle8;
		this._colFromDate.HeaderText = "FROM";
		this._colFromDate.Name = "colFromDate";
		this._colFromDate.ReadOnly = true;
		this._colFromDate.Width = 90;
		this._colToDate.DataPropertyName = "to_date";
		dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle9.Format = "d";
		dataGridViewCellStyle9.NullValue = null;
		this._colToDate.DefaultCellStyle = dataGridViewCellStyle9;
		this._colToDate.HeaderText = "TO";
		this._colToDate.Name = "colToDate";
		this._colToDate.ReadOnly = true;
		this._colToDate.Width = 90;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(438, 430);
		base.Controls.Add(this._lblYearData);
		base.Controls.Add(this._grdIssuedPayslip);
		base.Name = "frmTSPayrollIssuedPayslipInfo";
		base.Controls.SetChildIndex(this._grdIssuedPayslip, 0);
		base.Controls.SetChildIndex(this._lblYearData, 0);
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		((System.ComponentModel.ISupportInitialize)this._grdIssuedPayslip).EndInit();
		base.ResumeLayout(false);
	}

	private void MonthFill(double dblCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[1];
		if (Operators.CompareString(strEmploymentStatus, "O", TextCompare: false) == 0)
		{
			myMonthDAGrid = new SqlDataAdapter("SELECT 'Ordinary' AS type, payslip_no, from_date, to_date FROM Payslip WHERE '" + Conversions.ToString(datGlobeBeginSelection) + "' <= to_date  AND '" + Conversions.ToString(datGlobeEndSelection) + "' >= from_date AND payslip_no IN (SELECT payslip_no FROM PaySlip_Detail WHERE employee_code = " + Conversions.ToString(intPublicEmployeeCode) + ")  UNION SELECT '13th' AS type, payslip_no, from_date, to_date FROM Payslip_13th WHERE '" + Conversions.ToString(datGlobeBeginSelection) + "' <= to_date  AND '" + Conversions.ToString(datGlobeEndSelection) + "' >= from_date  UNION SELECT 'SIL' AS type, payslip_no, from_date, to_date FROM Payslip_SIL WHERE '" + Conversions.ToString(datGlobeBeginSelection) + "' <= to_date  AND '" + Conversions.ToString(datGlobeEndSelection) + "' >= from_date ", selectConnection);
		}
		else
		{
			myMonthDAGrid = new SqlDataAdapter("SELECT 'Ordinary' AS type, payslip_no, from_date, to_date FROM Off_Payslip WHERE '" + Conversions.ToString(datGlobeBeginSelection) + "' <= to_date  AND '" + Conversions.ToString(datGlobeEndSelection) + "' >= from_date AND payslip_no IN (SELECT payslip_no FROM Off_PaySlip_Detail WHERE employee_code = " + Conversions.ToString(intPublicEmployeeCode) + ")  UNION SELECT '13th' AS type, payslip_no, from_date, to_date FROM Off_Payslip_13th WHERE '" + Conversions.ToString(datGlobeBeginSelection) + "' <= to_date  AND '" + Conversions.ToString(datGlobeEndSelection) + "' >= from_date  UNION SELECT 'SIL' AS type, payslip_no, from_date, to_date FROM Off_Payslip_SIL WHERE '" + Conversions.ToString(datGlobeBeginSelection) + "' <= to_date  AND '" + Conversions.ToString(datGlobeEndSelection) + "' >= from_date ", selectConnection);
		}
		myMonthDAGrid.Fill(myMonthDSGrid, "Issued_Payslip");
		array[0] = myMonthDSGrid.Tables[0].Columns["payslip_no"];
		myMonthDSGrid.Tables[0].PrimaryKey = array;
	}

	private void MonthGridDelete()
	{
		myMonthDSGrid.Clear();
	}

	public override void ProcessOK()
	{
		Close();
	}

	private void frmTSPayrollPostingEmployee_Load(object sender, EventArgs e)
	{
		lblYearData.Text = Strings.Format(datGlobeBeginSelection, "MM/dd/yyyy") + " - " + Strings.Format(datGlobeEndSelection, "MM/dd/yyyy");
		MonthGridDelete();
		MonthFill(0.0);
		grdIssuedPayslip.DataSource = myMonthDSGrid;
	}
}
