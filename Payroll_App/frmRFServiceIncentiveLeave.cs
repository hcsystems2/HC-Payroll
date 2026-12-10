using System;
using System.ComponentModel;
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
public class frmRFServiceIncentiveLeave : frmAUD
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("txtDays")]
	private ccTextBox _txtDays;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpDate")]
	private DateTimePicker _dtpDate;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDate")]
	private Label _lblDate;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCodeNumber")]
	private Label _lblCodeNumber;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCode")]
	private Label _lblCode;

	[CompilerGenerated]
	[AccessedThroughProperty("picLock")]
	private PictureBox _picLock;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlProRata")]
	private Panel _pnlProRata;

	[CompilerGenerated]
	[AccessedThroughProperty("optYes")]
	private RadioButton _optYes;

	[CompilerGenerated]
	[AccessedThroughProperty("optNo")]
	private RadioButton _optNo;

	[CompilerGenerated]
	[AccessedThroughProperty("lblProRataBasis")]
	private Label _lblProRataBasis;

	[CompilerGenerated]
	[AccessedThroughProperty("lblServiceIncentiveDay")]
	private Label _lblServiceIncentiveDay;

	[CompilerGenerated]
	[AccessedThroughProperty("optYesIndividual")]
	private RadioButton _optYesIndividual;

	[CompilerGenerated]
	[AccessedThroughProperty("lblPeriod")]
	private Label _lblPeriod;

	private bool blnPass;

	internal virtual ccTextBox txtDays
	{
		[CompilerGenerated]
		get
		{
			return _txtDays;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtDays = value;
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

	internal virtual Label lblDate
	{
		[CompilerGenerated]
		get
		{
			return _lblDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDate = value;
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

	internal virtual PictureBox picLock
	{
		[CompilerGenerated]
		get
		{
			return _picLock;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_picLock = value;
		}
	}

	internal virtual Panel pnlProRata
	{
		[CompilerGenerated]
		get
		{
			return _pnlProRata;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlProRata = value;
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

	internal virtual Label lblProRataBasis
	{
		[CompilerGenerated]
		get
		{
			return _lblProRataBasis;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblProRataBasis = value;
		}
	}

	internal virtual Label lblServiceIncentiveDay
	{
		[CompilerGenerated]
		get
		{
			return _lblServiceIncentiveDay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblServiceIncentiveDay = value;
		}
	}

	internal virtual RadioButton optYesIndividual
	{
		[CompilerGenerated]
		get
		{
			return _optYesIndividual;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optYesIndividual = value;
		}
	}

	internal virtual Label lblPeriod
	{
		[CompilerGenerated]
		get
		{
			return _lblPeriod;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblPeriod = value;
		}
	}

	public frmRFServiceIncentiveLeave()
	{
		Load += frmRFTableTable_Pagibig_Load;
		Activated += frmRFTablePagibig_Activated;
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
		this._txtDays = new Payroll_App.ccTextBox();
		this._pnlData = new System.Windows.Forms.Panel();
		this._lblServiceIncentiveDay = new System.Windows.Forms.Label();
		this._pnlProRata = new System.Windows.Forms.Panel();
		this._optYesIndividual = new System.Windows.Forms.RadioButton();
		this._optYes = new System.Windows.Forms.RadioButton();
		this._optNo = new System.Windows.Forms.RadioButton();
		this._lblProRataBasis = new System.Windows.Forms.Label();
		this._lblDate = new System.Windows.Forms.Label();
		this._dtpDate = new System.Windows.Forms.DateTimePicker();
		this._lblCodeNumber = new System.Windows.Forms.Label();
		this._lblCode = new System.Windows.Forms.Label();
		this._picLock = new System.Windows.Forms.PictureBox();
		this._lblPeriod = new System.Windows.Forms.Label();
		this._pnlData.SuspendLayout();
		this._pnlProRata.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._picLock).BeginInit();
		base.SuspendLayout();
		this.btnAdd.FlatAppearance.BorderSize = 0;
		this.btnAdd.Location = new System.Drawing.Point(456, 232);
		this.btnAdd.TabIndex = 1;
		this.btnUpdate.FlatAppearance.BorderSize = 0;
		this.btnUpdate.Location = new System.Drawing.Point(456, 232);
		this.btnUpdate.TabIndex = 2;
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(512, 11);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(482, 11);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(464, 25);
		this.btnTitle.Text = "REFERENCE - SERVICE INCENTIVE LEAVE";
		this.btnDelete.FlatAppearance.BorderSize = 0;
		this.btnDelete.Location = new System.Drawing.Point(12, 232);
		this.btnDelete.TabIndex = 3;
		this.btnF2.FlatAppearance.BorderSize = 0;
		this.btnF2.Location = new System.Drawing.Point(399, 13);
		this.btnF5.FlatAppearance.BorderSize = 0;
		this.btnF5.Location = new System.Drawing.Point(306, 13);
		this._txtDays.BackColor = System.Drawing.Color.White;
		this._txtDays.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtDays.ForeColor = System.Drawing.Color.Black;
		this._txtDays.Location = new System.Drawing.Point(302, 12);
		this._txtDays.MaxLength = 19;
		this._txtDays.Name = "txtDays";
		this._txtDays.Size = new System.Drawing.Size(90, 23);
		this._txtDays.TabIndex = 1;
		this._txtDays.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._lblServiceIncentiveDay);
		this._pnlData.Controls.Add(this._pnlProRata);
		this._pnlData.Controls.Add(this._lblProRataBasis);
		this._pnlData.Controls.Add(this._lblDate);
		this._pnlData.Controls.Add(this._dtpDate);
		this._pnlData.Controls.Add(this._txtDays);
		this._pnlData.Controls.Add(this._lblCodeNumber);
		this._pnlData.Controls.Add(this._lblCode);
		this._pnlData.Location = new System.Drawing.Point(12, 85);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(524, 126);
		this._pnlData.TabIndex = 0;
		this._lblServiceIncentiveDay.BackColor = System.Drawing.Color.Transparent;
		this._lblServiceIncentiveDay.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblServiceIncentiveDay.ForeColor = System.Drawing.Color.Black;
		this._lblServiceIncentiveDay.Location = new System.Drawing.Point(168, 6);
		this._lblServiceIncentiveDay.Name = "lblServiceIncentiveDay";
		this._lblServiceIncentiveDay.Size = new System.Drawing.Size(121, 34);
		this._lblServiceIncentiveDay.TabIndex = 122;
		this._lblServiceIncentiveDay.Text = "Service Incentive No. of Day in a Year";
		this._lblServiceIncentiveDay.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._pnlProRata.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlProRata.Controls.Add(this._optYesIndividual);
		this._pnlProRata.Controls.Add(this._optYes);
		this._pnlProRata.Controls.Add(this._optNo);
		this._pnlProRata.Location = new System.Drawing.Point(271, 44);
		this._pnlProRata.Name = "pnlProRata";
		this._pnlProRata.Size = new System.Drawing.Size(238, 59);
		this._pnlProRata.TabIndex = 2;
		this._optYesIndividual.AutoSize = true;
		this._optYesIndividual.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optYesIndividual.ForeColor = System.Drawing.Color.Black;
		this._optYesIndividual.Location = new System.Drawing.Point(60, 30);
		this._optYesIndividual.Name = "optYesIndividual";
		this._optYesIndividual.Size = new System.Drawing.Size(163, 19);
		this._optYesIndividual.TabIndex = 2;
		this._optYesIndividual.Text = "Yes (Individual Employee)";
		this._optYesIndividual.UseVisualStyleBackColor = true;
		this._optYes.AutoSize = true;
		this._optYes.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optYes.ForeColor = System.Drawing.Color.Black;
		this._optYes.Location = new System.Drawing.Point(60, 5);
		this._optYes.Name = "optYes";
		this._optYes.Size = new System.Drawing.Size(123, 19);
		this._optYes.TabIndex = 1;
		this._optYes.Text = "Yes (Annual Table)";
		this._optYes.UseVisualStyleBackColor = true;
		this._optNo.AutoSize = true;
		this._optNo.Checked = true;
		this._optNo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optNo.ForeColor = System.Drawing.Color.Black;
		this._optNo.Location = new System.Drawing.Point(13, 5);
		this._optNo.Name = "optNo";
		this._optNo.Size = new System.Drawing.Size(41, 19);
		this._optNo.TabIndex = 0;
		this._optNo.TabStop = true;
		this._optNo.Text = "No";
		this._optNo.UseVisualStyleBackColor = true;
		this._lblProRataBasis.AutoSize = true;
		this._lblProRataBasis.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblProRataBasis.ForeColor = System.Drawing.Color.Black;
		this._lblProRataBasis.Location = new System.Drawing.Point(168, 52);
		this._lblProRataBasis.Name = "lblProRataBasis";
		this._lblProRataBasis.Size = new System.Drawing.Size(82, 15);
		this._lblProRataBasis.TabIndex = 91;
		this._lblProRataBasis.Text = "Pro Rata Basis";
		this._lblDate.AutoSize = true;
		this._lblDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDate.Location = new System.Drawing.Point(16, 48);
		this._lblDate.Name = "lblDate";
		this._lblDate.Size = new System.Drawing.Size(33, 15);
		this._lblDate.TabIndex = 83;
		this._lblDate.Text = "Date";
		this._dtpDate.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpDate.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpDate.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpDate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpDate.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpDate.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpDate.CustomFormat = "MM/dd/yyyy";
		this._dtpDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpDate.Location = new System.Drawing.Point(68, 44);
		this._dtpDate.MinDate = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
		this._dtpDate.Name = "dtpDate";
		this._dtpDate.Size = new System.Drawing.Size(90, 23);
		this._dtpDate.TabIndex = 0;
		this._lblCodeNumber.BackColor = System.Drawing.Color.White;
		this._lblCodeNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblCodeNumber.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCodeNumber.Location = new System.Drawing.Point(68, 12);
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
		this._picLock.BackgroundImage = Payroll_App.My.Resources.Resources.Lock;
		this._picLock.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._picLock.Location = new System.Drawing.Point(12, 43);
		this._picLock.Name = "picLock";
		this._picLock.Size = new System.Drawing.Size(36, 36);
		this._picLock.TabIndex = 77;
		this._picLock.TabStop = false;
		this._picLock.Visible = false;
		this._lblPeriod.AutoSize = true;
		this._lblPeriod.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPeriod.ForeColor = System.Drawing.Color.Maroon;
		this._lblPeriod.Location = new System.Drawing.Point(16, 214);
		this._lblPeriod.Name = "lblPeriod";
		this._lblPeriod.Size = new System.Drawing.Size(383, 15);
		this._lblPeriod.TabIndex = 106;
		this._lblPeriod.Text = "Note: For Yes (Individual Employee), you need to input SIL per Employee";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(558, 270);
		base.Controls.Add(this._lblPeriod);
		base.Controls.Add(this._picLock);
		base.Controls.Add(this._pnlData);
		base.Name = "frmRFServiceIncentiveLeave";
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnF5, 0);
		base.Controls.SetChildIndex(this.btnF2, 0);
		base.Controls.SetChildIndex(this._pnlData, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this.btnAdd, 0);
		base.Controls.SetChildIndex(this.btnDelete, 0);
		base.Controls.SetChildIndex(this.btnUpdate, 0);
		base.Controls.SetChildIndex(this._picLock, 0);
		base.Controls.SetChildIndex(this._lblPeriod, 0);
		this._pnlData.ResumeLayout(false);
		this._pnlData.PerformLayout();
		this._pnlProRata.ResumeLayout(false);
		this._pnlProRata.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._picLock).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	public override void AdditionalAdd()
	{
		picLock.Visible = false;
	}

	public override void AdditionalEdit()
	{
		picLock.Visible = false;
	}

	private void ClearInfo()
	{
		lblCodeNumber.Text = "NEW";
		dtpDate.Value = DateAndTime.Now;
		txtDays.Clear();
		optNo.Checked = true;
	}

	public override void PressF5()
	{
		ClearInfo();
		ModeAdd();
		dtpDate.Focus();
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
		sqlCommand.CommandText = "SELECT * FROM Service_Incentive_Leave WHERE [date] = '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modMessages.ExistError("DATE");
			dtpDate.Focus();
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
			sqlCommand.CommandText = "INSERT INTO Service_Incentive_Leave ([date], days, pro_rata) VALUES (@date, @days, @pro_rata); SELECT SCOPE_IDENTITY()";
			sqlCommand.Parameters.AddWithValue("@date", Strings.Format(dtpDate.Value, "MM/dd/yyyy"));
			sqlCommand.Parameters.AddWithValue("@days", txtDays.Text);
			if (optNo.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@pro_rata", "N");
			}
			else if (optYes.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@pro_rata", "Y");
			}
			else if (optYesIndividual.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@pro_rata", "I");
			}
			lblCodeNumber.Text = Conversions.ToString(sqlCommand.ExecuteScalar());
			modFunctions.AddProcess(strAccessForm, 1, Conversions.ToDecimal(lblCodeNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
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
			sqlCommand.CommandText = "DELETE FROM Service_Incentive_Leave WHERE code = @code";
			sqlCommand.Parameters.AddWithValue("@code", lblCodeNumber.Text.Trim());
			sqlCommand.ExecuteNonQuery();
			modFunctions.AddProcess(strAccessForm, 2, Conversions.ToDecimal(lblCodeNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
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
		if (!blnPass)
		{
			return;
		}
		myConnection.Open();
		sqlCommand.CommandText = "SELECT * FROM Service_Incentive_Leave WHERE code <> " + lblCodeNumber.Text.Trim() + " AND [date] = '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modMessages.ExistError("DATE");
			dtpDate.Focus();
			return;
		}
		sqlDataReader.Close();
		myConnection.Close();
		if (modMessages.UpdateMessage() == 1)
		{
			Enabled = false;
			myConnection.Open();
			SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
			sqlCommand.CommandText = "UPDATE Service_Incentive_Leave SET date = @date, days = @days, pro_rata = @pro_rata WHERE code = @code";
			sqlCommand.Parameters.AddWithValue("@code", lblCodeNumber.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@date", Strings.Format(dtpDate.Value, "MM/dd/yyyy"));
			sqlCommand.Parameters.AddWithValue("@days", Conversions.ToInteger(txtDays.Text));
			if (optNo.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@pro_rata", "N");
			}
			else if (optYes.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@pro_rata", "Y");
			}
			else if (optYesIndividual.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@pro_rata", "I");
			}
			sqlCommand.ExecuteNonQuery();
			modFunctions.AddProcess(strAccessForm, 3, Conversions.ToDecimal(lblCodeNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneUpdateInfo();
			dtpDate.Focus();
		}
	}

	private void ValidateData()
	{
		txtDays.Text = Strings.Replace(txtDays.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		string strFieldName = lblServiceIncentiveDay.Text;
		ref bool reference = ref blnPass;
		TextBox o = txtDays;
		modValidation.NotNumberZeroOK(strFieldName, ref reference, ref o, blnRequired: true, blnFraction: true);
		txtDays = (ccTextBox)o;
		if (modFunctions.DeterminePost(dtpDate.Value))
		{
			modMessages.PostError(Conversions.ToDate(Strings.Format(dtpDate.Value, "MM/dd/yyyy")));
			blnPass = false;
		}
	}

	private void frmRFTableTable_Pagibig_Load(object sender, EventArgs e)
	{
		txtDays.lblAssign = lblServiceIncentiveDay;
		dtpDate.Value = DateAndTime.Now;
	}

	private void frmRFTablePagibig_Activated(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		if (Operators.CompareString(modVariable.strShareSearchCodeNumber, "", TextCompare: false) != 0)
		{
			ModeEdit();
			ModeEnable();
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			sqlCommand.CommandText = "SELECT * FROM Service_Incentive_Leave WHERE code = " + modVariable.strShareSearchCodeNumber;
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				lblCodeNumber.Text = Conversions.ToString(sqlDataReader.GetValue(0));
				dtpDate.Value = Conversions.ToDate(Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(1)), "MM/dd/yyyy"));
				txtDays.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(2)), "#,##0.00");
				object value = sqlDataReader.GetValue(3);
				if (Operators.ConditionalCompareObjectEqual(value, "N", TextCompare: false))
				{
					optNo.Checked = true;
				}
				else if (Operators.ConditionalCompareObjectEqual(value, "Y", TextCompare: false))
				{
					optYes.Checked = true;
				}
				else if (Operators.ConditionalCompareObjectEqual(value, "I", TextCompare: false))
				{
					optYesIndividual.Checked = true;
				}
			}
			sqlDataReader.Close();
			(new string[1])[0] = "";
			int num = 0;
			do
			{
				_ = btnDelete.Enabled;
				num = checked(num + 1);
			}
			while (num <= 0);
			sqlConnection.Close();
			if (modFunctions.DeterminePost(dtpDate.Value))
			{
				picLock.Visible = true;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
			}
			else
			{
				picLock.Visible = false;
			}
			modVariable.strShareSearchCodeNumber = "";
			dtpDate.Focus();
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
}
