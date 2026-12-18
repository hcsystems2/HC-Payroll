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
public class frmTSPhilhealthPayment : frmAUV
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpDatePaid")]
	private DateTimePicker _dtpDatePaid;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDatePaid")]
	private Label _lblDatePaid;

	[CompilerGenerated]
	[AccessedThroughProperty("lblAmount")]
	private Label _lblAmount;

	[CompilerGenerated]
	[AccessedThroughProperty("txtAmount")]
	private ccTextBox _txtAmount;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpPeriod")]
	private DateTimePicker _dtpPeriod;

	[CompilerGenerated]
	[AccessedThroughProperty("lblAcknowledgementNo")]
	private Label _lblAcknowledgementNo;

	[CompilerGenerated]
	[AccessedThroughProperty("lblPhilhealthPeriod")]
	private Label _lblPhilhealthPeriod;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFormNo")]
	private Label _lblFormNo;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFormNumber")]
	private Label _lblFormNumber;

	[CompilerGenerated]
	[AccessedThroughProperty("txtAcknowledgementReceiptNo")]
	private ccTextBox _txtAcknowledgementReceiptNo;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDate")]
	private Label _lblDate;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDateData")]
	private Label _lblDateData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblUpdateDate")]
	private Label _lblUpdateDate;

	[CompilerGenerated]
	[AccessedThroughProperty("picLock")]
	private PictureBox _picLock;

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

	internal virtual DateTimePicker dtpDatePaid
	{
		[CompilerGenerated]
		get
		{
			return _dtpDatePaid;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_dtpDatePaid = value;
		}
	}

	internal virtual Label lblDatePaid
	{
		[CompilerGenerated]
		get
		{
			return _lblDatePaid;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDatePaid = value;
		}
	}

	internal virtual Label lblAmount
	{
		[CompilerGenerated]
		get
		{
			return _lblAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblAmount = value;
		}
	}

	internal virtual ccTextBox txtAmount
	{
		[CompilerGenerated]
		get
		{
			return _txtAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtAmount = value;
		}
	}

	internal virtual DateTimePicker dtpPeriod
	{
		[CompilerGenerated]
		get
		{
			return _dtpPeriod;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_dtpPeriod = value;
		}
	}

	internal virtual Label lblAcknowledgementNo
	{
		[CompilerGenerated]
		get
		{
			return _lblAcknowledgementNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblAcknowledgementNo = value;
		}
	}

	internal virtual Label lblPhilhealthPeriod
	{
		[CompilerGenerated]
		get
		{
			return _lblPhilhealthPeriod;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblPhilhealthPeriod = value;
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

	internal virtual ccTextBox txtAcknowledgementReceiptNo
	{
		[CompilerGenerated]
		get
		{
			return _txtAcknowledgementReceiptNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtAcknowledgementReceiptNo = value;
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

	internal virtual Label lblUpdateDate
	{
		[CompilerGenerated]
		get
		{
			return _lblUpdateDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblUpdateDate = value;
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

	public frmTSPhilhealthPayment()
	{
		Load += frmTSPhilhealthPayment_Load;
		Activated += frmTSPhilhealthPayment_Activated;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Payroll_App.frmTSPhilhealthPayment));
		this._pnlData = new System.Windows.Forms.Panel();
		this._lblDate = new System.Windows.Forms.Label();
		this._dtpDatePaid = new System.Windows.Forms.DateTimePicker();
		this._lblDateData = new System.Windows.Forms.Label();
		this._lblDatePaid = new System.Windows.Forms.Label();
		this._lblAmount = new System.Windows.Forms.Label();
		this._txtAmount = new Payroll_App.ccTextBox();
		this._dtpPeriod = new System.Windows.Forms.DateTimePicker();
		this._lblAcknowledgementNo = new System.Windows.Forms.Label();
		this._lblPhilhealthPeriod = new System.Windows.Forms.Label();
		this._lblFormNo = new System.Windows.Forms.Label();
		this._lblFormNumber = new System.Windows.Forms.Label();
		this._txtAcknowledgementReceiptNo = new Payroll_App.ccTextBox();
		this._lblUpdateDate = new System.Windows.Forms.Label();
		this._picLock = new System.Windows.Forms.PictureBox();
		this._pnlData.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._picLock).BeginInit();
		base.SuspendLayout();
		this.btnAdd.FlatAppearance.BorderSize = 0;
		this.btnAdd.Location = new System.Drawing.Point(322, 270);
		this.btnUpdate.FlatAppearance.BorderSize = 0;
		this.btnUpdate.Location = new System.Drawing.Point(322, 270);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(379, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(349, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(331, 25);
		this.btnTitle.Text = "PHILHEALTH PAYMENT";
		this.btnVoid.FlatAppearance.BorderSize = 0;
		this.btnVoid.Location = new System.Drawing.Point(12, 270);
		this.btnVoid.Text = "&DELETE";
		this.btnArrowDown.FlatAppearance.BorderSize = 0;
		this.btnArrowDown.Location = new System.Drawing.Point(414, 161);
		this.btnArrowDown.Visible = false;
		this.btnArrowUp.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnArrowUp.BackgroundImage");
		this.btnArrowUp.FlatAppearance.BorderSize = 0;
		this.btnArrowUp.Location = new System.Drawing.Point(414, 131);
		this.btnArrowUp.Visible = false;
		this.btnF5.FlatAppearance.BorderSize = 0;
		this.btnF5.Location = new System.Drawing.Point(173, 14);
		this.btnF2.FlatAppearance.BorderSize = 0;
		this.btnF2.Location = new System.Drawing.Point(266, 14);
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._lblDate);
		this._pnlData.Controls.Add(this._dtpDatePaid);
		this._pnlData.Controls.Add(this._lblDateData);
		this._pnlData.Controls.Add(this._lblDatePaid);
		this._pnlData.Controls.Add(this._lblAmount);
		this._pnlData.Controls.Add(this._txtAmount);
		this._pnlData.Controls.Add(this._dtpPeriod);
		this._pnlData.Controls.Add(this._lblAcknowledgementNo);
		this._pnlData.Controls.Add(this._lblPhilhealthPeriod);
		this._pnlData.Controls.Add(this._lblFormNo);
		this._pnlData.Controls.Add(this._lblFormNumber);
		this._pnlData.Controls.Add(this._txtAcknowledgementReceiptNo);
		this._pnlData.Location = new System.Drawing.Point(12, 85);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(390, 179);
		this._pnlData.TabIndex = 0;
		this._lblDate.AutoSize = true;
		this._lblDate.Font = new System.Drawing.Font("Calibri Light", 8.25f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDate.Location = new System.Drawing.Point(297, 4);
		this._lblDate.Name = "lblDate";
		this._lblDate.Size = new System.Drawing.Size(55, 13);
		this._lblDate.TabIndex = 121;
		this._lblDate.Text = "Entry Date";
		this._dtpDatePaid.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpDatePaid.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpDatePaid.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpDatePaid.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpDatePaid.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpDatePaid.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpDatePaid.CustomFormat = "MM/dd/yyyy";
		this._dtpDatePaid.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpDatePaid.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpDatePaid.Location = new System.Drawing.Point(165, 108);
		this._dtpDatePaid.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
		this._dtpDatePaid.Name = "dtpDatePaid";
		this._dtpDatePaid.Size = new System.Drawing.Size(96, 23);
		this._dtpDatePaid.TabIndex = 2;
		this._dtpDatePaid.Value = new System.DateTime(2017, 10, 22, 12, 0, 0, 0);
		this._lblDateData.BackColor = System.Drawing.Color.White;
		this._lblDateData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblDateData.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDateData.ForeColor = System.Drawing.Color.Black;
		this._lblDateData.Location = new System.Drawing.Point(277, 17);
		this._lblDateData.Name = "lblDateData";
		this._lblDateData.Size = new System.Drawing.Size(93, 18);
		this._lblDateData.TabIndex = 120;
		this._lblDateData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblDatePaid.AutoSize = true;
		this._lblDatePaid.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDatePaid.ForeColor = System.Drawing.Color.Black;
		this._lblDatePaid.Location = new System.Drawing.Point(27, 112);
		this._lblDatePaid.Name = "lblDatePaid";
		this._lblDatePaid.Size = new System.Drawing.Size(59, 15);
		this._lblDatePaid.TabIndex = 113;
		this._lblDatePaid.Text = "Date Paid";
		this._lblAmount.AutoSize = true;
		this._lblAmount.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAmount.ForeColor = System.Drawing.Color.Black;
		this._lblAmount.Location = new System.Drawing.Point(27, 144);
		this._lblAmount.Name = "lblAmount";
		this._lblAmount.Size = new System.Drawing.Size(52, 15);
		this._lblAmount.TabIndex = 109;
		this._lblAmount.Text = "Amount";
		this._txtAmount.BackColor = System.Drawing.Color.White;
		this._txtAmount.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtAmount.ForeColor = System.Drawing.Color.Black;
		this._txtAmount.Location = new System.Drawing.Point(165, 140);
		this._txtAmount.MaxLength = 19;
		this._txtAmount.Name = "txtAmount";
		this._txtAmount.Size = new System.Drawing.Size(131, 23);
		this._txtAmount.TabIndex = 3;
		this._txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._dtpPeriod.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpPeriod.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpPeriod.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpPeriod.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpPeriod.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpPeriod.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpPeriod.CustomFormat = "MMMM, yyyy";
		this._dtpPeriod.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpPeriod.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpPeriod.Location = new System.Drawing.Point(165, 76);
		this._dtpPeriod.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
		this._dtpPeriod.Name = "dtpPeriod";
		this._dtpPeriod.Size = new System.Drawing.Size(131, 23);
		this._dtpPeriod.TabIndex = 1;
		this._dtpPeriod.Value = new System.DateTime(2017, 10, 22, 12, 0, 0, 0);
		this._lblAcknowledgementNo.AutoSize = true;
		this._lblAcknowledgementNo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAcknowledgementNo.ForeColor = System.Drawing.Color.Black;
		this._lblAcknowledgementNo.Location = new System.Drawing.Point(27, 48);
		this._lblAcknowledgementNo.Name = "lblAcknowledgementNo";
		this._lblAcknowledgementNo.Size = new System.Drawing.Size(132, 15);
		this._lblAcknowledgementNo.TabIndex = 107;
		this._lblAcknowledgementNo.Text = "Acknowledgement No.";
		this._lblPhilhealthPeriod.AutoSize = true;
		this._lblPhilhealthPeriod.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPhilhealthPeriod.ForeColor = System.Drawing.Color.Black;
		this._lblPhilhealthPeriod.Location = new System.Drawing.Point(27, 80);
		this._lblPhilhealthPeriod.Name = "lblPhilhealthPeriod";
		this._lblPhilhealthPeriod.Size = new System.Drawing.Size(101, 15);
		this._lblPhilhealthPeriod.TabIndex = 106;
		this._lblPhilhealthPeriod.Text = "Philhealth Period";
		this._lblFormNo.AutoSize = true;
		this._lblFormNo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFormNo.Location = new System.Drawing.Point(27, 15);
		this._lblFormNo.Name = "lblFormNo";
		this._lblFormNo.Size = new System.Drawing.Size(58, 15);
		this._lblFormNo.TabIndex = 85;
		this._lblFormNo.Text = "Form No.";
		this._lblFormNumber.BackColor = System.Drawing.Color.White;
		this._lblFormNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblFormNumber.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFormNumber.Location = new System.Drawing.Point(165, 12);
		this._lblFormNumber.Name = "lblFormNumber";
		this._lblFormNumber.Size = new System.Drawing.Size(66, 23);
		this._lblFormNumber.TabIndex = 86;
		this._lblFormNumber.Text = "NEW";
		this._lblFormNumber.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._txtAcknowledgementReceiptNo.BackColor = System.Drawing.Color.White;
		this._txtAcknowledgementReceiptNo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtAcknowledgementReceiptNo.ForeColor = System.Drawing.Color.Black;
		this._txtAcknowledgementReceiptNo.Location = new System.Drawing.Point(165, 44);
		this._txtAcknowledgementReceiptNo.MaxLength = 30;
		this._txtAcknowledgementReceiptNo.Name = "txtAcknowledgementReceiptNo";
		this._txtAcknowledgementReceiptNo.Size = new System.Drawing.Size(205, 23);
		this._txtAcknowledgementReceiptNo.TabIndex = 0;
		this._lblUpdateDate.AutoSize = true;
		this._lblUpdateDate.Font = new System.Drawing.Font("Calibri Light", 8.25f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this._lblUpdateDate.ForeColor = System.Drawing.Color.Gray;
		this._lblUpdateDate.Location = new System.Drawing.Point(286, 50);
		this._lblUpdateDate.Name = "lblUpdateDate";
		this._lblUpdateDate.Size = new System.Drawing.Size(0, 13);
		this._lblUpdateDate.TabIndex = 121;
		this._picLock.BackgroundImage = Payroll_App.My.Resources.Resources.Lock;
		this._picLock.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._picLock.Location = new System.Drawing.Point(12, 43);
		this._picLock.Name = "picLock";
		this._picLock.Size = new System.Drawing.Size(36, 36);
		this._picLock.TabIndex = 123;
		this._picLock.TabStop = false;
		this._picLock.Visible = false;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(415, 310);
		base.Controls.Add(this._picLock);
		base.Controls.Add(this._lblUpdateDate);
		base.Controls.Add(this._pnlData);
		base.Name = "frmTSPhilhealthPayment";
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnF5, 0);
		base.Controls.SetChildIndex(this.btnF2, 0);
		base.Controls.SetChildIndex(this.btnUpdate, 0);
		base.Controls.SetChildIndex(this.btnAdd, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this.btnVoid, 0);
		base.Controls.SetChildIndex(this.btnArrowUp, 0);
		base.Controls.SetChildIndex(this.btnArrowDown, 0);
		base.Controls.SetChildIndex(this._pnlData, 0);
		base.Controls.SetChildIndex(this._lblUpdateDate, 0);
		base.Controls.SetChildIndex(this._picLock, 0);
		this._pnlData.ResumeLayout(false);
		this._pnlData.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._picLock).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void ClearInfo()
	{
		picLock.Visible = false;
		lblFormNumber.Text = "NEW";
		lblDateData.Text = "";
		lblUpdateDate.Text = "";
		txtAcknowledgementReceiptNo.Clear();
		dtpPeriod.Value = DateAndTime.Now;
		dtpDatePaid.Value = DateAndTime.Now;
		txtAmount.Clear();
	}

	public override void PressF5()
	{
		ClearInfo();
		ModeAdd();
		txtAcknowledgementReceiptNo.Focus();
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
		sqlCommand.CommandText = "SELECT * FROM Philhealth_Payment WHERE acknowledgement_no = '" + txtAcknowledgementReceiptNo.Text.Trim() + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modMessages.ExistError("ACKNOWLEDGEMENT NO.");
			txtAcknowledgementReceiptNo.Focus();
			return;
		}
		sqlDataReader.Close();
		sqlCommand.CommandText = "SELECT * FROM Philhealth_Payment WHERE philhealth_period = '" + Strings.Format(Conversions.ToDate(Conversions.ToString(dtpPeriod.Value.Month) + "/01/" + Conversions.ToString(dtpPeriod.Value.Year)), "MM/dd/yyyy") + "'";
		sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modMessages.ExistError("PHILHEALTH PERIOD");
			txtAcknowledgementReceiptNo.Focus();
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
			sqlCommand.CommandText = "INSERT INTO Philhealth_Payment (entry_date, acknowledgement_no, philhealth_period, date_paid, amount, encoded_by) VALUES (@entry_date, @acknowledgement_no, @philhealth_period, @date_paid, @amount, @encoded_by); SELECT SCOPE_IDENTITY()";
			sqlCommand.Parameters.AddWithValue("@entry_date", Strings.Format(DateAndTime.Now, "MM/dd/yyyy"));
			lblDateData.Text = Strings.Format(DateAndTime.Now, "MM/dd/yyyy");
			sqlCommand.Parameters.AddWithValue("@acknowledgement_no", txtAcknowledgementReceiptNo.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@philhealth_period", new DateTime(dtpPeriod.Value.Year, dtpPeriod.Value.Month, 1, 0, 0, 0));
			sqlCommand.Parameters.AddWithValue("@date_paid", Strings.Format(dtpDatePaid.Value, "MM/dd/yyyy"));
			sqlCommand.Parameters.AddWithValue("@amount", Strings.Format(Conversions.ToDecimal(txtAmount.Text.Trim()), "#,##0.00"));
			sqlCommand.Parameters.AddWithValue("@encoded_by", Conversions.ToInteger(modVariable.strShareCurrentEmployee));
			lblFormNumber.Text = Conversions.ToString(sqlCommand.ExecuteScalar());
			modFunctions.AddProcess(strAccessForm, 1, Conversions.ToDecimal(lblFormNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneAddInfo();
			ModeEnable();
			ModeEdit();
			txtAcknowledgementReceiptNo.Focus();
		}
	}

	public override void ProcessVoid()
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
			sqlCommand.CommandText = "DELETE FROM Philhealth_Payment WHERE form_no = @form_no";
			sqlCommand.Parameters.AddWithValue("@form_no", lblFormNumber.Text.Trim());
			sqlCommand.ExecuteNonQuery();
			modFunctions.AddProcess(strAccessForm, 2, Conversions.ToDecimal(lblFormNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneDeleteInfo();
			ClearInfo();
			ModeAdd();
			txtAcknowledgementReceiptNo.Focus();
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
		sqlCommand.CommandText = "SELECT * FROM Philhealth_Payment WHERE form_no <> " + lblFormNumber.Text.Trim() + " AND acknowledgement_no = '" + txtAcknowledgementReceiptNo.Text.Trim() + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modMessages.ExistError("ACKNOWLEDGEMENT NO.");
			txtAcknowledgementReceiptNo.Focus();
			return;
		}
		sqlDataReader.Close();
		sqlCommand.CommandText = "SELECT * FROM Philhealth_Payment WHERE form_no <> " + lblFormNumber.Text.Trim() + " AND philhealth_period = '" + Strings.Format(Conversions.ToDate(Conversions.ToString(dtpPeriod.Value.Month) + "/01/" + Conversions.ToString(dtpPeriod.Value.Year)), "MM/dd/yyyy") + "'";
		sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modMessages.ExistError("PHILHEALTH PERIOD");
			txtAcknowledgementReceiptNo.Focus();
			return;
		}
		sqlDataReader.Close();
		myConnection.Close();
		if (modMessages.UpdateMessage() == 1)
		{
			Enabled = false;
			myConnection.Open();
			SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
			sqlCommand.CommandText = "UPDATE Philhealth_Payment SET acknowledgement_no = @acknowledgement_no, philhealth_period = @philhealth_period, date_paid = @date_paid, amount = @amount, encoded_by = @encoded_by, updated_date = @updated_date WHERE form_no = @form_no";
			sqlCommand.Parameters.AddWithValue("@updated_date", DateAndTime.Now);
			lblUpdateDate.Text = "UD " + Strings.Format(DateAndTime.Now, "MM/dd/yyyy hh:mm:ss");
			sqlCommand.Parameters.AddWithValue("@form_no", lblFormNumber.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@acknowledgement_no", txtAcknowledgementReceiptNo.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@philhealth_period", new DateTime(dtpPeriod.Value.Year, dtpPeriod.Value.Month, 1));
			sqlCommand.Parameters.AddWithValue("@date_paid", Strings.Format(dtpDatePaid.Value, "MM/dd/yyyy"));
			sqlCommand.Parameters.AddWithValue("@amount", Strings.Format(Conversions.ToDecimal(txtAmount.Text.Trim()), "#,##0.00"));
			sqlCommand.Parameters.AddWithValue("@encoded_by", modVariable.strShareCurrentEmployee);
			sqlCommand.ExecuteNonQuery();
			modFunctions.AddProcess(strAccessForm, 3, Conversions.ToDecimal(lblFormNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneUpdateInfo();
			txtAcknowledgementReceiptNo.Focus();
		}
	}

	private void ValidateData()
	{
		txtAcknowledgementReceiptNo.Text = Strings.Replace(txtAcknowledgementReceiptNo.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		string strFieldName = lblAcknowledgementNo.Text;
		ref bool reference = ref blnPass;
		TextBox o = txtAcknowledgementReceiptNo;
		modValidation.NotBlank(strFieldName, ref reference, ref o);
		txtAcknowledgementReceiptNo = (ccTextBox)o;
		string strFieldName2 = lblAmount.Text;
		ref bool reference2 = ref blnPass;
		o = txtAmount;
		modValidation.NotNumber(strFieldName2, ref reference2, ref o, blnRequired: true);
		txtAmount = (ccTextBox)o;
		if (modFunctions.DeterminePost(dtpPeriod.Value))
		{
			modMessages.PostStyle2Error(dtpPeriod.Value);
			blnPass = false;
		}
	}

	private void frmTSPhilhealthPayment_Load(object sender, EventArgs e)
	{
		txtAcknowledgementReceiptNo.lblAssign = lblAcknowledgementNo;
		txtAmount.lblAssign = lblAmount;
		dtpPeriod.Value = DateAndTime.Now;
		dtpDatePaid.Value = DateAndTime.Now;
	}

	private void frmTSPhilhealthPayment_Activated(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		if (Operators.CompareString(modVariable.strShareSearchCodeNumber, "", TextCompare: false) != 0)
		{
			ModeEdit();
			ModeEnable();
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			sqlCommand.CommandText = "SELECT * FROM Philhealth_Payment WHERE form_no = " + modVariable.strShareSearchCodeNumber;
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				lblFormNumber.Text = Conversions.ToString(sqlDataReader.GetValue(0));
				lblDateData.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(1)), "MM/dd/yyyy");
				txtAcknowledgementReceiptNo.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2)));
				dtpPeriod.Value = Conversions.ToDate(sqlDataReader.GetValue(3));
				dtpDatePaid.Value = Conversions.ToDate(sqlDataReader.GetValue(4));
				txtAmount.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(5)), "#,##0.00");
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(7))))
				{
					lblUpdateDate.Text = "";
				}
				else
				{
					lblUpdateDate.Text = "UD " + Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(7)), "MM/dd/yyyy hh:mm:ss");
				}
			}
			sqlDataReader.Close();
			sqlConnection.Close();
			if (modFunctions.DeterminePost(dtpPeriod.Value))
			{
				picLock.Visible = true;
				btnUpdate.Enabled = false;
				btnVoid.Enabled = false;
			}
			else
			{
				picLock.Visible = false;
			}
			modVariable.strShareSearchCodeNumber = "";
			txtAcknowledgementReceiptNo.Focus();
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
				ProcessVoid();
			}
			modVariable.strShareFormAccess = "";
		}
	}
}
