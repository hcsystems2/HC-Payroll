using System;
using System.ComponentModel;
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
public class frmRFItem : frmAUD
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
	[AccessedThroughProperty("cmbUnitMeasure")]
	private ComboBox _cmbUnitMeasure;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCost")]
	private Label _lblCost;

	[CompilerGenerated]
	[AccessedThroughProperty("lblUnitMeasure")]
	private Label _lblUnitMeasure;

	[CompilerGenerated]
	[AccessedThroughProperty("picDefault")]
	private PictureBox _picDefault;

	[CompilerGenerated]
	[AccessedThroughProperty("txtCost")]
	private ccTextBox _txtCost;

	[CompilerGenerated]
	[AccessedThroughProperty("picProfile")]
	private PictureBox _picProfile;

	[CompilerGenerated]
	[AccessedThroughProperty("txtPath")]
	private TextBox _txtPath;

	[CompilerGenerated]
	[AccessedThroughProperty("OFDialog")]
	private OpenFileDialog _OFDialog;

	[CompilerGenerated]
	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[CompilerGenerated]
	[AccessedThroughProperty("grpInactive")]
	private GroupBox _grpInactive;

	[CompilerGenerated]
	[AccessedThroughProperty("optYes")]
	private RadioButton _optYes;

	[CompilerGenerated]
	[AccessedThroughProperty("optNo")]
	private RadioButton _optNo;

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

	internal virtual ComboBox cmbUnitMeasure
	{
		[CompilerGenerated]
		get
		{
			return _cmbUnitMeasure;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbUnitMeasure = value;
		}
	}

	internal virtual Label lblCost
	{
		[CompilerGenerated]
		get
		{
			return _lblCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblCost = value;
		}
	}

	internal virtual Label lblUnitMeasure
	{
		[CompilerGenerated]
		get
		{
			return _lblUnitMeasure;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblUnitMeasure = value;
		}
	}

	internal virtual PictureBox picDefault
	{
		[CompilerGenerated]
		get
		{
			return _picDefault;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = pic_MouseEnter;
			EventHandler value3 = pic_MouseLeave;
			EventHandler value4 = picDefault_DoubleClick;
			PictureBox pictureBox = _picDefault;
			if (pictureBox != null)
			{
				pictureBox.MouseEnter -= value2;
				pictureBox.MouseLeave -= value3;
				pictureBox.Click -= value4;
			}
			_picDefault = value;
			pictureBox = _picDefault;
			if (pictureBox != null)
			{
				pictureBox.MouseEnter += value2;
				pictureBox.MouseLeave += value3;
				pictureBox.Click += value4;
			}
		}
	}

	internal virtual ccTextBox txtCost
	{
		[CompilerGenerated]
		get
		{
			return _txtCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtCost = value;
		}
	}

	internal virtual PictureBox picProfile
	{
		[CompilerGenerated]
		get
		{
			return _picProfile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = pic_MouseEnter;
			EventHandler value3 = pic_MouseLeave;
			EventHandler value4 = picProfile_DoubleClick;
			PictureBox pictureBox = _picProfile;
			if (pictureBox != null)
			{
				pictureBox.MouseEnter -= value2;
				pictureBox.MouseLeave -= value3;
				pictureBox.Click -= value4;
			}
			_picProfile = value;
			pictureBox = _picProfile;
			if (pictureBox != null)
			{
				pictureBox.MouseEnter += value2;
				pictureBox.MouseLeave += value3;
				pictureBox.Click += value4;
			}
		}
	}

	internal virtual TextBox txtPath
	{
		[CompilerGenerated]
		get
		{
			return _txtPath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtPath = value;
		}
	}

	internal virtual OpenFileDialog OFDialog
	{
		[CompilerGenerated]
		get
		{
			return _OFDialog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_OFDialog = value;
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

	internal virtual GroupBox grpInactive
	{
		[CompilerGenerated]
		get
		{
			return _grpInactive;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpInactive = value;
		}
	}

	internal virtual RadioButton optYes
	{
		[CompilerGenerated]
		get
		{
			return _optYes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optYes = value;
		}
	}

	internal virtual RadioButton optNo
	{
		[CompilerGenerated]
		get
		{
			return _optNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optNo = value;
		}
	}

	public frmRFItem()
	{
		Load += frmRFDepartment_Load;
		Activated += frmRFItem_Activated;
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
		this._grpInactive = new System.Windows.Forms.GroupBox();
		this._optYes = new System.Windows.Forms.RadioButton();
		this._optNo = new System.Windows.Forms.RadioButton();
		this._Label1 = new System.Windows.Forms.Label();
		this._txtPath = new System.Windows.Forms.TextBox();
		this._txtCost = new Payroll_App.ccTextBox();
		this._picDefault = new System.Windows.Forms.PictureBox();
		this._lblCost = new System.Windows.Forms.Label();
		this._lblUnitMeasure = new System.Windows.Forms.Label();
		this._lblName = new System.Windows.Forms.Label();
		this._cmbUnitMeasure = new System.Windows.Forms.ComboBox();
		this._txtName = new Payroll_App.ccTextBox();
		this._lblCodeNumber = new System.Windows.Forms.Label();
		this._lblCode = new System.Windows.Forms.Label();
		this._picProfile = new System.Windows.Forms.PictureBox();
		this._OFDialog = new System.Windows.Forms.OpenFileDialog();
		this._pnlData.SuspendLayout();
		this._grpInactive.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._picDefault).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._picProfile).BeginInit();
		base.SuspendLayout();
		this.btnAdd.FlatAppearance.BorderSize = 0;
		this.btnAdd.Location = new System.Drawing.Point(452, 263);
		this.btnUpdate.FlatAppearance.BorderSize = 0;
		this.btnUpdate.Location = new System.Drawing.Point(452, 263);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(507, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(477, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(459, 25);
		this.btnTitle.Text = " REFERENCE - ITEM";
		this.btnDelete.FlatAppearance.BorderSize = 0;
		this.btnDelete.Location = new System.Drawing.Point(12, 263);
		this.btnF2.FlatAppearance.BorderSize = 0;
		this.btnF2.Location = new System.Drawing.Point(391, 13);
		this.btnF5.FlatAppearance.BorderSize = 0;
		this.btnF5.Location = new System.Drawing.Point(298, 13);
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._grpInactive);
		this._pnlData.Controls.Add(this._Label1);
		this._pnlData.Controls.Add(this._txtPath);
		this._pnlData.Controls.Add(this._txtCost);
		this._pnlData.Controls.Add(this._picDefault);
		this._pnlData.Controls.Add(this._lblCost);
		this._pnlData.Controls.Add(this._lblUnitMeasure);
		this._pnlData.Controls.Add(this._lblName);
		this._pnlData.Controls.Add(this._cmbUnitMeasure);
		this._pnlData.Controls.Add(this._txtName);
		this._pnlData.Controls.Add(this._lblCodeNumber);
		this._pnlData.Controls.Add(this._lblCode);
		this._pnlData.Controls.Add(this._picProfile);
		this._pnlData.Location = new System.Drawing.Point(12, 65);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(520, 192);
		this._pnlData.TabIndex = 0;
		this._grpInactive.Controls.Add(this._optYes);
		this._grpInactive.Controls.Add(this._optNo);
		this._grpInactive.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpInactive.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpInactive.Location = new System.Drawing.Point(131, 137);
		this._grpInactive.Name = "grpInactive";
		this._grpInactive.Size = new System.Drawing.Size(120, 43);
		this._grpInactive.TabIndex = 3;
		this._grpInactive.TabStop = false;
		this._grpInactive.Text = "Inactive";
		this._optYes.AutoSize = true;
		this._optYes.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optYes.ForeColor = System.Drawing.Color.Black;
		this._optYes.Location = new System.Drawing.Point(62, 16);
		this._optYes.Name = "optYes";
		this._optYes.Size = new System.Drawing.Size(43, 19);
		this._optYes.TabIndex = 1;
		this._optYes.Text = "Yes";
		this._optYes.UseVisualStyleBackColor = true;
		this._optNo.AutoSize = true;
		this._optNo.Checked = true;
		this._optNo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optNo.ForeColor = System.Drawing.Color.Black;
		this._optNo.Location = new System.Drawing.Point(15, 16);
		this._optNo.Name = "optNo";
		this._optNo.Size = new System.Drawing.Size(41, 19);
		this._optNo.TabIndex = 0;
		this._optNo.TabStop = true;
		this._optNo.Text = "No";
		this._optNo.UseVisualStyleBackColor = true;
		this._Label1.AutoSize = true;
		this._Label1.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._Label1.ForeColor = System.Drawing.Color.Black;
		this._Label1.Location = new System.Drawing.Point(16, 146);
		this._Label1.Name = "Label1";
		this._Label1.Size = new System.Drawing.Size(49, 15);
		this._Label1.TabIndex = 389;
		this._Label1.Text = "Inactive";
		this._txtPath.BackColor = System.Drawing.Color.White;
		this._txtPath.Enabled = false;
		this._txtPath.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtPath.ForeColor = System.Drawing.Color.Black;
		this._txtPath.Location = new System.Drawing.Point(482, 3);
		this._txtPath.MaxLength = 400;
		this._txtPath.Name = "txtPath";
		this._txtPath.Size = new System.Drawing.Size(21, 21);
		this._txtPath.TabIndex = 388;
		this._txtPath.Visible = false;
		this._txtCost.BackColor = System.Drawing.Color.White;
		this._txtCost.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtCost.ForeColor = System.Drawing.Color.Black;
		this._txtCost.Location = new System.Drawing.Point(131, 108);
		this._txtCost.MaxLength = 50;
		this._txtCost.Name = "txtCost";
		this._txtCost.Size = new System.Drawing.Size(120, 23);
		this._txtCost.TabIndex = 2;
		this._txtCost.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._picDefault.BackColor = System.Drawing.Color.White;
		this._picDefault.BackgroundImage = Payroll_App.My.Resources.Resources.Worker;
		this._picDefault.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._picDefault.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._picDefault.Location = new System.Drawing.Point(415, 29);
		this._picDefault.Name = "picDefault";
		this._picDefault.Size = new System.Drawing.Size(88, 88);
		this._picDefault.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this._picDefault.TabIndex = 385;
		this._picDefault.TabStop = false;
		this._lblCost.AutoSize = true;
		this._lblCost.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCost.ForeColor = System.Drawing.Color.Black;
		this._lblCost.Location = new System.Drawing.Point(16, 111);
		this._lblCost.Name = "lblCost";
		this._lblCost.Size = new System.Drawing.Size(31, 15);
		this._lblCost.TabIndex = 313;
		this._lblCost.Text = "Cost";
		this._lblUnitMeasure.AutoSize = true;
		this._lblUnitMeasure.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblUnitMeasure.ForeColor = System.Drawing.Color.Black;
		this._lblUnitMeasure.Location = new System.Drawing.Point(16, 79);
		this._lblUnitMeasure.Name = "lblUnitMeasure";
		this._lblUnitMeasure.Size = new System.Drawing.Size(81, 15);
		this._lblUnitMeasure.TabIndex = 312;
		this._lblUnitMeasure.Text = "Unit Measure";
		this._lblName.AutoSize = true;
		this._lblName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblName.Location = new System.Drawing.Point(16, 48);
		this._lblName.Name = "lblName";
		this._lblName.Size = new System.Drawing.Size(40, 15);
		this._lblName.TabIndex = 83;
		this._lblName.Text = "Name";
		this._cmbUnitMeasure.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbUnitMeasure.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbUnitMeasure.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbUnitMeasure.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbUnitMeasure.ForeColor = System.Drawing.Color.Black;
		this._cmbUnitMeasure.Items.AddRange(new object[5] { "BAG", "BOX", "PAIR", "PC", "SET" });
		this._cmbUnitMeasure.Location = new System.Drawing.Point(131, 76);
		this._cmbUnitMeasure.Name = "cmbUnitMeasure";
		this._cmbUnitMeasure.Size = new System.Drawing.Size(120, 23);
		this._cmbUnitMeasure.TabIndex = 1;
		this._txtName.BackColor = System.Drawing.Color.White;
		this._txtName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtName.ForeColor = System.Drawing.Color.Black;
		this._txtName.Location = new System.Drawing.Point(131, 44);
		this._txtName.MaxLength = 30;
		this._txtName.Name = "txtName";
		this._txtName.Size = new System.Drawing.Size(275, 23);
		this._txtName.TabIndex = 0;
		this._lblCodeNumber.BackColor = System.Drawing.Color.White;
		this._lblCodeNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblCodeNumber.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCodeNumber.Location = new System.Drawing.Point(131, 12);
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
		this._picProfile.BackColor = System.Drawing.Color.White;
		this._picProfile.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._picProfile.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._picProfile.Location = new System.Drawing.Point(415, 29);
		this._picProfile.Name = "picProfile";
		this._picProfile.Size = new System.Drawing.Size(88, 88);
		this._picProfile.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this._picProfile.TabIndex = 387;
		this._picProfile.TabStop = false;
		this._picProfile.Visible = false;
		this._OFDialog.Filter = "PNG Files (*.png)|*.png|JPG Files (*.jpg)|*.jpg|BMP Files (*.bmp)|*.bmp";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(545, 299);
		base.Controls.Add(this._pnlData);
		base.Name = "frmRFItem";
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnF5, 0);
		base.Controls.SetChildIndex(this.btnF2, 0);
		base.Controls.SetChildIndex(this.btnUpdate, 0);
		base.Controls.SetChildIndex(this.btnAdd, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this.btnDelete, 0);
		base.Controls.SetChildIndex(this._pnlData, 0);
		this._pnlData.ResumeLayout(false);
		this._pnlData.PerformLayout();
		this._grpInactive.ResumeLayout(false);
		this._grpInactive.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._picDefault).EndInit();
		((System.ComponentModel.ISupportInitialize)this._picProfile).EndInit();
		base.ResumeLayout(false);
	}

	private void ClearInfo()
	{
		lblCodeNumber.Text = "NEW";
		txtName.Clear();
		cmbUnitMeasure.SelectedIndex = 0;
		txtCost.Clear();
		optNo.Checked = true;
	}

	private void OpenPictureDialog()
	{
		if (OFDialog.ShowDialog() == DialogResult.OK)
		{
			FileInfo fileInfo = new FileInfo(OFDialog.FileName);
			if (!((Operators.CompareString(fileInfo.Extension.ToUpper(), ".PNG", TextCompare: false) == 0) | (Operators.CompareString(fileInfo.Extension.ToUpper(), ".BMP", TextCompare: false) == 0) | (Operators.CompareString(fileInfo.Extension.ToUpper(), ".JPG", TextCompare: false) == 0)))
			{
				txtPath.Clear();
				picDefault.Visible = true;
				picProfile.Visible = false;
				modMessages.FileTypeError("Picture File", "an Image");
			}
			else
			{
				txtPath.Text = OFDialog.FileName;
				picDefault.Visible = false;
				picProfile.Visible = true;
				picProfile.Image = Image.FromFile(txtPath.Text);
			}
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
		sqlCommand.CommandText = "SELECT * FROM Item WHERE name = '" + txtName.Text.Trim() + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modMessages.ExistError("NAME");
			txtName.Focus();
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
			sqlCommand.CommandText = "INSERT INTO Item (name, unit_measure, cost, picture_path, [inactive]) VALUES (@name, @unit_measure, @cost, @picture_path, @inactive); SELECT SCOPE_IDENTITY()";
			sqlCommand.Parameters.AddWithValue("@name", txtName.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@unit_measure", cmbUnitMeasure.Text);
			sqlCommand.Parameters.AddWithValue("@cost", txtCost.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@picture_path", txtPath.Text);
			if (optNo.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@inactive", "N");
			}
			else
			{
				sqlCommand.Parameters.AddWithValue("@inactive", "Y");
			}
			lblCodeNumber.Text = Conversions.ToString(sqlCommand.ExecuteScalar());
			modFunctions.AddProcess(strAccessForm, 1, Conversions.ToDecimal(lblCodeNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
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
			sqlCommand.CommandText = "DELETE FROM Item WHERE code = @code";
			sqlCommand.Parameters.AddWithValue("@code", lblCodeNumber.Text.Trim());
			sqlCommand.ExecuteNonQuery();
			modFunctions.AddProcess(strAccessForm, 2, Conversions.ToDecimal(lblCodeNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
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
		sqlCommand.CommandText = "SELECT * FROM Item WHERE code <> " + lblCodeNumber.Text.Trim() + " AND name = '" + txtName.Text.Trim() + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modMessages.ExistError("NAME");
			txtName.Focus();
			return;
		}
		sqlDataReader.Close();
		myConnection.Close();
		if (modMessages.UpdateMessage() == 1)
		{
			Enabled = false;
			myConnection.Open();
			SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
			sqlCommand.CommandText = "UPDATE Item SET name = @name, unit_measure = @unit_measure, cost = @cost, picture_path = @picture_path, [inactive] = @inactive WHERE code = @code";
			sqlCommand.Parameters.AddWithValue("@code", lblCodeNumber.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@name", txtName.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@unit_measure", cmbUnitMeasure.Text);
			sqlCommand.Parameters.AddWithValue("@cost", txtCost.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@picture_path", txtPath.Text);
			if (optNo.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@inactive", "N");
			}
			else
			{
				sqlCommand.Parameters.AddWithValue("@inactive", "Y");
			}
			sqlCommand.ExecuteNonQuery();
			modFunctions.AddProcess(strAccessForm, 3, Conversions.ToDecimal(lblCodeNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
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
		string strFieldName2 = lblCost.Text;
		ref bool reference2 = ref blnPass;
		o = txtCost;
		modValidation.NotNumberZeroOK(strFieldName2, ref reference2, ref o, blnRequired: true, blnFraction: true);
		txtCost = (ccTextBox)o;
	}

	private void frmRFDepartment_Load(object sender, EventArgs e)
	{
		txtName.lblAssign = lblName;
		cmbUnitMeasure.SelectedIndex = 0;
	}

	private void frmRFItem_Activated(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		if (Operators.CompareString(modVariable.strShareSearchCodeNumber, "", TextCompare: false) != 0)
		{
			ModeEdit();
			ModeEnable();
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			sqlCommand.CommandText = "SELECT * FROM Item WHERE code = " + modVariable.strShareSearchCodeNumber;
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				lblCodeNumber.Text = Conversions.ToString(sqlDataReader.GetValue(0));
				txtName.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1)));
				cmbUnitMeasure.Text = Conversions.ToString(sqlDataReader.GetValue(2));
				txtCost.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(3)), "#,##0.00");
				if (Operators.ConditionalCompareObjectEqual(sqlDataReader.GetValue(5), "N", TextCompare: false))
				{
					optNo.Checked = true;
				}
				else
				{
					optYes.Checked = true;
				}
			}
			sqlDataReader.Close();
			string[] array = new string[1] { "Issue_Item_Detail" };
			int num = 0;
			do
			{
				if (btnDelete.Enabled)
				{
					sqlCommand.CommandText = "SELECT item_code FROM " + array[num] + " WHERE item_code = " + modVariable.strShareSearchCodeNumber;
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

	private void pic_MouseEnter(object sender, EventArgs e)
	{
		Cursor = Cursors.Hand;
	}

	private void pic_MouseLeave(object sender, EventArgs e)
	{
		Cursor = Cursors.Default;
	}

	private void picDefault_DoubleClick(object sender, EventArgs e)
	{
		OpenPictureDialog();
	}

	private void picProfile_DoubleClick(object sender, EventArgs e)
	{
		OpenPictureDialog();
	}
}
