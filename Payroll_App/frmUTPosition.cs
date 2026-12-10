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
using Payroll_App.My.Resources;

namespace Payroll_App;

[DesignerGenerated]
public class frmUTPosition : frmAUD
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblName")]
	private Label _lblName;

	[CompilerGenerated]
	[AccessedThroughProperty("txtName")]
	private ccTextBox _txtName;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCodeNumber")]
	private Label _lblCodeNumber;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCode")]
	private Label _lblCode;

	[CompilerGenerated]
	[AccessedThroughProperty("grdAssign")]
	private DataGridView _grdAssign;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbAdd")]
	private ComboBox _cmbAdd;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbModule")]
	private ComboBox _cmbModule;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbUpdate")]
	private ComboBox _cmbUpdate;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbDelete")]
	private ComboBox _cmbDelete;

	[CompilerGenerated]
	[AccessedThroughProperty("lblModule")]
	private Label _lblModule;

	[CompilerGenerated]
	[AccessedThroughProperty("lblAdd")]
	private Label _lblAdd;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDelete")]
	private Label _lblDelete;

	[CompilerGenerated]
	[AccessedThroughProperty("lblUpdate")]
	private Label _lblUpdate;

	[CompilerGenerated]
	[AccessedThroughProperty("btnArrowUp")]
	private ccArrowUpButton _btnArrowUp;

	[CompilerGenerated]
	[AccessedThroughProperty("btnArrowDown")]
	private ccArrowDownButton _btnArrowDown;

	[CompilerGenerated]
	[AccessedThroughProperty("colPositionCode")]
	private DataGridViewTextBoxColumn _colPositionCode;

	[CompilerGenerated]
	[AccessedThroughProperty("colModuleCode")]
	private DataGridViewTextBoxColumn _colModuleCode;

	[CompilerGenerated]
	[AccessedThroughProperty("colModuleName")]
	private DataGridViewTextBoxColumn _colModuleName;

	[CompilerGenerated]
	[AccessedThroughProperty("colAdd")]
	private DataGridViewTextBoxColumn _colAdd;

	[CompilerGenerated]
	[AccessedThroughProperty("colUpdate")]
	private DataGridViewTextBoxColumn _colUpdate;

	[CompilerGenerated]
	[AccessedThroughProperty("colDelete")]
	private DataGridViewTextBoxColumn _colDelete;

	private SqlDataAdapter myDAGrid;

	private DataSet myDSGrid;

	private bool blnPass;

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

	internal virtual Label lblName
	{
		[CompilerGenerated]
		get
		{
			return _lblName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblName = value;
		}
	}

	internal virtual ccTextBox txtName
	{
		[CompilerGenerated]
		get
		{
			return _txtName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtName = value;
		}
	}

	internal virtual Label lblCodeNumber
	{
		[CompilerGenerated]
		get
		{
			return _lblCodeNumber;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblCodeNumber = value;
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

	protected virtual DataGridView grdAssign
	{
		[CompilerGenerated]
		get
		{
			return _grdAssign;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grdAssign = value;
		}
	}

	protected virtual ComboBox cmbAdd
	{
		[CompilerGenerated]
		get
		{
			return _cmbAdd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbAdd = value;
		}
	}

	protected virtual ComboBox cmbModule
	{
		[CompilerGenerated]
		get
		{
			return _cmbModule;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbModule = value;
		}
	}

	protected virtual ComboBox cmbUpdate
	{
		[CompilerGenerated]
		get
		{
			return _cmbUpdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbUpdate = value;
		}
	}

	protected virtual ComboBox cmbDelete
	{
		[CompilerGenerated]
		get
		{
			return _cmbDelete;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbDelete = value;
		}
	}

	internal virtual Label lblModule
	{
		[CompilerGenerated]
		get
		{
			return _lblModule;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblModule = value;
		}
	}

	internal virtual Label lblAdd
	{
		[CompilerGenerated]
		get
		{
			return _lblAdd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblAdd = value;
		}
	}

	internal virtual Label lblDelete
	{
		[CompilerGenerated]
		get
		{
			return _lblDelete;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDelete = value;
		}
	}

	internal virtual Label lblUpdate
	{
		[CompilerGenerated]
		get
		{
			return _lblUpdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblUpdate = value;
		}
	}

	internal virtual ccArrowUpButton btnArrowUp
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

	internal virtual ccArrowDownButton btnArrowDown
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

	internal virtual DataGridViewTextBoxColumn colPositionCode
	{
		[CompilerGenerated]
		get
		{
			return _colPositionCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colPositionCode = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colModuleCode
	{
		[CompilerGenerated]
		get
		{
			return _colModuleCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colModuleCode = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colModuleName
	{
		[CompilerGenerated]
		get
		{
			return _colModuleName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colModuleName = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colAdd
	{
		[CompilerGenerated]
		get
		{
			return _colAdd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colAdd = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colUpdate
	{
		[CompilerGenerated]
		get
		{
			return _colUpdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colUpdate = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn colDelete
	{
		[CompilerGenerated]
		get
		{
			return _colDelete;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colDelete = value;
		}
	}

	public frmUTPosition()
	{
		Activated += frmUTPosition_Activated;
		Load += frmUTPosition_Load;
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
		this._pnlData = new System.Windows.Forms.Panel();
		this._lblName = new System.Windows.Forms.Label();
		this._txtName = new Payroll_App.ccTextBox();
		this._lblCodeNumber = new System.Windows.Forms.Label();
		this._lblCode = new System.Windows.Forms.Label();
		this._grdAssign = new System.Windows.Forms.DataGridView();
		this._colPositionCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colModuleCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colModuleName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colAdd = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colUpdate = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colDelete = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._cmbAdd = new System.Windows.Forms.ComboBox();
		this._cmbModule = new System.Windows.Forms.ComboBox();
		this._cmbUpdate = new System.Windows.Forms.ComboBox();
		this._cmbDelete = new System.Windows.Forms.ComboBox();
		this._lblModule = new System.Windows.Forms.Label();
		this._lblAdd = new System.Windows.Forms.Label();
		this._lblUpdate = new System.Windows.Forms.Label();
		this._lblDelete = new System.Windows.Forms.Label();
		this._btnArrowUp = new Payroll_App.ccArrowUpButton();
		this._btnArrowDown = new Payroll_App.ccArrowDownButton();
		this._pnlData.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._grdAssign).BeginInit();
		base.SuspendLayout();
		this.btnAdd.FlatAppearance.BorderSize = 0;
		this.btnAdd.Location = new System.Drawing.Point(506, 561);
		this.btnAdd.TabIndex = 8;
		this.btnUpdate.FlatAppearance.BorderSize = 0;
		this.btnUpdate.Location = new System.Drawing.Point(506, 561);
		this.btnUpdate.TabIndex = 9;
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(592, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(562, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(544, 25);
		this.btnTitle.Text = "UTILITY - POSITION";
		this.btnDelete.FlatAppearance.BorderSize = 0;
		this.btnDelete.Location = new System.Drawing.Point(12, 563);
		this.btnDelete.TabIndex = 10;
		this.btnF2.FlatAppearance.BorderSize = 0;
		this.btnF2.Location = new System.Drawing.Point(479, 13);
		this.btnF5.FlatAppearance.BorderSize = 0;
		this.btnF5.Location = new System.Drawing.Point(386, 13);
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._lblName);
		this._pnlData.Controls.Add(this._txtName);
		this._pnlData.Controls.Add(this._lblCodeNumber);
		this._pnlData.Controls.Add(this._lblCode);
		this._pnlData.Location = new System.Drawing.Point(126, 65);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(379, 83);
		this._pnlData.TabIndex = 0;
		this._lblName.AutoSize = true;
		this._lblName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblName.Location = new System.Drawing.Point(16, 48);
		this._lblName.Name = "lblName";
		this._lblName.Size = new System.Drawing.Size(40, 15);
		this._lblName.TabIndex = 83;
		this._lblName.Text = "Name";
		this._txtName.BackColor = System.Drawing.Color.White;
		this._txtName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtName.ForeColor = System.Drawing.Color.Black;
		this._txtName.Location = new System.Drawing.Point(62, 44);
		this._txtName.MaxLength = 30;
		this._txtName.Name = "txtName";
		this._txtName.Size = new System.Drawing.Size(300, 23);
		this._txtName.TabIndex = 0;
		this._lblCodeNumber.BackColor = System.Drawing.Color.White;
		this._lblCodeNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblCodeNumber.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCodeNumber.Location = new System.Drawing.Point(62, 12);
		this._lblCodeNumber.Name = "lblCodeNumber";
		this._lblCodeNumber.Size = new System.Drawing.Size(90, 23);
		this._lblCodeNumber.TabIndex = 84;
		this._lblCodeNumber.Text = "NEW";
		this._lblCodeNumber.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblCode.AutoSize = true;
		this._lblCode.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCode.Location = new System.Drawing.Point(16, 15);
		this._lblCode.Name = "lblCode";
		this._lblCode.Size = new System.Drawing.Size(35, 15);
		this._lblCode.TabIndex = 85;
		this._lblCode.Text = "Code";
		this._grdAssign.AllowUserToAddRows = false;
		this._grdAssign.AllowUserToDeleteRows = false;
		dataGridViewCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.Color.White;
		this._grdAssign.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
		this._grdAssign.BackgroundColor = System.Drawing.Color.White;
		this._grdAssign.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdAssign.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this._grdAssign.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grdAssign.Columns.AddRange(this._colPositionCode, this._colModuleCode, this._colModuleName, this._colAdd, this._colUpdate, this._colDelete);
		this._grdAssign.DataMember = "Assign";
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdAssign.DefaultCellStyle = dataGridViewCellStyle3;
		this._grdAssign.EnableHeadersVisualStyles = false;
		this._grdAssign.GridColor = System.Drawing.Color.White;
		this._grdAssign.Location = new System.Drawing.Point(12, 206);
		this._grdAssign.Name = "grdAssign";
		this._grdAssign.ReadOnly = true;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdAssign.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
		this._grdAssign.RowHeadersVisible = false;
		dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle5.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
		this._grdAssign.RowsDefaultCellStyle = dataGridViewCellStyle5;
		this._grdAssign.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdAssign.Size = new System.Drawing.Size(574, 349);
		this._grdAssign.TabIndex = 5;
		this._colPositionCode.DataPropertyName = "position_code";
		this._colPositionCode.HeaderText = "POSITION CODE";
		this._colPositionCode.Name = "colPositionCode";
		this._colPositionCode.ReadOnly = true;
		this._colPositionCode.Visible = false;
		this._colModuleCode.DataPropertyName = "module_code";
		this._colModuleCode.HeaderText = "MODULE CODE";
		this._colModuleCode.Name = "colModuleCode";
		this._colModuleCode.ReadOnly = true;
		this._colModuleCode.Visible = false;
		this._colModuleName.DataPropertyName = "module_name";
		this._colModuleName.HeaderText = "MODULE";
		this._colModuleName.Name = "colModuleName";
		this._colModuleName.ReadOnly = true;
		this._colModuleName.Width = 285;
		this._colAdd.DataPropertyName = "acc_a";
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colAdd.DefaultCellStyle = dataGridViewCellStyle6;
		this._colAdd.HeaderText = "ADD/SET/OK";
		this._colAdd.Name = "colAdd";
		this._colAdd.ReadOnly = true;
		this._colAdd.Width = 90;
		this._colUpdate.DataPropertyName = "acc_u";
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colUpdate.DefaultCellStyle = dataGridViewCellStyle7;
		this._colUpdate.HeaderText = "UPDATE";
		this._colUpdate.Name = "colUpdate";
		this._colUpdate.ReadOnly = true;
		this._colUpdate.Width = 80;
		this._colDelete.DataPropertyName = "acc_d";
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this._colDelete.DefaultCellStyle = dataGridViewCellStyle8;
		this._colDelete.HeaderText = "DELETE/VOID";
		this._colDelete.Name = "colDelete";
		this._colDelete.ReadOnly = true;
		this._colDelete.Width = 90;
		this._cmbAdd.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbAdd.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbAdd.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbAdd.ForeColor = System.Drawing.Color.Black;
		this._cmbAdd.FormattingEnabled = true;
		this._cmbAdd.Items.AddRange(new object[2] { "No", "Yes" });
		this._cmbAdd.Location = new System.Drawing.Point(298, 179);
		this._cmbAdd.Name = "cmbAdd";
		this._cmbAdd.Size = new System.Drawing.Size(80, 23);
		this._cmbAdd.TabIndex = 2;
		this._cmbModule.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbModule.DisplayMember = "name";
		this._cmbModule.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbModule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbModule.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbModule.ForeColor = System.Drawing.Color.Black;
		this._cmbModule.FormattingEnabled = true;
		this._cmbModule.Location = new System.Drawing.Point(12, 179);
		this._cmbModule.Name = "cmbModule";
		this._cmbModule.Size = new System.Drawing.Size(280, 23);
		this._cmbModule.TabIndex = 1;
		this._cmbModule.ValueMember = "code";
		this._cmbUpdate.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbUpdate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbUpdate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbUpdate.ForeColor = System.Drawing.Color.Black;
		this._cmbUpdate.FormattingEnabled = true;
		this._cmbUpdate.Items.AddRange(new object[2] { "No", "Yes" });
		this._cmbUpdate.Location = new System.Drawing.Point(384, 179);
		this._cmbUpdate.Name = "cmbUpdate";
		this._cmbUpdate.Size = new System.Drawing.Size(80, 23);
		this._cmbUpdate.TabIndex = 3;
		this._cmbDelete.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbDelete.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbDelete.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbDelete.ForeColor = System.Drawing.Color.Black;
		this._cmbDelete.FormattingEnabled = true;
		this._cmbDelete.Items.AddRange(new object[2] { "No", "Yes" });
		this._cmbDelete.Location = new System.Drawing.Point(471, 179);
		this._cmbDelete.Name = "cmbDelete";
		this._cmbDelete.Size = new System.Drawing.Size(91, 23);
		this._cmbDelete.TabIndex = 4;
		this._lblModule.BackColor = System.Drawing.Color.Transparent;
		this._lblModule.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblModule.Location = new System.Drawing.Point(12, 160);
		this._lblModule.Name = "lblModule";
		this._lblModule.Size = new System.Drawing.Size(280, 16);
		this._lblModule.TabIndex = 94;
		this._lblModule.Text = "Module";
		this._lblModule.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblAdd.BackColor = System.Drawing.Color.Transparent;
		this._lblAdd.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAdd.Location = new System.Drawing.Point(298, 160);
		this._lblAdd.Name = "lblAdd";
		this._lblAdd.Size = new System.Drawing.Size(80, 16);
		this._lblAdd.TabIndex = 95;
		this._lblAdd.Text = "Add/Set/Ok";
		this._lblAdd.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblUpdate.BackColor = System.Drawing.Color.Transparent;
		this._lblUpdate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblUpdate.Location = new System.Drawing.Point(384, 160);
		this._lblUpdate.Name = "lblUpdate";
		this._lblUpdate.Size = new System.Drawing.Size(80, 16);
		this._lblUpdate.TabIndex = 96;
		this._lblUpdate.Text = "Update";
		this._lblUpdate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblDelete.BackColor = System.Drawing.Color.Transparent;
		this._lblDelete.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDelete.Location = new System.Drawing.Point(471, 160);
		this._lblDelete.Name = "lblDelete";
		this._lblDelete.Size = new System.Drawing.Size(91, 16);
		this._lblDelete.TabIndex = 97;
		this._lblDelete.Text = "Delete/Void";
		this._lblDelete.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._btnArrowUp.BackgroundImage = Payroll_App.My.Resources.Resources.Arrow_Up_Disabled;
		this._btnArrowUp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnArrowUp.Enabled = false;
		this._btnArrowUp.FlatAppearance.BorderSize = 0;
		this._btnArrowUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnArrowUp.Location = new System.Drawing.Point(592, 347);
		this._btnArrowUp.Name = "btnArrowUp";
		this._btnArrowUp.Size = new System.Drawing.Size(24, 24);
		this._btnArrowUp.TabIndex = 6;
		this._btnArrowUp.UseVisualStyleBackColor = true;
		this._btnArrowDown.BackgroundImage = Payroll_App.My.Resources.Resources.Arrow_Down;
		this._btnArrowDown.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnArrowDown.FlatAppearance.BorderSize = 0;
		this._btnArrowDown.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnArrowDown.Location = new System.Drawing.Point(592, 377);
		this._btnArrowDown.Name = "btnArrowDown";
		this._btnArrowDown.Size = new System.Drawing.Size(24, 24);
		this._btnArrowDown.TabIndex = 7;
		this._btnArrowDown.UseVisualStyleBackColor = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(630, 600);
		base.Controls.Add(this._btnArrowDown);
		base.Controls.Add(this._btnArrowUp);
		base.Controls.Add(this._lblDelete);
		base.Controls.Add(this._lblUpdate);
		base.Controls.Add(this._lblAdd);
		base.Controls.Add(this._lblModule);
		base.Controls.Add(this._cmbDelete);
		base.Controls.Add(this._cmbUpdate);
		base.Controls.Add(this._cmbAdd);
		base.Controls.Add(this._cmbModule);
		base.Controls.Add(this._pnlData);
		base.Controls.Add(this._grdAssign);
		this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.Name = "frmUTPosition";
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnF5, 0);
		base.Controls.SetChildIndex(this.btnF2, 0);
		base.Controls.SetChildIndex(this._grdAssign, 0);
		base.Controls.SetChildIndex(this._pnlData, 0);
		base.Controls.SetChildIndex(this._cmbModule, 0);
		base.Controls.SetChildIndex(this._cmbAdd, 0);
		base.Controls.SetChildIndex(this._cmbUpdate, 0);
		base.Controls.SetChildIndex(this._cmbDelete, 0);
		base.Controls.SetChildIndex(this.btnUpdate, 0);
		base.Controls.SetChildIndex(this.btnAdd, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this.btnDelete, 0);
		base.Controls.SetChildIndex(this._lblModule, 0);
		base.Controls.SetChildIndex(this._lblAdd, 0);
		base.Controls.SetChildIndex(this._lblUpdate, 0);
		base.Controls.SetChildIndex(this._lblDelete, 0);
		base.Controls.SetChildIndex(this._btnArrowUp, 0);
		base.Controls.SetChildIndex(this._btnArrowDown, 0);
		this._pnlData.ResumeLayout(false);
		this._pnlData.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._grdAssign).EndInit();
		base.ResumeLayout(false);
	}

	private void ClearInfo()
	{
		lblCodeNumber.Text = "NEW";
		txtName.Clear();
		cmbAdd.SelectedIndex = 0;
		cmbUpdate.SelectedIndex = 0;
		cmbDelete.SelectedIndex = 0;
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
		myDAGrid = new SqlDataAdapter("SELECT position_code, module_code, RTRIM(Module.name) AS module_name, RTRIM(acc_a) AS acc_a, RTRIM(acc_u) AS acc_u, RTRIM(acc_d) AS acc_d FROM Module INNER JOIN Assign ON Module.code = Assign.module_code WHERE Assign.position_code = " + Conversions.ToString(intCodeNumber) + " ORDER BY module_name", selectConnection);
		myDAGrid.Fill(myDSGrid, "Assign");
		array[0] = myDSGrid.Tables[0].Columns["position_code"];
		array[1] = myDSGrid.Tables[0].Columns["module_code"];
		myDSGrid.Tables[0].PrimaryKey = array;
		grdAssign.DataSource = myDSGrid;
		RefreshButton();
	}

	public void GridUpdatePrimaryKey(int intCode)
	{
		checked
		{
			int num = myDSGrid.Tables["Assign"].Rows.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				myDSGrid.Tables["Assign"].Rows[i][0] = intCode;
			}
		}
	}

	public void FillDatabaseRecord(ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		string[] array = new string[3] { "INSERT INTO Assign (position_code, module_code, acc_a, acc_u, acc_d) VALUES (@position_code, @module_code, @acc_a, @acc_u, @acc_d)", "UPDATE Assign SET acc_a = @acc_a, acc_u = @acc_u, acc_d = @acc_d WHERE position_code = @position_code AND module_code = @module_code", "DELETE Assign WHERE position_code = @position_code AND module_code = @module_code" };
		int num = 0;
		do
		{
			SqlCommand sqlCommand = new SqlCommand(array[num], myConnection, mySQLTransaction);
			sqlCommand.Parameters.Add("@position_code", SqlDbType.Int, 4, "position_code");
			sqlCommand.Parameters.Add("@module_code", SqlDbType.Int, 4, "module_code");
			sqlCommand.Parameters.Add("@acc_a", SqlDbType.Char, 1, "acc_a");
			sqlCommand.Parameters.Add("@acc_u", SqlDbType.Char, 1, "acc_u");
			sqlCommand.Parameters.Add("@acc_d", SqlDbType.Char, 1, "acc_d");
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
			myDAGrid.Update(myDSGrid.GetChanges(), "Assign");
		}
	}

	public void RecordIn()
	{
		object[] array = new object[2];
		DataTable dataTable = myDSGrid.Tables["Assign"];
		if (1 == 0)
		{
			return;
		}
		if (btnAdd.Visible)
		{
			array[0] = 0;
		}
		else
		{
			array[0] = lblCodeNumber.Text;
		}
		array[1] = RuntimeHelpers.GetObjectValue(cmbModule.SelectedValue);
		DataRow dataRow = dataTable.Rows.Find(array);
		if (dataRow != null)
		{
			modMessages.ItemInError();
			cmbModule.Focus();
			return;
		}
		dataRow = dataTable.NewRow();
		if (btnAdd.Visible)
		{
			dataRow["position_code"] = 0;
		}
		else
		{
			dataRow["position_code"] = lblCodeNumber.Text;
		}
		dataRow["module_code"] = RuntimeHelpers.GetObjectValue(cmbModule.SelectedValue);
		dataRow["module_name"] = cmbModule.Text;
		if (Operators.CompareString(cmbAdd.Text, "Yes", TextCompare: false) == 0)
		{
			dataRow["acc_a"] = "Y";
		}
		else
		{
			dataRow["acc_a"] = "N";
		}
		if (Operators.CompareString(cmbUpdate.Text, "Yes", TextCompare: false) == 0)
		{
			dataRow["acc_u"] = "Y";
		}
		else
		{
			dataRow["acc_u"] = "N";
		}
		if (Operators.CompareString(cmbDelete.Text, "Yes", TextCompare: false) == 0)
		{
			dataRow["acc_d"] = "Y";
		}
		else
		{
			dataRow["acc_d"] = "N";
		}
		dataTable.Rows.Add(dataRow);
		RefreshButton();
		cmbModule.Focus();
	}

	private void RecordOut()
	{
		object[] array = new object[2];
		DataTable dataTable = myDSGrid.Tables["Assign"];
		array[0] = RuntimeHelpers.GetObjectValue(grdAssign[0, grdAssign.CurrentCell.RowIndex].Value);
		array[1] = RuntimeHelpers.GetObjectValue(grdAssign[1, grdAssign.CurrentCell.RowIndex].Value);
		cmbModule.SelectedValue = RuntimeHelpers.GetObjectValue(grdAssign[1, grdAssign.CurrentCell.RowIndex].Value);
		if (Operators.ConditionalCompareObjectEqual(grdAssign[3, grdAssign.CurrentCell.RowIndex].Value, "Y", TextCompare: false))
		{
			cmbAdd.Text = "Yes";
		}
		else
		{
			cmbAdd.Text = "No";
		}
		if (Operators.ConditionalCompareObjectEqual(grdAssign[4, grdAssign.CurrentCell.RowIndex].Value, "Y", TextCompare: false))
		{
			cmbUpdate.Text = "Yes";
		}
		else
		{
			cmbUpdate.Text = "No";
		}
		if (Operators.ConditionalCompareObjectEqual(grdAssign[5, grdAssign.CurrentCell.RowIndex].Value, "Y", TextCompare: false))
		{
			cmbDelete.Text = "Yes";
		}
		else
		{
			cmbDelete.Text = "No";
		}
		dataTable.Rows.Find(array)?.Delete();
		RefreshButton();
		cmbModule.Focus();
	}

	public void RefreshButton()
	{
		if (grdAssign.RowCount > 0)
		{
			btnArrowUp.Enabled = true;
		}
		else
		{
			btnArrowUp.Enabled = false;
		}
	}

	public override void PressF5()
	{
		ClearInfo();
		ModeAdd();
		txtName.Focus();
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
		sqlCommand.CommandText = "SELECT * FROM Position WHERE name= '" + txtName.Text + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modMessages.ExistError("NAME");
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
			sqlCommand.CommandText = "INSERT INTO Position (name) VALUES (@name); SELECT SCOPE_IDENTITY()";
			sqlCommand.Parameters.AddWithValue("@name", txtName.Text);
			lblCodeNumber.Text = Conversions.ToString(sqlCommand.ExecuteScalar());
			GridUpdatePrimaryKey(Conversions.ToInteger(lblCodeNumber.Text.Trim()));
			FillDatabaseRecord(ref myConnection, ref mySQLTransaction);
			modFunctions.AddProcess(strAccessForm, 1, Conversions.ToDecimal(lblCodeNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myDSGrid.AcceptChanges();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneAddInfo();
			ModeEnable();
			ModeEdit();
			txtName.Focus();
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
			sqlCommand.Parameters.AddWithValue("@code", lblCodeNumber.Text.Trim());
			sqlCommand.CommandText = "DELETE FROM Assign WHERE position_code = @code";
			sqlCommand.ExecuteNonQuery();
			sqlCommand.CommandText = "DELETE FROM Position WHERE code = @code";
			sqlCommand.ExecuteNonQuery();
			modFunctions.AddProcess(strAccessForm, 2, Conversions.ToDecimal(lblCodeNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myDSGrid.AcceptChanges();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneDeleteInfo();
			ClearInfo();
			ModeAdd();
			txtName.Focus();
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
		sqlCommand.CommandText = "SELECT * FROM Position WHERE code <> " + lblCodeNumber.Text.Trim() + " AND name='" + txtName.Text + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modMessages.ExistError("NAME");
			return;
		}
		sqlDataReader.Close();
		myConnection.Close();
		if (modMessages.UpdateMessage() == 1)
		{
			Enabled = false;
			myConnection.Open();
			SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
			sqlCommand.CommandText = "UPDATE Position SET name = @name WHERE code = @code";
			sqlCommand.Parameters.AddWithValue("@code", lblCodeNumber.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@name", txtName.Text);
			sqlCommand.ExecuteNonQuery();
			FillDatabaseRecord(ref myConnection, ref mySQLTransaction);
			modFunctions.AddProcess(strAccessForm, 3, Conversions.ToDecimal(lblCodeNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myDSGrid.AcceptChanges();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneUpdateInfo();
			txtName.Focus();
		}
	}

	private void ValidateData()
	{
		txtName.Text = Strings.Replace(txtName.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		string strFieldName = lblName.Text;
		ref bool reference = ref blnPass;
		TextBox o = txtName;
		modValidation.NotBlank(strFieldName, ref reference, ref o);
		txtName = (ccTextBox)o;
	}

	private void btnArrowDown_Click(object sender, EventArgs e)
	{
		RecordIn();
	}

	private void btnArrowUp_Click(object sender, EventArgs e)
	{
		RecordOut();
	}

	private void frmUTPosition_Activated(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		if (Operators.CompareString(modVariable.strShareSearchCodeNumber, "", TextCompare: false) != 0)
		{
			ModeEdit();
			ModeEnable();
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			sqlCommand.CommandText = "SELECT * FROM Position WHERE code = " + modVariable.strShareSearchCodeNumber;
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				lblCodeNumber.Text = Conversions.ToString(sqlDataReader.GetValue(0));
				txtName.Text = sqlDataReader.GetString(1).Trim();
			}
			sqlDataReader.Close();
			string[] array = new string[1] { "[User]" };
			string[] array2 = new string[1] { " WHERE position_code = " + modVariable.strShareSearchCodeNumber };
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
			while (num <= 0);
			sqlConnection.Close();
			GridDelete();
			GridFill(Conversions.ToDecimal(lblCodeNumber.Text.Trim()));
			modVariable.strShareSearchCodeNumber = "";
			txtName.Focus();
		}
		else if (Operators.CompareString(modVariable.strShareOverwriteAccess, "Y", TextCompare: false) == 0)
		{
			modVariable.strShareOverwriteAccess = "";
			if (Operators.CompareString(modVariable.strShareFormAccess, "ADD", TextCompare: false) == 0)
			{
				ProcessAdd();
			}
			else if (Operators.CompareString(modVariable.strShareFormAccess, "UPDATE", TextCompare: false) == 0)
			{
				ProcessUpdate();
			}
			else if (Operators.CompareString(modVariable.strShareFormAccess, "DELETE", TextCompare: false) == 0)
			{
				ProcessDelete();
			}
			modVariable.strShareFormAccess = "";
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

	private void frmUTPosition_Load(object sender, EventArgs e)
	{
		txtName.lblAssign = lblName;
		ComboBox o = cmbModule;
		modFunctions.FillGlobalCombo("Module", ref o, "", "", "");
		cmbModule = o;
		GridFill(0m);
		cmbModule.SelectedIndex = 0;
		cmbAdd.SelectedIndex = 0;
		cmbUpdate.SelectedIndex = 0;
		cmbDelete.SelectedIndex = 0;
	}
}
