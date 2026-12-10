using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Payroll_App.My.Resources;

namespace Payroll_App;

[DesignerGenerated]
public class frmSearch : Form
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("btnMinimize")]
	private Button _btnMinimize;

	[CompilerGenerated]
	[AccessedThroughProperty("btnClose")]
	private Button _btnClose;

	[CompilerGenerated]
	[AccessedThroughProperty("btnTitle")]
	private Button _btnTitle;

	[CompilerGenerated]
	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[CompilerGenerated]
	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[CompilerGenerated]
	[AccessedThroughProperty("grdView")]
	private DataGridView _grdView;

	[CompilerGenerated]
	[AccessedThroughProperty("btnFind")]
	private Button _btnFind;

	[CompilerGenerated]
	[AccessedThroughProperty("txtSearch")]
	private TextBox _txtSearch;

	[CompilerGenerated]
	[AccessedThroughProperty("txtSearch2")]
	private TextBox _txtSearch2;

	[CompilerGenerated]
	[AccessedThroughProperty("lblLike1")]
	private Label _lblLike1;

	[CompilerGenerated]
	[AccessedThroughProperty("lblLike2")]
	private Label _lblLike2;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbColumn")]
	private ComboBox _cmbColumn;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbColumn2")]
	private ComboBox _cmbColumn2;

	public string strCurrentForm;

	private SqlDataAdapter myDANavigator;

	private DataSet myDSNavigator;

	public decimal dblGridCount;

	public string strSearchSQL;

	public bool blnShowClick;

	public string strTableName;

	public string strSearchSQLCount;

	private decimal dblRecordCount;

	private decimal dblCurrentBegin;

	private bool drag;

	private int mousex;

	private int mousey;

	protected virtual Button btnMinimize
	{
		[CompilerGenerated]
		get
		{
			return _btnMinimize;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnMinimize_Click;
			Button button = _btnMinimize;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnMinimize = value;
			button = _btnMinimize;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	protected virtual Button btnClose
	{
		[CompilerGenerated]
		get
		{
			return _btnClose;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnClose_Click;
			Button button = _btnClose;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnClose = value;
			button = _btnClose;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	protected virtual Button btnTitle
	{
		[CompilerGenerated]
		get
		{
			return _btnTitle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			MouseEventHandler value2 = btnTitle_MouseDown;
			MouseEventHandler value3 = btnTitle_MouseMove;
			MouseEventHandler value4 = btnTitle_MouseUp;
			Button button = _btnTitle;
			if (button != null)
			{
				button.MouseDown -= value2;
				button.MouseMove -= value3;
				button.MouseUp -= value4;
			}
			_btnTitle = value;
			button = _btnTitle;
			if (button != null)
			{
				button.MouseDown += value2;
				button.MouseMove += value3;
				button.MouseUp += value4;
			}
		}
	}

	protected virtual Button btnNext
	{
		[CompilerGenerated]
		get
		{
			return _btnNext;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnNext_Click;
			Button button = _btnNext;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnNext = value;
			button = _btnNext;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	protected virtual Button btnPrevious
	{
		[CompilerGenerated]
		get
		{
			return _btnPrevious;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnPrevious_Click;
			Button button = _btnPrevious;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnPrevious = value;
			button = _btnPrevious;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	protected virtual DataGridView grdView
	{
		[CompilerGenerated]
		get
		{
			return _grdView;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			DataGridViewCellEventHandler value2 = grdView_CellDoubleClick;
			DataGridView dataGridView = _grdView;
			if (dataGridView != null)
			{
				dataGridView.CellDoubleClick -= value2;
			}
			_grdView = value;
			dataGridView = _grdView;
			if (dataGridView != null)
			{
				dataGridView.CellDoubleClick += value2;
			}
		}
	}

	protected virtual Button btnFind
	{
		[CompilerGenerated]
		get
		{
			return _btnFind;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnFind_Click;
			Button button = _btnFind;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnFind = value;
			button = _btnFind;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	protected virtual TextBox txtSearch
	{
		[CompilerGenerated]
		get
		{
			return _txtSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtSearch = value;
		}
	}

	protected virtual TextBox txtSearch2
	{
		[CompilerGenerated]
		get
		{
			return _txtSearch2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtSearch2 = value;
		}
	}

	protected virtual Label lblLike1
	{
		[CompilerGenerated]
		get
		{
			return _lblLike1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblLike1 = value;
		}
	}

	protected virtual Label lblLike2
	{
		[CompilerGenerated]
		get
		{
			return _lblLike2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblLike2 = value;
		}
	}

	protected virtual ComboBox cmbColumn
	{
		[CompilerGenerated]
		get
		{
			return _cmbColumn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbColumn = value;
		}
	}

	protected virtual ComboBox cmbColumn2
	{
		[CompilerGenerated]
		get
		{
			return _cmbColumn2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbColumn2 = value;
		}
	}

	public frmSearch()
	{
		EnabledChanged += frmSearch_EnabledChanged;
		KeyDown += frmSearch_KeyDown;
		Paint += frmSearch_Paint;
		myDANavigator = new SqlDataAdapter();
		myDSNavigator = new DataSet();
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Payroll_App.frmSearch));
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
		this._btnNext = new System.Windows.Forms.Button();
		this._btnPrevious = new System.Windows.Forms.Button();
		this._btnMinimize = new System.Windows.Forms.Button();
		this._btnClose = new System.Windows.Forms.Button();
		this._btnTitle = new System.Windows.Forms.Button();
		this._grdView = new System.Windows.Forms.DataGridView();
		this._btnFind = new System.Windows.Forms.Button();
		this._txtSearch = new System.Windows.Forms.TextBox();
		this._txtSearch2 = new System.Windows.Forms.TextBox();
		this._lblLike1 = new System.Windows.Forms.Label();
		this._lblLike2 = new System.Windows.Forms.Label();
		this._cmbColumn = new System.Windows.Forms.ComboBox();
		this._cmbColumn2 = new System.Windows.Forms.ComboBox();
		((System.ComponentModel.ISupportInitialize)this._grdView).BeginInit();
		base.SuspendLayout();
		this._btnNext.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnNext.FlatAppearance.BorderSize = 0;
		this._btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnNext.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnNext.ForeColor = System.Drawing.Color.Black;
		this._btnNext.Location = new System.Drawing.Point(652, 566);
		this._btnNext.Name = "btnNext";
		this._btnNext.Size = new System.Drawing.Size(80, 22);
		this._btnNext.TabIndex = 5;
		this._btnNext.Text = "&NEXT";
		this._btnNext.UseVisualStyleBackColor = false;
		this._btnPrevious.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnPrevious.FlatAppearance.BorderSize = 0;
		this._btnPrevious.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnPrevious.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnPrevious.ForeColor = System.Drawing.Color.Black;
		this._btnPrevious.Location = new System.Drawing.Point(12, 566);
		this._btnPrevious.Name = "btnPrevious";
		this._btnPrevious.Size = new System.Drawing.Size(80, 22);
		this._btnPrevious.TabIndex = 6;
		this._btnPrevious.Text = "&PREVIOUS";
		this._btnPrevious.UseVisualStyleBackColor = false;
		this._btnMinimize.BackgroundImage = Payroll_App.My.Resources.Resources.Minimize;
		this._btnMinimize.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this._btnMinimize.FlatAppearance.BorderSize = 0;
		this._btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this._btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this._btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnMinimize.Location = new System.Drawing.Point(678, 12);
		this._btnMinimize.Name = "btnMinimize";
		this._btnMinimize.Size = new System.Drawing.Size(24, 24);
		this._btnMinimize.TabIndex = 8;
		this._btnMinimize.TabStop = false;
		this._btnMinimize.UseVisualStyleBackColor = true;
		this._btnClose.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this._btnClose.AutoSize = true;
		this._btnClose.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnClose.BackgroundImage");
		this._btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this._btnClose.FlatAppearance.BorderSize = 0;
		this._btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this._btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this._btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnClose.Location = new System.Drawing.Point(708, 12);
		this._btnClose.Name = "btnClose";
		this._btnClose.Size = new System.Drawing.Size(24, 24);
		this._btnClose.TabIndex = 7;
		this._btnClose.TabStop = false;
		this._btnClose.UseVisualStyleBackColor = true;
		this._btnTitle.BackColor = System.Drawing.Color.White;
		this._btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this._btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this._btnTitle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnTitle.Font = new System.Drawing.Font("Century Gothic", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnTitle.ForeColor = System.Drawing.Color.Black;
		this._btnTitle.Location = new System.Drawing.Point(12, 12);
		this._btnTitle.Name = "btnTitle";
		this._btnTitle.Size = new System.Drawing.Size(660, 25);
		this._btnTitle.TabIndex = 76;
		this._btnTitle.TabStop = false;
		this._btnTitle.Text = " SEARCH";
		this._btnTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._btnTitle.UseVisualStyleBackColor = false;
		this._grdView.AllowUserToAddRows = false;
		this._grdView.AllowUserToDeleteRows = false;
		dataGridViewCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 248, 236);
		dataGridViewCellStyle.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.Color.White;
		this._grdView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
		this._grdView.BackgroundColor = System.Drawing.Color.White;
		this._grdView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this._grdView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grdView.DefaultCellStyle = dataGridViewCellStyle3;
		this._grdView.EnableHeadersVisualStyles = false;
		this._grdView.GridColor = System.Drawing.Color.White;
		this._grdView.Location = new System.Drawing.Point(12, 120);
		this._grdView.Name = "grdView";
		this._grdView.ReadOnly = true;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grdView.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
		this._grdView.RowHeadersVisible = false;
		dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle5.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(109, 118, 136);
		dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
		this._grdView.RowsDefaultCellStyle = dataGridViewCellStyle5;
		this._grdView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grdView.Size = new System.Drawing.Size(720, 440);
		this._grdView.TabIndex = 77;
		this._btnFind.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnFind.FlatAppearance.BorderSize = 0;
		this._btnFind.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnFind.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnFind.ForeColor = System.Drawing.Color.Black;
		this._btnFind.Location = new System.Drawing.Point(368, 60);
		this._btnFind.Name = "btnFind";
		this._btnFind.Size = new System.Drawing.Size(80, 22);
		this._btnFind.TabIndex = 78;
		this._btnFind.Text = "&FIND";
		this._btnFind.UseVisualStyleBackColor = false;
		this._txtSearch.BackColor = System.Drawing.Color.White;
		this._txtSearch.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtSearch.ForeColor = System.Drawing.Color.Black;
		this._txtSearch.Location = new System.Drawing.Point(172, 60);
		this._txtSearch.Name = "txtSearch";
		this._txtSearch.Size = new System.Drawing.Size(189, 21);
		this._txtSearch.TabIndex = 79;
		this._txtSearch2.BackColor = System.Drawing.Color.White;
		this._txtSearch2.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtSearch2.ForeColor = System.Drawing.Color.Black;
		this._txtSearch2.Location = new System.Drawing.Point(172, 92);
		this._txtSearch2.Name = "txtSearch2";
		this._txtSearch2.Size = new System.Drawing.Size(189, 21);
		this._txtSearch2.TabIndex = 80;
		this._lblLike1.AutoSize = true;
		this._lblLike1.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblLike1.Location = new System.Drawing.Point(139, 66);
		this._lblLike1.Name = "lblLike1";
		this._lblLike1.Size = new System.Drawing.Size(33, 13);
		this._lblLike1.TabIndex = 86;
		this._lblLike1.Text = "LIKE =";
		this._lblLike2.AutoSize = true;
		this._lblLike2.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblLike2.Location = new System.Drawing.Point(139, 94);
		this._lblLike2.Name = "lblLike2";
		this._lblLike2.Size = new System.Drawing.Size(33, 13);
		this._lblLike2.TabIndex = 87;
		this._lblLike2.Text = "LIKE =";
		this._cmbColumn.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbColumn.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbColumn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbColumn.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbColumn.ForeColor = System.Drawing.Color.Black;
		this._cmbColumn.FormattingEnabled = true;
		this._cmbColumn.Location = new System.Drawing.Point(12, 60);
		this._cmbColumn.Name = "cmbColumn";
		this._cmbColumn.Size = new System.Drawing.Size(121, 23);
		this._cmbColumn.TabIndex = 88;
		this._cmbColumn2.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbColumn2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbColumn2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbColumn2.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbColumn2.ForeColor = System.Drawing.Color.Black;
		this._cmbColumn2.FormattingEnabled = true;
		this._cmbColumn2.Location = new System.Drawing.Point(12, 93);
		this._cmbColumn2.Name = "cmbColumn2";
		this._cmbColumn2.Size = new System.Drawing.Size(121, 23);
		this._cmbColumn2.TabIndex = 89;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.White;
		base.ClientSize = new System.Drawing.Size(744, 600);
		base.Controls.Add(this._cmbColumn2);
		base.Controls.Add(this._cmbColumn);
		base.Controls.Add(this._lblLike2);
		base.Controls.Add(this._lblLike1);
		base.Controls.Add(this._txtSearch2);
		base.Controls.Add(this._txtSearch);
		base.Controls.Add(this._btnFind);
		base.Controls.Add(this._grdView);
		base.Controls.Add(this._btnMinimize);
		base.Controls.Add(this._btnClose);
		base.Controls.Add(this._btnPrevious);
		base.Controls.Add(this._btnNext);
		base.Controls.Add(this._btnTitle);
		this.ForeColor = System.Drawing.Color.Black;
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.KeyPreview = true;
		base.Name = "frmSearch";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Search";
		((System.ComponentModel.ISupportInitialize)this._grdView).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	public virtual void GridDoubleClick(DataGridViewCellEventArgs e)
	{
	}

	public void GridFill()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		myDANavigator.SelectCommand = new SqlCommand();
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = strSearchSQLCount;
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			dblRecordCount = Conversions.ToDecimal(sqlDataReader.GetValue(0));
			dblCurrentBegin = 0m;
		}
		else
		{
			dblRecordCount = 0m;
			dblCurrentBegin = 0m;
		}
		sqlDataReader.Close();
		myDSNavigator.Clear();
		myDANavigator.SelectCommand.Connection = sqlConnection;
		myDANavigator.SelectCommand.CommandText = strSearchSQL;
		myDANavigator.SelectCommand.ExecuteNonQuery();
		myDANavigator.Fill(myDSNavigator, 0, 200, strCurrentForm);
		sqlConnection.Close();
		dblGridCount = new decimal(myDSNavigator.Tables[0].Rows.Count);
		grdView.DataSource = myDSNavigator;
		btnPrevious.Enabled = false;
		if (decimal.Compare(decimal.Add(dblCurrentBegin, 200m), dblRecordCount) >= 0)
		{
			btnNext.Enabled = false;
		}
		else
		{
			btnNext.Enabled = true;
		}
	}

	public virtual void ProcessFind()
	{
	}

	public virtual void ResizeForm()
	{
	}

	private void btnFind_Click(object sender, EventArgs e)
	{
		ProcessFind();
	}

	private void btnNext_Click(object sender, EventArgs e)
	{
		myDSNavigator.Clear();
		dblCurrentBegin = decimal.Add(dblCurrentBegin, 200m);
		myDANavigator.Fill(myDSNavigator, Convert.ToInt32(dblCurrentBegin), 200, strCurrentForm);
		dblGridCount = new decimal(myDSNavigator.Tables[0].Rows.Count);
		grdView.DataSource = myDSNavigator;
		btnPrevious.Enabled = true;
		if (decimal.Compare(decimal.Add(dblCurrentBegin, 200m), dblRecordCount) >= 0)
		{
			btnNext.Enabled = false;
		}
	}

	private void btnPrevious_Click(object sender, EventArgs e)
	{
		myDSNavigator.Clear();
		dblCurrentBegin = decimal.Subtract(dblCurrentBegin, 200m);
		myDANavigator.Fill(myDSNavigator, Convert.ToInt32(dblCurrentBegin), 200, strCurrentForm);
		dblGridCount = new decimal(myDSNavigator.Tables[0].Rows.Count);
		grdView.DataSource = myDSNavigator;
		if (decimal.Compare(dblCurrentBegin, 0m) == 0)
		{
			btnPrevious.Enabled = false;
		}
		else
		{
			btnPrevious.Enabled = true;
		}
		if (decimal.Compare(decimal.Add(dblCurrentBegin, 200m), dblRecordCount) >= 0)
		{
			btnNext.Enabled = false;
		}
		else
		{
			btnNext.Enabled = true;
		}
	}

	private void grdView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		GridDoubleClick(e);
	}

	public virtual void FormKeyDown(KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void btnClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnMinimize_Click(object sender, EventArgs e)
	{
		WindowState = FormWindowState.Minimized;
	}

	private void btnTitle_MouseDown(object sender, MouseEventArgs e)
	{
		checked
		{
			if (e.Button == MouseButtons.Left)
			{
				drag = true;
				mousex = Cursor.Position.X - Left;
				mousey = Cursor.Position.Y - Top;
			}
		}
	}

	private void btnTitle_MouseMove(object sender, MouseEventArgs e)
	{
		checked
		{
			if (e.Button == MouseButtons.Left)
			{
				Top = Cursor.Position.Y - mousey;
				Left = Cursor.Position.X - mousex;
			}
		}
	}

	private void btnTitle_MouseUp(object sender, MouseEventArgs e)
	{
		drag = false;
	}

	private void frmSearch_EnabledChanged(object sender, EventArgs e)
	{
		if (!Enabled)
		{
			Cursor = Cursors.WaitCursor;
		}
		else
		{
			Cursor = Cursors.Default;
		}
	}

	private void frmSearch_KeyDown(object sender, KeyEventArgs e)
	{
		FormKeyDown(e);
	}

	private void frmSearch_Paint(object sender, PaintEventArgs e)
	{
		Pen pen = new Pen(Color.Black, 1f);
		int num = Size.Width;
		int num2 = Size.Height;
		checked
		{
			CreateGraphics().DrawRectangle(pen, 0, 0, num - 1, num2 - 1);
		}
	}
}
