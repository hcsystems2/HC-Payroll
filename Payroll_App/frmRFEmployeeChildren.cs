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
public class frmRFEmployeeChildren : frmDetail
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpBirthdate")]
	private DateTimePicker _dtpBirthdate;

	[CompilerGenerated]
	[AccessedThroughProperty("lblBirthdate")]
	private Label _lblBirthdate;

	[CompilerGenerated]
	[AccessedThroughProperty("grdDetail")]
	private DataGridView _grdDetail;

	[CompilerGenerated]
	[AccessedThroughProperty("txtStart")]
	private ccTextBox _txtStart;

	[CompilerGenerated]
	[AccessedThroughProperty("lblStart")]
	private Label _lblStart;

	[CompilerGenerated]
	[AccessedThroughProperty("lblEnd")]
	private Label _lblEnd;

	[CompilerGenerated]
	[AccessedThroughProperty("txtEnd")]
	private ccTextBox _txtEnd;

	[CompilerGenerated]
	[AccessedThroughProperty("txtChildren")]
	private ccTextBox _txtChildren;

	[CompilerGenerated]
	[AccessedThroughProperty("lblChildrenName")]
	private Label _lblChildrenName;

	[CompilerGenerated]
	[AccessedThroughProperty("colChildren")]
	private DataGridViewTextBoxColumn _colChildren;

	[CompilerGenerated]
	[AccessedThroughProperty("colDate")]
	private DataGridViewTextBoxColumn _colDate;

	[CompilerGenerated]
	[AccessedThroughProperty("colStart")]
	private DataGridViewTextBoxColumn _colStart;

	[CompilerGenerated]
	[AccessedThroughProperty("colEnd")]
	private DataGridViewTextBoxColumn _colEnd;

	[CompilerGenerated]
	[AccessedThroughProperty("colEmployeeCode")]
	private DataGridViewTextBoxColumn _colEmployeeCode;

	[CompilerGenerated]
	[AccessedThroughProperty("lblYear")]
	private Label _lblYear;

	public int intPublicEmployeeCode;

	public SqlDataAdapter myDAGrid;

	public DataSet myDSGrid;

	private bool blnPass;

	internal virtual DateTimePicker dtpBirthdate
	{
		[CompilerGenerated]
		get
		{
			return _dtpBirthdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_dtpBirthdate = value;
		}
	}

	internal virtual Label lblBirthdate
	{
		[CompilerGenerated]
		get
		{
			return _lblBirthdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblBirthdate = value;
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

	internal virtual ccTextBox txtStart
	{
		[CompilerGenerated]
		get
		{
			return _txtStart;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtStart = value;
		}
	}

	internal virtual Label lblStart
	{
		[CompilerGenerated]
		get
		{
			return _lblStart;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblStart = value;
		}
	}

	internal virtual Label lblEnd
	{
		[CompilerGenerated]
		get
		{
			return _lblEnd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblEnd = value;
		}
	}

	internal virtual ccTextBox txtEnd
	{
		[CompilerGenerated]
		get
		{
			return _txtEnd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtEnd = value;
		}
	}

	internal virtual ccTextBox txtChildren
	{
		[CompilerGenerated]
		get
		{
			return _txtChildren;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtChildren = value;
		}
	}

	internal virtual Label lblChildrenName
	{
		[CompilerGenerated]
		get
		{
			return _lblChildrenName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblChildrenName = value;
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

	public frmRFEmployeeChildren()
	{
		Load += frmRFEmployeeChildren_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Payroll_App.frmRFEmployeeChildren));
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
		this._dtpBirthdate = new System.Windows.Forms.DateTimePicker();
		this._lblBirthdate = new System.Windows.Forms.Label();
		this._grdDetail = new System.Windows.Forms.DataGridView();
		this._colChildren = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colStart = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEnd = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEmployeeCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._txtStart = new Payroll_App.ccTextBox();
		this._lblStart = new System.Windows.Forms.Label();
		this._lblEnd = new System.Windows.Forms.Label();
		this._txtEnd = new Payroll_App.ccTextBox();
		this._txtChildren = new Payroll_App.ccTextBox();
		this._lblChildrenName = new System.Windows.Forms.Label();
		this._lblYear = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this._grdDetail).BeginInit();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(448, 313);
		this.btnOK.TabIndex = 6;
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(536, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(506, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(488, 25);
		this.btnTitle.Text = "CHILDREN";
		this.btnArrowDown.FlatAppearance.BorderSize = 0;
		this.btnArrowDown.Location = new System.Drawing.Point(534, 184);
		this.btnArrowDown.TabIndex = 5;
		this.btnArrowUp.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnArrowUp.BackgroundImage");
		this.btnArrowUp.FlatAppearance.BorderSize = 0;
		this.btnArrowUp.Location = new System.Drawing.Point(534, 154);
		this.btnArrowUp.TabIndex = 4;
		this._dtpBirthdate.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpBirthdate.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpBirthdate.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpBirthdate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpBirthdate.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpBirthdate.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpBirthdate.CustomFormat = "MM/dd/yyyy";
		this._dtpBirthdate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpBirthdate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpBirthdate.Location = new System.Drawing.Point(221, 92);
		this._dtpBirthdate.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
		this._dtpBirthdate.Name = "dtpBirthdate";
		this._dtpBirthdate.Size = new System.Drawing.Size(95, 23);
		this._dtpBirthdate.TabIndex = 1;
		this._lblBirthdate.BackColor = System.Drawing.Color.Transparent;
		this._lblBirthdate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblBirthdate.Location = new System.Drawing.Point(221, 73);
		this._lblBirthdate.Name = "lblBirthdate";
		this._lblBirthdate.Size = new System.Drawing.Size(95, 16);
		this._lblBirthdate.TabIndex = 95;
		this._lblBirthdate.Text = "Birthdate";
		this._lblBirthdate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
		this._grdDetail.Columns.AddRange(this._colChildren, this._colDate, this._colStart, this._colEnd, this._colEmployeeCode);
		this._grdDetail.DataMember = "Employee_Children";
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
		this._grdDetail.Size = new System.Drawing.Size(516, 186);
		this._grdDetail.TabIndex = 3;
		this._grdDetail.TabStop = false;
		this._colChildren.DataPropertyName = "children";
		this._colChildren.HeaderText = "CHILDREN";
		this._colChildren.Name = "colChildren";
		this._colChildren.ReadOnly = true;
		this._colChildren.Width = 205;
		this._colDate.DataPropertyName = "birthdate";
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle6.Format = "d";
		dataGridViewCellStyle6.NullValue = null;
		this._colDate.DefaultCellStyle = dataGridViewCellStyle6;
		this._colDate.HeaderText = "BIRTHDATE";
		this._colDate.Name = "colDate";
		this._colDate.ReadOnly = true;
		this._colStart.DataPropertyName = "start_year";
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle7.NullValue = null;
		this._colStart.DefaultCellStyle = dataGridViewCellStyle7;
		this._colStart.HeaderText = "START";
		this._colStart.Name = "colStart";
		this._colStart.ReadOnly = true;
		this._colStart.Width = 80;
		this._colEnd.DataPropertyName = "end_year";
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colEnd.DefaultCellStyle = dataGridViewCellStyle8;
		this._colEnd.HeaderText = "END";
		this._colEnd.Name = "colEnd";
		this._colEnd.ReadOnly = true;
		this._colEnd.Width = 80;
		this._colEmployeeCode.DataPropertyName = "employee_code";
		this._colEmployeeCode.HeaderText = "CODE";
		this._colEmployeeCode.Name = "colEmployeeCode";
		this._colEmployeeCode.ReadOnly = true;
		this._colEmployeeCode.Visible = false;
		this._colEmployeeCode.Width = 5;
		this._txtStart.BackColor = System.Drawing.Color.White;
		this._txtStart.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtStart.ForeColor = System.Drawing.Color.Black;
		this._txtStart.Location = new System.Drawing.Point(322, 92);
		this._txtStart.MaxLength = 19;
		this._txtStart.Name = "txtStart";
		this._txtStart.Size = new System.Drawing.Size(75, 23);
		this._txtStart.TabIndex = 2;
		this._txtStart.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblStart.BackColor = System.Drawing.Color.Transparent;
		this._lblStart.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblStart.Location = new System.Drawing.Point(322, 73);
		this._lblStart.Name = "lblStart";
		this._lblStart.Size = new System.Drawing.Size(75, 16);
		this._lblStart.TabIndex = 105;
		this._lblStart.Text = "Start";
		this._lblStart.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblEnd.BackColor = System.Drawing.Color.Transparent;
		this._lblEnd.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblEnd.Location = new System.Drawing.Point(403, 73);
		this._lblEnd.Name = "lblEnd";
		this._lblEnd.Size = new System.Drawing.Size(75, 16);
		this._lblEnd.TabIndex = 106;
		this._lblEnd.Text = "End";
		this._lblEnd.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._txtEnd.BackColor = System.Drawing.Color.White;
		this._txtEnd.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtEnd.ForeColor = System.Drawing.Color.Black;
		this._txtEnd.Location = new System.Drawing.Point(403, 92);
		this._txtEnd.MaxLength = 19;
		this._txtEnd.Name = "txtEnd";
		this._txtEnd.Size = new System.Drawing.Size(75, 23);
		this._txtEnd.TabIndex = 3;
		this._txtEnd.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtChildren.BackColor = System.Drawing.Color.White;
		this._txtChildren.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtChildren.ForeColor = System.Drawing.Color.Black;
		this._txtChildren.Location = new System.Drawing.Point(15, 92);
		this._txtChildren.MaxLength = 40;
		this._txtChildren.Name = "txtChildren";
		this._txtChildren.Size = new System.Drawing.Size(200, 23);
		this._txtChildren.TabIndex = 0;
		this._lblChildrenName.BackColor = System.Drawing.Color.Transparent;
		this._lblChildrenName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblChildrenName.Location = new System.Drawing.Point(15, 73);
		this._lblChildrenName.Name = "lblChildrenName";
		this._lblChildrenName.Size = new System.Drawing.Size(200, 16);
		this._lblChildrenName.TabIndex = 109;
		this._lblChildrenName.Text = "Children Name";
		this._lblChildrenName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblYear.BackColor = System.Drawing.Color.Transparent;
		this._lblYear.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblYear.Location = new System.Drawing.Point(322, 57);
		this._lblYear.Name = "lblYear";
		this._lblYear.Size = new System.Drawing.Size(156, 16);
		this._lblYear.TabIndex = 110;
		this._lblYear.Text = "Year";
		this._lblYear.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(572, 350);
		base.Controls.Add(this._lblYear);
		base.Controls.Add(this._lblChildrenName);
		base.Controls.Add(this._txtEnd);
		base.Controls.Add(this._lblEnd);
		base.Controls.Add(this._lblStart);
		base.Controls.Add(this._txtStart);
		base.Controls.Add(this._grdDetail);
		base.Controls.Add(this._lblBirthdate);
		base.Controls.Add(this._dtpBirthdate);
		base.Controls.Add(this._txtChildren);
		base.Name = "frmRFEmployeeChildren";
		base.Controls.SetChildIndex(this._txtChildren, 0);
		base.Controls.SetChildIndex(this._dtpBirthdate, 0);
		base.Controls.SetChildIndex(this._lblBirthdate, 0);
		base.Controls.SetChildIndex(this._grdDetail, 0);
		base.Controls.SetChildIndex(this._txtStart, 0);
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this.btnArrowUp, 0);
		base.Controls.SetChildIndex(this.btnArrowDown, 0);
		base.Controls.SetChildIndex(this._lblStart, 0);
		base.Controls.SetChildIndex(this._lblEnd, 0);
		base.Controls.SetChildIndex(this._txtEnd, 0);
		base.Controls.SetChildIndex(this._lblChildrenName, 0);
		base.Controls.SetChildIndex(this._lblYear, 0);
		((System.ComponentModel.ISupportInitialize)this._grdDetail).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	public void ClearInfo()
	{
		txtChildren.Clear();
		dtpBirthdate.Value = DateAndTime.Now;
		txtStart.Clear();
		txtEnd.Clear();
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
		myDAGrid = new SqlDataAdapter("SELECT employee_code, children, birthdate, start_year, end_year FROM Employee_Children WHERE employee_code = " + Conversions.ToString(intCodeNumber) + " ORDER BY birthdate", selectConnection);
		myDAGrid.Fill(myDSGrid, "Employee_Children");
		array[0] = myDSGrid.Tables[0].Columns["employee_code"];
		array[1] = myDSGrid.Tables[0].Columns["children"];
		myDSGrid.Tables[0].PrimaryKey = array;
		grdDetail.DataSource = myDSGrid;
		RefreshButton();
	}

	public void GridUpdatePrimaryKey(int intCode)
	{
		checked
		{
			int num = myDSGrid.Tables["Employee_Children"].Rows.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				myDSGrid.Tables["Employee_Children"].Rows[i][0] = intCode;
			}
		}
	}

	public void FillDatabaseRecord(ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		string[] array = new string[3] { "INSERT INTO Employee_Children (employee_code, children, birthdate, start_year, end_year) VALUES (@employee_code, @children, @birthdate, @start_year, @end_year)", "UPDATE Employee_Children SET birthdate = @birthdate, start_year = @start_year, end_year = @end_year WHERE employee_code = @employee_code AND children = @children", "DELETE Employee_Children WHERE employee_code = @employee_code AND children = @children" };
		int num = 0;
		do
		{
			SqlCommand sqlCommand = new SqlCommand(array[num], myConnection, mySQLTransaction);
			sqlCommand.Parameters.Add("@employee_code", SqlDbType.Int, 4, "employee_code");
			sqlCommand.Parameters.Add("@children", SqlDbType.Char, 40, "children");
			sqlCommand.Parameters.Add("@birthdate", SqlDbType.Date, 8, "birthdate");
			sqlCommand.Parameters.Add("@start_year", SqlDbType.Int, 4, "start_year");
			sqlCommand.Parameters.Add("@end_year", SqlDbType.Int, 4, "end_year");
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
			myDAGrid.Update(myDSGrid.GetChanges(), "Employee_Children");
		}
	}

	public override void RecordIn()
	{
		object[] array = new object[2];
		bool flag = true;
		DataTable dataTable = myDSGrid.Tables["Employee_Children"];
		txtChildren.Text = Strings.Replace(txtChildren.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtStart.Text = Strings.Replace(txtStart.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtEnd.Text = Strings.Replace(txtEnd.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		string strFieldName = lblChildrenName.Text;
		TextBox o = txtChildren;
		modValidation.NotBlank(strFieldName, ref flag, ref o);
		txtChildren = (ccTextBox)o;
		string strFieldName2 = lblStart.Text;
		o = txtStart;
		modValidation.NotYear(strFieldName2, ref flag, ref o, blnRequired: true);
		txtStart = (ccTextBox)o;
		string strFieldName3 = lblEnd.Text;
		o = txtEnd;
		modValidation.NotYear(strFieldName3, ref flag, ref o, blnRequired: true);
		txtEnd = (ccTextBox)o;
		if (flag)
		{
			if (Conversions.ToInteger(txtStart.Text) < dtpBirthdate.Value.Year)
			{
				modMessages.GreaterError("START YEAR", "BIRTHDATE YEAR");
				flag = false;
				txtStart.Focus();
			}
			else if (Conversions.ToInteger(txtStart.Text) > Conversions.ToInteger(txtEnd.Text))
			{
				modMessages.GreaterError("END YEAR", "START YEAR");
				flag = false;
				txtEnd.Focus();
			}
			else if (checked(Conversions.ToInteger(txtEnd.Text) - Conversions.ToInteger(txtStart.Text)) > 21)
			{
				modMessages.ChildrenAgeError("YEAR [End - Start]");
				flag = false;
				txtEnd.Focus();
			}
		}
		if (flag)
		{
			array[0] = intPublicEmployeeCode;
			array[1] = txtChildren.Text.Trim();
			DataRow dataRow = dataTable.Rows.Find(array);
			if (dataRow != null)
			{
				modMessages.ItemInError();
				txtChildren.Focus();
				return;
			}
			dataRow = dataTable.NewRow();
			dataRow["employee_code"] = intPublicEmployeeCode;
			dataRow["children"] = txtChildren.Text.Trim();
			dataRow["birthdate"] = Strings.Format(dtpBirthdate.Value, "MM/dd/yyyy");
			dataRow["start_year"] = txtStart.Text.Trim();
			dataRow["end_year"] = txtEnd.Text.Trim();
			dataTable.Rows.Add(dataRow);
			RefreshButton();
			txtChildren.Clear();
			dtpBirthdate.Value = DateAndTime.Now;
			txtStart.Clear();
			txtEnd.Clear();
			txtChildren.Focus();
		}
	}

	public override void RecordOut()
	{
		object[] array = new object[2];
		DataTable dataTable = myDSGrid.Tables["Employee_Children"];
		array[0] = RuntimeHelpers.GetObjectValue(grdDetail[0, grdDetail.CurrentCell.RowIndex].Value);
		array[1] = RuntimeHelpers.GetObjectValue(grdDetail[1, grdDetail.CurrentCell.RowIndex].Value);
		txtChildren.Text = Strings.Trim(Conversions.ToString(grdDetail[1, grdDetail.CurrentCell.RowIndex].Value));
		dtpBirthdate.Value = Conversions.ToDate(grdDetail[2, grdDetail.CurrentCell.RowIndex].Value);
		txtStart.Text = Strings.Format(RuntimeHelpers.GetObjectValue(grdDetail[3, grdDetail.CurrentCell.RowIndex].Value), "####");
		txtEnd.Text = Strings.Format(RuntimeHelpers.GetObjectValue(grdDetail[4, grdDetail.CurrentCell.RowIndex].Value), "####");
		dataTable.Rows.Find(array)?.Delete();
		RefreshButton();
		dtpBirthdate.Focus();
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

	private void frmRFEmployeeChildren_Load(object sender, EventArgs e)
	{
		txtChildren.lblAssign = lblChildrenName;
		txtStart.lblAssign = lblStart;
		txtEnd.lblAssign = lblEnd;
		dtpBirthdate.Value = DateAndTime.Now;
	}
}
