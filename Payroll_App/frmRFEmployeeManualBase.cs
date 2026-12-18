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
public class frmRFEmployeeManualBase : frmDetail
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpDate")]
	private DateTimePicker _dtpDate;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDate")]
	private Label _lblDate;

	[CompilerGenerated]
	[AccessedThroughProperty("lblManualBase")]
	private Label _lblManualBase;

	[CompilerGenerated]
	[AccessedThroughProperty("grdDetail")]
	private DataGridView _grdDetail;

	[CompilerGenerated]
	[AccessedThroughProperty("txtAmount")]
	private ccTextBox _txtAmount;

	[CompilerGenerated]
	[AccessedThroughProperty("lblAmount")]
	private Label _lblAmount;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlManual")]
	private Panel _pnlManual;

	[CompilerGenerated]
	[AccessedThroughProperty("optNo")]
	private RadioButton _optNo;

	[CompilerGenerated]
	[AccessedThroughProperty("optYes")]
	private RadioButton _optYes;

	[CompilerGenerated]
	[AccessedThroughProperty("colDate")]
	private DataGridViewTextBoxColumn _colDate;

	[CompilerGenerated]
	[AccessedThroughProperty("colAnnualLeaveEntitlement")]
	private DataGridViewTextBoxColumn _colAnnualLeaveEntitlement;

	[CompilerGenerated]
	[AccessedThroughProperty("colAmount")]
	private DataGridViewTextBoxColumn _colAmount;

	[CompilerGenerated]
	[AccessedThroughProperty("colEmployeeCode")]
	private DataGridViewTextBoxColumn _colEmployeeCode;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNote")]
	private Label _lblNote;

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

	internal virtual Label lblManualBase
	{
		[CompilerGenerated]
		get
		{
			return _lblManualBase;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblManualBase = value;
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

	internal virtual ccTextBox txtAmount
	{
		[CompilerGenerated]
		get
		{
			return _txtAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtAmount = value;
		}
	}

	internal virtual Label lblAmount
	{
		[CompilerGenerated]
		get
		{
			return _lblAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblAmount = value;
		}
	}

	internal virtual Panel pnlManual
	{
		[CompilerGenerated]
		get
		{
			return _pnlManual;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlManual = value;
		}
	}

	internal virtual RadioButton optNo
	{
		[CompilerGenerated]
		get
		{
			return _optNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optNo_CheckedChanged;
			RadioButton radioButton = _optNo;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optNo = value;
			radioButton = _optNo;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optYes
	{
		[CompilerGenerated]
		get
		{
			return _optYes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optNo_CheckedChanged;
			RadioButton radioButton = _optYes;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optYes = value;
			radioButton = _optYes;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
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

	internal virtual DataGridViewTextBoxColumn colAnnualLeaveEntitlement
	{
		[CompilerGenerated]
		get
		{
			return _colAnnualLeaveEntitlement;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colAnnualLeaveEntitlement = value;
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

	internal virtual Label lblNote
	{
		[CompilerGenerated]
		get
		{
			return _lblNote;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblNote = value;
		}
	}

	public frmRFEmployeeManualBase()
	{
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Payroll_App.frmRFEmployeeManualBase));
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
		this._lblManualBase = new System.Windows.Forms.Label();
		this._grdDetail = new System.Windows.Forms.DataGridView();
		this._colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colAnnualLeaveEntitlement = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEmployeeCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._txtAmount = new Payroll_App.ccTextBox();
		this._lblAmount = new System.Windows.Forms.Label();
		this._pnlManual = new System.Windows.Forms.Panel();
		this._optNo = new System.Windows.Forms.RadioButton();
		this._optYes = new System.Windows.Forms.RadioButton();
		this._lblNote = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this._grdDetail).BeginInit();
		this._pnlManual.SuspendLayout();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(328, 463);
		this.btnOK.TabIndex = 5;
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(414, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(384, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(366, 25);
		this.btnTitle.Text = "MANUAL BASE";
		this.btnArrowDown.FlatAppearance.BorderSize = 0;
		this.btnArrowDown.Location = new System.Drawing.Point(414, 281);
		this.btnArrowDown.TabIndex = 4;
		this.btnArrowUp.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnArrowUp.BackgroundImage");
		this.btnArrowUp.FlatAppearance.BorderSize = 0;
		this.btnArrowUp.Location = new System.Drawing.Point(414, 251);
		this.btnArrowUp.TabIndex = 3;
		this._dtpDate.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpDate.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpDate.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpDate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpDate.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpDate.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpDate.CustomFormat = "MM/dd/yyyy";
		this._dtpDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpDate.Location = new System.Drawing.Point(15, 92);
		this._dtpDate.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
		this._dtpDate.Name = "dtpDate";
		this._dtpDate.Size = new System.Drawing.Size(93, 23);
		this._dtpDate.TabIndex = 0;
		this._lblDate.BackColor = System.Drawing.Color.Transparent;
		this._lblDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDate.Location = new System.Drawing.Point(15, 65);
		this._lblDate.Name = "lblDate";
		this._lblDate.Size = new System.Drawing.Size(93, 21);
		this._lblDate.TabIndex = 95;
		this._lblDate.Text = "Date";
		this._lblDate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblManualBase.BackColor = System.Drawing.Color.Transparent;
		this._lblManualBase.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblManualBase.Location = new System.Drawing.Point(114, 65);
		this._lblManualBase.Name = "lblManualBase";
		this._lblManualBase.Size = new System.Drawing.Size(119, 21);
		this._lblManualBase.TabIndex = 98;
		this._lblManualBase.Text = "Manual Base";
		this._lblManualBase.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
		this._grdDetail.Columns.AddRange(this._colDate, this._colAnnualLeaveEntitlement, this._colAmount, this._colEmployeeCode);
		this._grdDetail.DataMember = "Employee_Manual_Base";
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
		this._grdDetail.Location = new System.Drawing.Point(12, 120);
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
		this._grdDetail.Size = new System.Drawing.Size(396, 337);
		this._grdDetail.TabIndex = 2;
		this._grdDetail.TabStop = false;
		this._colDate.DataPropertyName = "date";
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle6.Format = "MM/dd/yyyy";
		dataGridViewCellStyle6.NullValue = null;
		this._colDate.DefaultCellStyle = dataGridViewCellStyle6;
		this._colDate.HeaderText = "DATE";
		this._colDate.Name = "colDate";
		this._colDate.ReadOnly = true;
		this._colDate.Width = 98;
		this._colAnnualLeaveEntitlement.DataPropertyName = "manual_base";
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colAnnualLeaveEntitlement.DefaultCellStyle = dataGridViewCellStyle7;
		this._colAnnualLeaveEntitlement.HeaderText = "MANUAL BASE";
		this._colAnnualLeaveEntitlement.Name = "colAnnualLeaveEntitlement";
		this._colAnnualLeaveEntitlement.ReadOnly = true;
		this._colAnnualLeaveEntitlement.Width = 138;
		this._colAmount.DataPropertyName = "amount";
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle8.Format = "N2";
		dataGridViewCellStyle8.NullValue = null;
		this._colAmount.DefaultCellStyle = dataGridViewCellStyle8;
		this._colAmount.HeaderText = "AMOUNT";
		this._colAmount.Name = "colAmount";
		this._colAmount.ReadOnly = true;
		this._colEmployeeCode.DataPropertyName = "employee_code";
		this._colEmployeeCode.HeaderText = "CODE";
		this._colEmployeeCode.Name = "colEmployeeCode";
		this._colEmployeeCode.ReadOnly = true;
		this._colEmployeeCode.Visible = false;
		this._colEmployeeCode.Width = 5;
		this._txtAmount.BackColor = System.Drawing.Color.White;
		this._txtAmount.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtAmount.ForeColor = System.Drawing.Color.Black;
		this._txtAmount.Location = new System.Drawing.Point(239, 91);
		this._txtAmount.MaxLength = 19;
		this._txtAmount.Name = "txtAmount";
		this._txtAmount.Size = new System.Drawing.Size(112, 23);
		this._txtAmount.TabIndex = 1;
		this._txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblAmount.BackColor = System.Drawing.Color.Transparent;
		this._lblAmount.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAmount.Location = new System.Drawing.Point(239, 65);
		this._lblAmount.Name = "lblAmount";
		this._lblAmount.Size = new System.Drawing.Size(112, 21);
		this._lblAmount.TabIndex = 99;
		this._lblAmount.Text = "Amount";
		this._lblAmount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._pnlManual.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlManual.Controls.Add(this._optNo);
		this._pnlManual.Controls.Add(this._optYes);
		this._pnlManual.Location = new System.Drawing.Point(114, 85);
		this._pnlManual.Name = "pnlManual";
		this._pnlManual.Size = new System.Drawing.Size(119, 30);
		this._pnlManual.TabIndex = 100;
		this._optNo.AutoSize = true;
		this._optNo.Checked = true;
		this._optNo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optNo.ForeColor = System.Drawing.Color.Black;
		this._optNo.Location = new System.Drawing.Point(15, 5);
		this._optNo.Name = "optNo";
		this._optNo.Size = new System.Drawing.Size(41, 19);
		this._optNo.TabIndex = 1;
		this._optNo.TabStop = true;
		this._optNo.Text = "No";
		this._optNo.UseVisualStyleBackColor = true;
		this._optYes.AutoSize = true;
		this._optYes.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optYes.ForeColor = System.Drawing.Color.Black;
		this._optYes.Location = new System.Drawing.Point(62, 5);
		this._optYes.Name = "optYes";
		this._optYes.Size = new System.Drawing.Size(43, 19);
		this._optYes.TabIndex = 0;
		this._optYes.Text = "Yes";
		this._optYes.UseVisualStyleBackColor = true;
		this._lblNote.BackColor = System.Drawing.Color.Transparent;
		this._lblNote.Font = new System.Drawing.Font("Tahoma", 6.75f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNote.ForeColor = System.Drawing.Color.Black;
		this._lblNote.Location = new System.Drawing.Point(10, 460);
		this._lblNote.Name = "lblNote";
		this._lblNote.Size = new System.Drawing.Size(302, 28);
		this._lblNote.TabIndex = 125;
		this._lblNote.Text = "Note: If Yes, this will be the basic for computation of SSS & Philhealth";
		this._lblNote.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(450, 500);
		base.Controls.Add(this._lblNote);
		base.Controls.Add(this._pnlManual);
		base.Controls.Add(this._lblAmount);
		base.Controls.Add(this._txtAmount);
		base.Controls.Add(this._grdDetail);
		base.Controls.Add(this._lblManualBase);
		base.Controls.Add(this._lblDate);
		base.Controls.Add(this._dtpDate);
		base.Name = "frmRFEmployeeManualBase";
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this.btnArrowUp, 0);
		base.Controls.SetChildIndex(this.btnArrowDown, 0);
		base.Controls.SetChildIndex(this._dtpDate, 0);
		base.Controls.SetChildIndex(this._lblDate, 0);
		base.Controls.SetChildIndex(this._lblManualBase, 0);
		base.Controls.SetChildIndex(this._grdDetail, 0);
		base.Controls.SetChildIndex(this._txtAmount, 0);
		base.Controls.SetChildIndex(this._lblAmount, 0);
		base.Controls.SetChildIndex(this._pnlManual, 0);
		base.Controls.SetChildIndex(this._lblNote, 0);
		((System.ComponentModel.ISupportInitialize)this._grdDetail).EndInit();
		this._pnlManual.ResumeLayout(false);
		this._pnlManual.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	public void ClearInfo()
	{
		dtpDate.Value = DateAndTime.Now;
		txtAmount.Clear();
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
		myDAGrid = new SqlDataAdapter("SELECT employee_code, date, manual_base, amount FROM Employee_Manual_Base WHERE employee_code = " + Conversions.ToString(intCodeNumber) + " ORDER BY date", selectConnection);
		myDAGrid.Fill(myDSGrid, "Employee_Manual_Base");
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
			int num = myDSGrid.Tables["Employee_Manual_Base"].Rows.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				myDSGrid.Tables["Employee_Manual_Base"].Rows[i][0] = intCode;
			}
		}
	}

	public void FillDatabaseRecord(ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		string[] array = new string[3] { "INSERT INTO Employee_Manual_Base (employee_code, date, manual_base, amount) VALUES (@employee_code, @date, @manual_base, @amount)", "UPDATE Employee_Manual_Base SET manual_base = @manual_base, amount = @amount WHERE employee_code = @employee_code AND date = @date", "DELETE Employee_Manual_Base WHERE employee_code = @employee_code AND date = @date" };
		int num = 0;
		do
		{
			SqlCommand sqlCommand = new SqlCommand(array[num], myConnection, mySQLTransaction);
			sqlCommand.Parameters.Add("@employee_code", SqlDbType.Int, 4, "employee_code");
			sqlCommand.Parameters.Add("@date", SqlDbType.Date, 8, "date");
			sqlCommand.Parameters.Add("@manual_base", SqlDbType.Char, 1, "manual_base");
			sqlCommand.Parameters.Add("@amount", SqlDbType.Money, 8, "amount");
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
			myDAGrid.Update(myDSGrid.GetChanges(), "Employee_Manual_Base");
		}
	}

	public override void RecordIn()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		object[] array = new object[2];
		bool flag = true;
		DataTable dataTable = myDSGrid.Tables["Employee_Manual_Base"];
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = "SELECT * FROM PaySlip INNER JOIN PaySlip_Detail ON PaySlip.payslip_no = PaySlip_Detail.payslip_no WHERE employee_code = " + Conversions.ToString(intPublicEmployeeCode) + " AND '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' <= to_date";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modMessages.IssuedError("Payslip for this employee");
			flag = false;
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		if (flag && optYes.Checked)
		{
			string strFieldName = lblManualBase.Text;
			TextBox o = txtAmount;
			modValidation.NotNumber(strFieldName, ref flag, ref o, blnRequired: true);
			txtAmount = (ccTextBox)o;
		}
		if (!flag)
		{
			return;
		}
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
		if (optYes.Checked)
		{
			dataRow["manual_base"] = "Y";
			dataRow["amount"] = txtAmount.Text.Trim();
		}
		else
		{
			dataRow["manual_base"] = "N";
			dataRow["amount"] = 0;
		}
		dataTable.Rows.Add(dataRow);
		RefreshButton();
		dtpDate.Value = DateAndTime.Now;
		txtAmount.Clear();
		dtpDate.Focus();
	}

	public override void RecordOut()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		object[] array = new object[2];
		DateTime dateTime = Conversions.ToDate(grdDetail[1, grdDetail.CurrentCell.RowIndex].Value);
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = "SELECT * FROM PaySlip INNER JOIN PaySlip_Detail ON PaySlip.payslip_no = PaySlip_Detail.payslip_no WHERE employee_code = " + Conversions.ToString(intPublicEmployeeCode) + " AND '" + Strings.Format(dateTime, "MM/dd/yyyy") + "' <= to_date";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modMessages.IssuedError("Payslip for this employee");
			return;
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		DataTable dataTable = myDSGrid.Tables["Employee_Manual_Base"];
		array[0] = RuntimeHelpers.GetObjectValue(grdDetail[0, grdDetail.CurrentCell.RowIndex].Value);
		array[1] = RuntimeHelpers.GetObjectValue(grdDetail[1, grdDetail.CurrentCell.RowIndex].Value);
		dtpDate.Value = Conversions.ToDate(grdDetail[1, grdDetail.CurrentCell.RowIndex].Value);
		if (Operators.ConditionalCompareObjectEqual(grdDetail[2, grdDetail.CurrentCell.RowIndex].Value, "Y", TextCompare: false))
		{
			optYes.Checked = true;
		}
		else
		{
			optNo.Checked = true;
		}
		txtAmount.Text = Conversions.ToString(grdDetail[3, grdDetail.CurrentCell.RowIndex].Value);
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
	}

	private void optNo_CheckedChanged(object sender, EventArgs e)
	{
		if (optYes.Checked)
		{
			txtAmount.Enabled = true;
			lblAmount.ForeColor = Color.Black;
		}
		else
		{
			txtAmount.Enabled = false;
			txtAmount.Clear();
			lblAmount.ForeColor = Color.Gray;
		}
	}
}
