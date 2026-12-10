using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Payroll_App;

[DesignerGenerated]
public class frmRPTrip : frmOK
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("grpFile")]
	private GroupBox _grpFile;

	[CompilerGenerated]
	[AccessedThroughProperty("btnSVPath")]
	private Button _btnSVPath;

	[CompilerGenerated]
	[AccessedThroughProperty("grpStyle")]
	private GroupBox _grpStyle;

	[CompilerGenerated]
	[AccessedThroughProperty("optSummary")]
	private RadioButton _optSummary;

	[CompilerGenerated]
	[AccessedThroughProperty("optExcelFormat")]
	private RadioButton _optExcelFormat;

	[CompilerGenerated]
	[AccessedThroughProperty("grpEmploymentStatus")]
	private GroupBox _grpEmploymentStatus;

	[CompilerGenerated]
	[AccessedThroughProperty("optUnofficial")]
	private RadioButton _optUnofficial;

	[CompilerGenerated]
	[AccessedThroughProperty("optOfficial")]
	private RadioButton _optOfficial;

	[CompilerGenerated]
	[AccessedThroughProperty("grpGroup")]
	private GroupBox _grpGroup;

	[CompilerGenerated]
	[AccessedThroughProperty("lblGroup")]
	private Label _lblGroup;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbGroup")]
	private ComboBox _cmbGroup;

	[CompilerGenerated]
	[AccessedThroughProperty("optGroup")]
	private RadioButton _optGroup;

	[CompilerGenerated]
	[AccessedThroughProperty("optAllGroup")]
	private RadioButton _optAllGroup;

	[CompilerGenerated]
	[AccessedThroughProperty("grpDepartment")]
	private GroupBox _grpDepartment;

	[CompilerGenerated]
	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbDepartment")]
	private ComboBox _cmbDepartment;

	[CompilerGenerated]
	[AccessedThroughProperty("optDepartment")]
	private RadioButton _optDepartment;

	[CompilerGenerated]
	[AccessedThroughProperty("optAllDepartment")]
	private RadioButton _optAllDepartment;

	[CompilerGenerated]
	[AccessedThroughProperty("grpDateRange")]
	private GroupBox _grpDateRange;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpTo")]
	private DateTimePicker _dtpTo;

	[CompilerGenerated]
	[AccessedThroughProperty("lblTo")]
	private Label _lblTo;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpFrom")]
	private DateTimePicker _dtpFrom;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFrom")]
	private Label _lblFrom;

	[CompilerGenerated]
	[AccessedThroughProperty("txtFilePath")]
	private ccTextBox _txtFilePath;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlProgressBar")]
	private Panel _pnlProgressBar;

	[CompilerGenerated]
	[AccessedThroughProperty("prbProgress")]
	private ProgressBar _prbProgress;

	[CompilerGenerated]
	[AccessedThroughProperty("sdlgFile")]
	private SaveFileDialog _sdlgFile;

	private bool blnPass;

	private SqlDataAdapter myDATripGrid;

	private DataSet myDSTripGrid;

	private string strTableNameTrip;

	private string strTableNameMainTrip;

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

	internal virtual GroupBox grpStyle
	{
		[CompilerGenerated]
		get
		{
			return _grpStyle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpStyle = value;
		}
	}

	internal virtual RadioButton optSummary
	{
		[CompilerGenerated]
		get
		{
			return _optSummary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optSummary_CheckedChanged;
			RadioButton radioButton = _optSummary;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optSummary = value;
			radioButton = _optSummary;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optExcelFormat
	{
		[CompilerGenerated]
		get
		{
			return _optExcelFormat;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optExcelFormat_CheckedChanged;
			RadioButton radioButton = _optExcelFormat;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optExcelFormat = value;
			radioButton = _optExcelFormat;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpEmploymentStatus
	{
		[CompilerGenerated]
		get
		{
			return _grpEmploymentStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpEmploymentStatus = value;
		}
	}

	internal virtual RadioButton optUnofficial
	{
		[CompilerGenerated]
		get
		{
			return _optUnofficial;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optUnofficial = value;
		}
	}

	internal virtual RadioButton optOfficial
	{
		[CompilerGenerated]
		get
		{
			return _optOfficial;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optOfficial = value;
		}
	}

	internal virtual GroupBox grpGroup
	{
		[CompilerGenerated]
		get
		{
			return _grpGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpGroup = value;
		}
	}

	internal virtual Label lblGroup
	{
		[CompilerGenerated]
		get
		{
			return _lblGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblGroup = value;
		}
	}

	internal virtual ComboBox cmbGroup
	{
		[CompilerGenerated]
		get
		{
			return _cmbGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbGroup = value;
		}
	}

	internal virtual RadioButton optGroup
	{
		[CompilerGenerated]
		get
		{
			return _optGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optGroup_CheckedChanged;
			RadioButton radioButton = _optGroup;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optGroup = value;
			radioButton = _optGroup;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optAllGroup
	{
		[CompilerGenerated]
		get
		{
			return _optAllGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optAllGroup_CheckedChanged;
			RadioButton radioButton = _optAllGroup;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optAllGroup = value;
			radioButton = _optAllGroup;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpDepartment
	{
		[CompilerGenerated]
		get
		{
			return _grpDepartment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpDepartment = value;
		}
	}

	internal virtual Label Label1
	{
		[CompilerGenerated]
		get
		{
			return _Label1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label1 = value;
		}
	}

	internal virtual ComboBox cmbDepartment
	{
		[CompilerGenerated]
		get
		{
			return _cmbDepartment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbDepartment = value;
		}
	}

	internal virtual RadioButton optDepartment
	{
		[CompilerGenerated]
		get
		{
			return _optDepartment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optDepartment_CheckedChanged;
			RadioButton radioButton = _optDepartment;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optDepartment = value;
			radioButton = _optDepartment;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optAllDepartment
	{
		[CompilerGenerated]
		get
		{
			return _optAllDepartment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optAllDepartment_CheckedChanged;
			RadioButton radioButton = _optAllDepartment;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optAllDepartment = value;
			radioButton = _optAllDepartment;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpDateRange
	{
		[CompilerGenerated]
		get
		{
			return _grpDateRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpDateRange = value;
		}
	}

	internal virtual DateTimePicker dtpTo
	{
		[CompilerGenerated]
		get
		{
			return _dtpTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_dtpTo = value;
		}
	}

	internal virtual Label lblTo
	{
		[CompilerGenerated]
		get
		{
			return _lblTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblTo = value;
		}
	}

	internal virtual DateTimePicker dtpFrom
	{
		[CompilerGenerated]
		get
		{
			return _dtpFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_dtpFrom = value;
		}
	}

	internal virtual Label lblFrom
	{
		[CompilerGenerated]
		get
		{
			return _lblFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblFrom = value;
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

	public frmRPTrip()
	{
		Load += frmRPDTR_Load;
		blnPass = true;
		myDATripGrid = new SqlDataAdapter();
		myDSTripGrid = new DataSet();
		strTableNameTrip = "";
		strTableNameMainTrip = "";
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
		this._pnlProgressBar = new System.Windows.Forms.Panel();
		this._prbProgress = new System.Windows.Forms.ProgressBar();
		this._grpFile = new System.Windows.Forms.GroupBox();
		this._txtFilePath = new Payroll_App.ccTextBox();
		this._btnSVPath = new System.Windows.Forms.Button();
		this._grpStyle = new System.Windows.Forms.GroupBox();
		this._optSummary = new System.Windows.Forms.RadioButton();
		this._optExcelFormat = new System.Windows.Forms.RadioButton();
		this._grpEmploymentStatus = new System.Windows.Forms.GroupBox();
		this._optUnofficial = new System.Windows.Forms.RadioButton();
		this._optOfficial = new System.Windows.Forms.RadioButton();
		this._grpGroup = new System.Windows.Forms.GroupBox();
		this._lblGroup = new System.Windows.Forms.Label();
		this._cmbGroup = new System.Windows.Forms.ComboBox();
		this._optGroup = new System.Windows.Forms.RadioButton();
		this._optAllGroup = new System.Windows.Forms.RadioButton();
		this._grpDepartment = new System.Windows.Forms.GroupBox();
		this._Label1 = new System.Windows.Forms.Label();
		this._cmbDepartment = new System.Windows.Forms.ComboBox();
		this._optDepartment = new System.Windows.Forms.RadioButton();
		this._optAllDepartment = new System.Windows.Forms.RadioButton();
		this._grpDateRange = new System.Windows.Forms.GroupBox();
		this._dtpTo = new System.Windows.Forms.DateTimePicker();
		this._lblTo = new System.Windows.Forms.Label();
		this._dtpFrom = new System.Windows.Forms.DateTimePicker();
		this._lblFrom = new System.Windows.Forms.Label();
		this._sdlgFile = new System.Windows.Forms.SaveFileDialog();
		this._pnlData.SuspendLayout();
		this._pnlProgressBar.SuspendLayout();
		this._grpFile.SuspendLayout();
		this._grpStyle.SuspendLayout();
		this._grpEmploymentStatus.SuspendLayout();
		this._grpGroup.SuspendLayout();
		this._grpDepartment.SuspendLayout();
		this._grpDateRange.SuspendLayout();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(459, 347);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(514, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(484, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(466, 25);
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._pnlProgressBar);
		this._pnlData.Controls.Add(this._grpFile);
		this._pnlData.Controls.Add(this._grpStyle);
		this._pnlData.Controls.Add(this._grpEmploymentStatus);
		this._pnlData.Controls.Add(this._grpGroup);
		this._pnlData.Controls.Add(this._grpDepartment);
		this._pnlData.Controls.Add(this._grpDateRange);
		this._pnlData.Location = new System.Drawing.Point(12, 53);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(527, 288);
		this._pnlData.TabIndex = 0;
		this._pnlProgressBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlProgressBar.Controls.Add(this._prbProgress);
		this._pnlProgressBar.Location = new System.Drawing.Point(104, 136);
		this._pnlProgressBar.Name = "pnlProgressBar";
		this._pnlProgressBar.Size = new System.Drawing.Size(317, 50);
		this._pnlProgressBar.TabIndex = 406;
		this._pnlProgressBar.Visible = false;
		this._prbProgress.Location = new System.Drawing.Point(13, 13);
		this._prbProgress.Name = "prbProgress";
		this._prbProgress.Size = new System.Drawing.Size(289, 23);
		this._prbProgress.TabIndex = 79;
		this._grpFile.Controls.Add(this._txtFilePath);
		this._grpFile.Controls.Add(this._btnSVPath);
		this._grpFile.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpFile.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpFile.Location = new System.Drawing.Point(202, 188);
		this._grpFile.Name = "grpFile";
		this._grpFile.Size = new System.Drawing.Size(310, 83);
		this._grpFile.TabIndex = 5;
		this._grpFile.TabStop = false;
		this._grpFile.Text = "File Path";
		this._txtFilePath.BackColor = System.Drawing.Color.White;
		this._txtFilePath.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtFilePath.ForeColor = System.Drawing.Color.Black;
		this._txtFilePath.Location = new System.Drawing.Point(15, 33);
		this._txtFilePath.MaxLength = 500;
		this._txtFilePath.Name = "txtFilePath";
		this._txtFilePath.ReadOnly = true;
		this._txtFilePath.Size = new System.Drawing.Size(245, 23);
		this._txtFilePath.TabIndex = 3;
		this._btnSVPath.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnSVPath.FlatAppearance.BorderSize = 0;
		this._btnSVPath.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnSVPath.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnSVPath.ForeColor = System.Drawing.Color.Black;
		this._btnSVPath.Location = new System.Drawing.Point(266, 33);
		this._btnSVPath.Name = "btnSVPath";
		this._btnSVPath.Size = new System.Drawing.Size(30, 23);
		this._btnSVPath.TabIndex = 2;
		this._btnSVPath.Text = "...";
		this._btnSVPath.UseVisualStyleBackColor = false;
		this._grpStyle.Controls.Add(this._optSummary);
		this._grpStyle.Controls.Add(this._optExcelFormat);
		this._grpStyle.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpStyle.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpStyle.Location = new System.Drawing.Point(10, 188);
		this._grpStyle.Name = "grpStyle";
		this._grpStyle.Size = new System.Drawing.Size(186, 83);
		this._grpStyle.TabIndex = 4;
		this._grpStyle.TabStop = false;
		this._grpStyle.Text = "Style";
		this._optSummary.AutoSize = true;
		this._optSummary.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optSummary.ForeColor = System.Drawing.Color.Black;
		this._optSummary.Location = new System.Drawing.Point(46, 48);
		this._optSummary.Name = "optSummary";
		this._optSummary.Size = new System.Drawing.Size(77, 19);
		this._optSummary.TabIndex = 2;
		this._optSummary.Text = "Summary";
		this._optSummary.UseVisualStyleBackColor = true;
		this._optExcelFormat.AutoSize = true;
		this._optExcelFormat.Checked = true;
		this._optExcelFormat.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optExcelFormat.ForeColor = System.Drawing.Color.Black;
		this._optExcelFormat.Location = new System.Drawing.Point(46, 26);
		this._optExcelFormat.Name = "optExcelFormat";
		this._optExcelFormat.Size = new System.Drawing.Size(95, 19);
		this._optExcelFormat.TabIndex = 0;
		this._optExcelFormat.TabStop = true;
		this._optExcelFormat.Text = "Excel Format";
		this._optExcelFormat.UseVisualStyleBackColor = true;
		this._grpEmploymentStatus.Controls.Add(this._optUnofficial);
		this._grpEmploymentStatus.Controls.Add(this._optOfficial);
		this._grpEmploymentStatus.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpEmploymentStatus.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpEmploymentStatus.Location = new System.Drawing.Point(12, 16);
		this._grpEmploymentStatus.Name = "grpEmploymentStatus";
		this._grpEmploymentStatus.Size = new System.Drawing.Size(184, 61);
		this._grpEmploymentStatus.TabIndex = 0;
		this._grpEmploymentStatus.TabStop = false;
		this._grpEmploymentStatus.Text = "Employment Status";
		this._optUnofficial.AutoSize = true;
		this._optUnofficial.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optUnofficial.ForeColor = System.Drawing.Color.Black;
		this._optUnofficial.Location = new System.Drawing.Point(89, 26);
		this._optUnofficial.Name = "optUnofficial";
		this._optUnofficial.Size = new System.Drawing.Size(75, 19);
		this._optUnofficial.TabIndex = 1;
		this._optUnofficial.Text = "Unofficial";
		this._optUnofficial.UseVisualStyleBackColor = true;
		this._optOfficial.AutoSize = true;
		this._optOfficial.Checked = true;
		this._optOfficial.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optOfficial.ForeColor = System.Drawing.Color.Black;
		this._optOfficial.Location = new System.Drawing.Point(21, 26);
		this._optOfficial.Name = "optOfficial";
		this._optOfficial.Size = new System.Drawing.Size(62, 19);
		this._optOfficial.TabIndex = 0;
		this._optOfficial.TabStop = true;
		this._optOfficial.Text = "Official";
		this._optOfficial.UseVisualStyleBackColor = true;
		this._grpGroup.Controls.Add(this._lblGroup);
		this._grpGroup.Controls.Add(this._cmbGroup);
		this._grpGroup.Controls.Add(this._optGroup);
		this._grpGroup.Controls.Add(this._optAllGroup);
		this._grpGroup.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpGroup.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpGroup.Location = new System.Drawing.Point(202, 102);
		this._grpGroup.Name = "grpGroup";
		this._grpGroup.Size = new System.Drawing.Size(310, 80);
		this._grpGroup.TabIndex = 3;
		this._grpGroup.TabStop = false;
		this._grpGroup.Text = "Group";
		this._lblGroup.BackColor = System.Drawing.Color.Transparent;
		this._lblGroup.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblGroup.ForeColor = System.Drawing.Color.Black;
		this._lblGroup.Location = new System.Drawing.Point(12, 44);
		this._lblGroup.Name = "lblGroup";
		this._lblGroup.Size = new System.Drawing.Size(48, 22);
		this._lblGroup.TabIndex = 1;
		this._lblGroup.Text = "Group";
		this._lblGroup.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._cmbGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbGroup.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbGroup.DisplayMember = "name";
		this._cmbGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbGroup.Enabled = false;
		this._cmbGroup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbGroup.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbGroup.ForeColor = System.Drawing.Color.Black;
		this._cmbGroup.Location = new System.Drawing.Point(97, 43);
		this._cmbGroup.Name = "cmbGroup";
		this._cmbGroup.Size = new System.Drawing.Size(197, 23);
		this._cmbGroup.TabIndex = 2;
		this._cmbGroup.ValueMember = "code";
		this._optGroup.AutoSize = true;
		this._optGroup.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optGroup.ForeColor = System.Drawing.Color.Black;
		this._optGroup.Location = new System.Drawing.Point(155, 22);
		this._optGroup.Name = "optGroup";
		this._optGroup.Size = new System.Drawing.Size(75, 19);
		this._optGroup.TabIndex = 1;
		this._optGroup.Text = "By Group";
		this._optGroup.UseVisualStyleBackColor = true;
		this._optAllGroup.AutoSize = true;
		this._optAllGroup.Checked = true;
		this._optAllGroup.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optAllGroup.ForeColor = System.Drawing.Color.Black;
		this._optAllGroup.Location = new System.Drawing.Point(15, 22);
		this._optAllGroup.Name = "optAllGroup";
		this._optAllGroup.Size = new System.Drawing.Size(76, 19);
		this._optAllGroup.TabIndex = 0;
		this._optAllGroup.TabStop = true;
		this._optAllGroup.Text = "All Group";
		this._optAllGroup.UseVisualStyleBackColor = true;
		this._grpDepartment.Controls.Add(this._Label1);
		this._grpDepartment.Controls.Add(this._cmbDepartment);
		this._grpDepartment.Controls.Add(this._optDepartment);
		this._grpDepartment.Controls.Add(this._optAllDepartment);
		this._grpDepartment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpDepartment.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpDepartment.Location = new System.Drawing.Point(202, 16);
		this._grpDepartment.Name = "grpDepartment";
		this._grpDepartment.Size = new System.Drawing.Size(310, 80);
		this._grpDepartment.TabIndex = 1;
		this._grpDepartment.TabStop = false;
		this._grpDepartment.Text = "Department";
		this._Label1.BackColor = System.Drawing.Color.Transparent;
		this._Label1.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._Label1.ForeColor = System.Drawing.Color.Black;
		this._Label1.Location = new System.Drawing.Point(12, 48);
		this._Label1.Name = "Label1";
		this._Label1.Size = new System.Drawing.Size(79, 23);
		this._Label1.TabIndex = 1;
		this._Label1.Text = "Department";
		this._Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._cmbDepartment.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbDepartment.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbDepartment.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbDepartment.DisplayMember = "name";
		this._cmbDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbDepartment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbDepartment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbDepartment.ForeColor = System.Drawing.Color.Black;
		this._cmbDepartment.Location = new System.Drawing.Point(97, 48);
		this._cmbDepartment.Name = "cmbDepartment";
		this._cmbDepartment.Size = new System.Drawing.Size(197, 23);
		this._cmbDepartment.TabIndex = 2;
		this._cmbDepartment.ValueMember = "code";
		this._optDepartment.AutoSize = true;
		this._optDepartment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optDepartment.ForeColor = System.Drawing.Color.Black;
		this._optDepartment.Location = new System.Drawing.Point(155, 22);
		this._optDepartment.Name = "optDepartment";
		this._optDepartment.Size = new System.Drawing.Size(109, 19);
		this._optDepartment.TabIndex = 1;
		this._optDepartment.Text = "By Department";
		this._optDepartment.UseVisualStyleBackColor = true;
		this._optAllDepartment.AutoSize = true;
		this._optAllDepartment.Checked = true;
		this._optAllDepartment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optAllDepartment.ForeColor = System.Drawing.Color.Black;
		this._optAllDepartment.Location = new System.Drawing.Point(15, 22);
		this._optAllDepartment.Name = "optAllDepartment";
		this._optAllDepartment.Size = new System.Drawing.Size(110, 19);
		this._optAllDepartment.TabIndex = 0;
		this._optAllDepartment.TabStop = true;
		this._optAllDepartment.Text = "All Department";
		this._optAllDepartment.UseVisualStyleBackColor = true;
		this._grpDateRange.Controls.Add(this._dtpTo);
		this._grpDateRange.Controls.Add(this._lblTo);
		this._grpDateRange.Controls.Add(this._dtpFrom);
		this._grpDateRange.Controls.Add(this._lblFrom);
		this._grpDateRange.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpDateRange.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpDateRange.Location = new System.Drawing.Point(12, 83);
		this._grpDateRange.Name = "grpDateRange";
		this._grpDateRange.Size = new System.Drawing.Size(184, 99);
		this._grpDateRange.TabIndex = 2;
		this._grpDateRange.TabStop = false;
		this._grpDateRange.Text = "Date Range";
		this._dtpTo.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpTo.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpTo.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpTo.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpTo.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpTo.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpTo.CustomFormat = "MM/dd/yyyy";
		this._dtpTo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpTo.Location = new System.Drawing.Point(66, 58);
		this._dtpTo.MinDate = new System.DateTime(2018, 1, 1, 0, 0, 0, 0);
		this._dtpTo.Name = "dtpTo";
		this._dtpTo.Size = new System.Drawing.Size(95, 23);
		this._dtpTo.TabIndex = 1;
		this._lblTo.AutoSize = true;
		this._lblTo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblTo.ForeColor = System.Drawing.Color.Black;
		this._lblTo.Location = new System.Drawing.Point(25, 64);
		this._lblTo.Name = "lblTo";
		this._lblTo.Size = new System.Drawing.Size(19, 15);
		this._lblTo.TabIndex = 94;
		this._lblTo.Text = "To";
		this._dtpFrom.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpFrom.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpFrom.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpFrom.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpFrom.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpFrom.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpFrom.CustomFormat = "MM/dd/yyyy";
		this._dtpFrom.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpFrom.Location = new System.Drawing.Point(66, 26);
		this._dtpFrom.MinDate = new System.DateTime(2018, 1, 1, 0, 0, 0, 0);
		this._dtpFrom.Name = "dtpFrom";
		this._dtpFrom.Size = new System.Drawing.Size(95, 23);
		this._dtpFrom.TabIndex = 0;
		this._lblFrom.AutoSize = true;
		this._lblFrom.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFrom.ForeColor = System.Drawing.Color.Black;
		this._lblFrom.Location = new System.Drawing.Point(24, 29);
		this._lblFrom.Name = "lblFrom";
		this._lblFrom.Size = new System.Drawing.Size(36, 15);
		this._lblFrom.TabIndex = 92;
		this._lblFrom.Text = "From";
		this._sdlgFile.Filter = "All Files (*.*)|*.*";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(550, 384);
		base.Controls.Add(this._pnlData);
		base.Name = "frmRPTrip";
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this._pnlData, 0);
		this._pnlData.ResumeLayout(false);
		this._pnlProgressBar.ResumeLayout(false);
		this._grpFile.ResumeLayout(false);
		this._grpFile.PerformLayout();
		this._grpStyle.ResumeLayout(false);
		this._grpStyle.PerformLayout();
		this._grpEmploymentStatus.ResumeLayout(false);
		this._grpEmploymentStatus.PerformLayout();
		this._grpGroup.ResumeLayout(false);
		this._grpGroup.PerformLayout();
		this._grpDepartment.ResumeLayout(false);
		this._grpDepartment.PerformLayout();
		this._grpDateRange.ResumeLayout(false);
		this._grpDateRange.PerformLayout();
		base.ResumeLayout(false);
	}

	private void TripFill(double dblCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[7];
		myDATripGrid = new SqlDataAdapter("SELECT 0 AS employee_code, 0 AS period_month, CONVERT(date, '01/01/0001') AS date_day, 0 AS trip_code, '' AS trip_name, 0 AS destination_code, '' AS destination_name, 0 AS trip_type_code, '' AS trip_type_name, '' AS basic_mode, 0.0 AS salary, 0.0 AS eemr, 0.0 AS cola, '' AS mwe, 0.0 AS no_work, 0.0 AS present FROM " + strTableNameMainTrip + " WHERE ref_code = 0", selectConnection);
		myDATripGrid.Fill(myDSTripGrid, "RPTrip");
		array[0] = myDSTripGrid.Tables[0].Columns["employee_code"];
		array[1] = myDSTripGrid.Tables[0].Columns["period_month"];
		array[2] = myDSTripGrid.Tables[0].Columns["date_day"];
		array[3] = myDSTripGrid.Tables[0].Columns["trip_code"];
		array[4] = myDSTripGrid.Tables[0].Columns["destination_code"];
		array[5] = myDSTripGrid.Tables[0].Columns["trip_type_code"];
		array[6] = myDSTripGrid.Tables[0].Columns["basic_mode"];
		myDSTripGrid.Tables[0].PrimaryKey = array;
		DataColumn[] array2 = new DataColumn[1];
		myDATripGrid = new SqlDataAdapter("SELECT code, name FROM Department", selectConnection);
		myDATripGrid.Fill(myDSTripGrid, "Department");
		array2[0] = myDSTripGrid.Tables[1].Columns["code"];
		myDSTripGrid.Tables[1].PrimaryKey = array2;
		DataColumn[] array3 = new DataColumn[1];
		myDATripGrid = new SqlDataAdapter("SELECT code, name FROM [Grouping]", selectConnection);
		myDATripGrid.Fill(myDSTripGrid, "Grouping");
		array3[0] = myDSTripGrid.Tables[2].Columns["code"];
		myDSTripGrid.Tables[2].PrimaryKey = array3;
		myDATripGrid = new SqlDataAdapter("SELECT code, name FROM Destination", selectConnection);
		myDATripGrid.Fill(myDSTripGrid, "Destination");
		array2[0] = myDSTripGrid.Tables[3].Columns["code"];
		myDSTripGrid.Tables[3].PrimaryKey = array2;
	}

	private void TripGridDelete()
	{
		myDSTripGrid.Clear();
	}

	private void GridTripEmployeeFill(string strSQL)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[1];
		myDATripGrid = new SqlDataAdapter(strSQL, selectConnection);
		myDATripGrid.Fill(myDSTripGrid, "Employee_Name");
		array[0] = myDSTripGrid.Tables[3].Columns["code"];
		myDSTripGrid.Tables[3].PrimaryKey = array;
	}

	private void ExcelDTR(DateTime datHereBegin, DateTime datHereEnd)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 1;
		int num4 = 0;
		string text = "";
		string text2 = "";
		decimal num5 = 0m;
		decimal num6 = 0m;
		decimal num7 = 0m;
		string[] array = new string[25]
		{
			"", "A", "B", "C", "D", "E", "F", "G", "H", "I",
			"J", "K", "L", "M", "N", "O", "P", "Q", "R", "S",
			"T", "U", "V", "W", "X"
		};
		double[] array2 = new double[21]
		{
			0.0, 5.14, 3.14, 6.0, 4.43, 4.43, 4.43, 4.43, 4.43, 4.43,
			4.43, 4.43, 4.43, 4.43, 4.43, 4.43, 4.43, 4.43, 4.43, 4.43,
			4.43
		};
		string[] array3 = new string[20]
		{
			"", "DATE", "", "LOCATION", "BASIC (AMOUNT)", "", "", "", "", "OTHER (AMOUNT)",
			"", "", "", "", "DAY", "", "", "HRS.", "", ""
		};
		string[] array4 = new string[20]
		{
			"", "", "", "", "DRIVER", "HELPER", "D. PICK UP", "H. PICK UP", "DAILY", "DRIVER",
			"HELPER", "D. PICK UP", "H. PICK UP", "DAILY", "BASIC", "LH", "SPH", "OT", "ND", "NDOT"
		};
		string[] array5 = new string[7] { "Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat" };
		checked
		{
			num = (int)DateAndTime.DateDiff(DateInterval.Day, datHereBegin, datHereEnd);
			if (num == 0)
			{
				num = 1;
			}
			object objectValue = RuntimeHelpers.GetObjectValue(Interaction.CreateObject("Excel.Application"));
			object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Workbooks", new object[0], null, null, null), null, "Add", new object[0], null, null, null));
			object objectValue3 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue2, null, "Worksheets", new object[1] { 1 }, null, null, null));
			NewLateBinding.LateCall(objectValue3, null, "ResetAllPageBreaks", new object[0], null, null, null, IgnoreReturn: true);
			object instance = NewLateBinding.LateGet(objectValue3, null, "Pagesetup", new object[0], null, null, null);
			NewLateBinding.LateSetComplex(instance, null, "LeftMargin", new object[1] { 5 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(instance, null, "RightMargin", new object[1] { 5 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(instance, null, "TopMargin", new object[1] { 5 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(instance, null, "BottomMargin", new object[1] { 5 }, null, null, OptimisticSet: false, RValueBase: true);
			instance = null;
			DataTable dataTable = myDSTripGrid.Tables["RPTrip"];
			DataRow[] array6 = myDSTripGrid.Tables["Employee_name"].Select("", "department_name ASC, last_name ASC, first_name ASC, middle_name ASC, suffix ASC");
			pnlProgressBar.Visible = true;
			prbProgress.Value = 0;
			prbProgress.Maximum = array6.Length;
			DataRow[] array7 = array6;
			object[] array9;
			bool[] array11;
			foreach (DataRow dataRow in array7)
			{
				if (num4 != 0)
				{
					num3 = num3 + 15 + num;
				}
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(1 + num3) + ":" + array[19] + Conversions.ToString(1 + num3) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(1 + num3) }, null, null, null), null, "Value", new object[1] { modFunctions.GetCompanyName() }, null, null, OptimisticSet: false, RValueBase: true);
				if (num3 == 1)
				{
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(1) + ":" + array[19] + Conversions.ToString(1) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				}
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(1 + num3) + ":" + array[1] + Conversions.ToString(1 + num3 + num + 14) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[19] + Conversions.ToString(1 + num3) + ":" + array[19] + Conversions.ToString(1 + num3 + num + 14) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(1 + num3) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(1 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Calibri" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(1 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 9 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(1 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(2 + num3) + ":" + array[19] + Conversions.ToString(2 + num3) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(2 + num3) }, null, null, null), null, "Value", new object[1] { Strings.Format(datHereBegin, "MM/dd/yyyy") + " - " + Strings.Format(datHereEnd, "MM/dd/yyyy") }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(2 + num3) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(2 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Calibri" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(2 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 9 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(2 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Rows", new object[1] { 3 + num3 }, null, null, null), null, "RowHeight", new object[1] { 4 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(4 + num3) + ":" + array[2] + Conversions.ToString(4 + num3) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(4 + num3) }, null, null, null), null, "Value", new object[1] { "Employee" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(4 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Calibri" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(4 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 9 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(5 + num3) + ":" + array[2] + Conversions.ToString(5 + num3) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(5 + num3) }, null, null, null), null, "Value", new object[1] { "Department" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(5 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Calibri" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(5 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 9 }, null, null, OptimisticSet: false, RValueBase: true);
				text = Strings.Trim(Strings.Trim(Conversions.ToString(dataRow["last_name"])) + ", " + Strings.Trim(Conversions.ToString(dataRow["first_name"])) + " " + Strings.Trim(Conversions.ToString(dataRow["middle_name"])) + " " + Strings.Trim(Conversions.ToString(dataRow["suffix"])));
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(4 + num3) + ":" + array[7] + Conversions.ToString(4 + num3) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(4 + num3) }, null, null, null), null, "Value", new object[1] { text }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(4 + num3) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlLeft }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(4 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Calibri" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(4 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 9 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(4 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(5 + num3) + ":" + array[7] + Conversions.ToString(5 + num3) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(5 + num3) }, null, null, null), null, "Value", new object[1] { dataRow["department_name"] }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(5 + num3) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlLeft }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(5 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Calibri" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(5 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 9 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(5 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(4 + num3) + ":" + array[9] + Conversions.ToString(4 + num3) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(4 + num3) }, null, null, null), null, "Value", new object[1] { "Position" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(4 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Calibri" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(4 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 9 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(5 + num3) + ":" + array[9] + Conversions.ToString(5 + num3) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(5 + num3) }, null, null, null), null, "Value", new object[1] { "Alias" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(5 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Calibri" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(5 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 9 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(4 + num3) + ":" + array[19] + Conversions.ToString(4 + num3) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(4 + num3) }, null, null, null), null, "Value", new object[1] { dataRow["company_position"] }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(4 + num3) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlLeft }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(4 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Calibri" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(4 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 9 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(4 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(5 + num3) + ":" + array[19] + Conversions.ToString(5 + num3) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(5 + num3) }, null, null, null), null, "Value", new object[1] { dataRow["alias"] }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(5 + num3) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlLeft }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(5 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Calibri" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(5 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 9 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(5 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				int num8 = 1;
				do
				{
					object instance2 = objectValue3;
					object[] array8 = new object[1] { num8 };
					array9 = array8;
					bool[] array10 = new bool[1] { true };
					array11 = array10;
					object instance3 = NewLateBinding.LateGet(instance2, null, "Columns", array8, null, null, array10);
					if (array11[0])
					{
						num8 = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array9[0]), typeof(int));
					}
					NewLateBinding.LateSetComplex(instance3, null, "ColumnWidth", new object[1] { array2[num8] }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num8] + Conversions.ToString(7 + num3) }, null, null, null), null, "Value", new object[1] { array3[num8] }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num8] + Conversions.ToString(7 + num3) }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num8] + Conversions.ToString(8 + num3) }, null, null, null), null, "Value", new object[1] { array4[num8] }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num8] + Conversions.ToString(8 + num3) }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num8] + Conversions.ToString(7 + num3) + ":" + array[num8] + Conversions.ToString(Conversions.ToDouble(Conversions.ToString(7 + num3)) + (double)num + 2.0) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeRight }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
					if (num8 == 1)
					{
						NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[4] + Conversions.ToString(7 + num3) + ":" + array[8] + Conversions.ToString(7 + num3) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
						NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[9] + Conversions.ToString(7 + num3) + ":" + array[13] + Conversions.ToString(7 + num3) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
						NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[14] + Conversions.ToString(7 + num3) + ":" + array[16] + Conversions.ToString(7 + num3) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
						NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[17] + Conversions.ToString(7 + num3) + ":" + array[19] + Conversions.ToString(7 + num3) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
						NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(7 + num3) + ":" + array[1] + Conversions.ToString(8 + num3) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
						NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(7 + num3) + ":" + array[2] + Conversions.ToString(8 + num3) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
						NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(7 + num3) + ":" + array[3] + Conversions.ToString(8 + num3) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(7 + num3) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(7 + num3) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(7 + num3) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(7 + num3) }, null, null, null), null, "VerticalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(7 + num3) }, null, null, null), null, "VerticalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(7 + num3) }, null, null, null), null, "VerticalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[num8] + Conversions.ToString(7 + num3) + ":" + array[num8] + Conversions.ToString(Conversions.ToDouble(Conversions.ToString(7 + num3)) + (double)num + 2.0) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeLeft }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(7 + num3) + ":" + array[19] + Conversions.ToString(7 + num3) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeTop }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(7 + num3) + ":" + array[19] + Conversions.ToString(7 + num3) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(7 + num3) + ":" + array[19] + Conversions.ToString(7 + num3) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(7 + num3) + ":" + array[19] + Conversions.ToString(7 + num3) }, null, null, null), null, "VerticalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(7 + num3) + ":" + array[19] + Conversions.ToString(7 + num3) }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 35 }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(7 + num3) + ":" + array[19] + Conversions.ToString(7 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Calibri" }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(7 + num3) + ":" + array[19] + Conversions.ToString(7 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 6 }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(7 + num3) + ":" + array[19] + Conversions.ToString(7 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(8 + num3) + ":" + array[19] + Conversions.ToString(8 + num3) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeTop }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(8 + num3) + ":" + array[19] + Conversions.ToString(8 + num3) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(8 + num3) + ":" + array[19] + Conversions.ToString(8 + num3) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(8 + num3) + ":" + array[19] + Conversions.ToString(8 + num3) }, null, null, null), null, "VerticalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(8 + num3) + ":" + array[19] + Conversions.ToString(8 + num3) }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 35 }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(8 + num3) + ":" + array[19] + Conversions.ToString(8 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Calibri" }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(8 + num3) + ":" + array[19] + Conversions.ToString(8 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 6 }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(8 + num3) + ":" + array[19] + Conversions.ToString(8 + num3) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
					}
					num8++;
				}
				while (num8 <= 19);
				num2 = 9 + num3;
				DateTime dateTime = new DateTime(datHereBegin.Year, datHereBegin.Month, datHereBegin.Day, 0, 0, 0);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num2) + ":" + array[19] + Conversions.ToString(num2 + num) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num2) + ":" + array[19] + Conversions.ToString(num2 + num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Calibri" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num2) + ":" + array[19] + Conversions.ToString(num2 + num) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 7 }, null, null, OptimisticSet: false, RValueBase: true);
				do
				{
					DataRow[] array12 = dataTable.Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("employee_code = ", dataRow["code"]), " AND date_day = '"), Strings.Format(dateTime, "MM/dd/yyyy")), "'")), "date_day ASC");
					foreach (DataRow dataRow2 in array12)
					{
						if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[0], null, null, null), "", TextCompare: false))
						{
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { Strings.RTrim(Conversions.ToString(dataRow2["destination_name"])) }, null, null, OptimisticSet: false, RValueBase: true);
						}
						else if (!Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[0], null, null, null), Strings.RTrim(Conversions.ToString(dataRow2["destination_name"])), TextCompare: false))
						{
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { "Multiple" }, null, null, OptimisticSet: false, RValueBase: true);
						}
						if (Operators.ConditionalCompareObjectEqual(dataRow2["basic_mode"], "Y", TextCompare: false))
						{
							num5 = ((!Operators.ConditionalCompareObjectEqual(dataRow2["trip_type_code"], 1, TextCompare: false)) ? Conversions.ToDecimal(Operators.MultiplyObject(dataRow2["salary"], dataRow2["no_work"])) : Conversions.ToDecimal(Operators.MultiplyObject(dataRow2["salary"], Operators.DivideObject(dataRow2["present"], 8))));
							object left = dataRow2["trip_type_code"];
							if (Operators.ConditionalCompareObjectEqual(left, 1, TextCompare: false))
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { Operators.AddObject(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[8] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[0], null, null, null), num5) }, null, null, OptimisticSet: false, RValueBase: true);
							}
							else if (Operators.ConditionalCompareObjectEqual(left, 2, TextCompare: false))
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[4] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { Operators.AddObject(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[4] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[0], null, null, null), num5) }, null, null, OptimisticSet: false, RValueBase: true);
							}
							else if (Operators.ConditionalCompareObjectEqual(left, 3, TextCompare: false))
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[5] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { Operators.AddObject(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[5] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[0], null, null, null), num5) }, null, null, OptimisticSet: false, RValueBase: true);
							}
							else if (Operators.ConditionalCompareObjectEqual(left, 4, TextCompare: false))
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[6] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { Operators.AddObject(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[6] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[0], null, null, null), num5) }, null, null, OptimisticSet: false, RValueBase: true);
							}
							else if (Operators.ConditionalCompareObjectEqual(left, 5, TextCompare: false))
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[7] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { Operators.AddObject(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[7] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[0], null, null, null), num5) }, null, null, OptimisticSet: false, RValueBase: true);
							}
							continue;
						}
						if (Operators.ConditionalCompareObjectEqual(dataRow2["basic_mode"], "N", TextCompare: false))
						{
							num5 = ((!Operators.ConditionalCompareObjectEqual(dataRow2["trip_type_code"], 1, TextCompare: false)) ? Conversions.ToDecimal(Operators.MultiplyObject(dataRow2["salary"], dataRow2["no_work"])) : Conversions.ToDecimal(Operators.MultiplyObject(dataRow2["salary"], Operators.DivideObject(dataRow2["present"], 8))));
							object left2 = dataRow2["trip_type_code"];
							if (Operators.ConditionalCompareObjectEqual(left2, 1, TextCompare: false))
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[13] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { Operators.AddObject(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[13] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[0], null, null, null), num5) }, null, null, OptimisticSet: false, RValueBase: true);
							}
							else if (Operators.ConditionalCompareObjectEqual(left2, 2, TextCompare: false))
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[9] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { Operators.AddObject(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[9] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[0], null, null, null), num5) }, null, null, OptimisticSet: false, RValueBase: true);
							}
							else if (Operators.ConditionalCompareObjectEqual(left2, 3, TextCompare: false))
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { Operators.AddObject(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[10] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[0], null, null, null), num5) }, null, null, OptimisticSet: false, RValueBase: true);
							}
							else if (Operators.ConditionalCompareObjectEqual(left2, 4, TextCompare: false))
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[11] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { Operators.AddObject(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[11] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[0], null, null, null), num5) }, null, null, OptimisticSet: false, RValueBase: true);
							}
							else if (Operators.ConditionalCompareObjectEqual(left2, 5, TextCompare: false))
							{
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[12] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { Operators.AddObject(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[12] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[0], null, null, null), num5) }, null, null, OptimisticSet: false, RValueBase: true);
							}
							continue;
						}
						object left3 = dataRow2["trip_type_code"];
						if (Operators.ConditionalCompareObjectEqual(left3, 1, TextCompare: false))
						{
							num6 = Conversions.ToDecimal(Operators.DivideObject(dataRow2["present"], 8));
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[14] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { Operators.AddObject(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[14] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[0], null, null, null), num6) }, null, null, OptimisticSet: false, RValueBase: true);
						}
						else if (Operators.ConditionalCompareObjectEqual(left3, 4, TextCompare: false))
						{
							num6 = Conversions.ToDecimal(Operators.DivideObject(dataRow2["present"], 8));
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[15] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { Operators.AddObject(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[15] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[0], null, null, null), num6) }, null, null, OptimisticSet: false, RValueBase: true);
						}
						else if (Operators.ConditionalCompareObjectEqual(left3, 33, TextCompare: false))
						{
							num6 = Conversions.ToDecimal(Operators.DivideObject(dataRow2["present"], 8));
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[16] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { Operators.AddObject(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[16] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[0], null, null, null), num6) }, null, null, OptimisticSet: false, RValueBase: true);
						}
						else if (Operators.ConditionalCompareObjectEqual(left3, 9, TextCompare: false))
						{
							num7 = Conversions.ToDecimal(dataRow2["present"]);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[17] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { Operators.AddObject(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[17] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[0], null, null, null), num7) }, null, null, OptimisticSet: false, RValueBase: true);
						}
						else if (Operators.ConditionalCompareObjectEqual(left3, 17, TextCompare: false))
						{
							num7 = Conversions.ToDecimal(dataRow2["present"]);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[18] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { Operators.AddObject(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[18] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[0], null, null, null), num7) }, null, null, OptimisticSet: false, RValueBase: true);
						}
						else if (Operators.ConditionalCompareObjectEqual(left3, 25, TextCompare: false))
						{
							num7 = Conversions.ToDecimal(dataRow2["present"]);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[19] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { Operators.AddObject(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[19] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[0], null, null, null), num7) }, null, null, OptimisticSet: false, RValueBase: true);
						}
					}
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { Strings.Format(dateTime, "MM/dd") }, null, null, OptimisticSet: false, RValueBase: true);
					text2 = Conversions.ToString(unchecked((int)dateTime.DayOfWeek));
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { array5[Conversions.ToInteger(text2)] }, null, null, OptimisticSet: false, RValueBase: true);
					string left4 = array5[Conversions.ToInteger(text2)];
					if (Operators.CompareString(left4, "Sat", TextCompare: false) == 0 || Operators.CompareString(left4, "Sun", TextCompare: false) == 0)
					{
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num2) }, null, null, null), null, "Interior", new object[0], null, null, null), null, "ColorIndex", new object[1] { 19 }, null, null, OptimisticSet: false, RValueBase: true);
					}
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num2) + ":" + array[19] + Conversions.ToString(num2) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
					num2++;
					dateTime = dateTime.AddDays(1.0);
				}
				while (DateTime.Compare(dateTime, datHereEnd) <= 0);
				object instance4 = NewLateBinding.LateGet(objectValue3, null, "Rows", array9 = new object[1] { num2 }, null, null, array11 = new bool[1] { true });
				if (array11[0])
				{
					num2 = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array9[0]), typeof(int));
				}
				NewLateBinding.LateSetComplex(instance4, null, "RowHeight", new object[1] { 4 }, null, null, OptimisticSet: false, RValueBase: true);
				num2++;
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num2) + ":" + array[19] + Conversions.ToString(num2) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num2 + 1) + ":" + array[19] + Conversions.ToString(num2 + 1) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num2) + ":" + array[1] + Conversions.ToString(num2 + 1) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num2) }, null, null, null), null, "WrapText", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[2] + Conversions.ToString(num2) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlLeft }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { "I CERTIFY on my honor that the above is true and correct report of number of hours of work performed, record of which was made daily at the time of arrival and at departure from office." }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num2) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Calibri" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num2) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 6 }, null, null, OptimisticSet: false, RValueBase: true);
				num2 += 2;
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[3] + Conversions.ToString(num2) + ":" + array[17] + Conversions.ToString(num2) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				num2++;
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num2) + ":" + array[19] + Conversions.ToString(num2) }, null, null, null), null, "Merge", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num2) }, null, null, null), null, "value", new object[1] { "SIGNATURE" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num2) }, null, null, null), null, "HorizontalAlignment", new object[1] { Microsoft.Office.Interop.Excel.Constants.xlCenter }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num2) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Name", new object[1] { "Calibri" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num2) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Size", new object[1] { 8 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num2) }, null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Range", new object[1] { array[1] + Conversions.ToString(num2 + 1) + ":" + array[19] + Conversions.ToString(num2 + 1) }, null, null, null), null, "Borders", new object[1] { Excel.XlBordersIndex.xlEdgeBottom }, null, null, null), null, "LineStyle", new object[1] { Excel.XlLineStyle.xlContinuous }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Rows", new object[1] { num2 + 1 }, null, null, null), null, "RowHeight", new object[1] { 4 }, null, null, OptimisticSet: false, RValueBase: true);
				num4++;
				prbProgress.Value = num4;
			}
			pnlProgressBar.Visible = false;
			ccTextBox ccTextBox2;
			NewLateBinding.LateCall(objectValue2, null, "SaveAs", array9 = new object[1] { (ccTextBox2 = txtFilePath).Text }, null, null, array11 = new bool[1] { true }, IgnoreReturn: true);
			if (array11[0])
			{
				ccTextBox2.Text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array9[0]), typeof(string));
			}
			objectValue3 = null;
			objectValue2 = null;
			NewLateBinding.LateCall(objectValue, null, "Quit", new object[0], null, null, null, IgnoreReturn: true);
			objectValue = null;
			GC.Collect();
			modMessages.DoneFileInfo();
		}
	}

	private void ComputeRPTrip(int intEmployeeCode, DateTime datBeginCoverage, DateTime datEndCoverage)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		object[] array = new object[7];
		int num = 0;
		string text = "";
		int num2 = 0;
		string text2 = "";
		int num3 = 0;
		string text3 = "";
		decimal num4 = 0m;
		decimal num5 = 0m;
		string text4 = "";
		decimal num6 = 0m;
		decimal num7 = 0m;
		decimal num8 = 0m;
		decimal num9 = 0m;
		decimal num10 = 0m;
		int num11 = 0;
		int num12 = 0;
		bool flag = false;
		string text5 = "";
		int num13 = 0;
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		blnPass = true;
		DataTable dataTable = myDSTripGrid.Tables["RPTrip"];
		sqlCommand.CommandText = "SELECT " + strTableNameTrip + ".ref_code, period_month, date_day, ROW_NUMBER() OVER (PARTITION BY " + strTableNameTrip + ".ref_code,  period_month, date_day ORDER BY salary DESC) AS ranking_code, trip_code, Trip_Type_Rate.alias AS trip_name, destination_code, Destination.name AS destination_name, trip_type_code, Trip_Type.name AS trip_type_name, salary, eemr, cola, mwe, no_work FROM " + strTableNameTrip + " INNER JOIN " + strTableNameMainTrip + " ON " + strTableNameTrip + ".ref_code = " + strTableNameMainTrip + ".ref_code INNER JOIN Trip_Type_Rate ON " + strTableNameTrip + ".trip_code = Trip_Type_Rate.code INNER JOIN Trip_Type ON " + strTableNameTrip + ".trip_type_code = Trip_Type.code INNER JOIN Destination ON " + strTableNameTrip + ".destination_code = Destination.code WHERE " + strTableNameMainTrip + ".employee_code = " + Conversions.ToString(intEmployeeCode) + " AND " + strTableNameTrip + ".trip_type_code <> 1 AND date_day BETWEEN '" + Conversions.ToString(datBeginCoverage) + "' AND '" + Conversions.ToString(datEndCoverage) + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			do
			{
				num13 = Conversions.ToInteger(sqlDataReader.GetValue(1));
				DateTime dateTime = Conversions.ToDate(sqlDataReader.GetValue(2));
				int num14 = Conversions.ToInteger(sqlDataReader.GetValue(3));
				num = Conversions.ToInteger(sqlDataReader.GetValue(4));
				text = Conversions.ToString(sqlDataReader.GetValue(5));
				num2 = Conversions.ToInteger(sqlDataReader.GetValue(6));
				text2 = Conversions.ToString(sqlDataReader.GetValue(7));
				num3 = Conversions.ToInteger(sqlDataReader.GetValue(8));
				text3 = Conversions.ToString(sqlDataReader.GetValue(9));
				num8 = Conversions.ToDecimal(sqlDataReader.GetValue(10));
				num4 = Conversions.ToDecimal(sqlDataReader.GetValue(11));
				num5 = Conversions.ToDecimal(sqlDataReader.GetValue(12));
				text4 = Conversions.ToString(sqlDataReader.GetValue(13));
				num6 = Conversions.ToDecimal(sqlDataReader.GetValue(14));
				if (num14 == 1)
				{
					num9 = decimal.Subtract(num6, 1m);
					if (decimal.Compare(num9, 0m) > 0)
					{
						num6 = decimal.Subtract(num6, num9);
					}
					num11 = 1;
					num12 = 2;
				}
				else
				{
					num11 = 3;
					num12 = 3;
				}
				int num15 = num11;
				int num16 = num12;
				for (int i = num15; i <= num16; i = checked(i + 1))
				{
					switch (i)
					{
					case 1:
						num10 = num6;
						text5 = "Y";
						break;
					case 2:
						num10 = num9;
						text5 = "N";
						break;
					case 3:
						num10 = num6;
						text5 = "N";
						break;
					}
					if (decimal.Compare(num10, 0m) > 0)
					{
						array[0] = intEmployeeCode;
						array[1] = num13;
						array[2] = Strings.Format(dateTime, "MM/dd/yyyy");
						array[3] = num;
						array[4] = num2;
						array[5] = num3;
						array[6] = text5;
						DataRow dataRow = dataTable.Rows.Find(array);
						if (dataRow == null)
						{
							dataRow = dataTable.NewRow();
							dataRow["employee_code"] = intEmployeeCode;
							dataRow["period_month"] = num13;
							dataRow["date_day"] = Strings.Format(dateTime, "MM/dd/yyyy");
							dataRow["trip_code"] = num;
							dataRow["trip_name"] = text;
							dataRow["destination_code"] = num2;
							dataRow["destination_name"] = text2;
							dataRow["trip_type_code"] = num3;
							dataRow["trip_type_name"] = text3;
							dataRow["basic_mode"] = text5;
							dataRow["salary"] = num8;
							dataRow["eemr"] = num4;
							dataRow["cola"] = num5;
							dataRow["mwe"] = text4;
							dataRow["no_work"] = num10;
							dataRow["present"] = 0;
							dataTable.Rows.Add(dataRow);
						}
						else
						{
							dataRow["no_work"] = Operators.AddObject(dataRow["no_work"], num10);
						}
					}
				}
			}
			while (sqlDataReader.Read());
		}
		sqlDataReader.Close();
		sqlCommand.CommandText = "SELECT " + strTableNameTrip + ".ref_code, period_month, date_day, ROW_NUMBER() OVER (PARTITION BY " + strTableNameTrip + ".ref_code,  period_month, date_day ORDER BY salary DESC) AS ranking_code, trip_code, Trip_Type_Rate.alias AS trip_name, destination_code, Destination.name AS destination_name, trip_type_code, Trip_Type.name AS trip_type_name, salary, eemr, cola, mwe, present FROM " + strTableNameTrip + " INNER JOIN " + strTableNameMainTrip + " ON " + strTableNameTrip + ".ref_code = " + strTableNameMainTrip + ".ref_code INNER JOIN Trip_Type_Rate ON " + strTableNameTrip + ".trip_code = Trip_Type_Rate.code INNER JOIN Trip_Type ON " + strTableNameTrip + ".trip_type_code = Trip_Type.code INNER JOIN Destination ON " + strTableNameTrip + ".destination_code = Destination.code WHERE " + strTableNameMainTrip + ".employee_code = " + Conversions.ToString(intEmployeeCode) + " AND " + strTableNameTrip + ".trip_type_code = 1 AND date_day BETWEEN '" + Conversions.ToString(datBeginCoverage) + "' AND '" + Conversions.ToString(datEndCoverage) + "'";
		sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			do
			{
				num13 = Conversions.ToInteger(sqlDataReader.GetValue(1));
				DateTime dateTime = Conversions.ToDate(sqlDataReader.GetValue(2));
				Conversions.ToInteger(sqlDataReader.GetValue(3));
				num = Conversions.ToInteger(sqlDataReader.GetValue(4));
				text = Conversions.ToString(sqlDataReader.GetValue(5));
				num2 = Conversions.ToInteger(sqlDataReader.GetValue(6));
				text2 = Conversions.ToString(sqlDataReader.GetValue(7));
				num3 = Conversions.ToInteger(sqlDataReader.GetValue(8));
				text3 = Conversions.ToString(sqlDataReader.GetValue(9));
				num8 = Conversions.ToDecimal(sqlDataReader.GetValue(10));
				num4 = Conversions.ToDecimal(sqlDataReader.GetValue(11));
				num5 = Conversions.ToDecimal(sqlDataReader.GetValue(12));
				text4 = Conversions.ToString(sqlDataReader.GetValue(13));
				num7 = Conversions.ToDecimal(sqlDataReader.GetValue(14));
				flag = false;
				dataTable = myDSTripGrid.Tables["RPTrip"];
				DataRow[] array2 = dataTable.Select("employee_code = " + Conversions.ToString(intEmployeeCode) + " AND period_month = " + Conversions.ToString(num13) + " AND date_day = '" + Strings.Format(dateTime, "MM/dd/yyyy") + "' AND basic_mode = 'Y'");
				int num17 = 0;
				DataRow dataRow;
				if (num17 < array2.Length)
				{
					dataRow = array2[num17];
					dataRow["date_day"] = RuntimeHelpers.GetObjectValue(dataRow["date_day"]);
					flag = true;
				}
				text5 = ((!flag) ? "Y" : "N");
				array[0] = intEmployeeCode;
				array[1] = num13;
				array[2] = Strings.Format(dateTime, "MM/dd/yyyy");
				array[3] = num;
				array[4] = num2;
				array[5] = num3;
				array[6] = text5;
				dataRow = dataTable.Rows.Find(array);
				if (dataRow == null)
				{
					dataRow = dataTable.NewRow();
					dataRow["employee_code"] = intEmployeeCode;
					dataRow["period_month"] = num13;
					dataRow["date_day"] = Strings.Format(dateTime, "MM/dd/yyyy");
					dataRow["trip_code"] = num;
					dataRow["trip_name"] = text;
					dataRow["destination_code"] = num2;
					dataRow["destination_name"] = text2;
					dataRow["trip_type_code"] = num3;
					dataRow["trip_type_name"] = text3;
					dataRow["basic_mode"] = text5;
					dataRow["salary"] = num8;
					dataRow["eemr"] = num4;
					dataRow["cola"] = num5;
					dataRow["mwe"] = text4;
					dataRow["no_work"] = 0;
					dataRow["present"] = num7;
					dataTable.Rows.Add(dataRow);
				}
				else
				{
					dataRow["present"] = Operators.AddObject(dataRow["present"], num7);
				}
			}
			while (sqlDataReader.Read());
		}
		sqlDataReader.Close();
		sqlCommand.CommandText = "SELECT Payroll_Attendance.ref_code, period_month, date_day, day_type_code, present FROM Payroll_Attendance INNER JOIN " + strTableNameMainTrip + " ON Payroll_Attendance.ref_code = " + strTableNameMainTrip + ".ref_code WHERE " + strTableNameMainTrip + ".employee_code = " + Conversions.ToString(intEmployeeCode) + " AND date_day BETWEEN '" + Conversions.ToString(datBeginCoverage) + "' AND '" + Conversions.ToString(datEndCoverage) + "'";
		sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			do
			{
				num13 = Conversions.ToInteger(sqlDataReader.GetValue(1));
				DateTime dateTime = Conversions.ToDate(sqlDataReader.GetValue(2));
				num = 0;
				text = "";
				num2 = 0;
				text2 = "";
				num3 = Conversions.ToInteger(sqlDataReader.GetValue(3));
				text3 = "";
				num8 = 0m;
				num4 = 0m;
				num5 = 0m;
				text4 = "";
				num7 = Conversions.ToDecimal(sqlDataReader.GetValue(4));
				text5 = "O";
				array[0] = intEmployeeCode;
				array[1] = num13;
				array[2] = Strings.Format(dateTime, "MM/dd/yyyy");
				array[3] = num;
				array[4] = num2;
				array[5] = num3;
				array[6] = text5;
				DataRow dataRow = dataTable.Rows.Find(array);
				if (dataRow == null)
				{
					dataRow = dataTable.NewRow();
					dataRow["employee_code"] = intEmployeeCode;
					dataRow["period_month"] = num13;
					dataRow["date_day"] = Strings.Format(dateTime, "MM/dd/yyyy");
					dataRow["trip_code"] = num;
					dataRow["trip_name"] = text;
					dataRow["destination_code"] = num2;
					dataRow["destination_name"] = text2;
					dataRow["trip_type_code"] = num3;
					dataRow["trip_type_name"] = text3;
					dataRow["basic_mode"] = text5;
					dataRow["salary"] = num8;
					dataRow["eemr"] = num4;
					dataRow["cola"] = num5;
					dataRow["mwe"] = text4;
					dataRow["no_work"] = 0;
					dataRow["present"] = num7;
					dataTable.Rows.Add(dataRow);
				}
				else
				{
					dataRow["present"] = Operators.AddObject(dataRow["present"], num7);
				}
			}
			while (sqlDataReader.Read());
		}
		sqlDataReader.Close();
		sqlConnection.Close();
	}

	public override void ProcessOK()
	{
		frmRPViewerReport frmRPViewerReport2 = new frmRPViewerReport();
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		blnPass = true;
		ValidateData();
		if (!blnPass)
		{
			return;
		}
		DateTime value = dtpFrom.Value;
		DateTime value2 = dtpTo.Value;
		if (optOfficial.Checked)
		{
			text = "O";
			strTableNameTrip = "Payroll_Trip";
			strTableNameMainTrip = "Payroll";
		}
		else
		{
			text = "U";
			strTableNameTrip = "Off_Payroll_Trip";
			strTableNameMainTrip = "Off_Payroll";
		}
		if (optExcelFormat.Checked)
		{
			text3 = ", Department.name AS department_name, Grouping.name AS grouping_name ";
			text4 = " INNER JOIN Department ON Employee_Name.department_code = Department.code INNER JOIN Grouping ON Employee_Name.grouping_code = Grouping.code ";
		}
		if (optAllDepartment.Checked)
		{
			text2 = ((!optAllGroup.Checked) ? Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT * " + text3 + " FROM ( SELECT Employee.code, company_id, last_name, first_name, LEFT(middle_name, 1) + '.' AS middle_name, suffix, alias , (SELECT TOP 1 company_position FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Strings.Format(value2, "MM/dd/yyyy") + "' ORDER BY [date] DESC) AS company_position , (SELECT TOP 1 grouping_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Strings.Format(value2, "MM/dd/yyyy") + "' ORDER BY [date] DESC) AS grouping_code , (SELECT TOP 1 department_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Strings.Format(value2, "MM/dd/yyyy") + "' ORDER BY [date] DESC) AS department_code  FROM Employee ) AS Employee_Name " + text4 + " WHERE grouping_code = ", cmbGroup.SelectedValue), " AND Employee_Name.code IN (SELECT DISTINCT employee_code FROM Employee_Employment WHERE status = '"), text), "' AND '"), Strings.Format(value, "MM/dd/yyyy")), "' <= end_date  AND '"), Strings.Format(value2, "MM/dd/yyyy")), "' >= [start_date])")) : ("SELECT * " + text3 + " FROM ( SELECT Employee.code, company_id, last_name, first_name, LEFT(middle_name, 1) + '.' AS middle_name, suffix, alias , (SELECT TOP 1 company_position FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Strings.Format(value2, "MM/dd/yyyy") + "' ORDER BY [date] DESC) AS company_position , (SELECT TOP 1 grouping_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Strings.Format(value2, "MM/dd/yyyy") + "' ORDER BY [date] DESC) AS grouping_code , (SELECT TOP 1 department_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Strings.Format(value2, "MM/dd/yyyy") + "' ORDER BY [date] DESC) AS department_code  FROM Employee ) AS Employee_Name " + text4 + " WHERE Employee_Name.code IN (SELECT DISTINCT employee_code FROM Employee_Employment WHERE status = '" + text + "' AND '" + Strings.Format(value, "MM/dd/yyyy") + "' <= end_date  AND '" + Strings.Format(value2, "MM/dd/yyyy") + "' >= [start_date])"));
		}
		else
		{
			text2 = ((!optAllGroup.Checked) ? Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT * " + text3 + " FROM ( SELECT Employee.code, company_id, last_name, first_name, LEFT(middle_name, 1) + '.' AS middle_name, suffix, alias , (SELECT TOP 1 company_position FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Strings.Format(value2, "MM/dd/yyyy") + "' ORDER BY [date] DESC) AS company_position , (SELECT TOP 1 grouping_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Strings.Format(value2, "MM/dd/yyyy") + "' ORDER BY [date] DESC) AS grouping_code , (SELECT TOP 1 department_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Strings.Format(value2, "MM/dd/yyyy") + "' ORDER BY [date] DESC) AS department_code  FROM Employee ) AS Employee_Name " + text4 + " WHERE grouping_code = ", cmbGroup.SelectedValue), " AND department_code = "), cmbDepartment.SelectedValue), " AND Employee_Name.code IN (SELECT DISTINCT employee_code FROM Employee_Employment WHERE status = '"), text), "' AND '"), Strings.Format(value, "MM/dd/yyyy")), "' <= end_date  AND '"), Strings.Format(value2, "MM/dd/yyyy")), "' >= [start_date])")) : Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT * " + text3 + " FROM ( SELECT Employee.code, company_id, last_name, first_name, LEFT(middle_name, 1) + '.' AS middle_name, suffix, alias , (SELECT TOP 1 company_position FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Strings.Format(value2, "MM/dd/yyyy") + "' ORDER BY [date] DESC) AS company_position , (SELECT TOP 1 grouping_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Strings.Format(value2, "MM/dd/yyyy") + "' ORDER BY [date] DESC) AS grouping_code , (SELECT TOP 1 department_code FROM Employee_Salary_Rate WHERE Employee_Salary_Rate.employee_code = Employee.code AND [date] <= '" + Strings.Format(value2, "MM/dd/yyyy") + "' ORDER BY [date] DESC) AS department_code  FROM Employee ) AS Employee_Name " + text4 + " WHERE department_code = ", cmbDepartment.SelectedValue), " AND Employee_Name.code IN (SELECT DISTINCT employee_code FROM Employee_Employment WHERE status = '"), text), "' AND '"), Strings.Format(value, "MM/dd/yyyy")), "' <= end_date  AND '"), Strings.Format(value2, "MM/dd/yyyy")), "' >= [start_date])")));
		}
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = text2;
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (!sqlDataReader.Read())
		{
			blnPass = false;
		}
		else
		{
			blnPass = true;
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		Enabled = false;
		if (blnPass)
		{
			TripGridDelete();
			TripFill(0.0);
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			sqlCommand.CommandText = text2;
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				do
				{
					ComputeRPTrip(Conversions.ToInteger(sqlDataReader.GetValue(0)), dtpFrom.Value, dtpTo.Value);
				}
				while (sqlDataReader.Read());
			}
			sqlDataReader.Close();
			sqlConnection.Close();
			if (optExcelFormat.Checked)
			{
				GridTripEmployeeFill(text2);
				ExcelDTR(value, value2);
			}
			else
			{
				GridTripEmployeeFill(text2);
				frmRPViewerReport2.strReportForm = "frmRPTrip";
				frmRPViewerReport2.myPublicDS = myDSTripGrid;
				frmRPViewerReport2.blnNeedRunSQL = false;
				frmRPViewerReport2.strFormType = "REPORT";
				frmRPViewerReport2.strReportSubTitle = Strings.Format(value, "MM/dd/yyyy") + " - " + Strings.Format(value2, "MM/dd/yyyy");
				frmRPViewerReport2.Show();
				frmRPViewerReport2.ProcessReport();
			}
			Enabled = true;
		}
		else
		{
			Enabled = true;
			modMessages.NoRecordInfo();
		}
	}

	private void ValidateData()
	{
		txtFilePath.Text = Strings.Replace(txtFilePath.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		if (optExcelFormat.Checked)
		{
			ref bool reference = ref blnPass;
			TextBox o = txtFilePath;
			modValidation.NotBlank("FILE PATH", ref reference, ref o);
			txtFilePath = (ccTextBox)o;
		}
		string strFieldName = lblFrom.Text;
		string strFieldName2 = lblTo.Text;
		ref bool reference2 = ref blnPass;
		DateTimePicker o2 = dtpFrom;
		DateTimePicker p = dtpTo;
		modValidation.NotDateRange(strFieldName, strFieldName2, ref reference2, ref o2, ref p);
		dtpTo = p;
		dtpFrom = o2;
		if (optExcelFormat.Checked && (dtpTo.Value - dtpFrom.Value).Days > 31)
		{
			modMessages.DayError("Duration of day");
			blnPass = false;
			dtpFrom.Focus();
		}
	}

	private void btnSVPath_Click(object sender, EventArgs e)
	{
		sdlgFile.FileName = "TRIPREPORT_" + Strings.Format(dtpFrom.Value, "yyyyMMdd") + "_" + Strings.Format(dtpTo.Value, "yyyyMMdd") + ".xls";
		if (sdlgFile.ShowDialog() == DialogResult.OK)
		{
			new FileInfo(sdlgFile.FileName);
			txtFilePath.Text = sdlgFile.FileName;
		}
	}

	private void frmRPDTR_Load(object sender, EventArgs e)
	{
		ComboBox o = cmbDepartment;
		modFunctions.FillGlobalCombo("Department", ref o, "", "", "");
		cmbDepartment = o;
		o = cmbGroup;
		modFunctions.FillGlobalCombo("Grouping", ref o, "", "", "");
		cmbGroup = o;
		dtpFrom.Value = DateAndTime.Now;
		dtpTo.Value = DateAndTime.Now;
	}

	private void optAllDepartment_CheckedChanged(object sender, EventArgs e)
	{
		if (optAllDepartment.Checked)
		{
			cmbDepartment.Enabled = false;
		}
	}

	private void optAllGroup_CheckedChanged(object sender, EventArgs e)
	{
		if (optAllGroup.Checked)
		{
			cmbGroup.Enabled = false;
		}
	}

	private void optDepartment_CheckedChanged(object sender, EventArgs e)
	{
		if (optDepartment.Checked)
		{
			cmbDepartment.Enabled = true;
		}
	}

	private void optGroup_CheckedChanged(object sender, EventArgs e)
	{
		if (optGroup.Checked)
		{
			cmbGroup.Enabled = true;
		}
	}

	private void optExcelFormat_CheckedChanged(object sender, EventArgs e)
	{
		if (optExcelFormat.Checked)
		{
			grpFile.Enabled = true;
		}
	}

	private void optSummary_CheckedChanged(object sender, EventArgs e)
	{
		if (optSummary.Checked)
		{
			grpFile.Enabled = false;
			txtFilePath.Clear();
		}
	}
}
