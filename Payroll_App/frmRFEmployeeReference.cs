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
public class frmRFEmployeeReference : frmDetail
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("grdDetail")]
	private DataGridView _grdDetail;

	[CompilerGenerated]
	[AccessedThroughProperty("txtPolicyNo")]
	private ccTextBox _txtPolicyNo;

	[CompilerGenerated]
	[AccessedThroughProperty("lblPolicyNo")]
	private Label _lblPolicyNo;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCompany")]
	private Label _lblCompany;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbCompany")]
	private ComboBox _cmbCompany;

	[CompilerGenerated]
	[AccessedThroughProperty("colOtherCompanyCode")]
	private DataGridViewTextBoxColumn _colOtherCompanyCode;

	[CompilerGenerated]
	[AccessedThroughProperty("colFileRemark")]
	private DataGridViewTextBoxColumn _colFileRemark;

	[CompilerGenerated]
	[AccessedThroughProperty("colFilePath")]
	private DataGridViewTextBoxColumn _colFilePath;

	[CompilerGenerated]
	[AccessedThroughProperty("colEmployeeCode")]
	private DataGridViewTextBoxColumn _colEmployeeCode;

	public int intPublicEmployeeCode;

	public SqlDataAdapter myDAGrid;

	public DataSet myDSGrid;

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
			_grdDetail = value;
		}
	}

	internal virtual ccTextBox txtPolicyNo
	{
		[CompilerGenerated]
		get
		{
			return _txtPolicyNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtPolicyNo = value;
		}
	}

	internal virtual Label lblPolicyNo
	{
		[CompilerGenerated]
		get
		{
			return _lblPolicyNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblPolicyNo = value;
		}
	}

	internal virtual Label lblCompany
	{
		[CompilerGenerated]
		get
		{
			return _lblCompany;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblCompany = value;
		}
	}

	internal virtual ComboBox cmbCompany
	{
		[CompilerGenerated]
		get
		{
			return _cmbCompany;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbCompany = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colOtherCompanyCode
	{
		[CompilerGenerated]
		get
		{
			return _colOtherCompanyCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colOtherCompanyCode = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colFileRemark
	{
		[CompilerGenerated]
		get
		{
			return _colFileRemark;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colFileRemark = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colFilePath
	{
		[CompilerGenerated]
		get
		{
			return _colFilePath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colFilePath = value;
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

	public frmRFEmployeeReference()
	{
		Load += frmRFEmployeeFile_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Payroll_App.frmRFEmployeeReference));
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
		this._grdDetail = new System.Windows.Forms.DataGridView();
		this._txtPolicyNo = new Payroll_App.ccTextBox();
		this._lblPolicyNo = new System.Windows.Forms.Label();
		this._lblCompany = new System.Windows.Forms.Label();
		this._cmbCompany = new System.Windows.Forms.ComboBox();
		this._colOtherCompanyCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colFileRemark = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colFilePath = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEmployeeCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		((System.ComponentModel.ISupportInitialize)this._grdDetail).BeginInit();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(687, 313);
		this.btnOK.TabIndex = 6;
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(773, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(743, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(725, 25);
		this.btnTitle.Text = "REFERENCE";
		this.btnArrowDown.FlatAppearance.BorderSize = 0;
		this.btnArrowDown.Location = new System.Drawing.Point(773, 204);
		this.btnArrowDown.TabIndex = 5;
		this.btnArrowUp.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnArrowUp.BackgroundImage");
		this.btnArrowUp.FlatAppearance.BorderSize = 0;
		this.btnArrowUp.Location = new System.Drawing.Point(773, 174);
		this.btnArrowUp.TabIndex = 4;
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
		this._grdDetail.Columns.AddRange(this._colOtherCompanyCode, this._colFileRemark, this._colFilePath, this._colEmployeeCode);
		this._grdDetail.DataMember = "Employee_Reference";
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
		this._grdDetail.Size = new System.Drawing.Size(755, 186);
		this._grdDetail.TabIndex = 3;
		this._grdDetail.TabStop = false;
		this._txtPolicyNo.BackColor = System.Drawing.Color.White;
		this._txtPolicyNo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtPolicyNo.ForeColor = System.Drawing.Color.Black;
		this._txtPolicyNo.Location = new System.Drawing.Point(371, 92);
		this._txtPolicyNo.MaxLength = 40;
		this._txtPolicyNo.Name = "txtPolicyNo";
		this._txtPolicyNo.Size = new System.Drawing.Size(350, 23);
		this._txtPolicyNo.TabIndex = 1;
		this._lblPolicyNo.BackColor = System.Drawing.Color.Transparent;
		this._lblPolicyNo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPolicyNo.Location = new System.Drawing.Point(371, 73);
		this._lblPolicyNo.Name = "lblPolicyNo";
		this._lblPolicyNo.Size = new System.Drawing.Size(350, 16);
		this._lblPolicyNo.TabIndex = 105;
		this._lblPolicyNo.Text = "Policy No./Membership No.";
		this._lblPolicyNo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblCompany.BackColor = System.Drawing.Color.Transparent;
		this._lblCompany.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCompany.Location = new System.Drawing.Point(15, 73);
		this._lblCompany.Name = "lblCompany";
		this._lblCompany.Size = new System.Drawing.Size(350, 16);
		this._lblCompany.TabIndex = 109;
		this._lblCompany.Text = "Company";
		this._lblCompany.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._cmbCompany.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbCompany.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbCompany.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbCompany.DisplayMember = "name";
		this._cmbCompany.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbCompany.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbCompany.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbCompany.ForeColor = System.Drawing.Color.Black;
		this._cmbCompany.Location = new System.Drawing.Point(12, 92);
		this._cmbCompany.Name = "cmbCompany";
		this._cmbCompany.Size = new System.Drawing.Size(353, 23);
		this._cmbCompany.TabIndex = 110;
		this._cmbCompany.ValueMember = "code";
		this._colOtherCompanyCode.DataPropertyName = "other_company_code";
		this._colOtherCompanyCode.Frozen = true;
		this._colOtherCompanyCode.HeaderText = "";
		this._colOtherCompanyCode.Name = "colOtherCompanyCode";
		this._colOtherCompanyCode.ReadOnly = true;
		this._colOtherCompanyCode.Visible = false;
		this._colOtherCompanyCode.Width = 5;
		this._colFileRemark.DataPropertyName = "company_name";
		this._colFileRemark.HeaderText = "COMPANY";
		this._colFileRemark.Name = "colFileRemark";
		this._colFileRemark.ReadOnly = true;
		this._colFileRemark.Width = 355;
		this._colFilePath.DataPropertyName = "membership_no";
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle6.NullValue = null;
		this._colFilePath.DefaultCellStyle = dataGridViewCellStyle6;
		this._colFilePath.HeaderText = "POLICY NO./MEMBERSHIP NO.";
		this._colFilePath.Name = "colFilePath";
		this._colFilePath.ReadOnly = true;
		this._colFilePath.Width = 355;
		this._colEmployeeCode.DataPropertyName = "employee_code";
		this._colEmployeeCode.HeaderText = "CODE";
		this._colEmployeeCode.Name = "colEmployeeCode";
		this._colEmployeeCode.ReadOnly = true;
		this._colEmployeeCode.Visible = false;
		this._colEmployeeCode.Width = 5;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(809, 350);
		base.Controls.Add(this._cmbCompany);
		base.Controls.Add(this._lblCompany);
		base.Controls.Add(this._lblPolicyNo);
		base.Controls.Add(this._txtPolicyNo);
		base.Controls.Add(this._grdDetail);
		base.Name = "frmRFEmployeeReference";
		base.Controls.SetChildIndex(this._grdDetail, 0);
		base.Controls.SetChildIndex(this._txtPolicyNo, 0);
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this.btnArrowUp, 0);
		base.Controls.SetChildIndex(this.btnArrowDown, 0);
		base.Controls.SetChildIndex(this._lblPolicyNo, 0);
		base.Controls.SetChildIndex(this._lblCompany, 0);
		base.Controls.SetChildIndex(this._cmbCompany, 0);
		((System.ComponentModel.ISupportInitialize)this._grdDetail).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	public void ClearInfo()
	{
		txtPolicyNo.Clear();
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
		myDAGrid = new SqlDataAdapter("SELECT employee_code, other_company_code, RTRIM(Other_Company.name) AS company_name, RTRIM(membership_no) AS membership_no FROM Employee_Reference INNER JOIN Other_Company ON Employee_Reference.other_company_code = Other_Company.code WHERE employee_code = " + Conversions.ToString(intCodeNumber) + " ORDER BY Other_Company.name", selectConnection);
		myDAGrid.Fill(myDSGrid, "Employee_Reference");
		array[0] = myDSGrid.Tables[0].Columns["employee_code"];
		array[1] = myDSGrid.Tables[0].Columns["other_company_code"];
		myDSGrid.Tables[0].PrimaryKey = array;
		grdDetail.DataSource = myDSGrid;
		RefreshButton();
	}

	public void GridUpdatePrimaryKey(int intCode)
	{
		checked
		{
			int num = myDSGrid.Tables["Employee_Reference"].Rows.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				myDSGrid.Tables["Employee_Reference"].Rows[i][0] = intCode;
			}
		}
	}

	public void FillDatabaseRecord(ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		string[] array = new string[3] { "INSERT INTO Employee_Reference (employee_code, other_company_code, membership_no) VALUES (@employee_code, @other_company_code, @membership_no)", "UPDATE Employee_Reference SET membership_no = @membership_no WHERE employee_code = @employee_code AND other_company_code = @other_company_code", "DELETE Employee_Reference WHERE employee_code = @employee_code AND other_company_code = @other_company_code" };
		int num = 0;
		do
		{
			SqlCommand sqlCommand = new SqlCommand(array[num], myConnection, mySQLTransaction);
			sqlCommand.Parameters.Add("@employee_code", SqlDbType.Int, 4, "employee_code");
			sqlCommand.Parameters.Add("@other_company_code", SqlDbType.Char, 40, "other_company_code");
			sqlCommand.Parameters.Add("@membership_no", SqlDbType.Char, 40, "membership_no");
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
			myDAGrid.Update(myDSGrid.GetChanges(), "Employee_Reference");
		}
	}

	public override void RecordIn()
	{
		object[] array = new object[2];
		bool flag = true;
		DataTable dataTable = myDSGrid.Tables["Employee_Reference"];
		txtPolicyNo.Text = Strings.Replace(txtPolicyNo.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		string strFieldName = lblPolicyNo.Text;
		TextBox o = txtPolicyNo;
		modValidation.NotBlank(strFieldName, ref flag, ref o);
		txtPolicyNo = (ccTextBox)o;
		if (Operators.ConditionalCompareObjectEqual(cmbCompany.SelectedValue, 0, TextCompare: false))
		{
			modMessages.BlankError("COMPANY");
		}
		if (flag)
		{
			array[0] = intPublicEmployeeCode;
			array[1] = RuntimeHelpers.GetObjectValue(cmbCompany.SelectedValue);
			DataRow dataRow = dataTable.Rows.Find(array);
			if (dataRow != null)
			{
				modMessages.ItemInError();
				cmbCompany.Focus();
				return;
			}
			dataRow = dataTable.NewRow();
			dataRow["employee_code"] = intPublicEmployeeCode;
			dataRow["other_company_code"] = RuntimeHelpers.GetObjectValue(cmbCompany.SelectedValue);
			dataRow["company_name"] = cmbCompany.Text.Trim();
			dataRow["membership_no"] = txtPolicyNo.Text.Trim();
			dataTable.Rows.Add(dataRow);
			RefreshButton();
			txtPolicyNo.Clear();
			cmbCompany.Focus();
		}
	}

	public override void RecordOut()
	{
		object[] array = new object[2];
		DataTable dataTable = myDSGrid.Tables["Employee_Reference"];
		array[0] = RuntimeHelpers.GetObjectValue(grdDetail[0, grdDetail.CurrentCell.RowIndex].Value);
		array[1] = RuntimeHelpers.GetObjectValue(grdDetail[1, grdDetail.CurrentCell.RowIndex].Value);
		cmbCompany.SelectedValue = RuntimeHelpers.GetObjectValue(grdDetail[1, grdDetail.CurrentCell.RowIndex].Value);
		txtPolicyNo.Text = Conversions.ToString(grdDetail[3, grdDetail.CurrentCell.RowIndex].Value);
		dataTable.Rows.Find(array)?.Delete();
		RefreshButton();
		cmbCompany.Focus();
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

	private void frmRFEmployeeFile_Load(object sender, EventArgs e)
	{
		txtPolicyNo.lblAssign = lblPolicyNo;
		ComboBox o = cmbCompany;
		modFunctions.FillGlobalCombo("Other Company", ref o, "", "", "");
		cmbCompany = o;
	}
}
