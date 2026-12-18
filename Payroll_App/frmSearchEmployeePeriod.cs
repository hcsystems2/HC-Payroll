using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Payroll_App;

[DesignerGenerated]
public class frmSearchEmployeePeriod : frmSearch
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("lblLastName")]
	private Label _lblLastName;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFirstName")]
	private Label _lblFirstName;

	public int intDepartment;

	public DateTime datStartDate;

	public DateTime datEndDate;

	public string strDepartmentCondition;

	internal virtual Label lblLastName
	{
		[CompilerGenerated]
		get
		{
			return _lblLastName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblLastName = value;
		}
	}

	internal virtual Label lblFirstName
	{
		[CompilerGenerated]
		get
		{
			return _lblFirstName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblFirstName = value;
		}
	}

	public frmSearchEmployeePeriod()
	{
		Closing += frmSearchReference_Closing;
		Load += frmSearchReference_Load;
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
		this._lblLastName = new System.Windows.Forms.Label();
		this._lblFirstName = new System.Windows.Forms.Label();
		base.SuspendLayout();
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnNext.FlatAppearance.BorderSize = 0;
		this.btnNext.TabIndex = 4;
		this.btnPrevious.FlatAppearance.BorderSize = 0;
		this.btnPrevious.TabIndex = 3;
		this.btnFind.FlatAppearance.BorderSize = 0;
		this.btnFind.Location = new System.Drawing.Point(489, 74);
		this.btnFind.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
		this.btnFind.TabIndex = 2;
		this.txtSearch.Location = new System.Drawing.Point(113, 74);
		this.txtSearch.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
		this.txtSearch.MaxLength = 50;
		this.txtSearch.Size = new System.Drawing.Size(367, 24);
		this.txtSearch.TabIndex = 0;
		this.txtSearch2.Location = new System.Drawing.Point(113, 113);
		this.txtSearch2.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
		this.txtSearch2.MaxLength = 50;
		this.txtSearch2.Size = new System.Drawing.Size(367, 24);
		this.txtSearch2.TabIndex = 1;
		this.lblLike1.Location = new System.Drawing.Point(633, 374);
		this.lblLike1.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
		this.lblLike1.Visible = false;
		this.lblLike2.Location = new System.Drawing.Point(633, 409);
		this.lblLike2.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
		this.lblLike2.Visible = false;
		this.cmbColumn.Location = new System.Drawing.Point(464, 367);
		this.cmbColumn.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
		this.cmbColumn.Size = new System.Drawing.Size(160, 27);
		this.cmbColumn.TabStop = false;
		this.cmbColumn.Visible = false;
		this.cmbColumn2.Location = new System.Drawing.Point(464, 407);
		this.cmbColumn2.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
		this.cmbColumn2.Size = new System.Drawing.Size(160, 27);
		this.cmbColumn2.TabStop = false;
		this.cmbColumn2.Visible = false;
		this._lblLastName.AutoSize = true;
		this._lblLastName.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblLastName.Location = new System.Drawing.Point(17, 79);
		this._lblLastName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this._lblLastName.Name = "lblLastName";
		this._lblLastName.Size = new System.Drawing.Size(81, 17);
		this._lblLastName.TabIndex = 90;
		this._lblLastName.Text = "Last Name";
		this._lblFirstName.AutoSize = true;
		this._lblFirstName.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFirstName.Location = new System.Drawing.Point(16, 118);
		this._lblFirstName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this._lblFirstName.Name = "lblFirstName";
		this._lblFirstName.Size = new System.Drawing.Size(82, 17);
		this._lblFirstName.TabIndex = 91;
		this._lblFirstName.Text = "First Name";
		base.AutoScaleDimensions = new System.Drawing.SizeF(8f, 16f);
		base.ClientSize = new System.Drawing.Size(992, 738);
		base.Controls.Add(this._lblFirstName);
		base.Controls.Add(this._lblLastName);
		base.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
		base.Name = "frmSearchEmployeePeriod";
		base.Controls.SetChildIndex(this.btnNext, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnPrevious, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this.btnFind, 0);
		base.Controls.SetChildIndex(this.txtSearch, 0);
		base.Controls.SetChildIndex(this.txtSearch2, 0);
		base.Controls.SetChildIndex(this.lblLike1, 0);
		base.Controls.SetChildIndex(this.lblLike2, 0);
		base.Controls.SetChildIndex(this.cmbColumn, 0);
		base.Controls.SetChildIndex(this.cmbColumn2, 0);
		base.Controls.SetChildIndex(this._lblLastName, 0);
		base.Controls.SetChildIndex(this._lblFirstName, 0);
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void DesignTable()
	{
		string[,,] array = new string[1, 17, 7] { 
		{
			{
				"code",
				"CODE",
				Conversions.ToString(32),
				Conversions.ToString(60),
				Conversions.ToString(Value: true),
				"",
				Conversions.ToString(Value: true)
			},
			{
				"company_id",
				"CO. ID",
				Conversions.ToString(32),
				Conversions.ToString(80),
				Conversions.ToString(Value: true),
				"",
				Conversions.ToString(Value: true)
			},
			{
				"last_name",
				"LAST NAME",
				Conversions.ToString(16),
				Conversions.ToString(100),
				Conversions.ToString(Value: true),
				"",
				Conversions.ToString(Value: true)
			},
			{
				"first_name",
				"FIRST NAME",
				Conversions.ToString(16),
				Conversions.ToString(100),
				Conversions.ToString(Value: true),
				"",
				Conversions.ToString(Value: true)
			},
			{
				"middle_name",
				"MIDDLE NAME",
				Conversions.ToString(16),
				Conversions.ToString(120),
				Conversions.ToString(Value: true),
				"",
				Conversions.ToString(Value: true)
			},
			{
				"suffix",
				"SUF",
				Conversions.ToString(32),
				Conversions.ToString(50),
				Conversions.ToString(Value: true),
				"",
				Conversions.ToString(Value: true)
			},
			{
				"gender",
				"GENDER",
				Conversions.ToString(32),
				Conversions.ToString(60),
				Conversions.ToString(Value: false),
				"",
				Conversions.ToString(Value: true)
			},
			{
				"birthdate",
				"BIRTHDATE",
				Conversions.ToString(32),
				Conversions.ToString(100),
				Conversions.ToString(Value: false),
				"MM/dd/yyyy",
				Conversions.ToString(Value: true)
			},
			{
				"civil_status",
				"STATUS",
				Conversions.ToString(32),
				Conversions.ToString(80),
				Conversions.ToString(Value: false),
				"",
				Conversions.ToString(Value: true)
			},
			{
				"alias",
				"ALIAS",
				Conversions.ToString(32),
				Conversions.ToString(60),
				Conversions.ToString(Value: false),
				"",
				Conversions.ToString(Value: true)
			},
			{
				"tin",
				"TIN",
				Conversions.ToString(16),
				Conversions.ToString(90),
				Conversions.ToString(Value: false),
				"",
				Conversions.ToString(Value: true)
			},
			{
				"sss",
				"SSS",
				Conversions.ToString(16),
				Conversions.ToString(90),
				Conversions.ToString(Value: false),
				"",
				Conversions.ToString(Value: true)
			},
			{
				"philhealth",
				"PHILHEALTH",
				Conversions.ToString(16),
				Conversions.ToString(90),
				Conversions.ToString(Value: false),
				"",
				Conversions.ToString(Value: true)
			},
			{
				"pagibig",
				"PAGIBIG",
				Conversions.ToString(16),
				Conversions.ToString(90),
				Conversions.ToString(Value: false),
				"",
				Conversions.ToString(Value: true)
			},
			{
				"unifed",
				"UNIFIED",
				Conversions.ToString(16),
				Conversions.ToString(90),
				Conversions.ToString(Value: false),
				"",
				Conversions.ToString(Value: true)
			},
			{
				"national_id",
				"NATIONAL",
				Conversions.ToString(16),
				Conversions.ToString(90),
				Conversions.ToString(Value: false),
				"",
				Conversions.ToString(Value: true)
			},
			{
				Conversions.ToString(0),
				Conversions.ToString(0),
				Conversions.ToString(0),
				Conversions.ToString(0),
				Conversions.ToString(0),
				"",
				Conversions.ToString(Value: true)
			}
		} };
		DataGridViewTextBoxColumn[] array2 = new DataGridViewTextBoxColumn[1];
		array2 = new DataGridViewTextBoxColumn[16];
		int num = 0;
		int num2 = Information.UBound(array2);
		for (int i = 0; i <= num2; i = checked(i + 1))
		{
			array2[i] = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn obj = array2[i];
			obj.DataPropertyName = array[num, i, 0];
			obj.HeaderText = array[num, i, 1];
			obj.DefaultCellStyle.Alignment = (DataGridViewContentAlignment)Conversions.ToInteger(array[num, i, 2]);
			obj.Width = Conversions.ToInteger(array[num, i, 3]);
			obj.Frozen = Conversions.ToBoolean(array[num, i, 4]);
			obj.DefaultCellStyle.Format = array[num, i, 5];
			obj.Visible = Conversions.ToBoolean(array[num, i, 6]);
			grdView.Columns.Add(array2[i]);
		}
	}

	public override void GridDoubleClick(DataGridViewCellEventArgs e)
	{
		if ((e.RowIndex >= 0) & (decimal.Compare(new decimal(e.RowIndex), dblGridCount) < 0))
		{
			string text = strCurrentForm;
			modVariable.strShareSearchCodeNumber = Strings.Trim(Conversions.ToString(grdView[0, e.RowIndex].Value));
			modVariable.strShareSearchEmployeeDepartmentCode = modFunctions.GetEmployeeDepartment(Conversions.ToInteger(Strings.Trim(Conversions.ToString(grdView[0, e.RowIndex].Value))), datEndDate);
			Owner.Focus();
			Focus();
			blnShowClick = true;
			Close();
		}
	}

	public override void ResizeForm()
	{
		grdView.Width = 1320;
		Width = 1348;
		checked
		{
			btnMinimize.Location = new Point(btnMinimize.Location.X + 604, btnMinimize.Location.Y);
			btnTitle.Width += 604;
			btnNext.Left = grdView.Width - 68;
			Left = (int)Math.Round((double)(Screen.PrimaryScreen.WorkingArea.Width - Width) / 2.0);
			Top = (int)Math.Round((double)(Screen.PrimaryScreen.WorkingArea.Height - Height) / 2.0);
		}
	}

	public override void ProcessFind()
	{
		string text = "";
		Enabled = false;
		string text2 = Strings.Replace(txtSearch.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		text = Strings.Replace(txtSearch2.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		if (Operators.CompareString(text2, "", TextCompare: false) == 0)
		{
			text2 = "%";
		}
		if (Operators.CompareString(text, "", TextCompare: false) == 0)
		{
			text = "%";
		}
		if (DateTime.Compare(datStartDate, datEndDate) > 0)
		{
			strSearchSQL = "SELECT Employee.code, RTRIM(company_id) AS company_id, RTRIM(last_name) AS last_name, RTRIM(first_name) AS first_name, RTRIM(middle_name) AS middle_name, RTRIM(suffix) AS suffix, CASE gender WHEN 'M' THEN 'Male' WHEN 'F' THEN 'Female' END AS gender, birthdate, CASE civil_status WHEN 'S' THEN 'Single' WHEN 'M' THEN 'Married' WHEN 'W' THEN 'Widowed' END AS civil_status, RTRIM(alias) AS alias, RTRIM(tin) AS tin, RTRIM(sss) AS sss, RTRIM(philhealth) AS philhealth, RTRIM(pagibig) AS pagibig, RTRIM(unifed) AS unifed, RTRIM(national_id) AS national_id FROM Employee WHERE code = 0 AND last_name LIKE '%" + text2 + "%' AND first_name LIKE '%" + text + "%' ORDER BY last_name, first_name, middle_name, suffix";
			strSearchSQLCount = "SELECT COUNT(*) FROM Employee WHERE code = 0 AND last_name LIKE '%" + text2 + "%' AND first_name LIKE '%" + text + "%' ";
		}
		else if (Operators.CompareString(strDepartmentCondition, "", TextCompare: false) == 0)
		{
			strSearchSQL = "SELECT Employee.code, RTRIM(company_id) AS company_id, RTRIM(last_name) AS last_name, RTRIM(first_name) AS first_name, RTRIM(middle_name) AS middle_name, RTRIM(suffix) AS suffix, CASE gender WHEN 'M' THEN 'Male' WHEN 'F' THEN 'Female' END AS gender, birthdate, CASE civil_status WHEN 'S' THEN 'Single' WHEN 'M' THEN 'Married' WHEN 'W' THEN 'Widowed' END AS civil_status, RTRIM(alias) AS alias, RTRIM(tin) AS tin, RTRIM(sss) AS sss, RTRIM(philhealth) AS philhealth, RTRIM(pagibig) AS pagibig, RTRIM(unifed) AS unifed, RTRIM(national_id) AS national_id FROM Employee WHERE last_name LIKE '%" + text2 + "%' AND first_name LIKE '%" + text + "%' AND code IN (SELECT DISTINCT employee_code FROM Employee_Employment WHERE status = 'O' AND '" + Strings.Format(datStartDate, "MM/dd/yyyy") + "' <= end_date  AND '" + Strings.Format(datEndDate, "MM/dd/yyyy") + "' >= [start_date]) ORDER BY last_name, first_name, middle_name, suffix";
			strSearchSQLCount = "SELECT COUNT(*) FROM Employee WHERE last_name LIKE '%" + text2 + "%' AND first_name LIKE '%" + text + "%' ";
		}
		else
		{
			strSearchSQL = "SELECT Employee.code, RTRIM(company_id) AS company_id, RTRIM(last_name) AS last_name, RTRIM(first_name) AS first_name, RTRIM(middle_name) AS middle_name, RTRIM(suffix) AS suffix, CASE gender WHEN 'M' THEN 'Male' WHEN 'F' THEN 'Female' END AS gender, birthdate, CASE civil_status WHEN 'S' THEN 'Single' WHEN 'M' THEN 'Married' WHEN 'W' THEN 'Widowed' END AS civil_status, RTRIM(alias) AS alias, RTRIM(tin) AS tin, RTRIM(sss) AS sss, RTRIM(philhealth) AS philhealth, RTRIM(pagibig) AS pagibig, RTRIM(unifed) AS unifed, RTRIM(national_id) AS national_id FROM Employee WHERE last_name LIKE '%" + text2 + "%' AND first_name LIKE '%" + text + "%' AND code IN (SELECT DISTINCT employee_code FROM Employee_Employment WHERE status = 'O' AND '" + Strings.Format(datStartDate, "MM/dd/yyyy") + "' <= end_date  AND '" + Strings.Format(datEndDate, "MM/dd/yyyy") + "' >= [start_date]) AND code IN (SELECT employee_code FROM (SELECT employee_code, ROW_NUMBER() OVER (PARTITION BY employee_code ORDER BY [date] DESC ) AS ranking, department_code FROM Employee_Salary_Rate WHERE [date] <= '" + Strings.Format(datEndDate, "MM/dd/yyyy") + "') AS Employee_Department WHERE ranking = 1 AND department_code IN " + strDepartmentCondition + ") ORDER BY last_name, first_name, middle_name, suffix";
			strSearchSQLCount = "SELECT COUNT(*) FROM Employee WHERE last_name LIKE '%" + text2 + "%' AND first_name LIKE '%" + text + "%' AND code IN (SELECT DISTINCT employee_code FROM Employee_Employment WHERE status = 'O' AND '" + Strings.Format(datStartDate, "MM/dd/yyyy") + "' <= end_date  AND '" + Strings.Format(datEndDate, "MM/dd/yyyy") + "' >= [start_date]) AND code IN (SELECT employee_code FROM (SELECT employee_code, ROW_NUMBER() OVER (PARTITION BY employee_code ORDER BY [date] DESC ) AS ranking, department_code FROM Employee_Salary_Rate WHERE [date] <= '" + Strings.Format(datEndDate, "MM/dd/yyyy") + "') AS Employee_Department WHERE ranking = 1 AND department_code IN " + strDepartmentCondition + ")";
		}
		GridFill();
		grdView.ScrollBars = ScrollBars.None;
		grdView.ScrollBars = ScrollBars.Both;
		Enabled = true;
	}

	private void frmSearchReference_Closing(object sender, CancelEventArgs e)
	{
		Enabled = false;
		if (!blnShowClick)
		{
			modVariable.strShareSearchCodeNumber = "";
		}
	}

	private void frmSearchReference_Load(object sender, EventArgs e)
	{
		blnShowClick = false;
		grdView.DataMember = strCurrentForm;
		grdView.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		grdView.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 8f, FontStyle.Bold);
		grdView.ScrollBars = ScrollBars.Both;
		ResizeForm();
		DesignTable();
		grdView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
	}
}
