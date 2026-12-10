using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Payroll_App;

[DesignerGenerated]
public class frmUTTransactionPost : frmOK
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlWarning")]
	private Panel _pnlWarning;

	[CompilerGenerated]
	[AccessedThroughProperty("lblWarning")]
	private Label _lblWarning;

	[CompilerGenerated]
	[AccessedThroughProperty("lblWarningDetail")]
	private Label _lblWarningDetail;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("grpDate")]
	private GroupBox _grpDate;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpFrom")]
	private DateTimePicker _dtpFrom;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFrom")]
	private Label _lblFrom;

	[CompilerGenerated]
	[AccessedThroughProperty("lblTo")]
	private Label _lblTo;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpTo")]
	private DateTimePicker _dtpTo;

	private bool blnClose;

	internal virtual Panel pnlWarning
	{
		[CompilerGenerated]
		get
		{
			return _pnlWarning;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlWarning = value;
		}
	}

	internal virtual Label lblWarning
	{
		[CompilerGenerated]
		get
		{
			return _lblWarning;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblWarning = value;
		}
	}

	internal virtual Label lblWarningDetail
	{
		[CompilerGenerated]
		get
		{
			return _lblWarningDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblWarningDetail = value;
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

	internal virtual GroupBox grpDate
	{
		[CompilerGenerated]
		get
		{
			return _grpDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpDate = value;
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

	public frmUTTransactionPost()
	{
		Load += frmUTTransactionPost_Load;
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
		this._pnlWarning = new System.Windows.Forms.Panel();
		this._lblWarning = new System.Windows.Forms.Label();
		this._lblWarningDetail = new System.Windows.Forms.Label();
		this._pnlData = new System.Windows.Forms.Panel();
		this._grpDate = new System.Windows.Forms.GroupBox();
		this._dtpFrom = new System.Windows.Forms.DateTimePicker();
		this._lblFrom = new System.Windows.Forms.Label();
		this._lblTo = new System.Windows.Forms.Label();
		this._dtpTo = new System.Windows.Forms.DateTimePicker();
		this._pnlWarning.SuspendLayout();
		this._pnlData.SuspendLayout();
		this._grpDate.SuspendLayout();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(310, 213);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(366, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(336, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(318, 25);
		this.btnTitle.Text = "UTILITY - TRANSACTION POST";
		this._pnlWarning.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlWarning.Controls.Add(this._lblWarning);
		this._pnlWarning.Controls.Add(this._lblWarningDetail);
		this._pnlWarning.Location = new System.Drawing.Point(12, 43);
		this._pnlWarning.Name = "pnlWarning";
		this._pnlWarning.Size = new System.Drawing.Size(377, 62);
		this._pnlWarning.TabIndex = 84;
		this._lblWarning.BackColor = System.Drawing.Color.White;
		this._lblWarning.Font = new System.Drawing.Font("Calibri", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblWarning.ForeColor = System.Drawing.Color.Red;
		this._lblWarning.Location = new System.Drawing.Point(0, 0);
		this._lblWarning.Name = "lblWarning";
		this._lblWarning.Size = new System.Drawing.Size(376, 26);
		this._lblWarning.TabIndex = 80;
		this._lblWarning.Text = "WARNING!";
		this._lblWarning.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblWarningDetail.BackColor = System.Drawing.Color.White;
		this._lblWarningDetail.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblWarningDetail.ForeColor = System.Drawing.Color.Firebrick;
		this._lblWarningDetail.Location = new System.Drawing.Point(0, 26);
		this._lblWarningDetail.Name = "lblWarningDetail";
		this._lblWarningDetail.Size = new System.Drawing.Size(376, 34);
		this._lblWarningDetail.TabIndex = 60;
		this._lblWarningDetail.Text = "THIS WILL PERMANENTLY LOCK ALL TRANSACTION FOR THAT PARTICULAR DATE";
		this._lblWarningDetail.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._pnlData.BackColor = System.Drawing.Color.White;
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._grpDate);
		this._pnlData.Location = new System.Drawing.Point(12, 124);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(377, 83);
		this._pnlData.TabIndex = 0;
		this._grpDate.Controls.Add(this._dtpFrom);
		this._grpDate.Controls.Add(this._lblFrom);
		this._grpDate.Controls.Add(this._lblTo);
		this._grpDate.Controls.Add(this._dtpTo);
		this._grpDate.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this._grpDate.ForeColor = System.Drawing.Color.SteelBlue;
		this._grpDate.Location = new System.Drawing.Point(21, 10);
		this._grpDate.Name = "grpDate";
		this._grpDate.Size = new System.Drawing.Size(337, 56);
		this._grpDate.TabIndex = 0;
		this._grpDate.TabStop = false;
		this._grpDate.Text = "Date";
		this._dtpFrom.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpFrom.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpFrom.CalendarTitleBackColor = System.Drawing.Color.FromArgb(151, 151, 255);
		this._dtpFrom.CalendarTitleForeColor = System.Drawing.Color.White;
		this._dtpFrom.CalendarTrailingForeColor = System.Drawing.Color.DarkGray;
		this._dtpFrom.CustomFormat = "MM/dd/yyyy";
		this._dtpFrom.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpFrom.Location = new System.Drawing.Point(82, 20);
		this._dtpFrom.MinDate = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
		this._dtpFrom.Name = "dtpFrom";
		this._dtpFrom.Size = new System.Drawing.Size(88, 21);
		this._dtpFrom.TabIndex = 0;
		this._lblFrom.BackColor = System.Drawing.Color.White;
		this._lblFrom.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFrom.ForeColor = System.Drawing.Color.Black;
		this._lblFrom.Location = new System.Drawing.Point(36, 20);
		this._lblFrom.Name = "lblFrom";
		this._lblFrom.Size = new System.Drawing.Size(40, 21);
		this._lblFrom.TabIndex = 59;
		this._lblFrom.Text = "From";
		this._lblFrom.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblTo.BackColor = System.Drawing.Color.White;
		this._lblTo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblTo.ForeColor = System.Drawing.Color.Black;
		this._lblTo.Location = new System.Drawing.Point(176, 20);
		this._lblTo.Name = "lblTo";
		this._lblTo.Size = new System.Drawing.Size(25, 21);
		this._lblTo.TabIndex = 61;
		this._lblTo.Text = "To";
		this._lblTo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._dtpTo.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpTo.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpTo.CalendarTitleBackColor = System.Drawing.Color.FromArgb(151, 151, 255);
		this._dtpTo.CalendarTitleForeColor = System.Drawing.Color.White;
		this._dtpTo.CalendarTrailingForeColor = System.Drawing.Color.DarkGray;
		this._dtpTo.CustomFormat = "MM/dd/yyyy";
		this._dtpTo.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpTo.Location = new System.Drawing.Point(207, 20);
		this._dtpTo.MinDate = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
		this._dtpTo.Name = "dtpTo";
		this._dtpTo.Size = new System.Drawing.Size(88, 21);
		this._dtpTo.TabIndex = 1;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(402, 255);
		base.Controls.Add(this._pnlData);
		base.Controls.Add(this._pnlWarning);
		base.Name = "frmUTTransactionPost";
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this._pnlWarning, 0);
		base.Controls.SetChildIndex(this._pnlData, 0);
		this._pnlWarning.ResumeLayout(false);
		this._pnlData.ResumeLayout(false);
		this._grpDate.ResumeLayout(false);
		base.ResumeLayout(false);
	}

	public override void ProcessOK()
	{
		SqlConnection myConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		string text = "";
		bool flag = true;
		DateTime dateTime = Conversions.ToDate(Strings.Format(dtpFrom.Value, "MM/dd/yyyy"));
		DateTime dateTime2 = Conversions.ToDate(Strings.Format(dtpTo.Value, "MM/dd/yyyy"));
		if (DateTime.Compare(dateTime, dateTime2) > 0)
		{
			flag = false;
			modMessages.DateEarlyError("FROM", "TO");
			dtpFrom.Focus();
		}
		if (!flag || modMessages.PostMessage() != 1)
		{
			return;
		}
		Enabled = false;
		myConnection.Open();
		sqlCommand.Connection = myConnection;
		SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
		bool flag2 = false;
		decimal num = new decimal(DateAndTime.DateDiff(DateInterval.Day, dateTime, dateTime2));
		text = Strings.Format(dateTime, "yyyyMMdd") + Strings.Format(dateTime2, "yyyyMMdd");
		decimal d = num;
		decimal num2 = 0m;
		while (decimal.Compare(num2, d) <= 0)
		{
			sqlCommand.CommandText = "SELECT * FROM Post_Transaction WHERE date = '" + Conversions.ToString(dateTime.AddDays(Convert.ToDouble(num2))) + "'";
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			flag2 = (sqlDataReader.Read() ? true : false);
			sqlDataReader.Close();
			if (!flag2)
			{
				DateTime dateTime3 = dateTime.AddDays(Convert.ToDouble(num2));
				if (dateTime3.Day > 9)
				{
					Conversions.ToDecimal(Conversions.ToString(dateTime3.Month) + Conversions.ToString(dateTime3.Day) + Conversions.ToString(dateTime3.Year));
				}
				else
				{
					Conversions.ToDecimal(Conversions.ToString(dateTime3.Month) + Conversions.ToString(0) + Conversions.ToString(dateTime3.Day) + Conversions.ToString(dateTime3.Year));
				}
				sqlCommand.CommandText = "INSERT INTO Post_Transaction ([date]) VALUES ('" + Conversions.ToString(dateTime3) + "')";
				sqlCommand.ExecuteNonQuery();
			}
			num2 = decimal.Add(num2, 1m);
		}
		modFunctions.AddProcess(strAccessForm, 8, Conversions.ToDecimal(text), ref myConnection, ref mySQLTransaction);
		mySQLTransaction.Commit();
		myConnection.Close();
		Enabled = true;
		modMessages.DonePostInfo();
		dtpFrom.Focus();
	}

	private void frmUTTransactionPost_Load(object sender, EventArgs e)
	{
		blnClose = true;
		dtpFrom.Value = DateAndTime.Now;
		dtpTo.Value = DateAndTime.Now;
	}
}
