using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Payroll_App;

[DesignerGenerated]
public class frmTSPayslipExcelConsolidation : frmOK
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("grpFile")]
	private GroupBox _grpFile;

	[CompilerGenerated]
	[AccessedThroughProperty("txtSavePath")]
	private ccTextBox _txtSavePath;

	[CompilerGenerated]
	[AccessedThroughProperty("btnSVPath")]
	private Button _btnSVPath;

	[CompilerGenerated]
	[AccessedThroughProperty("sdlgFile")]
	private SaveFileDialog _sdlgFile;

	[CompilerGenerated]
	[AccessedThroughProperty("odlgFile")]
	private OpenFileDialog _odlgFile;

	[CompilerGenerated]
	[AccessedThroughProperty("grpOpenFile")]
	private GroupBox _grpOpenFile;

	[CompilerGenerated]
	[AccessedThroughProperty("txtSelectedFile")]
	private ccTextBox _txtSelectedFile;

	[CompilerGenerated]
	[AccessedThroughProperty("btnOpenPath")]
	private Button _btnOpenPath;

	[CompilerGenerated]
	[AccessedThroughProperty("btnProcess")]
	private Button _btnProcess;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlProgressBar")]
	private Panel _pnlProgressBar;

	[CompilerGenerated]
	[AccessedThroughProperty("prbProgress")]
	private ProgressBar _prbProgress;

	internal virtual GroupBox grpFile
	{
		[CompilerGenerated]
		get
		{
			return _grpFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpFile = value;
		}
	}

	internal virtual ccTextBox txtSavePath
	{
		[CompilerGenerated]
		get
		{
			return _txtSavePath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtSavePath = value;
		}
	}

	internal virtual Button btnSVPath
	{
		[CompilerGenerated]
		get
		{
			return _btnSVPath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnSVPath_Click;
			Button button = _btnSVPath;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnSVPath = value;
			button = _btnSVPath;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual SaveFileDialog sdlgFile
	{
		[CompilerGenerated]
		get
		{
			return _sdlgFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_sdlgFile = value;
		}
	}

	internal virtual OpenFileDialog odlgFile
	{
		[CompilerGenerated]
		get
		{
			return _odlgFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_odlgFile = value;
		}
	}

	internal virtual GroupBox grpOpenFile
	{
		[CompilerGenerated]
		get
		{
			return _grpOpenFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpOpenFile = value;
		}
	}

	internal virtual ccTextBox txtSelectedFile
	{
		[CompilerGenerated]
		get
		{
			return _txtSelectedFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtSelectedFile = value;
		}
	}

	internal virtual Button btnOpenPath
	{
		[CompilerGenerated]
		get
		{
			return _btnOpenPath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnOpenPath_Click;
			Button button = _btnOpenPath;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnOpenPath = value;
			button = _btnOpenPath;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnProcess
	{
		[CompilerGenerated]
		get
		{
			return _btnProcess;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnProcess_Click;
			Button button = _btnProcess;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnProcess = value;
			button = _btnProcess;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Panel pnlProgressBar
	{
		[CompilerGenerated]
		get
		{
			return _pnlProgressBar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlProgressBar = value;
		}
	}

	internal virtual ProgressBar prbProgress
	{
		[CompilerGenerated]
		get
		{
			return _prbProgress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_prbProgress = value;
		}
	}

	public frmTSPayslipExcelConsolidation()
	{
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
		this._grpFile = new System.Windows.Forms.GroupBox();
		this._txtSavePath = new Payroll_App.ccTextBox();
		this._btnSVPath = new System.Windows.Forms.Button();
		this._sdlgFile = new System.Windows.Forms.SaveFileDialog();
		this._odlgFile = new System.Windows.Forms.OpenFileDialog();
		this._grpOpenFile = new System.Windows.Forms.GroupBox();
		this._txtSelectedFile = new Payroll_App.ccTextBox();
		this._btnOpenPath = new System.Windows.Forms.Button();
		this._btnProcess = new System.Windows.Forms.Button();
		this._pnlProgressBar = new System.Windows.Forms.Panel();
		this._prbProgress = new System.Windows.Forms.ProgressBar();
		this._grpFile.SuspendLayout();
		this._grpOpenFile.SuspendLayout();
		this._pnlProgressBar.SuspendLayout();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(421, 247);
		this.btnOK.Size = new System.Drawing.Size(95, 25);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(494, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(464, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(446, 25);
		this.btnTitle.Text = " PAYSLIP EXCEL CONSOLIDATION";
		this._grpFile.Controls.Add(this._txtSavePath);
		this._grpFile.Controls.Add(this._btnSVPath);
		this._grpFile.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpFile.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpFile.Location = new System.Drawing.Point(12, 59);
		this._grpFile.Name = "grpFile";
		this._grpFile.Size = new System.Drawing.Size(504, 68);
		this._grpFile.TabIndex = 0;
		this._grpFile.TabStop = false;
		this._grpFile.Text = "Save File Path";
		this._txtSavePath.BackColor = System.Drawing.Color.White;
		this._txtSavePath.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtSavePath.ForeColor = System.Drawing.Color.Black;
		this._txtSavePath.Location = new System.Drawing.Point(15, 25);
		this._txtSavePath.MaxLength = 500;
		this._txtSavePath.Name = "txtSavePath";
		this._txtSavePath.ReadOnly = true;
		this._txtSavePath.Size = new System.Drawing.Size(431, 23);
		this._txtSavePath.TabIndex = 1;
		this._btnSVPath.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnSVPath.FlatAppearance.BorderSize = 0;
		this._btnSVPath.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnSVPath.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnSVPath.ForeColor = System.Drawing.Color.Black;
		this._btnSVPath.Location = new System.Drawing.Point(452, 24);
		this._btnSVPath.Name = "btnSVPath";
		this._btnSVPath.Size = new System.Drawing.Size(30, 23);
		this._btnSVPath.TabIndex = 2;
		this._btnSVPath.Text = "...";
		this._btnSVPath.UseVisualStyleBackColor = false;
		this._sdlgFile.Filter = "All Files (*.*)|*.*";
		this._odlgFile.Filter = "Excel Files|*.xls;*.xlsx";
		this._odlgFile.Multiselect = true;
		this._grpOpenFile.Controls.Add(this._txtSelectedFile);
		this._grpOpenFile.Controls.Add(this._btnOpenPath);
		this._grpOpenFile.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpOpenFile.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpOpenFile.Location = new System.Drawing.Point(12, 133);
		this._grpOpenFile.Name = "grpOpenFile";
		this._grpOpenFile.Size = new System.Drawing.Size(504, 68);
		this._grpOpenFile.TabIndex = 76;
		this._grpOpenFile.TabStop = false;
		this._grpOpenFile.Text = "Selected Files";
		this._txtSelectedFile.BackColor = System.Drawing.Color.White;
		this._txtSelectedFile.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtSelectedFile.ForeColor = System.Drawing.Color.Black;
		this._txtSelectedFile.Location = new System.Drawing.Point(15, 25);
		this._txtSelectedFile.MaxLength = 500;
		this._txtSelectedFile.Name = "txtSelectedFile";
		this._txtSelectedFile.ReadOnly = true;
		this._txtSelectedFile.Size = new System.Drawing.Size(431, 23);
		this._txtSelectedFile.TabIndex = 1;
		this._btnOpenPath.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnOpenPath.FlatAppearance.BorderSize = 0;
		this._btnOpenPath.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnOpenPath.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnOpenPath.ForeColor = System.Drawing.Color.Black;
		this._btnOpenPath.Location = new System.Drawing.Point(452, 24);
		this._btnOpenPath.Name = "btnOpenPath";
		this._btnOpenPath.Size = new System.Drawing.Size(30, 23);
		this._btnOpenPath.TabIndex = 2;
		this._btnOpenPath.Text = "...";
		this._btnOpenPath.UseVisualStyleBackColor = false;
		this._btnProcess.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnProcess.FlatAppearance.BorderSize = 0;
		this._btnProcess.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnProcess.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnProcess.ForeColor = System.Drawing.Color.Black;
		this._btnProcess.Location = new System.Drawing.Point(217, 207);
		this._btnProcess.Name = "btnProcess";
		this._btnProcess.Size = new System.Drawing.Size(100, 23);
		this._btnProcess.TabIndex = 77;
		this._btnProcess.Text = "PROCESS";
		this._btnProcess.UseVisualStyleBackColor = false;
		this._pnlProgressBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlProgressBar.Controls.Add(this._prbProgress);
		this._pnlProgressBar.Location = new System.Drawing.Point(109, 105);
		this._pnlProgressBar.Name = "pnlProgressBar";
		this._pnlProgressBar.Size = new System.Drawing.Size(317, 50);
		this._pnlProgressBar.TabIndex = 405;
		this._pnlProgressBar.Visible = false;
		this._prbProgress.Location = new System.Drawing.Point(13, 13);
		this._prbProgress.Name = "prbProgress";
		this._prbProgress.Size = new System.Drawing.Size(289, 23);
		this._prbProgress.TabIndex = 79;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(532, 286);
		base.Controls.Add(this._pnlProgressBar);
		base.Controls.Add(this._btnProcess);
		base.Controls.Add(this._grpOpenFile);
		base.Controls.Add(this._grpFile);
		base.Name = "frmTSPayslipExcelConsolidation";
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this._grpFile, 0);
		base.Controls.SetChildIndex(this._grpOpenFile, 0);
		base.Controls.SetChildIndex(this._btnProcess, 0);
		base.Controls.SetChildIndex(this._pnlProgressBar, 0);
		this._grpFile.ResumeLayout(false);
		this._grpFile.PerformLayout();
		this._grpOpenFile.ResumeLayout(false);
		this._grpOpenFile.PerformLayout();
		this._pnlProgressBar.ResumeLayout(false);
		base.ResumeLayout(false);
	}

	private void CreateSummary()
	{
		Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Activator.CreateInstance(Marshal.GetTypeFromCLSID(new Guid("00024500-0000-0000-C000-000000000046")));
		Excel.Workbook workbook = application.Workbooks.Add(RuntimeHelpers.GetObjectValue(Missing.Value));
		Excel.Worksheet worksheet = (Excel.Worksheet)workbook.Sheets[1];
		worksheet.Name = "Sheet1 Summary";
		Excel.Worksheet worksheet2 = (Excel.Worksheet)workbook.Sheets.Add(RuntimeHelpers.GetObjectValue(Missing.Value), worksheet, RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value));
		worksheet2.Name = "Sheet2 Summary";
		ProcessSheet(application, odlgFile.FileNames, "Sheet1", worksheet, 2, 5, 6, 5);
		ProcessSheet(application, odlgFile.FileNames, "Sheet2", worksheet2, 2, 4, 5, 4);
		workbook.SaveAs(txtSavePath.Text.Trim(), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), Excel.XlSaveAsAccessMode.xlNoChange, RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value));
		workbook.Close(true, RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value));
		application.Quit();
		modMessages.DoneFileInfo();
	}

	private void ProcessSheet(Microsoft.Office.Interop.Excel.Application xlApp, string[] files, string sheetName, Excel.Worksheet targetSheet, int headerStartRow, int headerEndRow, int employeeStartRow, int lastColumnHeaderRow)
	{
		bool flag = true;
		int num = 1;
		int num2 = 0;
		checked
		{
			foreach (string filename in files)
			{
				Excel.Workbook workbook = xlApp.Workbooks.Open(filename, RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value));
				Excel.Worksheet worksheet = (Excel.Worksheet)workbook.Sheets[sheetName];
				if (flag)
				{
					num2 = ((Operators.CompareString(sheetName, "Sheet1", TextCompare: false) != 0) ? Conversions.ToInteger(NewLateBinding.LateGet(NewLateBinding.LateGet(worksheet.Cells[lastColumnHeaderRow, worksheet.Columns.Count], null, "End", new object[1] { Excel.XlDirection.xlToLeft }, null, null, null), null, "Column", new object[0], null, null, null)) : 46);
					((Excel._Worksheet)worksheet).get_Range(RuntimeHelpers.GetObjectValue(worksheet.Cells[headerStartRow, 1]), RuntimeHelpers.GetObjectValue(worksheet.Cells[headerEndRow, num2])).Copy(RuntimeHelpers.GetObjectValue(targetSheet.Cells[1, 1]));
					num = headerEndRow - headerStartRow + 1 + 1;
					flag = false;
				}
				num = CopyEmployees(worksheet, targetSheet, num, employeeStartRow, num2);
				workbook.Close(false, RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value));
				prbProgress.Value += 1;
			}
			num++;
			NewLateBinding.LateSetComplex(targetSheet.Cells[num, 1], null, "Value", new object[1] { "TOTAL" }, null, null, OptimisticSet: false, RValueBase: true);
			int num3 = headerEndRow - headerStartRow + 2;
			int num4 = num - 2;
			int num5 = num2;
			for (int j = 9; j <= num5; j++)
			{
				NewLateBinding.LateSetComplex(targetSheet.Cells[num, j], null, "Formula", new object[1] { Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("=SUM(", NewLateBinding.LateGet(targetSheet.Cells[num3, j], null, "Address", new object[2] { false, false }, null, null, null)), ":"), NewLateBinding.LateGet(targetSheet.Cells[num4, j], null, "Address", new object[2] { false, false }, null, null, null)), ")") }, null, null, OptimisticSet: false, RValueBase: true);
			}
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(targetSheet.Rows[num, RuntimeHelpers.GetObjectValue(Missing.Value)], null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			targetSheet.Columns.AutoFit();
		}
	}

	private int CopyEmployees(Excel.Worksheet sourceSheet, Excel.Worksheet targetSheet, int startRow, int employeeStartRow, int lastCol)
	{
		int num = Conversions.ToInteger(NewLateBinding.LateGet(NewLateBinding.LateGet(sourceSheet.Cells[sourceSheet.Rows.Count, 1], null, "End", new object[1] { Excel.XlDirection.xlUp }, null, null, null), null, "Row", new object[0], null, null, null));
		int num2 = num;
		checked
		{
			for (int i = employeeStartRow; i <= num2; i++)
			{
				string text = Convert.ToString(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(sourceSheet.Cells[i, 1], null, "Value", new object[0], null, null, null)));
				if (!string.IsNullOrWhiteSpace(text))
				{
					if (Operators.CompareString(text.Trim().ToUpper(), "TOTAL", TextCompare: false) == 0)
					{
						break;
					}
					((Excel._Worksheet)sourceSheet).get_Range(RuntimeHelpers.GetObjectValue(sourceSheet.Cells[i, 1]), RuntimeHelpers.GetObjectValue(sourceSheet.Cells[i, lastCol])).Copy(RuntimeHelpers.GetObjectValue(targetSheet.Cells[startRow, 1]));
					startRow++;
				}
			}
			return startRow;
		}
	}

	private int GetLastColumnFromRow(Excel.Worksheet ws, int rowNumber)
	{
		int result = 1;
		int count = ws.Columns.Count;
		for (int i = 1; i <= count; i = checked(i + 1))
		{
			if (Operators.CompareString(Strings.Trim(Conversions.ToString(NewLateBinding.LateGet(ws.Cells[rowNumber, i], null, "Text", new object[0], null, null, null))), "", TextCompare: false) != 0)
			{
				result = i;
			}
		}
		return result;
	}

	private bool ValidateRow2ColumnC(string[] files, Microsoft.Office.Interop.Excel.Application xlApp)
	{
		string text = "";
		foreach (string text2 in files)
		{
			Excel.Workbook workbook = xlApp.Workbooks.Open(text2, RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value));
			string text3 = Strings.Trim(Conversions.ToString(NewLateBinding.LateGet(((Excel.Worksheet)workbook.Sheets["Sheet1"]).Cells[2, 3], null, "Text", new object[0], null, null, null)));
			if (Operators.CompareString(text, "", TextCompare: false) == 0)
			{
				text = text3;
			}
			else if (Operators.CompareString(text3, text, TextCompare: false) != 0)
			{
				MessageBox.Show("Mismatch found.\r\nFile: " + text2 + "\r\nExpected: " + text + "\r\nFound: " + text3);
				workbook.Close(false, RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value));
				return false;
			}
			workbook.Close(false, RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value));
		}
		return true;
	}

	private void btnOpenPath_Click(object sender, EventArgs e)
	{
		if (odlgFile.ShowDialog() == DialogResult.OK)
		{
			txtSelectedFile.Text = odlgFile.FileName;
		}
	}

	private void btnProcess_Click(object sender, EventArgs e)
	{
		Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Activator.CreateInstance(Marshal.GetTypeFromCLSID(new Guid("00024500-0000-0000-C000-000000000046")));
		bool blnPass = true;
		txtSavePath.Text = Strings.Replace(txtSavePath.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtSelectedFile.Text = Strings.Replace(txtSelectedFile.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		TextBox o = txtSavePath;
		modValidation.NotBlank("Save File Path", ref blnPass, ref o);
		txtSavePath = (ccTextBox)o;
		o = txtSelectedFile;
		modValidation.NotBlank("Open File Path", ref blnPass, ref o);
		txtSelectedFile = (ccTextBox)o;
		if (!ValidateRow2ColumnC(odlgFile.FileNames, application))
		{
			blnPass = false;
			modMessages.VariableError("Files does not have the Date Range.");
		}
		application.Quit();
		if (odlgFile.FileNames.Length < 2)
		{
			modMessages.VariableError("Please select at least 2 Excel files.");
			blnPass = false;
		}
		if (blnPass)
		{
			Enabled = false;
			int num = odlgFile.FileNames.Length;
			num = checked(num * 2);
			pnlProgressBar.Visible = true;
			prbProgress.Value = 0;
			prbProgress.Maximum = num;
			CreateSummary();
			pnlProgressBar.Visible = false;
			Enabled = true;
		}
	}

	private void btnSVPath_Click(object sender, EventArgs e)
	{
		sdlgFile.FileName = "PAYSLIPCOMBINESUMMARY.xls";
		if (sdlgFile.ShowDialog() == DialogResult.OK)
		{
			new FileInfo(sdlgFile.FileName);
			txtSavePath.Text = sdlgFile.FileName;
		}
	}
}
