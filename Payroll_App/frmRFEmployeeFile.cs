using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Payroll_App;

[DesignerGenerated]
public class frmRFEmployeeFile : frmDetail
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("grdDetail")]
	private DataGridView _grdDetail;

	[CompilerGenerated]
	[AccessedThroughProperty("txtFilePath")]
	private ccTextBox _txtFilePath;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFilePath")]
	private Label _lblFilePath;

	[CompilerGenerated]
	[AccessedThroughProperty("txtFileRemark")]
	private ccTextBox _txtFileRemark;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFileRemark")]
	private Label _lblFileRemark;

	[CompilerGenerated]
	[AccessedThroughProperty("btnFile")]
	private Button _btnFile;

	[CompilerGenerated]
	[AccessedThroughProperty("SaveFileDialog")]
	private SaveFileDialog _SaveFileDialog;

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

	internal virtual ccTextBox txtFilePath
	{
		[CompilerGenerated]
		get
		{
			return _txtFilePath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtFilePath = value;
		}
	}

	internal virtual Label lblFilePath
	{
		[CompilerGenerated]
		get
		{
			return _lblFilePath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblFilePath = value;
		}
	}

	internal virtual ccTextBox txtFileRemark
	{
		[CompilerGenerated]
		get
		{
			return _txtFileRemark;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtFileRemark = value;
		}
	}

	internal virtual Label lblFileRemark
	{
		[CompilerGenerated]
		get
		{
			return _lblFileRemark;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblFileRemark = value;
		}
	}

	protected virtual Button btnFile
	{
		[CompilerGenerated]
		get
		{
			return _btnFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnFile_Click;
			Button button = _btnFile;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnFile = value;
			button = _btnFile;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual SaveFileDialog SaveFileDialog
	{
		[CompilerGenerated]
		get
		{
			return _SaveFileDialog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_SaveFileDialog = value;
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

	public frmRFEmployeeFile()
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Payroll_App.frmRFEmployeeFile));
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
		this._grdDetail = new System.Windows.Forms.DataGridView();
		this._colFileRemark = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colFilePath = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEmployeeCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._txtFilePath = new Payroll_App.ccTextBox();
		this._lblFilePath = new System.Windows.Forms.Label();
		this._txtFileRemark = new Payroll_App.ccTextBox();
		this._lblFileRemark = new System.Windows.Forms.Label();
		this._btnFile = new System.Windows.Forms.Button();
		this._SaveFileDialog = new System.Windows.Forms.SaveFileDialog();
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
		this.btnTitle.Text = "DIGITAL FILE";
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
		this._grdDetail.Columns.AddRange(this._colFileRemark, this._colFilePath, this._colEmployeeCode);
		this._grdDetail.DataMember = "Employee_File";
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
		this._colFileRemark.DataPropertyName = "file_remark";
		this._colFileRemark.HeaderText = "FILE REMARK";
		this._colFileRemark.Name = "colFileRemark";
		this._colFileRemark.ReadOnly = true;
		this._colFileRemark.Width = 355;
		this._colFilePath.DataPropertyName = "file_path";
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle6.NullValue = null;
		this._colFilePath.DefaultCellStyle = dataGridViewCellStyle6;
		this._colFilePath.HeaderText = "FILE PATH";
		this._colFilePath.Name = "colFilePath";
		this._colFilePath.ReadOnly = true;
		this._colFilePath.Width = 355;
		this._colEmployeeCode.DataPropertyName = "employee_code";
		this._colEmployeeCode.HeaderText = "CODE";
		this._colEmployeeCode.Name = "colEmployeeCode";
		this._colEmployeeCode.ReadOnly = true;
		this._colEmployeeCode.Visible = false;
		this._colEmployeeCode.Width = 5;
		this._txtFilePath.BackColor = System.Drawing.Color.White;
		this._txtFilePath.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtFilePath.ForeColor = System.Drawing.Color.Black;
		this._txtFilePath.Location = new System.Drawing.Point(371, 92);
		this._txtFilePath.MaxLength = 500;
		this._txtFilePath.Name = "txtFilePath";
		this._txtFilePath.ReadOnly = true;
		this._txtFilePath.Size = new System.Drawing.Size(350, 23);
		this._txtFilePath.TabIndex = 1;
		this._lblFilePath.BackColor = System.Drawing.Color.Transparent;
		this._lblFilePath.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFilePath.Location = new System.Drawing.Point(371, 73);
		this._lblFilePath.Name = "lblFilePath";
		this._lblFilePath.Size = new System.Drawing.Size(350, 16);
		this._lblFilePath.TabIndex = 105;
		this._lblFilePath.Text = "File Path";
		this._lblFilePath.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._txtFileRemark.BackColor = System.Drawing.Color.White;
		this._txtFileRemark.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtFileRemark.ForeColor = System.Drawing.Color.Black;
		this._txtFileRemark.Location = new System.Drawing.Point(15, 92);
		this._txtFileRemark.MaxLength = 50;
		this._txtFileRemark.Name = "txtFileRemark";
		this._txtFileRemark.Size = new System.Drawing.Size(350, 23);
		this._txtFileRemark.TabIndex = 0;
		this._lblFileRemark.BackColor = System.Drawing.Color.Transparent;
		this._lblFileRemark.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFileRemark.Location = new System.Drawing.Point(15, 73);
		this._lblFileRemark.Name = "lblFileRemark";
		this._lblFileRemark.Size = new System.Drawing.Size(350, 16);
		this._lblFileRemark.TabIndex = 109;
		this._lblFileRemark.Text = "File Remark";
		this._lblFileRemark.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._btnFile.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnFile.FlatAppearance.BorderSize = 0;
		this._btnFile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnFile.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnFile.ForeColor = System.Drawing.Color.Black;
		this._btnFile.Location = new System.Drawing.Point(727, 92);
		this._btnFile.Name = "btnFile";
		this._btnFile.Size = new System.Drawing.Size(40, 23);
		this._btnFile.TabIndex = 2;
		this._btnFile.Text = "...";
		this._btnFile.UseVisualStyleBackColor = false;
		this._SaveFileDialog.Filter = "Image Files(*.BMP;*.JPG;*.GIF)|*.BMP;*.JPG;*.PNG|JPG File|*.JPG|BMP File|*.BMP|PNG File|*.PNG|PDF File|*.PDF";
		this._SaveFileDialog.OverwritePrompt = false;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(809, 350);
		base.Controls.Add(this._btnFile);
		base.Controls.Add(this._lblFileRemark);
		base.Controls.Add(this._lblFilePath);
		base.Controls.Add(this._txtFilePath);
		base.Controls.Add(this._grdDetail);
		base.Controls.Add(this._txtFileRemark);
		base.Name = "frmRFEmployeeFile";
		base.Controls.SetChildIndex(this._txtFileRemark, 0);
		base.Controls.SetChildIndex(this._grdDetail, 0);
		base.Controls.SetChildIndex(this._txtFilePath, 0);
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this.btnArrowUp, 0);
		base.Controls.SetChildIndex(this.btnArrowDown, 0);
		base.Controls.SetChildIndex(this._lblFilePath, 0);
		base.Controls.SetChildIndex(this._lblFileRemark, 0);
		base.Controls.SetChildIndex(this._btnFile, 0);
		((System.ComponentModel.ISupportInitialize)this._grdDetail).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	public void ClearInfo()
	{
		txtFileRemark.Clear();
		txtFilePath.Clear();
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
		myDAGrid = new SqlDataAdapter("SELECT employee_code, RTRIM(file_remark) AS file_remark, RTRIM(file_path) AS file_path FROM Employee_File WHERE employee_code = " + Conversions.ToString(intCodeNumber) + " ORDER BY file_remark", selectConnection);
		myDAGrid.Fill(myDSGrid, "Employee_File");
		array[0] = myDSGrid.Tables[0].Columns["employee_code"];
		array[1] = myDSGrid.Tables[0].Columns["file_remark"];
		myDSGrid.Tables[0].PrimaryKey = array;
		grdDetail.DataSource = myDSGrid;
		RefreshButton();
	}

	public void GridUpdatePrimaryKey(int intCode)
	{
		checked
		{
			int num = myDSGrid.Tables["Employee_File"].Rows.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				myDSGrid.Tables["Employee_File"].Rows[i][0] = intCode;
			}
		}
	}

	public void FillDatabaseRecord(ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		string[] array = new string[3] { "INSERT INTO Employee_File (employee_code, file_remark, file_path) VALUES (@employee_code, @file_remark, @file_path)", "UPDATE Employee_File SET file_path = @file_path WHERE employee_code = @employee_code AND file_remark = @file_remark", "DELETE Employee_File WHERE employee_code = @employee_code AND file_remark = @file_remark" };
		int num = 0;
		do
		{
			SqlCommand sqlCommand = new SqlCommand(array[num], myConnection, mySQLTransaction);
			sqlCommand.Parameters.Add("@employee_code", SqlDbType.Int, 4, "employee_code");
			sqlCommand.Parameters.Add("@file_remark", SqlDbType.Char, 50, "file_remark");
			sqlCommand.Parameters.Add("@file_path", SqlDbType.Char, 500, "file_path");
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
			myDAGrid.Update(myDSGrid.GetChanges(), "Employee_File");
		}
	}

	public override void RecordIn()
	{
		object[] array = new object[2];
		bool flag = true;
		DataTable dataTable = myDSGrid.Tables["Employee_File"];
		txtFileRemark.Text = Strings.Replace(txtFileRemark.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtFilePath.Text = Strings.Replace(txtFilePath.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		string strFieldName = lblFileRemark.Text;
		TextBox o = txtFileRemark;
		modValidation.NotBlank(strFieldName, ref flag, ref o);
		txtFileRemark = (ccTextBox)o;
		string strFieldName2 = lblFilePath.Text;
		o = txtFilePath;
		modValidation.NotBlank(strFieldName2, ref flag, ref o);
		txtFilePath = (ccTextBox)o;
		if (flag && !modFileProperty.IsExistFilename(txtFilePath.Text.Trim()))
		{
			flag = false;
			modMessages.FileNotExistError("FILE PATH");
			txtFilePath.Focus();
		}
		if (flag)
		{
			array[0] = intPublicEmployeeCode;
			array[1] = txtFileRemark.Text.Trim();
			DataRow dataRow = dataTable.Rows.Find(array);
			if (dataRow != null)
			{
				modMessages.ItemInError();
				txtFileRemark.Focus();
				return;
			}
			dataRow = dataTable.NewRow();
			dataRow["employee_code"] = intPublicEmployeeCode;
			dataRow["file_remark"] = txtFileRemark.Text.Trim();
			dataRow["file_path"] = txtFilePath.Text.Trim();
			dataTable.Rows.Add(dataRow);
			RefreshButton();
			txtFileRemark.Clear();
			txtFilePath.Clear();
			txtFileRemark.Focus();
		}
	}

	public override void RecordOut()
	{
		object[] array = new object[2];
		DataTable dataTable = myDSGrid.Tables["Employee_File"];
		array[0] = RuntimeHelpers.GetObjectValue(grdDetail[0, grdDetail.CurrentCell.RowIndex].Value);
		array[1] = RuntimeHelpers.GetObjectValue(grdDetail[1, grdDetail.CurrentCell.RowIndex].Value);
		txtFileRemark.Text = Conversions.ToString(grdDetail[1, grdDetail.CurrentCell.RowIndex].Value);
		txtFilePath.Text = Conversions.ToString(grdDetail[2, grdDetail.CurrentCell.RowIndex].Value);
		dataTable.Rows.Find(array)?.Delete();
		RefreshButton();
		txtFileRemark.Focus();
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

	private void btnFile_Click(object sender, EventArgs e)
	{
		if (SaveFileDialog.ShowDialog() == DialogResult.OK)
		{
			txtFilePath.Text = SaveFileDialog.FileName;
		}
	}

	private void grdDetail_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		try
		{
			string text = "";
			if (grdDetail[2, e.RowIndex].Value != null)
			{
				text = grdDetail[2, e.RowIndex].Value.ToString().Trim();
			}
			if (Operators.CompareString(text, "", TextCompare: false) == 0)
			{
				modMessages.FileNotExistError("File");
			}
			else if (text.StartsWith("http://") || text.StartsWith("https://"))
			{
				Process.Start(new ProcessStartInfo(text)
				{
					UseShellExecute = true
				});
			}
			else if (File.Exists(text))
			{
				Process.Start(text);
			}
			else
			{
				modMessages.FileNotExistError("File");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Error opening Image or PDF: " + ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmRFEmployeeFile_Load(object sender, EventArgs e)
	{
		txtFileRemark.lblAssign = lblFileRemark;
		txtFilePath.lblAssign = lblFilePath;
	}
}
