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
using Payroll_App.My.Resources;

namespace Payroll_App;

[DesignerGenerated]
public class frmTSEmployeeExplanation : frmAUD
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("btnPreviewMemo")]
	private ccPreviewPayslipButton _btnPreviewMemo;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFilePath")]
	private Label _lblFilePath;

	[CompilerGenerated]
	[AccessedThroughProperty("btnFile")]
	private Button _btnFile;

	[CompilerGenerated]
	[AccessedThroughProperty("txtFilePath")]
	private ccTextBox _txtFilePath;

	[CompilerGenerated]
	[AccessedThroughProperty("lblMemoNo")]
	private Label _lblMemoNo;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpDate")]
	private DateTimePicker _dtpDate;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDateGranted")]
	private Label _lblDateGranted;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFormNo")]
	private Label _lblFormNo;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFormNumber")]
	private Label _lblFormNumber;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlNTEInfo")]
	private Panel _pnlNTEInfo;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNTEPathData")]
	private Label _lblNTEPathData;

	[CompilerGenerated]
	[AccessedThroughProperty("btnPreviewNTE")]
	private ccPreviewPayslipButton _btnPreviewNTE;

	[CompilerGenerated]
	[AccessedThroughProperty("btnMemo")]
	private Button _btnMemo;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNTESubject")]
	private Label _lblNTESubject;

	[CompilerGenerated]
	[AccessedThroughProperty("lblSubjectData")]
	private Label _lblSubjectData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNTEFormNo")]
	private Label _lblNTEFormNo;

	[CompilerGenerated]
	[AccessedThroughProperty("lblMemoNoData")]
	private Label _lblMemoNoData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNTEMemo")]
	private Label _lblNTEMemo;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFormNoData")]
	private Label _lblFormNoData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNTEInfo")]
	private Label _lblNTEInfo;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCodeData")]
	private Label _lblCodeData;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbEmployee")]
	private ComboBox _cmbEmployee;

	[CompilerGenerated]
	[AccessedThroughProperty("SaveFileDialog")]
	private SaveFileDialog _SaveFileDialog;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDateData")]
	private Label _lblDateData;

	private bool blnPass;

	private SqlDataAdapter myDAGrid;

	private DataSet myDSGrid;

	internal virtual Panel pnlData
	{
		[CompilerGenerated]
		get
		{
			return _pnlData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlData = value;
		}
	}

	internal virtual ccPreviewPayslipButton btnPreviewMemo
	{
		[CompilerGenerated]
		get
		{
			return _btnPreviewMemo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnPreviewMemo_Click;
			ccPreviewPayslipButton ccPreviewPayslipButton2 = _btnPreviewMemo;
			if (ccPreviewPayslipButton2 != null)
			{
				ccPreviewPayslipButton2.Click -= value2;
			}
			_btnPreviewMemo = value;
			ccPreviewPayslipButton2 = _btnPreviewMemo;
			if (ccPreviewPayslipButton2 != null)
			{
				ccPreviewPayslipButton2.Click += value2;
			}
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
			EventHandler value2 = txtFilePath_TextChanged;
			ccTextBox ccTextBox2 = _txtFilePath;
			if (ccTextBox2 != null)
			{
				ccTextBox2.TextChanged -= value2;
			}
			_txtFilePath = value;
			ccTextBox2 = _txtFilePath;
			if (ccTextBox2 != null)
			{
				ccTextBox2.TextChanged += value2;
			}
		}
	}

	internal virtual Label lblMemoNo
	{
		[CompilerGenerated]
		get
		{
			return _lblMemoNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblMemoNo = value;
		}
	}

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

	internal virtual Label lblDateGranted
	{
		[CompilerGenerated]
		get
		{
			return _lblDateGranted;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDateGranted = value;
		}
	}

	internal virtual Label lblFormNo
	{
		[CompilerGenerated]
		get
		{
			return _lblFormNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblFormNo = value;
		}
	}

	internal virtual Label lblFormNumber
	{
		[CompilerGenerated]
		get
		{
			return _lblFormNumber;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblFormNumber = value;
		}
	}

	internal virtual Panel pnlNTEInfo
	{
		[CompilerGenerated]
		get
		{
			return _pnlNTEInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlNTEInfo = value;
		}
	}

	internal virtual Label lblNTEPathData
	{
		[CompilerGenerated]
		get
		{
			return _lblNTEPathData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblNTEPathData = value;
		}
	}

	internal virtual ccPreviewPayslipButton btnPreviewNTE
	{
		[CompilerGenerated]
		get
		{
			return _btnPreviewNTE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnPreviewNTE_Click;
			ccPreviewPayslipButton ccPreviewPayslipButton2 = _btnPreviewNTE;
			if (ccPreviewPayslipButton2 != null)
			{
				ccPreviewPayslipButton2.Click -= value2;
			}
			_btnPreviewNTE = value;
			ccPreviewPayslipButton2 = _btnPreviewNTE;
			if (ccPreviewPayslipButton2 != null)
			{
				ccPreviewPayslipButton2.Click += value2;
			}
		}
	}

	protected virtual Button btnMemo
	{
		[CompilerGenerated]
		get
		{
			return _btnMemo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnMemo_Click;
			Button button = _btnMemo;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnMemo = value;
			button = _btnMemo;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Label lblNTESubject
	{
		[CompilerGenerated]
		get
		{
			return _lblNTESubject;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblNTESubject = value;
		}
	}

	internal virtual Label lblSubjectData
	{
		[CompilerGenerated]
		get
		{
			return _lblSubjectData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblSubjectData = value;
		}
	}

	internal virtual Label lblNTEFormNo
	{
		[CompilerGenerated]
		get
		{
			return _lblNTEFormNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblNTEFormNo = value;
		}
	}

	internal virtual Label lblMemoNoData
	{
		[CompilerGenerated]
		get
		{
			return _lblMemoNoData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblMemoNoData = value;
		}
	}

	internal virtual Label lblNTEMemo
	{
		[CompilerGenerated]
		get
		{
			return _lblNTEMemo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblNTEMemo = value;
		}
	}

	internal virtual Label lblFormNoData
	{
		[CompilerGenerated]
		get
		{
			return _lblFormNoData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = lblFormNoData_TextChanged;
			Label label = _lblFormNoData;
			if (label != null)
			{
				label.TextChanged -= value2;
			}
			_lblFormNoData = value;
			label = _lblFormNoData;
			if (label != null)
			{
				label.TextChanged += value2;
			}
		}
	}

	internal virtual Label lblNTEInfo
	{
		[CompilerGenerated]
		get
		{
			return _lblNTEInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblNTEInfo = value;
		}
	}

	internal virtual Label lblCodeData
	{
		[CompilerGenerated]
		get
		{
			return _lblCodeData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblCodeData = value;
		}
	}

	internal virtual ComboBox cmbEmployee
	{
		[CompilerGenerated]
		get
		{
			return _cmbEmployee;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = cmbEmployee_SelectedValueChanged;
			ComboBox comboBox = _cmbEmployee;
			if (comboBox != null)
			{
				comboBox.SelectedValueChanged -= value2;
			}
			_cmbEmployee = value;
			comboBox = _cmbEmployee;
			if (comboBox != null)
			{
				comboBox.SelectedValueChanged += value2;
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

	internal virtual Label lblDateData
	{
		[CompilerGenerated]
		get
		{
			return _lblDateData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDateData = value;
		}
	}

	public frmTSEmployeeExplanation()
	{
		Activated += frmTSMemo_Activated;
		Load += frmTSMemo_Load;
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
		this._pnlData = new System.Windows.Forms.Panel();
		this._pnlNTEInfo = new System.Windows.Forms.Panel();
		this._lblNTEPathData = new System.Windows.Forms.Label();
		this._btnPreviewNTE = new Payroll_App.ccPreviewPayslipButton();
		this._btnMemo = new System.Windows.Forms.Button();
		this._lblNTESubject = new System.Windows.Forms.Label();
		this._lblSubjectData = new System.Windows.Forms.Label();
		this._lblNTEFormNo = new System.Windows.Forms.Label();
		this._lblMemoNoData = new System.Windows.Forms.Label();
		this._lblNTEMemo = new System.Windows.Forms.Label();
		this._lblFormNoData = new System.Windows.Forms.Label();
		this._lblNTEInfo = new System.Windows.Forms.Label();
		this._btnPreviewMemo = new Payroll_App.ccPreviewPayslipButton();
		this._lblCodeData = new System.Windows.Forms.Label();
		this._cmbEmployee = new System.Windows.Forms.ComboBox();
		this._lblFilePath = new System.Windows.Forms.Label();
		this._btnFile = new System.Windows.Forms.Button();
		this._txtFilePath = new Payroll_App.ccTextBox();
		this._lblMemoNo = new System.Windows.Forms.Label();
		this._dtpDate = new System.Windows.Forms.DateTimePicker();
		this._lblDateGranted = new System.Windows.Forms.Label();
		this._lblFormNo = new System.Windows.Forms.Label();
		this._lblFormNumber = new System.Windows.Forms.Label();
		this._SaveFileDialog = new System.Windows.Forms.SaveFileDialog();
		this._lblDateData = new System.Windows.Forms.Label();
		this._pnlData.SuspendLayout();
		this._pnlNTEInfo.SuspendLayout();
		base.SuspendLayout();
		this.btnAdd.FlatAppearance.BorderSize = 0;
		this.btnAdd.Location = new System.Drawing.Point(456, 353);
		this.btnAdd.TabIndex = 1;
		this.btnUpdate.FlatAppearance.BorderSize = 0;
		this.btnUpdate.Location = new System.Drawing.Point(456, 353);
		this.btnUpdate.TabIndex = 2;
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(512, 13);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(482, 13);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Font = new System.Drawing.Font("Century Gothic", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnTitle.Size = new System.Drawing.Size(456, 25);
		this.btnTitle.Text = " TRANSACTION - EMPLOYEE EXPLANATION";
		this.btnDelete.FlatAppearance.BorderSize = 0;
		this.btnDelete.Location = new System.Drawing.Point(12, 353);
		this.btnDelete.TabIndex = 3;
		this.btnF2.FlatAppearance.BorderSize = 0;
		this.btnF2.Location = new System.Drawing.Point(388, 13);
		this.btnF5.FlatAppearance.BorderSize = 0;
		this.btnF5.Location = new System.Drawing.Point(295, 13);
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._pnlNTEInfo);
		this._pnlData.Controls.Add(this._btnPreviewMemo);
		this._pnlData.Controls.Add(this._lblCodeData);
		this._pnlData.Controls.Add(this._cmbEmployee);
		this._pnlData.Controls.Add(this._lblFilePath);
		this._pnlData.Controls.Add(this._btnFile);
		this._pnlData.Controls.Add(this._txtFilePath);
		this._pnlData.Controls.Add(this._lblMemoNo);
		this._pnlData.Controls.Add(this._dtpDate);
		this._pnlData.Controls.Add(this._lblDateGranted);
		this._pnlData.Controls.Add(this._lblFormNo);
		this._pnlData.Controls.Add(this._lblFormNumber);
		this._pnlData.Location = new System.Drawing.Point(12, 80);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(524, 267);
		this._pnlData.TabIndex = 0;
		this._pnlNTEInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlNTEInfo.Controls.Add(this._lblNTEPathData);
		this._pnlNTEInfo.Controls.Add(this._btnPreviewNTE);
		this._pnlNTEInfo.Controls.Add(this._btnMemo);
		this._pnlNTEInfo.Controls.Add(this._lblNTESubject);
		this._pnlNTEInfo.Controls.Add(this._lblSubjectData);
		this._pnlNTEInfo.Controls.Add(this._lblNTEFormNo);
		this._pnlNTEInfo.Controls.Add(this._lblMemoNoData);
		this._pnlNTEInfo.Controls.Add(this._lblNTEMemo);
		this._pnlNTEInfo.Controls.Add(this._lblFormNoData);
		this._pnlNTEInfo.Controls.Add(this._lblNTEInfo);
		this._pnlNTEInfo.Location = new System.Drawing.Point(23, 48);
		this._pnlNTEInfo.Name = "pnlNTEInfo";
		this._pnlNTEInfo.Size = new System.Drawing.Size(478, 82);
		this._pnlNTEInfo.TabIndex = 0;
		this._lblNTEPathData.BackColor = System.Drawing.Color.White;
		this._lblNTEPathData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblNTEPathData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNTEPathData.ForeColor = System.Drawing.Color.Black;
		this._lblNTEPathData.Location = new System.Drawing.Point(122, 49);
		this._lblNTEPathData.Name = "lblNTEPathData";
		this._lblNTEPathData.Size = new System.Drawing.Size(30, 23);
		this._lblNTEPathData.TabIndex = 418;
		this._lblNTEPathData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblNTEPathData.Visible = false;
		this._btnPreviewNTE.BackColor = System.Drawing.Color.Transparent;
		this._btnPreviewNTE.BackgroundImage = Payroll_App.My.Resources.Resources.Preview_Disabled;
		this._btnPreviewNTE.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		this._btnPreviewNTE.Enabled = false;
		this._btnPreviewNTE.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
		this._btnPreviewNTE.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnPreviewNTE.Location = new System.Drawing.Point(426, 26);
		this._btnPreviewNTE.Name = "btnPreviewNTE";
		this._btnPreviewNTE.Size = new System.Drawing.Size(40, 40);
		this._btnPreviewNTE.TabIndex = 417;
		this._btnPreviewNTE.UseVisualStyleBackColor = false;
		this._btnMemo.BackColor = System.Drawing.Color.White;
		this._btnMemo.BackgroundImage = Payroll_App.My.Resources.Resources.Invoice;
		this._btnMemo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		this._btnMemo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnMemo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnMemo.ForeColor = System.Drawing.Color.Black;
		this._btnMemo.Location = new System.Drawing.Point(8, 22);
		this._btnMemo.Name = "btnMemo";
		this._btnMemo.Size = new System.Drawing.Size(40, 44);
		this._btnMemo.TabIndex = 411;
		this._btnMemo.Text = "...";
		this._btnMemo.UseVisualStyleBackColor = false;
		this._lblNTESubject.AutoSize = true;
		this._lblNTESubject.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNTESubject.ForeColor = System.Drawing.Color.Black;
		this._lblNTESubject.Location = new System.Drawing.Point(54, 53);
		this._lblNTESubject.Name = "lblNTESubject";
		this._lblNTESubject.Size = new System.Drawing.Size(47, 15);
		this._lblNTESubject.TabIndex = 407;
		this._lblNTESubject.Text = "Subject";
		this._lblSubjectData.BackColor = System.Drawing.Color.White;
		this._lblSubjectData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblSubjectData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblSubjectData.ForeColor = System.Drawing.Color.Black;
		this._lblSubjectData.Location = new System.Drawing.Point(122, 49);
		this._lblSubjectData.Name = "lblSubjectData";
		this._lblSubjectData.Size = new System.Drawing.Size(298, 23);
		this._lblSubjectData.TabIndex = 406;
		this._lblSubjectData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblNTEFormNo.AutoSize = true;
		this._lblNTEFormNo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNTEFormNo.ForeColor = System.Drawing.Color.Black;
		this._lblNTEFormNo.Location = new System.Drawing.Point(54, 25);
		this._lblNTEFormNo.Name = "lblNTEFormNo";
		this._lblNTEFormNo.Size = new System.Drawing.Size(58, 15);
		this._lblNTEFormNo.TabIndex = 404;
		this._lblNTEFormNo.Text = "Form No.";
		this._lblMemoNoData.BackColor = System.Drawing.Color.White;
		this._lblMemoNoData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblMemoNoData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblMemoNoData.ForeColor = System.Drawing.Color.Black;
		this._lblMemoNoData.Location = new System.Drawing.Point(258, 21);
		this._lblMemoNoData.Name = "lblMemoNoData";
		this._lblMemoNoData.Size = new System.Drawing.Size(162, 23);
		this._lblMemoNoData.TabIndex = 400;
		this._lblMemoNoData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblNTEMemo.AutoSize = true;
		this._lblNTEMemo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNTEMemo.ForeColor = System.Drawing.Color.Black;
		this._lblNTEMemo.Location = new System.Drawing.Point(187, 25);
		this._lblNTEMemo.Name = "lblNTEMemo";
		this._lblNTEMemo.Size = new System.Drawing.Size(65, 15);
		this._lblNTEMemo.TabIndex = 405;
		this._lblNTEMemo.Text = "Memo No.";
		this._lblFormNoData.BackColor = System.Drawing.Color.White;
		this._lblFormNoData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblFormNoData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFormNoData.ForeColor = System.Drawing.Color.Black;
		this._lblFormNoData.Location = new System.Drawing.Point(122, 21);
		this._lblFormNoData.Name = "lblFormNoData";
		this._lblFormNoData.Size = new System.Drawing.Size(59, 23);
		this._lblFormNoData.TabIndex = 401;
		this._lblFormNoData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblNTEInfo.BackColor = System.Drawing.Color.Transparent;
		this._lblNTEInfo.Font = new System.Drawing.Font("Calibri", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNTEInfo.ForeColor = System.Drawing.Color.Black;
		this._lblNTEInfo.Location = new System.Drawing.Point(3, 4);
		this._lblNTEInfo.Name = "lblNTEInfo";
		this._lblNTEInfo.Size = new System.Drawing.Size(463, 14);
		this._lblNTEInfo.TabIndex = 0;
		this._lblNTEInfo.Text = "LINK NTE INFO";
		this._lblNTEInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._btnPreviewMemo.BackColor = System.Drawing.Color.Transparent;
		this._btnPreviewMemo.BackgroundImage = Payroll_App.My.Resources.Resources.Preview_Disabled;
		this._btnPreviewMemo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		this._btnPreviewMemo.Enabled = false;
		this._btnPreviewMemo.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
		this._btnPreviewMemo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnPreviewMemo.Location = new System.Drawing.Point(461, 207);
		this._btnPreviewMemo.Name = "btnPreviewMemo";
		this._btnPreviewMemo.Size = new System.Drawing.Size(40, 40);
		this._btnPreviewMemo.TabIndex = 5;
		this._btnPreviewMemo.UseVisualStyleBackColor = false;
		this._lblCodeData.BackColor = System.Drawing.Color.White;
		this._lblCodeData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblCodeData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCodeData.ForeColor = System.Drawing.Color.Black;
		this._lblCodeData.Location = new System.Drawing.Point(95, 177);
		this._lblCodeData.Name = "lblCodeData";
		this._lblCodeData.Size = new System.Drawing.Size(59, 23);
		this._lblCodeData.TabIndex = 399;
		this._lblCodeData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._cmbEmployee.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbEmployee.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbEmployee.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbEmployee.DisplayMember = "name";
		this._cmbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbEmployee.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbEmployee.ForeColor = System.Drawing.Color.Black;
		this._cmbEmployee.Location = new System.Drawing.Point(160, 177);
		this._cmbEmployee.Name = "cmbEmployee";
		this._cmbEmployee.Size = new System.Drawing.Size(341, 23);
		this._cmbEmployee.TabIndex = 2;
		this._cmbEmployee.ValueMember = "code";
		this._lblFilePath.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFilePath.ForeColor = System.Drawing.Color.Black;
		this._lblFilePath.Location = new System.Drawing.Point(21, 222);
		this._lblFilePath.Name = "lblFilePath";
		this._lblFilePath.Size = new System.Drawing.Size(69, 30);
		this._lblFilePath.TabIndex = 410;
		this._lblFilePath.Text = "Local Path / Google Drive";
		this._btnFile.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnFile.FlatAppearance.BorderSize = 0;
		this._btnFile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnFile.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnFile.ForeColor = System.Drawing.Color.Black;
		this._btnFile.Location = new System.Drawing.Point(415, 224);
		this._btnFile.Name = "btnFile";
		this._btnFile.Size = new System.Drawing.Size(40, 23);
		this._btnFile.TabIndex = 4;
		this._btnFile.Text = "...";
		this._btnFile.UseVisualStyleBackColor = false;
		this._txtFilePath.BackColor = System.Drawing.Color.White;
		this._txtFilePath.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtFilePath.ForeColor = System.Drawing.Color.Black;
		this._txtFilePath.Location = new System.Drawing.Point(95, 224);
		this._txtFilePath.MaxLength = 500;
		this._txtFilePath.Name = "txtFilePath";
		this._txtFilePath.Size = new System.Drawing.Size(314, 23);
		this._txtFilePath.TabIndex = 3;
		this._lblMemoNo.AutoSize = true;
		this._lblMemoNo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblMemoNo.ForeColor = System.Drawing.Color.Black;
		this._lblMemoNo.Location = new System.Drawing.Point(21, 181);
		this._lblMemoNo.Name = "lblMemoNo";
		this._lblMemoNo.Size = new System.Drawing.Size(61, 15);
		this._lblMemoNo.TabIndex = 110;
		this._lblMemoNo.Text = "Employee";
		this._dtpDate.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpDate.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpDate.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpDate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpDate.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpDate.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpDate.CustomFormat = "MM/dd/yyyy";
		this._dtpDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpDate.Location = new System.Drawing.Point(95, 138);
		this._dtpDate.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
		this._dtpDate.Name = "dtpDate";
		this._dtpDate.Size = new System.Drawing.Size(95, 23);
		this._dtpDate.TabIndex = 0;
		this._dtpDate.Value = new System.DateTime(2017, 10, 22, 12, 0, 0, 0);
		this._lblDateGranted.AutoSize = true;
		this._lblDateGranted.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDateGranted.ForeColor = System.Drawing.Color.Black;
		this._lblDateGranted.Location = new System.Drawing.Point(21, 144);
		this._lblDateGranted.Name = "lblDateGranted";
		this._lblDateGranted.Size = new System.Drawing.Size(33, 15);
		this._lblDateGranted.TabIndex = 106;
		this._lblDateGranted.Text = "Date";
		this._lblFormNo.AutoSize = true;
		this._lblFormNo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFormNo.ForeColor = System.Drawing.Color.Black;
		this._lblFormNo.Location = new System.Drawing.Point(21, 16);
		this._lblFormNo.Name = "lblFormNo";
		this._lblFormNo.Size = new System.Drawing.Size(58, 15);
		this._lblFormNo.TabIndex = 85;
		this._lblFormNo.Text = "Form No.";
		this._lblFormNumber.BackColor = System.Drawing.Color.White;
		this._lblFormNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblFormNumber.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFormNumber.ForeColor = System.Drawing.Color.Black;
		this._lblFormNumber.Location = new System.Drawing.Point(95, 12);
		this._lblFormNumber.Name = "lblFormNumber";
		this._lblFormNumber.Size = new System.Drawing.Size(66, 23);
		this._lblFormNumber.TabIndex = 86;
		this._lblFormNumber.Text = "NEW";
		this._lblFormNumber.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._SaveFileDialog.Filter = "Image Files(*.PDF;*.BMP;*.JPG;*.GIF)|*.BMP;*.JPG;*.PNG|JPG File|*.JPG|BMP File|*.BMP|PNG File|*.PNG|PDF File|*.PDF";
		this._SaveFileDialog.OverwritePrompt = false;
		this._lblDateData.BackColor = System.Drawing.Color.White;
		this._lblDateData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblDateData.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDateData.Location = new System.Drawing.Point(12, 40);
		this._lblDateData.Name = "lblDateData";
		this._lblDateData.Size = new System.Drawing.Size(161, 20);
		this._lblDateData.TabIndex = 147;
		this._lblDateData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblDateData.Visible = false;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(553, 393);
		base.Controls.Add(this._lblDateData);
		base.Controls.Add(this._pnlData);
		base.Name = "frmTSEmployeeExplanation";
		base.Controls.SetChildIndex(this.btnUpdate, 0);
		base.Controls.SetChildIndex(this.btnAdd, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this.btnDelete, 0);
		base.Controls.SetChildIndex(this.btnF5, 0);
		base.Controls.SetChildIndex(this.btnF2, 0);
		base.Controls.SetChildIndex(this._pnlData, 0);
		base.Controls.SetChildIndex(this._lblDateData, 0);
		this._pnlData.ResumeLayout(false);
		this._pnlData.PerformLayout();
		this._pnlNTEInfo.ResumeLayout(false);
		this._pnlNTEInfo.PerformLayout();
		base.ResumeLayout(false);
	}

	private void ClearInfo()
	{
		lblFormNo.Text = "NEW";
		dtpDate.Value = DateAndTime.Now;
		txtFilePath.Clear();
		lblFormNoData.Text = "";
		lblMemoNoData.Text = "";
		lblSubjectData.Text = "";
		btnPreviewNTE.Enabled = false;
		ComboBox o = cmbEmployee;
		modFunctions.FillMemoEmployeeCombo(ref o, "0");
		cmbEmployee = o;
		lblCodeData.Text = "";
	}

	public override void PressF5()
	{
		ClearInfo();
		ModeAdd();
		dtpDate.Focus();
	}

	public override void FormKeyDown(KeyEventArgs e)
	{
		if (e.KeyCode == Keys.F2)
		{
			frmSearchReference frmSearchReference2 = new frmSearchReference();
			AddOwnedForm(frmSearchReference2);
			frmSearchReference2.strCurrentForm = strCurrentForm;
			frmSearchReference2.Show();
		}
		else if (e.KeyCode == Keys.F5)
		{
			PressF5();
		}
		else if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	public override void ProcessAdd()
	{
		SqlConnection myConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		blnPass = true;
		ValidateData();
		if (blnPass && modMessages.AddMessage() == 1)
		{
			Enabled = false;
			myConnection.Open();
			sqlCommand.Connection = myConnection;
			SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
			sqlCommand.CommandText = "INSERT INTO Employee_Explanation (nte_form_no, [date], employee_code, file_path) VALUES (@nte_form_no, @date, @employee_code, @file_path); SELECT SCOPE_IDENTITY()";
			sqlCommand.Parameters.AddWithValue("@nte_form_no", lblFormNoData.Text);
			sqlCommand.Parameters.AddWithValue("@date", dtpDate.Value);
			sqlCommand.Parameters.AddWithValue("@employee_code", RuntimeHelpers.GetObjectValue(cmbEmployee.SelectedValue));
			sqlCommand.Parameters.AddWithValue("@file_path", txtFilePath.Text.Trim());
			lblFormNumber.Text = Conversions.ToString(sqlCommand.ExecuteScalar());
			modFunctions.AddProcess(strAccessForm, 1, Conversions.ToDecimal(lblFormNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myDSGrid.AcceptChanges();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneAddInfo();
			ModeEnable();
			ModeEdit();
			dtpDate.Focus();
		}
	}

	public override void ProcessDelete()
	{
		SqlConnection myConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = myConnection;
		if (modMessages.DeleteMessage() == 1)
		{
			Enabled = false;
			myConnection.Open();
			sqlCommand.Connection = myConnection;
			SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
			sqlCommand.CommandText = "DELETE FROM Employee_Explanation WHERE form_no = @form_no";
			sqlCommand.Parameters.AddWithValue("@form_no", lblFormNumber.Text.Trim());
			sqlCommand.ExecuteNonQuery();
			modFunctions.AddProcess(strAccessForm, 2, Conversions.ToDecimal(lblFormNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneDeleteInfo();
			ClearInfo();
			ModeAdd();
			dtpDate.Focus();
		}
	}

	public override void ProcessUpdate()
	{
		SqlConnection myConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = myConnection;
		blnPass = true;
		ValidateData();
		if (blnPass && modMessages.UpdateMessage() == 1)
		{
			Enabled = false;
			myConnection.Open();
			SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
			sqlCommand.CommandText = "UPDATE Employee_Explanation SET nte_form_no = @nte_form_no, [date] = @date, employee_code = @employee_code, file_path = @file_path  WHERE form_no = @form_no";
			sqlCommand.Parameters.AddWithValue("@form_no", lblFormNumber.Text);
			sqlCommand.Parameters.AddWithValue("@nte_form_no", lblFormNoData.Text);
			sqlCommand.Parameters.AddWithValue("@date", dtpDate.Value);
			sqlCommand.Parameters.AddWithValue("@employee_code", RuntimeHelpers.GetObjectValue(cmbEmployee.SelectedValue));
			sqlCommand.Parameters.AddWithValue("@file_path", txtFilePath.Text.Trim());
			sqlCommand.ExecuteNonQuery();
			modFunctions.AddProcess(strAccessForm, 3, Conversions.ToDecimal(lblFormNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneUpdateInfo();
			dtpDate.Focus();
		}
	}

	private void ValidateData()
	{
		string text = txtFilePath.Text.Trim();
		if (Operators.CompareString(lblFormNoData.Text, "", TextCompare: false) == 0)
		{
			modMessages.BlankError("Link NTE Info");
			blnPass = false;
			btnMemo.Focus();
		}
		if (Operators.ConditionalCompareObjectEqual(cmbEmployee.SelectedValue, 0, TextCompare: false))
		{
			modMessages.NoSelectedError("EMPLOYEE");
			blnPass = false;
			cmbEmployee.Focus();
		}
		if (text.Length > 0)
		{
			if (!text.StartsWith("http://") && !text.StartsWith("https://") && !modFileProperty.IsExistFilename(text))
			{
				modMessages.FileNotExistError("FILE PATH");
				blnPass = false;
				txtFilePath.Focus();
			}
		}
		else
		{
			modMessages.FileNotExistError("FILE PATH");
			blnPass = false;
			txtFilePath.Focus();
		}
	}

	private void btnFile_Click(object sender, EventArgs e)
	{
		if (SaveFileDialog.ShowDialog() == DialogResult.OK)
		{
			txtFilePath.Text = SaveFileDialog.FileName;
		}
	}

	private void btnMemo_Click(object sender, EventArgs e)
	{
		frmTSFindMemo frmTSFindMemo2 = new frmTSFindMemo();
		modVariable.strShareFindMemo = "";
		AddOwnedForm(frmTSFindMemo2);
		frmTSFindMemo2.ShowDialog();
	}

	private void btnPreviewMemo_Click(object sender, EventArgs e)
	{
		try
		{
			string text = txtFilePath.Text.Trim();
			if (Operators.CompareString(text, "", TextCompare: false) == 0)
			{
				modMessages.FileNotExistError("File");
			}
			else if (text.StartsWith("http://") || text.StartsWith("https://"))
			{
				Process.Start(text);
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

	private void btnPreviewNTE_Click(object sender, EventArgs e)
	{
		try
		{
			string text = lblNTEPathData.Text.Trim();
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

	private void btnReset_Click(object sender, EventArgs e)
	{
		ComboBox o = cmbEmployee;
		modFunctions.FillEmployedCombo("", ref o, dtpDate.Value, dtpDate.Value, "", "O");
		cmbEmployee = o;
	}

	private void cmbEmployee_SelectedValueChanged(object sender, EventArgs e)
	{
		if (cmbEmployee.Items.Count > 0)
		{
			lblCodeData.Text = Strings.Format(RuntimeHelpers.GetObjectValue(cmbEmployee.SelectedValue), "####");
		}
		else
		{
			lblCodeData.Text = "";
		}
	}

	private void frmTSMemo_Activated(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		if (Operators.CompareString(modVariable.strShareSearchCodeNumber, "", TextCompare: false) != 0)
		{
			ModeEdit();
			ModeEnable();
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			sqlCommand.CommandText = "SELECT * FROM Employee_Explanation WHERE form_no = " + modVariable.strShareSearchCodeNumber;
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				lblFormNumber.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0)));
				lblFormNoData.Text = Conversions.ToString(sqlDataReader.GetValue(1));
				dtpDate.Value = Conversions.ToDate(sqlDataReader.GetValue(2));
				cmbEmployee.SelectedValue = RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(3));
				txtFilePath.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4)));
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(5))))
				{
					lblDateData.Text = "";
				}
				else
				{
					lblDateData.Text = " UD - " + Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(5)), "MM/dd/yyyy hh:mm:ss tt");
				}
			}
			sqlDataReader.Close();
			sqlConnection.Close();
			if (Operators.CompareString(lblFormNoData.Text, "", TextCompare: false) == 0)
			{
				btnPreviewNTE.Enabled = false;
			}
			else
			{
				btnPreviewNTE.Enabled = true;
			}
			modVariable.strShareSearchCodeNumber = "";
			dtpDate.Focus();
		}
		else if (Operators.CompareString(modVariable.strShareFindMemo, "", TextCompare: false) != 0)
		{
			using (SqlConnection sqlConnection2 = new SqlConnection(modVariable.strConnection))
			{
				using SqlCommand sqlCommand2 = new SqlCommand("SELECT memo_no, subject, file_path FROM Memo WHERE form_no = @form_no", sqlConnection2);
				sqlCommand2.Parameters.AddWithValue("@form_no", modVariable.strShareFindMemo);
				sqlConnection2.Open();
				using SqlDataReader sqlDataReader2 = sqlCommand2.ExecuteReader();
				if (sqlDataReader2.Read())
				{
					lblFormNoData.Text = modVariable.strShareFindMemo;
					lblMemoNoData.Text = sqlDataReader2["memo_no"].ToString().Trim();
					lblSubjectData.Text = sqlDataReader2["subject"].ToString().Trim();
					lblNTEPathData.Text = sqlDataReader2["file_path"].ToString().Trim();
				}
			}
			if (Operators.CompareString(lblFormNoData.Text, "", TextCompare: false) == 0)
			{
				btnPreviewNTE.Enabled = false;
			}
			else
			{
				btnPreviewNTE.Enabled = true;
			}
			modVariable.strShareFindMemo = "";
		}
		else if (Operators.CompareString(modVariable.strShareOverwriteAccess, "Y", TextCompare: false) == 0)
		{
			modVariable.strShareOverwriteAccess = "";
			if (Operators.CompareString(modVariable.strShareFormAccess, "ADD", TextCompare: false) == 0)
			{
				ProcessAdd();
			}
			else if (Operators.CompareString(modVariable.strShareFormAccess, "DELETE", TextCompare: false) == 0)
			{
				ProcessDelete();
			}
			modVariable.strShareFormAccess = "";
		}
	}

	private void frmTSMemo_Load(object sender, EventArgs e)
	{
		dtpDate.Value = DateAndTime.Now;
	}

	private void lblFormNoData_TextChanged(object sender, EventArgs e)
	{
		using SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		using SqlCommand sqlCommand = new SqlCommand("SELECT memo_no, subject FROM Memo WHERE form_no = @form_no", sqlConnection);
		sqlCommand.Parameters.AddWithValue("@form_no", lblFormNoData.Text.Trim());
		sqlConnection.Open();
		using SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			lblMemoNoData.Text = sqlDataReader["memo_no"].ToString().Trim();
			lblSubjectData.Text = sqlDataReader["subject"].ToString().Trim();
			ComboBox o = cmbEmployee;
			modFunctions.FillMemoEmployeeCombo(ref o, lblFormNoData.Text.Trim());
			cmbEmployee = o;
		}
	}

	private void rtbContext_Enter(object sender, EventArgs e)
	{
		AcceptButton = null;
	}

	private void rtbContext_Leave(object sender, EventArgs e)
	{
		AcceptButton = btnAdd;
	}

	private void txtFilePath_TextChanged(object sender, EventArgs e)
	{
		if (txtFilePath.Text.Length > 0)
		{
			btnPreviewMemo.Enabled = true;
		}
		else
		{
			btnPreviewMemo.Enabled = false;
		}
	}
}
