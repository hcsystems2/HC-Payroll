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
public class frmTSMemo : frmAUD
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDateData")]
	private Label _lblDateData;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("txtSender")]
	private ccTextBox _txtSender;

	[CompilerGenerated]
	[AccessedThroughProperty("lblAuthor")]
	private Label _lblAuthor;

	[CompilerGenerated]
	[AccessedThroughProperty("lblSubject")]
	private Label _lblSubject;

	[CompilerGenerated]
	[AccessedThroughProperty("txtSubject")]
	private ccTextBox _txtSubject;

	[CompilerGenerated]
	[AccessedThroughProperty("txtMemoNo")]
	private ccTextBox _txtMemoNo;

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
	[AccessedThroughProperty("grdDetail")]
	private DataGridView _grdDetail;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCode")]
	private Label _lblCode;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCodeData")]
	private Label _lblCodeData;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbEmployee")]
	private ComboBox _cmbEmployee;

	[CompilerGenerated]
	[AccessedThroughProperty("lblEmployee")]
	private Label _lblEmployee;

	[CompilerGenerated]
	[AccessedThroughProperty("lblPreparedBy")]
	private Label _lblPreparedBy;

	[CompilerGenerated]
	[AccessedThroughProperty("grpType")]
	private GroupBox _grpType;

	[CompilerGenerated]
	[AccessedThroughProperty("lblMemoNoData")]
	private Label _lblMemoNoData;

	[CompilerGenerated]
	[AccessedThroughProperty("optNOD")]
	private RadioButton _optNOD;

	[CompilerGenerated]
	[AccessedThroughProperty("optNTE")]
	private RadioButton _optNTE;

	[CompilerGenerated]
	[AccessedThroughProperty("btnFile")]
	private Button _btnFile;

	[CompilerGenerated]
	[AccessedThroughProperty("txtFilePath")]
	private ccTextBox _txtFilePath;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNTEFormNoData")]
	private Label _lblNTEFormNoData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFilePath")]
	private Label _lblFilePath;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNTESubject")]
	private Label _lblNTESubject;

	[CompilerGenerated]
	[AccessedThroughProperty("lblSubjectData")]
	private Label _lblSubjectData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNTEMemo")]
	private Label _lblNTEMemo;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNTEFormNo")]
	private Label _lblNTEFormNo;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlNTEInfo")]
	private Panel _pnlNTEInfo;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbPrepared")]
	private ComboBox _cmbPrepared;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbNoted")]
	private ComboBox _cmbNoted;

	[CompilerGenerated]
	[AccessedThroughProperty("grpTo")]
	private GroupBox _grpTo;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNTEInfo")]
	private Label _lblNTEInfo;

	[CompilerGenerated]
	[AccessedThroughProperty("btnArrowDown")]
	private ccArrowDownButton _btnArrowDown;

	[CompilerGenerated]
	[AccessedThroughProperty("btnArrowUp")]
	private ccArrowUpButton _btnArrowUp;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRefresh")]
	private ccSearchButton _btnRefresh;

	[CompilerGenerated]
	[AccessedThroughProperty("btnMemo")]
	private Button _btnMemo;

	[CompilerGenerated]
	[AccessedThroughProperty("chkNoted")]
	private CheckBox _chkNoted;

	[CompilerGenerated]
	[AccessedThroughProperty("btnPreviewMemo")]
	private ccPreviewPayslipButton _btnPreviewMemo;

	[CompilerGenerated]
	[AccessedThroughProperty("SaveFileDialog")]
	private SaveFileDialog _SaveFileDialog;

	[CompilerGenerated]
	[AccessedThroughProperty("colPaySlipNo")]
	private DataGridViewTextBoxColumn _colPaySlipNo;

	[CompilerGenerated]
	[AccessedThroughProperty("colBenefitCode")]
	private DataGridViewTextBoxColumn _colBenefitCode;

	[CompilerGenerated]
	[AccessedThroughProperty("colEmployee")]
	private DataGridViewTextBoxColumn _colEmployee;

	[CompilerGenerated]
	[AccessedThroughProperty("btnPreviewNTE")]
	private ccPreviewPayslipButton _btnPreviewNTE;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNTEPathData")]
	private Label _lblNTEPathData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNote")]
	private Label _lblNote;

	[CompilerGenerated]
	[AccessedThroughProperty("btnPreviewEE")]
	private ccPreviewPayslipButton _btnPreviewEE;

	[CompilerGenerated]
	[AccessedThroughProperty("lbl1")]
	private Label _lbl1;

	[CompilerGenerated]
	[AccessedThroughProperty("lbl2")]
	private Label _lbl2;

	[CompilerGenerated]
	[AccessedThroughProperty("picRefresh")]
	private PictureBox _picRefresh;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlNote")]
	private Panel _pnlNote;

	private bool blnPass;

	private SqlDataAdapter myDAGrid;

	private DataSet myDSGrid;

	private int intGridEmployeeCount;

	private int intEEFormNo;

	private string strEEFilePath;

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

	internal virtual ccTextBox txtSender
	{
		[CompilerGenerated]
		get
		{
			return _txtSender;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtSender = value;
		}
	}

	internal virtual Label lblAuthor
	{
		[CompilerGenerated]
		get
		{
			return _lblAuthor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblAuthor = value;
		}
	}

	internal virtual Label lblSubject
	{
		[CompilerGenerated]
		get
		{
			return _lblSubject;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblSubject = value;
		}
	}

	internal virtual ccTextBox txtSubject
	{
		[CompilerGenerated]
		get
		{
			return _txtSubject;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtSubject = value;
		}
	}

	internal virtual ccTextBox txtMemoNo
	{
		[CompilerGenerated]
		get
		{
			return _txtMemoNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtMemoNo = value;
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
			DataGridViewCellEventHandler value2 = grdDetail_CellClick;
			DataGridView dataGridView = _grdDetail;
			if (dataGridView != null)
			{
				dataGridView.CellClick -= value2;
			}
			_grdDetail = value;
			dataGridView = _grdDetail;
			if (dataGridView != null)
			{
				dataGridView.CellClick += value2;
			}
		}
	}

	internal virtual Label lblCode
	{
		[CompilerGenerated]
		get
		{
			return _lblCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblCode = value;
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

	internal virtual Label lblEmployee
	{
		[CompilerGenerated]
		get
		{
			return _lblEmployee;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblEmployee = value;
		}
	}

	internal virtual Label lblPreparedBy
	{
		[CompilerGenerated]
		get
		{
			return _lblPreparedBy;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblPreparedBy = value;
		}
	}

	internal virtual GroupBox grpType
	{
		[CompilerGenerated]
		get
		{
			return _grpType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpType = value;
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

	internal virtual RadioButton optNOD
	{
		[CompilerGenerated]
		get
		{
			return _optNOD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optNTE_CheckedChanged;
			RadioButton radioButton = _optNOD;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optNOD = value;
			radioButton = _optNOD;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optNTE
	{
		[CompilerGenerated]
		get
		{
			return _optNTE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optNTE_CheckedChanged;
			RadioButton radioButton = _optNTE;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optNTE = value;
			radioButton = _optNTE;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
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

	internal virtual Label lblNTEFormNoData
	{
		[CompilerGenerated]
		get
		{
			return _lblNTEFormNoData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = lblFormNoData_TextChanged;
			Label label = _lblNTEFormNoData;
			if (label != null)
			{
				label.TextChanged -= value2;
			}
			_lblNTEFormNoData = value;
			label = _lblNTEFormNoData;
			if (label != null)
			{
				label.TextChanged += value2;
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

	internal virtual ComboBox cmbPrepared
	{
		[CompilerGenerated]
		get
		{
			return _cmbPrepared;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbPrepared = value;
		}
	}

	internal virtual ComboBox cmbNoted
	{
		[CompilerGenerated]
		get
		{
			return _cmbNoted;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbNoted = value;
		}
	}

	internal virtual GroupBox grpTo
	{
		[CompilerGenerated]
		get
		{
			return _grpTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpTo = value;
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

	protected virtual ccArrowDownButton btnArrowDown
	{
		[CompilerGenerated]
		get
		{
			return _btnArrowDown;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnArrowDown_Click;
			ccArrowDownButton ccArrowDownButton2 = _btnArrowDown;
			if (ccArrowDownButton2 != null)
			{
				ccArrowDownButton2.Click -= value2;
			}
			_btnArrowDown = value;
			ccArrowDownButton2 = _btnArrowDown;
			if (ccArrowDownButton2 != null)
			{
				ccArrowDownButton2.Click += value2;
			}
		}
	}

	protected virtual ccArrowUpButton btnArrowUp
	{
		[CompilerGenerated]
		get
		{
			return _btnArrowUp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnArrowUp_Click;
			ccArrowUpButton ccArrowUpButton2 = _btnArrowUp;
			if (ccArrowUpButton2 != null)
			{
				ccArrowUpButton2.Click -= value2;
			}
			_btnArrowUp = value;
			ccArrowUpButton2 = _btnArrowUp;
			if (ccArrowUpButton2 != null)
			{
				ccArrowUpButton2.Click += value2;
			}
		}
	}

	internal virtual ccSearchButton btnRefresh
	{
		[CompilerGenerated]
		get
		{
			return _btnRefresh;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnReset_Click;
			ccSearchButton ccSearchButton2 = _btnRefresh;
			if (ccSearchButton2 != null)
			{
				ccSearchButton2.Click -= value2;
			}
			_btnRefresh = value;
			ccSearchButton2 = _btnRefresh;
			if (ccSearchButton2 != null)
			{
				ccSearchButton2.Click += value2;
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

	internal virtual CheckBox chkNoted
	{
		[CompilerGenerated]
		get
		{
			return _chkNoted;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = chkNoted_CheckedChanged;
			CheckBox checkBox = _chkNoted;
			if (checkBox != null)
			{
				checkBox.CheckedChanged -= value2;
			}
			_chkNoted = value;
			checkBox = _chkNoted;
			if (checkBox != null)
			{
				checkBox.CheckedChanged += value2;
			}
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

	internal virtual DataGridViewTextBoxColumn colPaySlipNo
	{
		[CompilerGenerated]
		get
		{
			return _colPaySlipNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colPaySlipNo = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colBenefitCode
	{
		[CompilerGenerated]
		get
		{
			return _colBenefitCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colBenefitCode = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colEmployee
	{
		[CompilerGenerated]
		get
		{
			return _colEmployee;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colEmployee = value;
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

	internal virtual ccPreviewPayslipButton btnPreviewEE
	{
		[CompilerGenerated]
		get
		{
			return _btnPreviewEE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnPreviewEE_Click;
			ccPreviewPayslipButton ccPreviewPayslipButton2 = _btnPreviewEE;
			if (ccPreviewPayslipButton2 != null)
			{
				ccPreviewPayslipButton2.Click -= value2;
			}
			_btnPreviewEE = value;
			ccPreviewPayslipButton2 = _btnPreviewEE;
			if (ccPreviewPayslipButton2 != null)
			{
				ccPreviewPayslipButton2.Click += value2;
			}
		}
	}

	internal virtual Label lbl1
	{
		[CompilerGenerated]
		get
		{
			return _lbl1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lbl1 = value;
		}
	}

	internal virtual Label lbl2
	{
		[CompilerGenerated]
		get
		{
			return _lbl2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lbl2 = value;
		}
	}

	internal virtual PictureBox picRefresh
	{
		[CompilerGenerated]
		get
		{
			return _picRefresh;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_picRefresh = value;
		}
	}

	internal virtual Panel pnlNote
	{
		[CompilerGenerated]
		get
		{
			return _pnlNote;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlNote = value;
		}
	}

	public frmTSMemo()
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Payroll_App.frmTSMemo));
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
		this._lblDateData = new System.Windows.Forms.Label();
		this._pnlData = new System.Windows.Forms.Panel();
		this._btnPreviewMemo = new Payroll_App.ccPreviewPayslipButton();
		this._chkNoted = new System.Windows.Forms.CheckBox();
		this._btnRefresh = new Payroll_App.ccSearchButton();
		this._cmbPrepared = new System.Windows.Forms.ComboBox();
		this._cmbNoted = new System.Windows.Forms.ComboBox();
		this._lblFilePath = new System.Windows.Forms.Label();
		this._btnFile = new System.Windows.Forms.Button();
		this._txtFilePath = new Payroll_App.ccTextBox();
		this._lblPreparedBy = new System.Windows.Forms.Label();
		this._lblSubject = new System.Windows.Forms.Label();
		this._txtSubject = new Payroll_App.ccTextBox();
		this._dtpDate = new System.Windows.Forms.DateTimePicker();
		this._lblFormNo = new System.Windows.Forms.Label();
		this._lblFormNumber = new System.Windows.Forms.Label();
		this._grpType = new System.Windows.Forms.GroupBox();
		this._pnlNTEInfo = new System.Windows.Forms.Panel();
		this._lblNTEPathData = new System.Windows.Forms.Label();
		this._btnPreviewNTE = new Payroll_App.ccPreviewPayslipButton();
		this._btnMemo = new System.Windows.Forms.Button();
		this._lblNTESubject = new System.Windows.Forms.Label();
		this._lblSubjectData = new System.Windows.Forms.Label();
		this._lblNTEFormNo = new System.Windows.Forms.Label();
		this._lblMemoNoData = new System.Windows.Forms.Label();
		this._lblNTEMemo = new System.Windows.Forms.Label();
		this._lblNTEFormNoData = new System.Windows.Forms.Label();
		this._lblNTEInfo = new System.Windows.Forms.Label();
		this._optNOD = new System.Windows.Forms.RadioButton();
		this._optNTE = new System.Windows.Forms.RadioButton();
		this._txtMemoNo = new Payroll_App.ccTextBox();
		this._lblMemoNo = new System.Windows.Forms.Label();
		this._lblDateGranted = new System.Windows.Forms.Label();
		this._grpTo = new System.Windows.Forms.GroupBox();
		this._btnPreviewEE = new Payroll_App.ccPreviewPayslipButton();
		this._btnArrowDown = new Payroll_App.ccArrowDownButton();
		this._btnArrowUp = new Payroll_App.ccArrowUpButton();
		this._grdDetail = new System.Windows.Forms.DataGridView();
		this._colPaySlipNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colBenefitCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colEmployee = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._lblEmployee = new System.Windows.Forms.Label();
		this._cmbEmployee = new System.Windows.Forms.ComboBox();
		this._lblCodeData = new System.Windows.Forms.Label();
		this._lblCode = new System.Windows.Forms.Label();
		this._txtSender = new Payroll_App.ccTextBox();
		this._lblAuthor = new System.Windows.Forms.Label();
		this._SaveFileDialog = new System.Windows.Forms.SaveFileDialog();
		this._lblNote = new System.Windows.Forms.Label();
		this._lbl1 = new System.Windows.Forms.Label();
		this._lbl2 = new System.Windows.Forms.Label();
		this._picRefresh = new System.Windows.Forms.PictureBox();
		this._pnlNote = new System.Windows.Forms.Panel();
		this._pnlData.SuspendLayout();
		this._grpType.SuspendLayout();
		this._pnlNTEInfo.SuspendLayout();
		this._grpTo.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._grdDetail).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._picRefresh).BeginInit();
		this._pnlNote.SuspendLayout();
		base.SuspendLayout();
		this.btnAdd.FlatAppearance.BorderSize = 0;
		this.btnAdd.Location = new System.Drawing.Point(882, 530);
		this.btnUpdate.FlatAppearance.BorderSize = 0;
		this.btnUpdate.Location = new System.Drawing.Point(882, 530);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(938, 14);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(908, 14);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(890, 25);
		this.btnTitle.Text = " TRANSACTION - MEMO";
		this.btnDelete.FlatAppearance.BorderSize = 0;
		this.btnDelete.Location = new System.Drawing.Point(12, 530);
		this.btnF2.FlatAppearance.BorderSize = 0;
		this.btnF2.Location = new System.Drawing.Point(824, 14);
		this.btnF5.FlatAppearance.BorderSize = 0;
		this.btnF5.Location = new System.Drawing.Point(731, 14);
		this._lblDateData.BackColor = System.Drawing.Color.White;
		this._lblDateData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblDateData.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDateData.Location = new System.Drawing.Point(12, 40);
		this._lblDateData.Name = "lblDateData";
		this._lblDateData.Size = new System.Drawing.Size(161, 20);
		this._lblDateData.TabIndex = 146;
		this._lblDateData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblDateData.Visible = false;
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._btnPreviewMemo);
		this._pnlData.Controls.Add(this._chkNoted);
		this._pnlData.Controls.Add(this._btnRefresh);
		this._pnlData.Controls.Add(this._cmbPrepared);
		this._pnlData.Controls.Add(this._cmbNoted);
		this._pnlData.Controls.Add(this._lblFilePath);
		this._pnlData.Controls.Add(this._btnFile);
		this._pnlData.Controls.Add(this._txtFilePath);
		this._pnlData.Controls.Add(this._lblPreparedBy);
		this._pnlData.Controls.Add(this._lblSubject);
		this._pnlData.Controls.Add(this._txtSubject);
		this._pnlData.Controls.Add(this._dtpDate);
		this._pnlData.Controls.Add(this._lblFormNo);
		this._pnlData.Controls.Add(this._lblFormNumber);
		this._pnlData.Controls.Add(this._grpType);
		this._pnlData.Controls.Add(this._txtMemoNo);
		this._pnlData.Controls.Add(this._lblMemoNo);
		this._pnlData.Controls.Add(this._lblDateGranted);
		this._pnlData.Controls.Add(this._grpTo);
		this._pnlData.Controls.Add(this._txtSender);
		this._pnlData.Controls.Add(this._lblAuthor);
		this._pnlData.Location = new System.Drawing.Point(12, 80);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(950, 444);
		this._pnlData.TabIndex = 0;
		this._btnPreviewMemo.BackColor = System.Drawing.Color.Transparent;
		this._btnPreviewMemo.BackgroundImage = Payroll_App.My.Resources.Resources.Preview_Disabled;
		this._btnPreviewMemo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		this._btnPreviewMemo.Enabled = false;
		this._btnPreviewMemo.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
		this._btnPreviewMemo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnPreviewMemo.Location = new System.Drawing.Point(889, 373);
		this._btnPreviewMemo.Name = "btnPreviewMemo";
		this._btnPreviewMemo.Size = new System.Drawing.Size(40, 40);
		this._btnPreviewMemo.TabIndex = 11;
		this._btnPreviewMemo.UseVisualStyleBackColor = false;
		this._chkNoted.AutoSize = true;
		this._chkNoted.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkNoted.ForeColor = System.Drawing.Color.Black;
		this._chkNoted.Location = new System.Drawing.Point(496, 346);
		this._chkNoted.Name = "chkNoted";
		this._chkNoted.Size = new System.Drawing.Size(77, 19);
		this._chkNoted.TabIndex = 415;
		this._chkNoted.Text = "Noted By";
		this._chkNoted.UseVisualStyleBackColor = true;
		this._btnRefresh.BackColor = System.Drawing.Color.Transparent;
		this._btnRefresh.BackgroundImage = Payroll_App.My.Resources.Resources.Reverse;
		this._btnRefresh.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRefresh.ForeColor = System.Drawing.Color.Black;
		this._btnRefresh.Location = new System.Drawing.Point(219, 178);
		this._btnRefresh.Name = "btnRefresh";
		this._btnRefresh.Size = new System.Drawing.Size(24, 24);
		this._btnRefresh.TabIndex = 2;
		this._btnRefresh.Text = "                                       &S";
		this._btnRefresh.UseVisualStyleBackColor = false;
		this._cmbPrepared.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbPrepared.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbPrepared.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbPrepared.DisplayMember = "name";
		this._cmbPrepared.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbPrepared.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbPrepared.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbPrepared.ForeColor = System.Drawing.Color.Black;
		this._cmbPrepared.Location = new System.Drawing.Point(591, 312);
		this._cmbPrepared.Name = "cmbPrepared";
		this._cmbPrepared.Size = new System.Drawing.Size(338, 23);
		this._cmbPrepared.TabIndex = 7;
		this._cmbPrepared.ValueMember = "code";
		this._cmbNoted.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbNoted.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbNoted.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbNoted.DisplayMember = "name";
		this._cmbNoted.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbNoted.Enabled = false;
		this._cmbNoted.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbNoted.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbNoted.ForeColor = System.Drawing.Color.Black;
		this._cmbNoted.Location = new System.Drawing.Point(591, 344);
		this._cmbNoted.Name = "cmbNoted";
		this._cmbNoted.Size = new System.Drawing.Size(338, 23);
		this._cmbNoted.TabIndex = 8;
		this._cmbNoted.ValueMember = "code";
		this._lblFilePath.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFilePath.ForeColor = System.Drawing.Color.Black;
		this._lblFilePath.Location = new System.Drawing.Point(494, 388);
		this._lblFilePath.Name = "lblFilePath";
		this._lblFilePath.Size = new System.Drawing.Size(92, 30);
		this._lblFilePath.TabIndex = 410;
		this._lblFilePath.Text = "Local Path / Google Drive Link";
		this._btnFile.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnFile.FlatAppearance.BorderSize = 0;
		this._btnFile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnFile.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnFile.ForeColor = System.Drawing.Color.Black;
		this._btnFile.Location = new System.Drawing.Point(843, 390);
		this._btnFile.Name = "btnFile";
		this._btnFile.Size = new System.Drawing.Size(40, 23);
		this._btnFile.TabIndex = 10;
		this._btnFile.Text = "...";
		this._btnFile.UseVisualStyleBackColor = false;
		this._txtFilePath.BackColor = System.Drawing.Color.White;
		this._txtFilePath.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtFilePath.ForeColor = System.Drawing.Color.Black;
		this._txtFilePath.Location = new System.Drawing.Point(591, 390);
		this._txtFilePath.MaxLength = 500;
		this._txtFilePath.Name = "txtFilePath";
		this._txtFilePath.Size = new System.Drawing.Size(246, 23);
		this._txtFilePath.TabIndex = 9;
		this._lblPreparedBy.AutoSize = true;
		this._lblPreparedBy.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPreparedBy.ForeColor = System.Drawing.Color.Black;
		this._lblPreparedBy.Location = new System.Drawing.Point(494, 315);
		this._lblPreparedBy.Name = "lblPreparedBy";
		this._lblPreparedBy.Size = new System.Drawing.Size(74, 15);
		this._lblPreparedBy.TabIndex = 404;
		this._lblPreparedBy.Text = "Prepared By";
		this._lblSubject.AutoSize = true;
		this._lblSubject.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblSubject.ForeColor = System.Drawing.Color.Black;
		this._lblSubject.Location = new System.Drawing.Point(496, 215);
		this._lblSubject.Name = "lblSubject";
		this._lblSubject.Size = new System.Drawing.Size(47, 15);
		this._lblSubject.TabIndex = 393;
		this._lblSubject.Text = "Subject";
		this._txtSubject.BackColor = System.Drawing.Color.White;
		this._txtSubject.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtSubject.ForeColor = System.Drawing.Color.Black;
		this._txtSubject.Location = new System.Drawing.Point(591, 212);
		this._txtSubject.MaxLength = 50;
		this._txtSubject.Name = "txtSubject";
		this._txtSubject.Size = new System.Drawing.Size(338, 23);
		this._txtSubject.TabIndex = 5;
		this._dtpDate.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpDate.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpDate.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpDate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpDate.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpDate.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpDate.CustomFormat = "MM/dd/yyyy";
		this._dtpDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpDate.Location = new System.Drawing.Point(118, 178);
		this._dtpDate.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
		this._dtpDate.Name = "dtpDate";
		this._dtpDate.Size = new System.Drawing.Size(95, 23);
		this._dtpDate.TabIndex = 1;
		this._dtpDate.Value = new System.DateTime(2017, 10, 22, 12, 0, 0, 0);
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
		this._lblFormNumber.Location = new System.Drawing.Point(118, 12);
		this._lblFormNumber.Name = "lblFormNumber";
		this._lblFormNumber.Size = new System.Drawing.Size(66, 23);
		this._lblFormNumber.TabIndex = 86;
		this._lblFormNumber.Text = "NEW";
		this._lblFormNumber.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._grpType.Controls.Add(this._pnlNTEInfo);
		this._grpType.Controls.Add(this._optNOD);
		this._grpType.Controls.Add(this._optNTE);
		this._grpType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpType.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpType.Location = new System.Drawing.Point(24, 47);
		this._grpType.Name = "grpType";
		this._grpType.Size = new System.Drawing.Size(677, 116);
		this._grpType.TabIndex = 0;
		this._grpType.TabStop = false;
		this._grpType.Text = "Type";
		this._pnlNTEInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlNTEInfo.Controls.Add(this._lblNTEPathData);
		this._pnlNTEInfo.Controls.Add(this._btnPreviewNTE);
		this._pnlNTEInfo.Controls.Add(this._btnMemo);
		this._pnlNTEInfo.Controls.Add(this._lblNTESubject);
		this._pnlNTEInfo.Controls.Add(this._lblSubjectData);
		this._pnlNTEInfo.Controls.Add(this._lblNTEFormNo);
		this._pnlNTEInfo.Controls.Add(this._lblMemoNoData);
		this._pnlNTEInfo.Controls.Add(this._lblNTEMemo);
		this._pnlNTEInfo.Controls.Add(this._lblNTEFormNoData);
		this._pnlNTEInfo.Controls.Add(this._lblNTEInfo);
		this._pnlNTEInfo.Location = new System.Drawing.Point(187, 21);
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
		this._btnPreviewNTE.TabIndex = 2;
		this._btnPreviewNTE.UseVisualStyleBackColor = false;
		this._btnMemo.BackColor = System.Drawing.Color.White;
		this._btnMemo.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnMemo.BackgroundImage");
		this._btnMemo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnMemo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnMemo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnMemo.ForeColor = System.Drawing.Color.Black;
		this._btnMemo.Location = new System.Drawing.Point(3, 21);
		this._btnMemo.Name = "btnMemo";
		this._btnMemo.Size = new System.Drawing.Size(50, 50);
		this._btnMemo.TabIndex = 1;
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
		this._lblNTEFormNoData.BackColor = System.Drawing.Color.White;
		this._lblNTEFormNoData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblNTEFormNoData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNTEFormNoData.ForeColor = System.Drawing.Color.Black;
		this._lblNTEFormNoData.Location = new System.Drawing.Point(122, 21);
		this._lblNTEFormNoData.Name = "lblNTEFormNoData";
		this._lblNTEFormNoData.Size = new System.Drawing.Size(59, 23);
		this._lblNTEFormNoData.TabIndex = 401;
		this._lblNTEFormNoData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblNTEInfo.BackColor = System.Drawing.Color.Transparent;
		this._lblNTEInfo.Font = new System.Drawing.Font("Calibri", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNTEInfo.ForeColor = System.Drawing.Color.Black;
		this._lblNTEInfo.Location = new System.Drawing.Point(3, 4);
		this._lblNTEInfo.Name = "lblNTEInfo";
		this._lblNTEInfo.Size = new System.Drawing.Size(463, 14);
		this._lblNTEInfo.TabIndex = 0;
		this._lblNTEInfo.Text = "LINK NTE INFO";
		this._lblNTEInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._optNOD.AutoSize = true;
		this._optNOD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optNOD.ForeColor = System.Drawing.Color.Black;
		this._optNOD.Location = new System.Drawing.Point(17, 63);
		this._optNOD.Name = "optNOD";
		this._optNOD.Size = new System.Drawing.Size(160, 19);
		this._optNOD.TabIndex = 1;
		this._optNOD.Text = "NOD (Notice of Decision)";
		this._optNOD.UseVisualStyleBackColor = true;
		this._optNTE.AutoSize = true;
		this._optNTE.Checked = true;
		this._optNTE.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optNTE.ForeColor = System.Drawing.Color.Black;
		this._optNTE.Location = new System.Drawing.Point(17, 38);
		this._optNTE.Name = "optNTE";
		this._optNTE.Size = new System.Drawing.Size(149, 19);
		this._optNTE.TabIndex = 0;
		this._optNTE.TabStop = true;
		this._optNTE.Text = "NTE (Notice To Explain)";
		this._optNTE.UseVisualStyleBackColor = true;
		this._txtMemoNo.BackColor = System.Drawing.Color.White;
		this._txtMemoNo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtMemoNo.ForeColor = System.Drawing.Color.Black;
		this._txtMemoNo.Location = new System.Drawing.Point(591, 180);
		this._txtMemoNo.MaxLength = 20;
		this._txtMemoNo.Name = "txtMemoNo";
		this._txtMemoNo.Size = new System.Drawing.Size(338, 23);
		this._txtMemoNo.TabIndex = 4;
		this._lblMemoNo.AutoSize = true;
		this._lblMemoNo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblMemoNo.ForeColor = System.Drawing.Color.Black;
		this._lblMemoNo.Location = new System.Drawing.Point(496, 183);
		this._lblMemoNo.Name = "lblMemoNo";
		this._lblMemoNo.Size = new System.Drawing.Size(65, 15);
		this._lblMemoNo.TabIndex = 110;
		this._lblMemoNo.Text = "Memo No.";
		this._lblDateGranted.AutoSize = true;
		this._lblDateGranted.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDateGranted.ForeColor = System.Drawing.Color.Black;
		this._lblDateGranted.Location = new System.Drawing.Point(23, 181);
		this._lblDateGranted.Name = "lblDateGranted";
		this._lblDateGranted.Size = new System.Drawing.Size(72, 15);
		this._lblDateGranted.TabIndex = 106;
		this._lblDateGranted.Text = "Memo Date";
		this._grpTo.Controls.Add(this._btnPreviewEE);
		this._grpTo.Controls.Add(this._btnArrowDown);
		this._grpTo.Controls.Add(this._btnArrowUp);
		this._grpTo.Controls.Add(this._grdDetail);
		this._grpTo.Controls.Add(this._lblEmployee);
		this._grpTo.Controls.Add(this._cmbEmployee);
		this._grpTo.Controls.Add(this._lblCodeData);
		this._grpTo.Controls.Add(this._lblCode);
		this._grpTo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpTo.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpTo.Location = new System.Drawing.Point(24, 204);
		this._grpTo.Name = "grpTo";
		this._grpTo.Size = new System.Drawing.Size(461, 226);
		this._grpTo.TabIndex = 3;
		this._grpTo.TabStop = false;
		this._grpTo.Text = "Issued To";
		this._btnPreviewEE.BackColor = System.Drawing.Color.Transparent;
		this._btnPreviewEE.BackgroundImage = Payroll_App.My.Resources.Resources.Preview_Disabled;
		this._btnPreviewEE.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnPreviewEE.Enabled = false;
		this._btnPreviewEE.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
		this._btnPreviewEE.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnPreviewEE.Location = new System.Drawing.Point(423, 73);
		this._btnPreviewEE.Name = "btnPreviewEE";
		this._btnPreviewEE.Size = new System.Drawing.Size(30, 30);
		this._btnPreviewEE.TabIndex = 4;
		this._btnPreviewEE.UseVisualStyleBackColor = false;
		this._btnArrowDown.BackgroundImage = Payroll_App.My.Resources.Resources.Arrow_Down;
		this._btnArrowDown.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnArrowDown.FlatAppearance.BorderSize = 0;
		this._btnArrowDown.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnArrowDown.Location = new System.Drawing.Point(423, 166);
		this._btnArrowDown.Name = "btnArrowDown";
		this._btnArrowDown.Size = new System.Drawing.Size(24, 24);
		this._btnArrowDown.TabIndex = 3;
		this._btnArrowDown.UseVisualStyleBackColor = true;
		this._btnArrowUp.BackgroundImage = Payroll_App.My.Resources.Resources.Arrow_Up_Disabled;
		this._btnArrowUp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnArrowUp.Enabled = false;
		this._btnArrowUp.FlatAppearance.BorderSize = 0;
		this._btnArrowUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnArrowUp.Location = new System.Drawing.Point(423, 136);
		this._btnArrowUp.Name = "btnArrowUp";
		this._btnArrowUp.Size = new System.Drawing.Size(24, 24);
		this._btnArrowUp.TabIndex = 2;
		this._btnArrowUp.UseVisualStyleBackColor = true;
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
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdDetail.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this._grdDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdDetail.Columns.AddRange(this._colPaySlipNo, this._colBenefitCode, this._colEmployee);
		this._grdDetail.DataMember = "Memo_Employee";
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdDetail.DefaultCellStyle = dataGridViewCellStyle3;
		this._grdDetail.EnableHeadersVisualStyles = false;
		this._grdDetail.GridColor = System.Drawing.Color.White;
		this._grdDetail.Location = new System.Drawing.Point(21, 73);
		this._grdDetail.Name = "grdDetail";
		this._grdDetail.ReadOnly = true;
		this._grdDetail.RowHeadersVisible = false;
		dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
		this._grdDetail.RowsDefaultCellStyle = dataGridViewCellStyle4;
		this._grdDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdDetail.Size = new System.Drawing.Size(396, 136);
		this._grdDetail.TabIndex = 1;
		this._grdDetail.TabStop = false;
		this._colPaySlipNo.DataPropertyName = "form_no";
		this._colPaySlipNo.HeaderText = "FORM NO.";
		this._colPaySlipNo.Name = "colPaySlipNo";
		this._colPaySlipNo.ReadOnly = true;
		this._colPaySlipNo.Visible = false;
		this._colBenefitCode.DataPropertyName = "employee_code";
		dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colBenefitCode.DefaultCellStyle = dataGridViewCellStyle5;
		this._colBenefitCode.HeaderText = "CODE";
		this._colBenefitCode.Name = "colBenefitCode";
		this._colBenefitCode.ReadOnly = true;
		this._colBenefitCode.Width = 50;
		this._colEmployee.DataPropertyName = "employee_name";
		this._colEmployee.HeaderText = "EMPLOYEE";
		this._colEmployee.Name = "colEmployee";
		this._colEmployee.ReadOnly = true;
		this._colEmployee.Width = 310;
		this._lblEmployee.BackColor = System.Drawing.Color.Transparent;
		this._lblEmployee.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblEmployee.ForeColor = System.Drawing.Color.Black;
		this._lblEmployee.Location = new System.Drawing.Point(85, 20);
		this._lblEmployee.Name = "lblEmployee";
		this._lblEmployee.Size = new System.Drawing.Size(300, 21);
		this._lblEmployee.TabIndex = 398;
		this._lblEmployee.Text = "Employee List";
		this._lblEmployee.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._cmbEmployee.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbEmployee.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbEmployee.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbEmployee.DisplayMember = "name";
		this._cmbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbEmployee.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbEmployee.ForeColor = System.Drawing.Color.Black;
		this._cmbEmployee.Location = new System.Drawing.Point(85, 44);
		this._cmbEmployee.Name = "cmbEmployee";
		this._cmbEmployee.Size = new System.Drawing.Size(300, 23);
		this._cmbEmployee.TabIndex = 0;
		this._cmbEmployee.ValueMember = "code";
		this._lblCodeData.BackColor = System.Drawing.Color.White;
		this._lblCodeData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblCodeData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCodeData.ForeColor = System.Drawing.Color.Black;
		this._lblCodeData.Location = new System.Drawing.Point(20, 44);
		this._lblCodeData.Name = "lblCodeData";
		this._lblCodeData.Size = new System.Drawing.Size(59, 23);
		this._lblCodeData.TabIndex = 399;
		this._lblCodeData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblCode.BackColor = System.Drawing.Color.Transparent;
		this._lblCode.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCode.ForeColor = System.Drawing.Color.Black;
		this._lblCode.Location = new System.Drawing.Point(20, 20);
		this._lblCode.Name = "lblCode";
		this._lblCode.Size = new System.Drawing.Size(59, 21);
		this._lblCode.TabIndex = 400;
		this._lblCode.Text = "Code";
		this._lblCode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._txtSender.BackColor = System.Drawing.Color.White;
		this._txtSender.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtSender.ForeColor = System.Drawing.Color.Black;
		this._txtSender.Location = new System.Drawing.Point(591, 245);
		this._txtSender.MaxLength = 50;
		this._txtSender.Multiline = true;
		this._txtSender.Name = "txtSender";
		this._txtSender.Size = new System.Drawing.Size(338, 60);
		this._txtSender.TabIndex = 6;
		this._lblAuthor.AutoSize = true;
		this._lblAuthor.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAuthor.ForeColor = System.Drawing.Color.Black;
		this._lblAuthor.Location = new System.Drawing.Point(496, 248);
		this._lblAuthor.Name = "lblAuthor";
		this._lblAuthor.Size = new System.Drawing.Size(57, 15);
		this._lblAuthor.TabIndex = 395;
		this._lblAuthor.Text = "Issued By";
		this._SaveFileDialog.Filter = "Image Files(*.PDF;*.BMP;*.JPG;*.GIF)|*.BMP;*.JPG;*.PNG|JPG File|*.JPG|BMP File|*.BMP|PNG File|*.PNG|PDF File|*.PDF";
		this._SaveFileDialog.OverwritePrompt = false;
		this._lblNote.AutoSize = true;
		this._lblNote.Font = new System.Drawing.Font("Calibri Light", 9.75f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNote.ForeColor = System.Drawing.Color.Black;
		this._lblNote.Location = new System.Drawing.Point(2, 0);
		this._lblNote.Name = "lblNote";
		this._lblNote.Size = new System.Drawing.Size(38, 15);
		this._lblNote.TabIndex = 396;
		this._lblNote.Text = "Note: ";
		this._lbl1.AutoSize = true;
		this._lbl1.Font = new System.Drawing.Font("Calibri Light", 9.75f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this._lbl1.ForeColor = System.Drawing.Color.Black;
		this._lbl1.Location = new System.Drawing.Point(2, 17);
		this._lbl1.Name = "lbl1";
		this._lbl1.Size = new System.Drawing.Size(113, 15);
		this._lbl1.TabIndex = 398;
		this._lbl1.Text = "1. Input Memo Date";
		this._lbl2.AutoSize = true;
		this._lbl2.Font = new System.Drawing.Font("Calibri Light", 9.75f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this._lbl2.ForeColor = System.Drawing.Color.Black;
		this._lbl2.Location = new System.Drawing.Point(2, 35);
		this._lbl2.Name = "lbl2";
		this._lbl2.Size = new System.Drawing.Size(198, 15);
		this._lbl2.TabIndex = 399;
		this._lbl2.Text = "2. Click          to refresh Employee List";
		this._picRefresh.BackgroundImage = Payroll_App.My.Resources.Resources.Reverse;
		this._picRefresh.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._picRefresh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._picRefresh.Location = new System.Drawing.Point(47, 32);
		this._picRefresh.Name = "picRefresh";
		this._picRefresh.Size = new System.Drawing.Size(20, 20);
		this._picRefresh.TabIndex = 400;
		this._picRefresh.TabStop = false;
		this._pnlNote.Controls.Add(this._lblNote);
		this._pnlNote.Controls.Add(this._picRefresh);
		this._pnlNote.Controls.Add(this._lbl1);
		this._pnlNote.Controls.Add(this._lbl2);
		this._pnlNote.Location = new System.Drawing.Point(12, 561);
		this._pnlNote.Name = "pnlNote";
		this._pnlNote.Size = new System.Drawing.Size(266, 58);
		this._pnlNote.TabIndex = 401;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(980, 630);
		base.Controls.Add(this._pnlNote);
		base.Controls.Add(this._pnlData);
		base.Controls.Add(this._lblDateData);
		base.Name = "frmTSMemo";
		base.Controls.SetChildIndex(this.btnUpdate, 0);
		base.Controls.SetChildIndex(this.btnAdd, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this.btnDelete, 0);
		base.Controls.SetChildIndex(this.btnF5, 0);
		base.Controls.SetChildIndex(this.btnF2, 0);
		base.Controls.SetChildIndex(this._lblDateData, 0);
		base.Controls.SetChildIndex(this._pnlData, 0);
		base.Controls.SetChildIndex(this._pnlNote, 0);
		this._pnlData.ResumeLayout(false);
		this._pnlData.PerformLayout();
		this._grpType.ResumeLayout(false);
		this._grpType.PerformLayout();
		this._pnlNTEInfo.ResumeLayout(false);
		this._pnlNTEInfo.PerformLayout();
		this._grpTo.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._grdDetail).EndInit();
		((System.ComponentModel.ISupportInitialize)this._picRefresh).EndInit();
		this._pnlNote.ResumeLayout(false);
		this._pnlNote.PerformLayout();
		base.ResumeLayout(false);
	}

	private void ClearInfo()
	{
		lblFormNo.Text = "NEW";
		txtMemoNo.Clear();
		dtpDate.Value = DateAndTime.Now;
		txtSubject.Clear();
		txtSender.Clear();
		txtFilePath.Clear();
		optNTE.Checked = true;
		GridDelete();
		GridFill(0.0);
		btnPreviewEE.Visible = false;
		lblNTEFormNoData.Text = "";
		lblMemoNoData.Text = "";
		lblSubjectData.Text = "";
		btnPreviewNTE.Enabled = false;
	}

	public override void PressF5()
	{
		ClearInfo();
		ModeAdd();
		txtMemoNo.Focus();
	}

	private void GridDelete()
	{
		myDSGrid.Clear();
	}

	private void GridFill(double dblCodeNumber)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		DataColumn[] array = new DataColumn[2];
		myDAGrid = new SqlDataAdapter("SELECT form_no, employee_code, RTRIM(RTRIM(Employee.last_name) + ', ' + RTRIM(Employee.first_name) + ' ' + RTRIM(Employee.middle_name) + ' ' + RTRIM(Employee.suffix)) AS employee_name FROM Memo_Employee INNER JOIN Employee ON Memo_Employee.employee_code = Employee.code WHERE form_no = " + Conversions.ToString(dblCodeNumber), selectConnection);
		myDAGrid.Fill(myDSGrid, "Memo_Employee");
		array[0] = myDSGrid.Tables[0].Columns["form_no"];
		array[1] = myDSGrid.Tables[0].Columns["employee_code"];
		myDSGrid.Tables[0].PrimaryKey = array;
		grdDetail.DataSource = myDSGrid;
		RefreshButton();
	}

	private void GridUpdatePrimaryKey(double dblCode)
	{
		checked
		{
			int num = myDSGrid.Tables["Memo_Employee"].Rows.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				myDSGrid.Tables["Memo_Employee"].Rows[i][0] = dblCode;
			}
		}
	}

	private void FillDatabaseRecord(ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		string[] array = new string[3] { "INSERT INTO Memo_Employee (form_no, employee_code) VALUES (@form_no, @employee_code)", "UPDATE Memo_Employee SET employee_code = @employee_code WHERE form_no = @form_no AND employee_code = @employee_code", "DELETE Memo_Employee WHERE form_no = @form_no AND employee_code = @employee_code" };
		int num = 0;
		do
		{
			SqlCommand sqlCommand = new SqlCommand(array[num], myConnection, mySQLTransaction);
			sqlCommand.Parameters.Add("@form_no", SqlDbType.BigInt, 8, "form_no");
			sqlCommand.Parameters.Add("@employee_code", SqlDbType.BigInt, 8, "employee_code");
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
			myDAGrid.Update(myDSGrid.GetChanges(), "Memo_Employee");
		}
	}

	public override void FormKeyDown(KeyEventArgs e)
	{
		if (e.Alt & (e.KeyCode == Keys.E) & btnArrowDown.Enabled)
		{
			RecordIn();
		}
		else if (e.Alt & (e.KeyCode == Keys.R) & btnArrowUp.Enabled)
		{
			RecordOut();
		}
		else if (e.KeyCode == Keys.F2)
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
		if (!blnPass)
		{
			return;
		}
		myConnection.Open();
		sqlCommand.Connection = myConnection;
		sqlCommand.CommandText = "SELECT * FROM Memo WHERE memo_no = '" + txtMemoNo.Text.Trim() + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modMessages.ExistError("MEMO NO.");
			txtMemoNo.Focus();
			return;
		}
		sqlDataReader.Close();
		myConnection.Close();
		if (modMessages.AddMessage() == 1)
		{
			Enabled = false;
			myConnection.Open();
			sqlCommand.Connection = myConnection;
			SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
			sqlCommand.CommandText = "INSERT INTO Memo (memo_no, type, nte_form_no, [date], sender, subject, prepared_by, noted_by, file_path) VALUES (@memo_no, @type, @nte_form_no, @date, @sender, @subject, @prepared_by, @noted_by, @file_path); SELECT SCOPE_IDENTITY()";
			sqlCommand.Parameters.AddWithValue("@memo_no", txtMemoNo.Text.Trim());
			if (optNTE.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@type", "N");
				sqlCommand.Parameters.AddWithValue("@nte_form_no", 0);
			}
			else
			{
				sqlCommand.Parameters.AddWithValue("@type", "D");
				sqlCommand.Parameters.AddWithValue("@nte_form_no", lblNTEFormNoData.Text);
			}
			sqlCommand.Parameters.AddWithValue("@date", dtpDate.Value);
			sqlCommand.Parameters.AddWithValue("@sender", txtSender.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@subject", txtSubject.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@prepared_by", RuntimeHelpers.GetObjectValue(cmbPrepared.SelectedValue));
			if (chkNoted.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@noted_by", RuntimeHelpers.GetObjectValue(cmbNoted.SelectedValue));
			}
			else
			{
				sqlCommand.Parameters.AddWithValue("@noted_by", 0);
			}
			sqlCommand.Parameters.AddWithValue("@file_path", txtFilePath.Text.Trim());
			lblFormNumber.Text = Conversions.ToString(sqlCommand.ExecuteScalar());
			GridUpdatePrimaryKey(Conversions.ToDouble(lblFormNumber.Text.Trim()));
			FillDatabaseRecord(ref myConnection, ref mySQLTransaction);
			modFunctions.AddProcess(strAccessForm, 1, Conversions.ToDecimal(lblFormNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myDSGrid.AcceptChanges();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneAddInfo();
			ModeEnable();
			ModeEdit();
			txtMemoNo.Focus();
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
			sqlCommand.CommandText = "DELETE FROM Memo_Employee WHERE form_no = @form_no";
			sqlCommand.Parameters.AddWithValue("@form_no", lblFormNumber.Text.Trim());
			sqlCommand.ExecuteNonQuery();
			sqlCommand.CommandText = "DELETE FROM Memo WHERE form_no = @form_no";
			sqlCommand.ExecuteNonQuery();
			modFunctions.AddProcess(strAccessForm, 2, Conversions.ToDecimal(lblFormNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneDeleteInfo();
			ClearInfo();
			ModeAdd();
			txtMemoNo.Focus();
		}
	}

	public override void ProcessUpdate()
	{
		SqlConnection myConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = myConnection;
		blnPass = true;
		ValidateData();
		if (!blnPass)
		{
			return;
		}
		myConnection.Open();
		sqlCommand.CommandText = "SELECT * FROM Memo WHERE form_no <> " + lblFormNumber.Text.Trim() + " AND memo_no = '" + txtMemoNo.Text.Trim() + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modMessages.ExistError("MEMO NO.");
			txtMemoNo.Focus();
			return;
		}
		sqlDataReader.Close();
		myConnection.Close();
		if (modMessages.UpdateMessage() == 1)
		{
			Enabled = false;
			myConnection.Open();
			SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
			sqlCommand.CommandText = "UPDATE Memo SET memo_no = @memo_no, type = @type, nte_form_no = @nte_form_no, [date] = @date, sender = @sender, subject = @subject, prepared_by = @prepared_by, noted_by = @noted_by, file_path = @file_path  WHERE form_no = @form_no";
			sqlCommand.Parameters.AddWithValue("@form_no", lblFormNumber.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@memo_no", txtMemoNo.Text.Trim());
			if (optNTE.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@type", "N");
				sqlCommand.Parameters.AddWithValue("@nte_form_no", 0);
			}
			else
			{
				sqlCommand.Parameters.AddWithValue("@type", "D");
				sqlCommand.Parameters.AddWithValue("@nte_form_no", lblNTEFormNoData.Text);
			}
			sqlCommand.Parameters.AddWithValue("@date", dtpDate.Value);
			sqlCommand.Parameters.AddWithValue("@sender", txtSender.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@subject", txtSubject.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@prepared_by", RuntimeHelpers.GetObjectValue(cmbPrepared.SelectedValue));
			if (chkNoted.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@noted_by", RuntimeHelpers.GetObjectValue(cmbNoted.SelectedValue));
			}
			else
			{
				sqlCommand.Parameters.AddWithValue("@noted_by", 0);
			}
			sqlCommand.Parameters.AddWithValue("@file_path", txtFilePath.Text.Trim());
			sqlCommand.ExecuteNonQuery();
			FillDatabaseRecord(ref myConnection, ref mySQLTransaction);
			modFunctions.AddProcess(strAccessForm, 3, Conversions.ToDecimal(lblFormNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneUpdateInfo();
			txtMemoNo.Focus();
		}
	}

	private void RecordIn()
	{
		new SqlConnection(modVariable.strConnection);
		new SqlCommand();
		object[] array = new object[2];
		bool flag = true;
		DataTable dataTable = myDSGrid.Tables["Memo_Employee"];
		if (Operators.ConditionalCompareObjectEqual(cmbEmployee.SelectedValue, null, TextCompare: false))
		{
			flag = false;
		}
		if (!flag)
		{
			return;
		}
		if (btnAdd.Visible)
		{
			array[0] = 0;
		}
		else
		{
			array[0] = lblFormNumber.Text;
		}
		array[1] = RuntimeHelpers.GetObjectValue(cmbEmployee.SelectedValue);
		DataRow dataRow = dataTable.Rows.Find(array);
		if (dataRow != null)
		{
			modMessages.ItemInError();
			cmbEmployee.Focus();
			return;
		}
		dataRow = dataTable.NewRow();
		if (btnAdd.Visible)
		{
			dataRow["form_no"] = 0;
		}
		else
		{
			dataRow["form_no"] = lblFormNumber.Text;
		}
		dataRow["employee_code"] = RuntimeHelpers.GetObjectValue(cmbEmployee.SelectedValue);
		dataRow["employee_name"] = cmbEmployee.Text.Trim();
		dataTable.Rows.Add(dataRow);
		RefreshButton();
		cmbEmployee.Focus();
	}

	private void RecordOut()
	{
		object[] array = new object[2];
		DataTable dataTable = myDSGrid.Tables["Memo_Employee"];
		array[0] = RuntimeHelpers.GetObjectValue(grdDetail[0, grdDetail.CurrentCell.RowIndex].Value);
		array[1] = RuntimeHelpers.GetObjectValue(grdDetail[1, grdDetail.CurrentCell.RowIndex].Value);
		cmbEmployee.SelectedValue = RuntimeHelpers.GetObjectValue(grdDetail[1, grdDetail.CurrentCell.RowIndex].Value);
		dataTable.Rows.Find(array)?.Delete();
		RefreshButton();
		cmbEmployee.Focus();
	}

	private void RefreshButton()
	{
		intGridEmployeeCount = grdDetail.RowCount;
		if (grdDetail.RowCount > 0)
		{
			btnArrowUp.Enabled = true;
		}
		else
		{
			btnArrowUp.Enabled = false;
		}
		if (cmbEmployee.Items.Count > 0)
		{
			btnArrowDown.Enabled = true;
		}
		else
		{
			btnArrowDown.Enabled = false;
		}
	}

	private void ValidateData()
	{
		string text = txtFilePath.Text.Trim();
		txtMemoNo.Text = Strings.Replace(txtMemoNo.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtSender.Text = Strings.Replace(txtSender.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtSubject.Text = Strings.Replace(txtSubject.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		string strFieldName = lblMemoNo.Text;
		ref bool reference = ref blnPass;
		TextBox o = txtMemoNo;
		modValidation.NotBlank(strFieldName, ref reference, ref o);
		txtMemoNo = (ccTextBox)o;
		string strFieldName2 = lblAuthor.Text;
		ref bool reference2 = ref blnPass;
		o = txtSender;
		modValidation.NotBlank(strFieldName2, ref reference2, ref o);
		txtSender = (ccTextBox)o;
		string strFieldName3 = lblSubject.Text;
		ref bool reference3 = ref blnPass;
		o = txtSubject;
		modValidation.NotBlank(strFieldName3, ref reference3, ref o);
		txtSubject = (ccTextBox)o;
		if (optNOD.Checked && Operators.CompareString(lblNTEFormNoData.Text, "", TextCompare: false) == 0)
		{
			modMessages.BlankError("Link NTE Info");
			blnPass = false;
			btnMemo.Focus();
		}
		if (grdDetail.RowCount == 0)
		{
			modMessages.BlankItemError("EMPLOYEE");
			blnPass = false;
			cmbEmployee.Focus();
		}
		ref bool reference4 = ref blnPass;
		ComboBox o2 = cmbPrepared;
		modValidation.NotSelected("Prepared By", ref reference4, ref o2);
		cmbPrepared = o2;
		if (chkNoted.Checked)
		{
			ref bool reference5 = ref blnPass;
			o2 = cmbNoted;
			modValidation.NotSelected("Noted By", ref reference5, ref o2);
			cmbNoted = o2;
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

	private void btnArrowUp_Click(object sender, EventArgs e)
	{
		RecordOut();
	}

	private void btnArrowDown_Click(object sender, EventArgs e)
	{
		RecordIn();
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

	private void btnPreviewEE_Click(object sender, EventArgs e)
	{
		try
		{
			if (File.Exists(strEEFilePath))
			{
				Process.Start(strEEFilePath);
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

	private void chkNoted_CheckedChanged(object sender, EventArgs e)
	{
		if (chkNoted.Checked)
		{
			cmbNoted.Enabled = true;
		}
		else
		{
			cmbNoted.Enabled = false;
		}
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
			btnPreviewEE.Visible = true;
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			sqlCommand.CommandText = "SELECT * FROM Memo WHERE form_no = " + modVariable.strShareSearchCodeNumber;
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				lblFormNumber.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0)));
				txtMemoNo.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1)));
				object value = sqlDataReader.GetValue(2);
				if (Operators.ConditionalCompareObjectEqual(value, "N", TextCompare: false))
				{
					optNTE.Checked = true;
				}
				else if (Operators.ConditionalCompareObjectEqual(value, "D", TextCompare: false))
				{
					optNOD.Checked = true;
					lblNTEFormNoData.Text = Conversions.ToString(sqlDataReader.GetValue(3));
				}
				dtpDate.Value = Conversions.ToDate(sqlDataReader.GetValue(4));
				txtSender.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(5)));
				txtSubject.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(6)));
				cmbPrepared.SelectedValue = RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(7));
				if (Operators.ConditionalCompareObjectEqual(sqlDataReader.GetValue(8), 0, TextCompare: false))
				{
					chkNoted.Checked = false;
				}
				else
				{
					chkNoted.Checked = true;
					cmbNoted.SelectedValue = RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(8));
				}
				txtFilePath.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(9)));
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(10))))
				{
					lblDateData.Text = "";
				}
				else
				{
					lblDateData.Text = " UD - " + Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(10)), "MM/dd/yyyy hh:mm:ss tt");
				}
			}
			sqlDataReader.Close();
			string[] array = new string[2] { "Employee_Explanation", "Memo" };
			string[] array2 = new string[1] { " WHERE nte_form_no = " + modVariable.strShareSearchCodeNumber };
			int num = 0;
			do
			{
				if (btnDelete.Enabled)
				{
					sqlCommand.CommandText = "SELECT * FROM " + array[num] + array2[0];
					sqlDataReader = sqlCommand.ExecuteReader();
					if (sqlDataReader.Read())
					{
						btnDelete.Enabled = false;
						sqlDataReader.Close();
						break;
					}
					sqlDataReader.Close();
				}
				num = checked(num + 1);
			}
			while (num <= 1);
			sqlConnection.Close();
			GridDelete();
			GridFill(Conversions.ToDouble(lblFormNumber.Text.Trim()));
			if (Operators.CompareString(lblNTEFormNoData.Text, "", TextCompare: false) == 0)
			{
				btnPreviewNTE.Enabled = false;
			}
			else
			{
				btnPreviewNTE.Enabled = true;
			}
			modVariable.strShareSearchCodeNumber = "";
			txtMemoNo.Focus();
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
					lblNTEFormNoData.Text = modVariable.strShareFindMemo;
					lblMemoNoData.Text = sqlDataReader2["memo_no"].ToString().Trim();
					lblSubjectData.Text = sqlDataReader2["subject"].ToString().Trim();
					lblNTEPathData.Text = sqlDataReader2["file_path"].ToString().Trim();
				}
			}
			if (Operators.CompareString(lblNTEFormNoData.Text, "", TextCompare: false) == 0)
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
		intGridEmployeeCount = 0;
		dtpDate.Value = DateAndTime.Now;
		ComboBox o = cmbEmployee;
		modFunctions.FillEmployedCombo("", ref o, dtpDate.Value, dtpDate.Value, "", "O");
		cmbEmployee = o;
		o = cmbPrepared;
		modFunctions.FillGlobalCombo("Memo Writer", ref o, " WHERE appear LIKE '%P%' ", "", "");
		cmbPrepared = o;
		o = cmbNoted;
		modFunctions.FillGlobalCombo("Memo Writer", ref o, " WHERE appear LIKE '%N%' ", "", "");
		cmbNoted = o;
		GridDelete();
		GridFill(0.0);
	}

	private void grdDetail_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		bool flag = false;
		if ((e.RowIndex >= 0) & (e.RowIndex < intGridEmployeeCount) & btnUpdate.Visible)
		{
			Conversions.ToInteger(grdDetail[0, e.RowIndex].Value);
			using SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
			using SqlCommand sqlCommand = new SqlCommand("SELECT form_no, file_path FROM Employee_Explanation WHERE nte_form_no = @nte_form_no AND employee_code = @employee_code", sqlConnection);
			sqlCommand.Parameters.AddWithValue("@nte_form_no", lblNTEFormNoData.Text.Trim());
			sqlConnection.Open();
			using SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				flag = true;
				intEEFormNo = Conversions.ToInteger(sqlDataReader["form_no"].ToString());
				strEEFilePath = sqlDataReader["file_path"].ToString();
			}
			else
			{
				flag = false;
				intEEFormNo = 0;
				strEEFilePath = "";
			}
		}
		if (flag)
		{
			btnPreviewEE.Enabled = true;
		}
		else
		{
			btnPreviewEE.Enabled = false;
		}
	}

	private void lblFormNoData_TextChanged(object sender, EventArgs e)
	{
		using SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		using SqlCommand sqlCommand = new SqlCommand("SELECT memo_no, subject FROM Memo WHERE form_no = @form_no", sqlConnection);
		sqlCommand.Parameters.AddWithValue("@form_no", lblNTEFormNoData.Text.Trim());
		sqlConnection.Open();
		using SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			lblMemoNoData.Text = sqlDataReader["memo_no"].ToString().Trim();
			lblSubjectData.Text = sqlDataReader["subject"].ToString().Trim();
		}
	}

	private void optNTE_CheckedChanged(object sender, EventArgs e)
	{
		if (optNTE.Checked)
		{
			pnlNTEInfo.Enabled = false;
			lblNTEFormNoData.Text = "";
			lblMemoNoData.Text = "";
			lblSubjectData.Text = "";
			btnPreviewNTE.Enabled = false;
		}
		else if (optNOD.Checked)
		{
			pnlNTEInfo.Enabled = true;
		}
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
