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
public class frmTSPaymentInfo : frmDialog
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("grdPayment")]
	private DataGridView _grdPayment;

	[CompilerGenerated]
	[AccessedThroughProperty("lblTotal")]
	private Label _lblTotal;

	[CompilerGenerated]
	[AccessedThroughProperty("lblTotalData")]
	private Label _lblTotalData;

	[CompilerGenerated]
	[AccessedThroughProperty("colKind")]
	private DataGridViewTextBoxColumn _colKind;

	[CompilerGenerated]
	[AccessedThroughProperty("colLoanRefCode")]
	private DataGridViewTextBoxColumn _colLoanRefCode;

	[CompilerGenerated]
	[AccessedThroughProperty("colLoanDay")]
	private DataGridViewTextBoxColumn _colLoanDay;

	[CompilerGenerated]
	[AccessedThroughProperty("colPaying")]
	private DataGridViewTextBoxColumn _colPaying;

	public string strFormType;

	public decimal dblFormNo;

	private SqlDataAdapter myDAGrid;

	private DataSet myDSGrid;

	protected virtual DataGridView grdPayment
	{
		[CompilerGenerated]
		get
		{
			return _grdPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grdPayment = value;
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

	internal virtual Label lblTotalData
	{
		[CompilerGenerated]
		get
		{
			return _lblTotalData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblTotalData = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colKind
	{
		[CompilerGenerated]
		get
		{
			return _colKind;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colKind = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colLoanRefCode
	{
		[CompilerGenerated]
		get
		{
			return _colLoanRefCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colLoanRefCode = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colLoanDay
	{
		[CompilerGenerated]
		get
		{
			return _colLoanDay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colLoanDay = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colPaying
	{
		[CompilerGenerated]
		get
		{
			return _colPaying;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colPaying = value;
		}
	}

	public frmTSPaymentInfo()
	{
		Closing += frmTSAvailableQty_Closing;
		KeyDown += frmTSAvailableQty_KeyDown;
		Load += frmTSViewAvailableQty_Load;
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
		this._grdPayment = new System.Windows.Forms.DataGridView();
		this._lblTotal = new System.Windows.Forms.Label();
		this._lblTotalData = new System.Windows.Forms.Label();
		this._colKind = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colLoanRefCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colLoanDay = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colPaying = new System.Windows.Forms.DataGridViewTextBoxColumn();
		((System.ComponentModel.ISupportInitialize)this._grdPayment).BeginInit();
		base.SuspendLayout();
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(434, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(416, 25);
		this.btnTitle.Text = "PAYMENT INFO";
		this._grdPayment.AllowUserToAddRows = false;
		this._grdPayment.AllowUserToDeleteRows = false;
		dataGridViewCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.Color.White;
		this._grdPayment.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
		this._grdPayment.BackgroundColor = System.Drawing.Color.White;
		this._grdPayment.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdPayment.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this._grdPayment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdPayment.Columns.AddRange(this._colKind, this._colLoanRefCode, this._colLoanDay, this._colPaying);
		this._grdPayment.DataMember = "Payment_Loan";
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdPayment.DefaultCellStyle = dataGridViewCellStyle3;
		this._grdPayment.EnableHeadersVisualStyles = false;
		this._grdPayment.GridColor = System.Drawing.Color.White;
		this._grdPayment.Location = new System.Drawing.Point(12, 60);
		this._grdPayment.Name = "grdPayment";
		this._grdPayment.ReadOnly = true;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdPayment.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
		this._grdPayment.RowHeadersVisible = false;
		dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle5.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
		this._grdPayment.RowsDefaultCellStyle = dataGridViewCellStyle5;
		this._grdPayment.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdPayment.Size = new System.Drawing.Size(445, 400);
		this._grdPayment.TabIndex = 130;
		this._grdPayment.TabStop = false;
		this._lblTotal.BackColor = System.Drawing.Color.Transparent;
		this._lblTotal.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblTotal.ForeColor = System.Drawing.Color.Black;
		this._lblTotal.Location = new System.Drawing.Point(241, 470);
		this._lblTotal.Name = "lblTotal";
		this._lblTotal.Size = new System.Drawing.Size(61, 21);
		this._lblTotal.TabIndex = 345;
		this._lblTotal.Text = "Total Paid";
		this._lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblTotalData.BackColor = System.Drawing.Color.White;
		this._lblTotalData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblTotalData.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblTotalData.ForeColor = System.Drawing.Color.Black;
		this._lblTotalData.Location = new System.Drawing.Point(308, 470);
		this._lblTotalData.Name = "lblTotalData";
		this._lblTotalData.Size = new System.Drawing.Size(120, 21);
		this._lblTotalData.TabIndex = 344;
		this._lblTotalData.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this._colKind.DataPropertyName = "kind";
		this._colKind.HeaderText = "KIND";
		this._colKind.Name = "colKind";
		this._colKind.ReadOnly = true;
		this._colLoanRefCode.DataPropertyName = "ref_code";
		this._colLoanRefCode.HeaderText = "REF CODE";
		this._colLoanRefCode.Name = "colLoanRefCode";
		this._colLoanRefCode.ReadOnly = true;
		this._colLoanDay.DataPropertyName = "date_day";
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle6.Format = "MM/dd/yyyy";
		this._colLoanDay.DefaultCellStyle = dataGridViewCellStyle6;
		this._colLoanDay.HeaderText = "DAY";
		this._colLoanDay.Name = "colLoanDay";
		this._colLoanDay.ReadOnly = true;
		this._colLoanDay.Width = 95;
		this._colPaying.DataPropertyName = "amount";
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle7.Format = "#,##0.00";
		this._colPaying.DefaultCellStyle = dataGridViewCellStyle7;
		this._colPaying.HeaderText = "AMOUNT PAID";
		this._colPaying.Name = "colPaying";
		this._colPaying.ReadOnly = true;
		this._colPaying.Width = 120;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(470, 500);
		base.Controls.Add(this._lblTotal);
		base.Controls.Add(this._lblTotalData);
		base.Controls.Add(this._grdPayment);
		base.Name = "frmTSPaymentInfo";
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this._grdPayment, 0);
		base.Controls.SetChildIndex(this._lblTotalData, 0);
		base.Controls.SetChildIndex(this._lblTotal, 0);
		((System.ComponentModel.ISupportInitialize)this._grdPayment).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	public void GridFill(string strType, decimal dblCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[2];
		switch (strType)
		{
		case "C":
			myDAGrid = new SqlDataAdapter("SELECT 'Company Loan' AS kind, ref_code, date_day, amount FROM Payroll_Loan WHERE loan_type = 'C' AND form_no = " + Conversions.ToString(dblCodeNumber), selectConnection);
			break;
		case "P":
			myDAGrid = new SqlDataAdapter("SELECT 'Pagibig Loan' AS kind, ref_code, date_day, amount FROM Payroll_Loan WHERE loan_type = 'P' AND form_no = " + Conversions.ToString(dblCodeNumber), selectConnection);
			break;
		case "S":
			myDAGrid = new SqlDataAdapter("SELECT 'SSS Loan' AS kind, ref_code, date_day, amount FROM Payroll_Loan WHERE loan_type = 'S' AND form_no = " + Conversions.ToString(dblCodeNumber), selectConnection);
			break;
		}
		myDAGrid.Fill(myDSGrid, "Payment_Loan");
		array[0] = myDSGrid.Tables[0].Columns["type"];
		array[1] = myDSGrid.Tables[0].Columns["ref_code"];
		myDSGrid.Tables[0].PrimaryKey = array;
		grdPayment.DataSource = myDSGrid;
	}

	private void frmTSAvailableQty_Closing(object sender, CancelEventArgs e)
	{
		e.Cancel = true;
		Visible = false;
	}

	private void frmTSAvailableQty_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmTSViewAvailableQty_Load(object sender, EventArgs e)
	{
		GridFill(strFormType, dblFormNo);
		DataGridView o = grdPayment;
		decimal num = modFunctions.CheckTotalAmount(ref o, 3);
		grdPayment = o;
		decimal num2 = num;
		lblTotalData.Text = Strings.Format(num2, "#,##0.00");
	}
}
