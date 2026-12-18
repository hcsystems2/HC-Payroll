using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Payroll_App;

[DesignerGenerated]
public class frmRPViewerReport : frmOK
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("crpViewer")]
	private CrystalReportViewer _crpViewer;

	public string strReportForm;

	public string strReportSql;

	public string strReportTable;

	public string strReportType;

	public string strReportTitle;

	public string strReportSubTitle;

	public string strReportOther;

	public DataSet myPublicDS;

	public bool blnNeedRunSQL;

	public string[] strReportArrayTable;

	public string[] strReportArraySql;

	public decimal dblReportArrayNumber;

	public string strReportMonth;

	private string strBusinessName;

	private string strBusinessNature;

	private string strBusinessAddress;

	private string strOwnerName;

	private string strOwnerLastName;

	private string strOwnerFirstName;

	private string strOwnerMiddleName;

	private string strOwnerSuffix;

	private string strOwnerTIN;

	private string strOwnerPagibigNo;

	private string strOwnerPhilhealthNo;

	private string strOwnerSSSNo;

	private string strOwnerRDOCode;

	private string strOwnerZIPCode;

	private string strAdminSignatory;

	private string strAdminTitle;

	private string strPaymasterSignatory;

	private string strPaymasterTitle;

	private string strBIRSignatory;

	private string strBIRTitle;

	private string strTaxPayerType;

	public string strPaymentApplicablePeriod;

	public string strAcknowledgementReceiptNo;

	public decimal decRemittedAmount;

	public DateTime datTransactionDate;

	public string strSSSNo;

	public string strSSSFileName;

	public string strApplicablePeriod;

	public string strSSSSBRNo;

	public string strSSSAgency;

	public DateTime datSSSDatePaid;

	public decimal decSSSAmount;

	public decimal decSSSLoanAmountDue;

	public decimal decSSSLoanAmountPaid;

	public int intSSSLoanTotalCount;

	public int intPaySlipNo;

	public DateTime datStartDate;

	public DateTime datEndDate;

	public DateTime datClaimDate;

	public string strFooterRemark;

	public int intPD851TotalEmployee;

	public int intPD851TotalEmployeeReceived;

	public decimal decPD85113thMonthPay;

	public int intPD851Year;

	private string strDoleHeader;

	private string strDoleName;

	private string strDoleAddress;

	private string strDolePosition;

	private string strDoleNumber;

	internal virtual CrystalReportViewer crpViewer
	{
		[CompilerGenerated]
		get
		{
			return _crpViewer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_crpViewer = value;
		}
	}

	public frmRPViewerReport()
	{
		KeyDown += frmRPReportViewer_KeyDown;
		Load += frmRPReportViewer_Load;
		Resize += frmRPReportViewer_Resize;
		myPublicDS = new DataSet();
		strReportArrayTable = new string[21];
		strReportArraySql = new string[21];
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
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		this._crpViewer = new CrystalReportViewer();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(651, 350);
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(707, 12);
		this.btnClose.Visible = false;
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(677, 12);
		this.btnMinimize.Visible = false;
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Size = new System.Drawing.Size(659, 25);
		this.btnTitle.Visible = false;
		this._crpViewer.ActiveViewIndex = -1;
		((System.Windows.Forms.UserControl)(object)this._crpViewer).BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		((System.Windows.Forms.Control)(object)this._crpViewer).Cursor = System.Windows.Forms.Cursors.Default;
		((System.Windows.Forms.Control)(object)this._crpViewer).Location = new System.Drawing.Point(12, 12);
		((System.Windows.Forms.Control)(object)this._crpViewer).Name = "crpViewer";
		this._crpViewer.ShowParameterPanelButton = false;
		((System.Windows.Forms.Control)(object)this._crpViewer).Size = new System.Drawing.Size(719, 363);
		((System.Windows.Forms.Control)(object)this._crpViewer).TabIndex = 76;
		this._crpViewer.ToolPanelView = ToolPanelViewType.None;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(743, 387);
		base.Controls.Add((System.Windows.Forms.Control)(object)this._crpViewer);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
		base.Name = "frmRPViewerReport";
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex((System.Windows.Forms.Control)(object)this._crpViewer, 0);
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void ProcessCRP(ref Section section, ref object CRPReport, ref DataSet myDS)
	{
		object instance = CRPReport;
		object[] array = new object[1] { myDS };
		object[] array2 = array;
		bool[] array3 = new bool[1] { true };
		bool[] array4 = array3;
		NewLateBinding.LateCall(instance, null, "SetDataSource", array, null, null, array3, IgnoreReturn: true);
		if (array4[0])
		{
			myDS = (DataSet)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(DataSet));
		}
		crpViewer.ReportSource = RuntimeHelpers.GetObjectValue(CRPReport);
	}

	private void ProcessCRPTitleOnly(ref Section section, ref object CRPReport, ref DataSet myDS)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		((TextObject)section.ReportObjects["txtReportTitle"]).Text = strReportTitle;
		object instance = CRPReport;
		object[] array = new object[1] { myDS };
		object[] array2 = array;
		bool[] array3 = new bool[1] { true };
		bool[] array4 = array3;
		NewLateBinding.LateCall(instance, null, "SetDataSource", array, null, null, array3, IgnoreReturn: true);
		if (array4[0])
		{
			myDS = (DataSet)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(DataSet));
		}
		crpViewer.ReportSource = RuntimeHelpers.GetObjectValue(CRPReport);
	}

	private void ProcessCRPTitleSubtitleOnly(ref Section section, ref object CRPReport, ref DataSet myDS)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		((TextObject)section.ReportObjects["txtReportTitle"]).Text = strReportTitle;
		((TextObject)section.ReportObjects["txtReportSubTitle"]).Text = strReportSubTitle;
		object instance = CRPReport;
		object[] array = new object[1] { myDS };
		object[] array2 = array;
		bool[] array3 = new bool[1] { true };
		bool[] array4 = array3;
		NewLateBinding.LateCall(instance, null, "SetDataSource", array, null, null, array3, IgnoreReturn: true);
		if (array4[0])
		{
			myDS = (DataSet)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(DataSet));
		}
		crpViewer.ReportSource = RuntimeHelpers.GetObjectValue(CRPReport);
	}

	public void ProcessReport()
	{
		//IL_3546: Unknown result type (might be due to invalid IL or missing references)
		//IL_354d: Expected Obj, but got Unknown
		//IL_356b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3572: Expected Obj, but got Unknown
		//IL_3425: Unknown result type (might be due to invalid IL or missing references)
		//IL_342c: Expected Obj, but got Unknown
		//IL_344a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3451: Expected Obj, but got Unknown
		//IL_0a02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a09: Expected Obj, but got Unknown
		//IL_1c2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c36: Expected Obj, but got Unknown
		//IL_1c54: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c5b: Expected Obj, but got Unknown
		//IL_1bb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bb9: Expected Obj, but got Unknown
		//IL_1bd7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bde: Expected Obj, but got Unknown
		//IL_22e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_22ed: Expected Obj, but got Unknown
		//IL_230b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2312: Expected Obj, but got Unknown
		//IL_1d6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d71: Expected Obj, but got Unknown
		//IL_1d8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d96: Expected Obj, but got Unknown
		//IL_25e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_25ec: Expected Obj, but got Unknown
		//IL_260a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2611: Expected Obj, but got Unknown
		//IL_1777: Unknown result type (might be due to invalid IL or missing references)
		//IL_177e: Expected Obj, but got Unknown
		//IL_17a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_17a8: Expected Obj, but got Unknown
		//IL_17cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_17d2: Expected Obj, but got Unknown
		//IL_17f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_17fc: Expected Obj, but got Unknown
		//IL_181f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1826: Expected Obj, but got Unknown
		//IL_1844: Unknown result type (might be due to invalid IL or missing references)
		//IL_184b: Expected Obj, but got Unknown
		//IL_1869: Unknown result type (might be due to invalid IL or missing references)
		//IL_1870: Expected Obj, but got Unknown
		//IL_188e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1895: Expected Obj, but got Unknown
		//IL_18b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ba: Expected Obj, but got Unknown
		//IL_18d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_18df: Expected Obj, but got Unknown
		//IL_18fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1904: Expected Obj, but got Unknown
		//IL_1927: Unknown result type (might be due to invalid IL or missing references)
		//IL_192e: Expected Obj, but got Unknown
		//IL_1951: Unknown result type (might be due to invalid IL or missing references)
		//IL_1958: Expected Obj, but got Unknown
		//IL_0b39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b40: Expected Obj, but got Unknown
		//IL_3159: Unknown result type (might be due to invalid IL or missing references)
		//IL_3160: Expected Obj, but got Unknown
		//IL_317e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3185: Expected Obj, but got Unknown
		//IL_096d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0974: Expected Obj, but got Unknown
		//IL_0992: Unknown result type (might be due to invalid IL or missing references)
		//IL_0999: Expected Obj, but got Unknown
		//IL_08ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f5: Expected Obj, but got Unknown
		//IL_0913: Unknown result type (might be due to invalid IL or missing references)
		//IL_091a: Expected Obj, but got Unknown
		//IL_1cb3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cba: Expected Obj, but got Unknown
		//IL_1cd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cdf: Expected Obj, but got Unknown
		//IL_1cfd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d04: Expected Obj, but got Unknown
		//IL_2380: Unknown result type (might be due to invalid IL or missing references)
		//IL_2387: Expected Obj, but got Unknown
		//IL_23a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_23ac: Expected Obj, but got Unknown
		//IL_2bee: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bf5: Expected Obj, but got Unknown
		//IL_6c80: Unknown result type (might be due to invalid IL or missing references)
		//IL_6c87: Expected Obj, but got Unknown
		//IL_6ca5: Unknown result type (might be due to invalid IL or missing references)
		//IL_6cac: Expected Obj, but got Unknown
		//IL_6cca: Unknown result type (might be due to invalid IL or missing references)
		//IL_6cd1: Expected Obj, but got Unknown
		//IL_6cef: Unknown result type (might be due to invalid IL or missing references)
		//IL_6cf6: Expected Obj, but got Unknown
		//IL_6d14: Unknown result type (might be due to invalid IL or missing references)
		//IL_6d1b: Expected Obj, but got Unknown
		//IL_6d51: Unknown result type (might be due to invalid IL or missing references)
		//IL_6d58: Expected Obj, but got Unknown
		//IL_6d76: Unknown result type (might be due to invalid IL or missing references)
		//IL_6d7d: Expected Obj, but got Unknown
		//IL_6d9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_6da2: Expected Obj, but got Unknown
		//IL_3608: Unknown result type (might be due to invalid IL or missing references)
		//IL_360f: Expected Obj, but got Unknown
		//IL_713b: Unknown result type (might be due to invalid IL or missing references)
		//IL_7142: Expected Obj, but got Unknown
		//IL_7160: Unknown result type (might be due to invalid IL or missing references)
		//IL_7167: Expected Obj, but got Unknown
		//IL_7185: Unknown result type (might be due to invalid IL or missing references)
		//IL_718c: Expected Obj, but got Unknown
		//IL_71aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_71b1: Expected Obj, but got Unknown
		//IL_71cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_71d6: Expected Obj, but got Unknown
		//IL_71f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_7200: Expected Obj, but got Unknown
		//IL_19e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_19e7: Expected Obj, but got Unknown
		//IL_1a05: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a0c: Expected Obj, but got Unknown
		//IL_367d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3684: Expected Obj, but got Unknown
		//IL_36a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_36a9: Expected Obj, but got Unknown
		//IL_34e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_34ee: Expected Obj, but got Unknown
		//IL_1dfc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e03: Expected Obj, but got Unknown
		//IL_1e21: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e28: Expected Obj, but got Unknown
		//IL_26f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_26fd: Expected Obj, but got Unknown
		//IL_271b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2722: Expected Obj, but got Unknown
		//IL_2677: Unknown result type (might be due to invalid IL or missing references)
		//IL_267e: Expected Obj, but got Unknown
		//IL_269c: Unknown result type (might be due to invalid IL or missing references)
		//IL_26a3: Expected Obj, but got Unknown
		//IL_0c70: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c77: Expected Obj, but got Unknown
		//IL_0a9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa6: Expected Obj, but got Unknown
		//IL_0ac4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0acb: Expected Obj, but got Unknown
		//IL_667f: Unknown result type (might be due to invalid IL or missing references)
		//IL_6686: Expected Obj, but got Unknown
		//IL_66d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_66d9: Expected Obj, but got Unknown
		//IL_66fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_6703: Expected Obj, but got Unknown
		//IL_6730: Unknown result type (might be due to invalid IL or missing references)
		//IL_6737: Expected Obj, but got Unknown
		//IL_6755: Unknown result type (might be due to invalid IL or missing references)
		//IL_675c: Expected Obj, but got Unknown
		//IL_6551: Unknown result type (might be due to invalid IL or missing references)
		//IL_6558: Expected Obj, but got Unknown
		//IL_65a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_65ab: Expected Obj, but got Unknown
		//IL_65ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_65d5: Expected Obj, but got Unknown
		//IL_6602: Unknown result type (might be due to invalid IL or missing references)
		//IL_6609: Expected Obj, but got Unknown
		//IL_6627: Unknown result type (might be due to invalid IL or missing references)
		//IL_662e: Expected Obj, but got Unknown
		//IL_31eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_31f2: Expected Obj, but got Unknown
		//IL_3210: Unknown result type (might be due to invalid IL or missing references)
		//IL_3217: Expected Obj, but got Unknown
		//IL_1fb8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fbf: Expected Obj, but got Unknown
		//IL_1fdd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fe4: Expected Obj, but got Unknown
		//IL_2002: Unknown result type (might be due to invalid IL or missing references)
		//IL_2009: Expected Obj, but got Unknown
		//IL_3f6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3f74: Expected Obj, but got Unknown
		//IL_3f92: Unknown result type (might be due to invalid IL or missing references)
		//IL_3f99: Expected Obj, but got Unknown
		//IL_3ef0: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ef7: Expected Obj, but got Unknown
		//IL_3f15: Unknown result type (might be due to invalid IL or missing references)
		//IL_3f1c: Expected Obj, but got Unknown
		//IL_241a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2421: Expected Obj, but got Unknown
		//IL_243f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2446: Expected Obj, but got Unknown
		//IL_2c5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c62: Expected Obj, but got Unknown
		//IL_7395: Unknown result type (might be due to invalid IL or missing references)
		//IL_739c: Expected Obj, but got Unknown
		//IL_73ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_73c1: Expected Obj, but got Unknown
		//IL_73df: Unknown result type (might be due to invalid IL or missing references)
		//IL_73e6: Expected Obj, but got Unknown
		//IL_7273: Unknown result type (might be due to invalid IL or missing references)
		//IL_727a: Expected Obj, but got Unknown
		//IL_7298: Unknown result type (might be due to invalid IL or missing references)
		//IL_729f: Expected Obj, but got Unknown
		//IL_72bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_72c4: Expected Obj, but got Unknown
		//IL_72e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_72e9: Expected Obj, but got Unknown
		//IL_7307: Unknown result type (might be due to invalid IL or missing references)
		//IL_730e: Expected Obj, but got Unknown
		//IL_7331: Unknown result type (might be due to invalid IL or missing references)
		//IL_7338: Expected Obj, but got Unknown
		//IL_27a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_27aa: Expected Obj, but got Unknown
		//IL_27c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_27cf: Expected Obj, but got Unknown
		//IL_1a7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a81: Expected Obj, but got Unknown
		//IL_1a9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aa6: Expected Obj, but got Unknown
		//IL_7598: Unknown result type (might be due to invalid IL or missing references)
		//IL_759f: Expected Obj, but got Unknown
		//IL_75bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_75c4: Expected Obj, but got Unknown
		//IL_75ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_75f3: Expected Obj, but got Unknown
		//IL_7629: Unknown result type (might be due to invalid IL or missing references)
		//IL_7630: Expected Obj, but got Unknown
		//IL_764e: Unknown result type (might be due to invalid IL or missing references)
		//IL_7655: Expected Obj, but got Unknown
		//IL_3717: Unknown result type (might be due to invalid IL or missing references)
		//IL_371e: Expected Obj, but got Unknown
		//IL_373c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3743: Expected Obj, but got Unknown
		//IL_6ee9: Unknown result type (might be due to invalid IL or missing references)
		//IL_6ef0: Expected Obj, but got Unknown
		//IL_1e8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e95: Expected Obj, but got Unknown
		//IL_1eb3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1eba: Expected Obj, but got Unknown
		//IL_5011: Unknown result type (might be due to invalid IL or missing references)
		//IL_5018: Expected Obj, but got Unknown
		//IL_5064: Unknown result type (might be due to invalid IL or missing references)
		//IL_506b: Expected Obj, but got Unknown
		//IL_5089: Unknown result type (might be due to invalid IL or missing references)
		//IL_5090: Expected Obj, but got Unknown
		//IL_4f41: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f48: Expected Obj, but got Unknown
		//IL_4f94: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f9b: Expected Obj, but got Unknown
		//IL_4fb9: Unknown result type (might be due to invalid IL or missing references)
		//IL_4fc0: Expected Obj, but got Unknown
		//IL_0da7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dae: Expected Obj, but got Unknown
		//IL_0bd6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bdd: Expected Obj, but got Unknown
		//IL_0bfb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c02: Expected Obj, but got Unknown
		//IL_690a: Unknown result type (might be due to invalid IL or missing references)
		//IL_6911: Expected Obj, but got Unknown
		//IL_695d: Unknown result type (might be due to invalid IL or missing references)
		//IL_6964: Expected Obj, but got Unknown
		//IL_6987: Unknown result type (might be due to invalid IL or missing references)
		//IL_698e: Expected Obj, but got Unknown
		//IL_69bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_69c2: Expected Obj, but got Unknown
		//IL_69e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_69e7: Expected Obj, but got Unknown
		//IL_67dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_67e3: Expected Obj, but got Unknown
		//IL_682f: Unknown result type (might be due to invalid IL or missing references)
		//IL_6836: Expected Obj, but got Unknown
		//IL_6859: Unknown result type (might be due to invalid IL or missing references)
		//IL_6860: Expected Obj, but got Unknown
		//IL_688d: Unknown result type (might be due to invalid IL or missing references)
		//IL_6894: Expected Obj, but got Unknown
		//IL_68b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_68b9: Expected Obj, but got Unknown
		//IL_327d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3284: Expected Obj, but got Unknown
		//IL_32a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_32a9: Expected Obj, but got Unknown
		//IL_2089: Unknown result type (might be due to invalid IL or missing references)
		//IL_2090: Expected Obj, but got Unknown
		//IL_20ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_20b5: Expected Obj, but got Unknown
		//IL_20d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_20da: Expected Obj, but got Unknown
		//IL_530f: Unknown result type (might be due to invalid IL or missing references)
		//IL_5316: Expected Obj, but got Unknown
		//IL_5334: Unknown result type (might be due to invalid IL or missing references)
		//IL_533b: Expected Obj, but got Unknown
		//IL_5292: Unknown result type (might be due to invalid IL or missing references)
		//IL_5299: Expected Obj, but got Unknown
		//IL_52b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_52be: Expected Obj, but got Unknown
		//IL_419b: Unknown result type (might be due to invalid IL or missing references)
		//IL_41a2: Expected Obj, but got Unknown
		//IL_41c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_41c7: Expected Obj, but got Unknown
		//IL_41e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_41ec: Expected Obj, but got Unknown
		//IL_4222: Unknown result type (might be due to invalid IL or missing references)
		//IL_4229: Expected Obj, but got Unknown
		//IL_4247: Unknown result type (might be due to invalid IL or missing references)
		//IL_424e: Expected Obj, but got Unknown
		//IL_426c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4273: Expected Obj, but got Unknown
		//IL_4291: Unknown result type (might be due to invalid IL or missing references)
		//IL_4298: Expected Obj, but got Unknown
		//IL_42b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_42bd: Expected Obj, but got Unknown
		//IL_4019: Unknown result type (might be due to invalid IL or missing references)
		//IL_4020: Expected Obj, but got Unknown
		//IL_403e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4045: Expected Obj, but got Unknown
		//IL_4063: Unknown result type (might be due to invalid IL or missing references)
		//IL_406a: Expected Obj, but got Unknown
		//IL_40a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_40a7: Expected Obj, but got Unknown
		//IL_40c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_40cc: Expected Obj, but got Unknown
		//IL_40ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_40f1: Expected Obj, but got Unknown
		//IL_410f: Unknown result type (might be due to invalid IL or missing references)
		//IL_4116: Expected Obj, but got Unknown
		//IL_4134: Unknown result type (might be due to invalid IL or missing references)
		//IL_413b: Expected Obj, but got Unknown
		//IL_24b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_24bb: Expected Obj, but got Unknown
		//IL_24d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_24e0: Expected Obj, but got Unknown
		//IL_62cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_62d4: Expected Obj, but got Unknown
		//IL_6320: Unknown result type (might be due to invalid IL or missing references)
		//IL_6327: Expected Obj, but got Unknown
		//IL_6345: Unknown result type (might be due to invalid IL or missing references)
		//IL_634c: Expected Obj, but got Unknown
		//IL_61fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_6204: Expected Obj, but got Unknown
		//IL_6250: Unknown result type (might be due to invalid IL or missing references)
		//IL_6257: Expected Obj, but got Unknown
		//IL_6275: Unknown result type (might be due to invalid IL or missing references)
		//IL_627c: Expected Obj, but got Unknown
		//IL_2cc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ccf: Expected Obj, but got Unknown
		//IL_2ced: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cf4: Expected Obj, but got Unknown
		//IL_6df0: Unknown result type (might be due to invalid IL or missing references)
		//IL_6df7: Expected Obj, but got Unknown
		//IL_28b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_28b7: Expected Obj, but got Unknown
		//IL_28d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_28dc: Expected Obj, but got Unknown
		//IL_2818: Unknown result type (might be due to invalid IL or missing references)
		//IL_281f: Expected Obj, but got Unknown
		//IL_283c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2843: Expected Obj, but got Unknown
		//IL_1b14: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b1b: Expected Obj, but got Unknown
		//IL_1b39: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b40: Expected Obj, but got Unknown
		//IL_76e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_76e8: Expected Obj, but got Unknown
		//IL_7709: Unknown result type (might be due to invalid IL or missing references)
		//IL_7710: Expected Obj, but got Unknown
		//IL_7731: Unknown result type (might be due to invalid IL or missing references)
		//IL_7738: Expected Obj, but got Unknown
		//IL_7759: Unknown result type (might be due to invalid IL or missing references)
		//IL_7760: Expected Obj, but got Unknown
		//IL_777e: Unknown result type (might be due to invalid IL or missing references)
		//IL_7785: Expected Obj, but got Unknown
		//IL_77a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_77aa: Expected Obj, but got Unknown
		//IL_77c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_77cf: Expected Obj, but got Unknown
		//IL_37b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_37b8: Expected Obj, but got Unknown
		//IL_37d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_37dd: Expected Obj, but got Unknown
		//IL_70a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_70a8: Expected Obj, but got Unknown
		//IL_70c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_70cd: Expected Obj, but got Unknown
		//IL_6f57: Unknown result type (might be due to invalid IL or missing references)
		//IL_6f5e: Expected Obj, but got Unknown
		//IL_6f7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_6f83: Expected Obj, but got Unknown
		//IL_6fa1: Unknown result type (might be due to invalid IL or missing references)
		//IL_6fa8: Expected Obj, but got Unknown
		//IL_6fc6: Unknown result type (might be due to invalid IL or missing references)
		//IL_6fcd: Expected Obj, but got Unknown
		//IL_6feb: Unknown result type (might be due to invalid IL or missing references)
		//IL_6ff2: Expected Obj, but got Unknown
		//IL_7010: Unknown result type (might be due to invalid IL or missing references)
		//IL_7017: Expected Obj, but got Unknown
		//IL_703a: Unknown result type (might be due to invalid IL or missing references)
		//IL_7041: Expected Obj, but got Unknown
		//IL_4918: Unknown result type (might be due to invalid IL or missing references)
		//IL_491f: Expected Obj, but got Unknown
		//IL_496b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4972: Expected Obj, but got Unknown
		//IL_4995: Unknown result type (might be due to invalid IL or missing references)
		//IL_499c: Expected Obj, but got Unknown
		//IL_49c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_49d0: Expected Obj, but got Unknown
		//IL_49ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_49f5: Expected Obj, but got Unknown
		//IL_47ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_47f1: Expected Obj, but got Unknown
		//IL_483d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4844: Expected Obj, but got Unknown
		//IL_4867: Unknown result type (might be due to invalid IL or missing references)
		//IL_486e: Expected Obj, but got Unknown
		//IL_489b: Unknown result type (might be due to invalid IL or missing references)
		//IL_48a2: Expected Obj, but got Unknown
		//IL_48c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_48c7: Expected Obj, but got Unknown
		//IL_1f23: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f2a: Expected Obj, but got Unknown
		//IL_1f48: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f4f: Expected Obj, but got Unknown
		//IL_51bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_51c2: Expected Obj, but got Unknown
		//IL_520e: Unknown result type (might be due to invalid IL or missing references)
		//IL_5215: Expected Obj, but got Unknown
		//IL_5110: Unknown result type (might be due to invalid IL or missing references)
		//IL_5117: Expected Obj, but got Unknown
		//IL_5163: Unknown result type (might be due to invalid IL or missing references)
		//IL_516a: Expected Obj, but got Unknown
		//IL_0ede: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee5: Expected Obj, but got Unknown
		//IL_0d0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d14: Expected Obj, but got Unknown
		//IL_0d32: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d39: Expected Obj, but got Unknown
		//IL_6b70: Unknown result type (might be due to invalid IL or missing references)
		//IL_6b77: Expected Obj, but got Unknown
		//IL_6bc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_6bca: Expected Obj, but got Unknown
		//IL_6bed: Unknown result type (might be due to invalid IL or missing references)
		//IL_6bf4: Expected Obj, but got Unknown
		//IL_6c21: Unknown result type (might be due to invalid IL or missing references)
		//IL_6c28: Expected Obj, but got Unknown
		//IL_6a67: Unknown result type (might be due to invalid IL or missing references)
		//IL_6a6e: Expected Obj, but got Unknown
		//IL_6aba: Unknown result type (might be due to invalid IL or missing references)
		//IL_6ac1: Expected Obj, but got Unknown
		//IL_6ae4: Unknown result type (might be due to invalid IL or missing references)
		//IL_6aeb: Expected Obj, but got Unknown
		//IL_6b18: Unknown result type (might be due to invalid IL or missing references)
		//IL_6b1f: Expected Obj, but got Unknown
		//IL_338e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3395: Expected Obj, but got Unknown
		//IL_33cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_33d2: Expected Obj, but got Unknown
		//IL_330f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3316: Expected Obj, but got Unknown
		//IL_3334: Unknown result type (might be due to invalid IL or missing references)
		//IL_333b: Expected Obj, but got Unknown
		//IL_215a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2161: Expected Obj, but got Unknown
		//IL_217f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2186: Expected Obj, but got Unknown
		//IL_21a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_21ab: Expected Obj, but got Unknown
		//IL_553d: Unknown result type (might be due to invalid IL or missing references)
		//IL_5544: Expected Obj, but got Unknown
		//IL_5562: Unknown result type (might be due to invalid IL or missing references)
		//IL_5569: Expected Obj, but got Unknown
		//IL_5587: Unknown result type (might be due to invalid IL or missing references)
		//IL_558e: Expected Obj, but got Unknown
		//IL_55c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_55cb: Expected Obj, but got Unknown
		//IL_55e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_55f0: Expected Obj, but got Unknown
		//IL_560e: Unknown result type (might be due to invalid IL or missing references)
		//IL_5615: Expected Obj, but got Unknown
		//IL_5633: Unknown result type (might be due to invalid IL or missing references)
		//IL_563a: Expected Obj, but got Unknown
		//IL_5658: Unknown result type (might be due to invalid IL or missing references)
		//IL_565f: Expected Obj, but got Unknown
		//IL_53bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_53c2: Expected Obj, but got Unknown
		//IL_53e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_53e7: Expected Obj, but got Unknown
		//IL_5405: Unknown result type (might be due to invalid IL or missing references)
		//IL_540c: Expected Obj, but got Unknown
		//IL_5442: Unknown result type (might be due to invalid IL or missing references)
		//IL_5449: Expected Obj, but got Unknown
		//IL_5467: Unknown result type (might be due to invalid IL or missing references)
		//IL_546e: Expected Obj, but got Unknown
		//IL_548c: Unknown result type (might be due to invalid IL or missing references)
		//IL_5493: Expected Obj, but got Unknown
		//IL_54b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_54b8: Expected Obj, but got Unknown
		//IL_54d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_54dd: Expected Obj, but got Unknown
		//IL_466d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4674: Expected Obj, but got Unknown
		//IL_4692: Unknown result type (might be due to invalid IL or missing references)
		//IL_4699: Expected Obj, but got Unknown
		//IL_46b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_46be: Expected Obj, but got Unknown
		//IL_46f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_46fb: Expected Obj, but got Unknown
		//IL_4719: Unknown result type (might be due to invalid IL or missing references)
		//IL_4720: Expected Obj, but got Unknown
		//IL_473e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4745: Expected Obj, but got Unknown
		//IL_4763: Unknown result type (might be due to invalid IL or missing references)
		//IL_476a: Expected Obj, but got Unknown
		//IL_44ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_44d5: Expected Obj, but got Unknown
		//IL_44f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_44fa: Expected Obj, but got Unknown
		//IL_4518: Unknown result type (might be due to invalid IL or missing references)
		//IL_451f: Expected Obj, but got Unknown
		//IL_4555: Unknown result type (might be due to invalid IL or missing references)
		//IL_455c: Expected Obj, but got Unknown
		//IL_457a: Unknown result type (might be due to invalid IL or missing references)
		//IL_4581: Expected Obj, but got Unknown
		//IL_459f: Unknown result type (might be due to invalid IL or missing references)
		//IL_45a6: Expected Obj, but got Unknown
		//IL_45c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_45cb: Expected Obj, but got Unknown
		//IL_45e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_45f0: Expected Obj, but got Unknown
		//IL_434c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4353: Expected Obj, but got Unknown
		//IL_4371: Unknown result type (might be due to invalid IL or missing references)
		//IL_4378: Expected Obj, but got Unknown
		//IL_4396: Unknown result type (might be due to invalid IL or missing references)
		//IL_439d: Expected Obj, but got Unknown
		//IL_43d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_43da: Expected Obj, but got Unknown
		//IL_43f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_43ff: Expected Obj, but got Unknown
		//IL_441d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4424: Expected Obj, but got Unknown
		//IL_4442: Unknown result type (might be due to invalid IL or missing references)
		//IL_4449: Expected Obj, but got Unknown
		//IL_4467: Unknown result type (might be due to invalid IL or missing references)
		//IL_446e: Expected Obj, but got Unknown
		//IL_254e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2555: Expected Obj, but got Unknown
		//IL_2573: Unknown result type (might be due to invalid IL or missing references)
		//IL_257a: Expected Obj, but got Unknown
		//IL_6477: Unknown result type (might be due to invalid IL or missing references)
		//IL_647e: Expected Obj, but got Unknown
		//IL_64ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_64d1: Expected Obj, but got Unknown
		//IL_63cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_63d3: Expected Obj, but got Unknown
		//IL_641f: Unknown result type (might be due to invalid IL or missing references)
		//IL_6426: Expected Obj, but got Unknown
		//IL_2d5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d61: Expected Obj, but got Unknown
		//IL_747c: Unknown result type (might be due to invalid IL or missing references)
		//IL_7483: Expected Obj, but got Unknown
		//IL_74a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_74ad: Expected Obj, but got Unknown
		//IL_74da: Unknown result type (might be due to invalid IL or missing references)
		//IL_74e1: Expected Obj, but got Unknown
		//IL_29bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_29c4: Expected Obj, but got Unknown
		//IL_29e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_29e9: Expected Obj, but got Unknown
		//IL_2925: Unknown result type (might be due to invalid IL or missing references)
		//IL_292c: Expected Obj, but got Unknown
		//IL_2949: Unknown result type (might be due to invalid IL or missing references)
		//IL_2950: Expected Obj, but got Unknown
		//IL_784b: Unknown result type (might be due to invalid IL or missing references)
		//IL_7852: Expected Obj, but got Unknown
		//IL_7870: Unknown result type (might be due to invalid IL or missing references)
		//IL_7877: Expected Obj, but got Unknown
		//IL_7800: Unknown result type (might be due to invalid IL or missing references)
		//IL_7807: Expected Obj, but got Unknown
		//IL_7824: Unknown result type (might be due to invalid IL or missing references)
		//IL_782b: Expected Obj, but got Unknown
		//IL_3848: Unknown result type (might be due to invalid IL or missing references)
		//IL_384f: Expected Obj, but got Unknown
		//IL_386d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3874: Expected Obj, but got Unknown
		//IL_4ba3: Unknown result type (might be due to invalid IL or missing references)
		//IL_4baa: Expected Obj, but got Unknown
		//IL_4bf6: Unknown result type (might be due to invalid IL or missing references)
		//IL_4bfd: Expected Obj, but got Unknown
		//IL_4c20: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c27: Expected Obj, but got Unknown
		//IL_4c54: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c5b: Expected Obj, but got Unknown
		//IL_4c79: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c80: Expected Obj, but got Unknown
		//IL_4a75: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a7c: Expected Obj, but got Unknown
		//IL_4ac8: Unknown result type (might be due to invalid IL or missing references)
		//IL_4acf: Expected Obj, but got Unknown
		//IL_4af2: Unknown result type (might be due to invalid IL or missing references)
		//IL_4af9: Expected Obj, but got Unknown
		//IL_4b26: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b2d: Expected Obj, but got Unknown
		//IL_4b4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b52: Expected Obj, but got Unknown
		//IL_1015: Unknown result type (might be due to invalid IL or missing references)
		//IL_101c: Expected Obj, but got Unknown
		//IL_0e44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4b: Expected Obj, but got Unknown
		//IL_0e69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e70: Expected Obj, but got Unknown
		//IL_222b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2232: Expected Obj, but got Unknown
		//IL_2250: Unknown result type (might be due to invalid IL or missing references)
		//IL_2257: Expected Obj, but got Unknown
		//IL_2275: Unknown result type (might be due to invalid IL or missing references)
		//IL_227c: Expected Obj, but got Unknown
		//IL_5a0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a16: Expected Obj, but got Unknown
		//IL_5a34: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a3b: Expected Obj, but got Unknown
		//IL_5a59: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a60: Expected Obj, but got Unknown
		//IL_5a96: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a9d: Expected Obj, but got Unknown
		//IL_5abb: Unknown result type (might be due to invalid IL or missing references)
		//IL_5ac2: Expected Obj, but got Unknown
		//IL_5ae0: Unknown result type (might be due to invalid IL or missing references)
		//IL_5ae7: Expected Obj, but got Unknown
		//IL_5b05: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b0c: Expected Obj, but got Unknown
		//IL_5870: Unknown result type (might be due to invalid IL or missing references)
		//IL_5877: Expected Obj, but got Unknown
		//IL_5895: Unknown result type (might be due to invalid IL or missing references)
		//IL_589c: Expected Obj, but got Unknown
		//IL_58ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_58c1: Expected Obj, but got Unknown
		//IL_58f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_58fe: Expected Obj, but got Unknown
		//IL_591c: Unknown result type (might be due to invalid IL or missing references)
		//IL_5923: Expected Obj, but got Unknown
		//IL_5941: Unknown result type (might be due to invalid IL or missing references)
		//IL_5948: Expected Obj, but got Unknown
		//IL_5966: Unknown result type (might be due to invalid IL or missing references)
		//IL_596d: Expected Obj, but got Unknown
		//IL_598b: Unknown result type (might be due to invalid IL or missing references)
		//IL_5992: Expected Obj, but got Unknown
		//IL_56ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_56f5: Expected Obj, but got Unknown
		//IL_5713: Unknown result type (might be due to invalid IL or missing references)
		//IL_571a: Expected Obj, but got Unknown
		//IL_5738: Unknown result type (might be due to invalid IL or missing references)
		//IL_573f: Expected Obj, but got Unknown
		//IL_5775: Unknown result type (might be due to invalid IL or missing references)
		//IL_577c: Expected Obj, but got Unknown
		//IL_579a: Unknown result type (might be due to invalid IL or missing references)
		//IL_57a1: Expected Obj, but got Unknown
		//IL_57bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_57c6: Expected Obj, but got Unknown
		//IL_57e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_57eb: Expected Obj, but got Unknown
		//IL_5809: Unknown result type (might be due to invalid IL or missing references)
		//IL_5810: Expected Obj, but got Unknown
		//IL_2dc7: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dce: Expected Obj, but got Unknown
		//IL_2dec: Unknown result type (might be due to invalid IL or missing references)
		//IL_2df3: Expected Obj, but got Unknown
		//IL_6e44: Unknown result type (might be due to invalid IL or missing references)
		//IL_6e4b: Expected Obj, but got Unknown
		//IL_6e69: Unknown result type (might be due to invalid IL or missing references)
		//IL_6e70: Expected Obj, but got Unknown
		//IL_2ac7: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ace: Expected Obj, but got Unknown
		//IL_2aec: Unknown result type (might be due to invalid IL or missing references)
		//IL_2af3: Expected Obj, but got Unknown
		//IL_2a32: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a39: Expected Obj, but got Unknown
		//IL_2a56: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a5d: Expected Obj, but got Unknown
		//IL_38dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_38e4: Expected Obj, but got Unknown
		//IL_3902: Unknown result type (might be due to invalid IL or missing references)
		//IL_3909: Expected Obj, but got Unknown
		//IL_4e09: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e10: Expected Obj, but got Unknown
		//IL_4e5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e63: Expected Obj, but got Unknown
		//IL_4e86: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e8d: Expected Obj, but got Unknown
		//IL_4eba: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ec1: Expected Obj, but got Unknown
		//IL_4d00: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d07: Expected Obj, but got Unknown
		//IL_4d53: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d5a: Expected Obj, but got Unknown
		//IL_4d7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d84: Expected Obj, but got Unknown
		//IL_4db1: Unknown result type (might be due to invalid IL or missing references)
		//IL_4db8: Expected Obj, but got Unknown
		//IL_114c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1153: Expected Obj, but got Unknown
		//IL_0f7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f82: Expected Obj, but got Unknown
		//IL_0fa0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa7: Expected Obj, but got Unknown
		//IL_5b7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b81: Expected Obj, but got Unknown
		//IL_5b9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_5ba6: Expected Obj, but got Unknown
		//IL_5bc4: Unknown result type (might be due to invalid IL or missing references)
		//IL_5bcb: Expected Obj, but got Unknown
		//IL_5c01: Unknown result type (might be due to invalid IL or missing references)
		//IL_5c08: Expected Obj, but got Unknown
		//IL_5c26: Unknown result type (might be due to invalid IL or missing references)
		//IL_5c2d: Expected Obj, but got Unknown
		//IL_5c4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_5c52: Expected Obj, but got Unknown
		//IL_5c70: Unknown result type (might be due to invalid IL or missing references)
		//IL_5c77: Expected Obj, but got Unknown
		//IL_5c95: Unknown result type (might be due to invalid IL or missing references)
		//IL_5c9c: Expected Obj, but got Unknown
		//IL_2e59: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e60: Expected Obj, but got Unknown
		//IL_2e7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e85: Expected Obj, but got Unknown
		//IL_2b5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b63: Expected Obj, but got Unknown
		//IL_2b81: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b88: Expected Obj, but got Unknown
		//IL_3977: Unknown result type (might be due to invalid IL or missing references)
		//IL_397e: Expected Obj, but got Unknown
		//IL_399c: Unknown result type (might be due to invalid IL or missing references)
		//IL_39a3: Expected Obj, but got Unknown
		//IL_1283: Unknown result type (might be due to invalid IL or missing references)
		//IL_128a: Expected Obj, but got Unknown
		//IL_10b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b9: Expected Obj, but got Unknown
		//IL_10d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_10de: Expected Obj, but got Unknown
		//IL_5d19: Unknown result type (might be due to invalid IL or missing references)
		//IL_5d20: Expected Obj, but got Unknown
		//IL_5d3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_5d45: Expected Obj, but got Unknown
		//IL_5d63: Unknown result type (might be due to invalid IL or missing references)
		//IL_5d6a: Expected Obj, but got Unknown
		//IL_5da0: Unknown result type (might be due to invalid IL or missing references)
		//IL_5da7: Expected Obj, but got Unknown
		//IL_5dc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_5dcc: Expected Obj, but got Unknown
		//IL_5dea: Unknown result type (might be due to invalid IL or missing references)
		//IL_5df1: Expected Obj, but got Unknown
		//IL_5e0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_5e16: Expected Obj, but got Unknown
		//IL_5e34: Unknown result type (might be due to invalid IL or missing references)
		//IL_5e3b: Expected Obj, but got Unknown
		//IL_2eeb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ef2: Expected Obj, but got Unknown
		//IL_2f10: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f17: Expected Obj, but got Unknown
		//IL_3a11: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a18: Expected Obj, but got Unknown
		//IL_3a36: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a3d: Expected Obj, but got Unknown
		//IL_13ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_13c1: Expected Obj, but got Unknown
		//IL_11e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_11f0: Expected Obj, but got Unknown
		//IL_120e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1215: Expected Obj, but got Unknown
		//IL_2f7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f84: Expected Obj, but got Unknown
		//IL_2fa2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fa9: Expected Obj, but got Unknown
		//IL_3aab: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ab2: Expected Obj, but got Unknown
		//IL_3ad0: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ad7: Expected Obj, but got Unknown
		//IL_14f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_14f8: Expected Obj, but got Unknown
		//IL_1320: Unknown result type (might be due to invalid IL or missing references)
		//IL_1327: Expected Obj, but got Unknown
		//IL_1345: Unknown result type (might be due to invalid IL or missing references)
		//IL_134c: Expected Obj, but got Unknown
		//IL_604c: Unknown result type (might be due to invalid IL or missing references)
		//IL_6053: Expected Obj, but got Unknown
		//IL_6071: Unknown result type (might be due to invalid IL or missing references)
		//IL_6078: Expected Obj, but got Unknown
		//IL_6096: Unknown result type (might be due to invalid IL or missing references)
		//IL_609d: Expected Obj, but got Unknown
		//IL_60d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_60da: Expected Obj, but got Unknown
		//IL_60f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_60ff: Expected Obj, but got Unknown
		//IL_611d: Unknown result type (might be due to invalid IL or missing references)
		//IL_6124: Expected Obj, but got Unknown
		//IL_6142: Unknown result type (might be due to invalid IL or missing references)
		//IL_6149: Expected Obj, but got Unknown
		//IL_6167: Unknown result type (might be due to invalid IL or missing references)
		//IL_616e: Expected Obj, but got Unknown
		//IL_5eca: Unknown result type (might be due to invalid IL or missing references)
		//IL_5ed1: Expected Obj, but got Unknown
		//IL_5eef: Unknown result type (might be due to invalid IL or missing references)
		//IL_5ef6: Expected Obj, but got Unknown
		//IL_5f14: Unknown result type (might be due to invalid IL or missing references)
		//IL_5f1b: Expected Obj, but got Unknown
		//IL_5f51: Unknown result type (might be due to invalid IL or missing references)
		//IL_5f58: Expected Obj, but got Unknown
		//IL_5f76: Unknown result type (might be due to invalid IL or missing references)
		//IL_5f7d: Expected Obj, but got Unknown
		//IL_5f9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_5fa2: Expected Obj, but got Unknown
		//IL_5fc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_5fc7: Expected Obj, but got Unknown
		//IL_5fe5: Unknown result type (might be due to invalid IL or missing references)
		//IL_5fec: Expected Obj, but got Unknown
		//IL_300f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3016: Expected Obj, but got Unknown
		//IL_3b45: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b4c: Expected Obj, but got Unknown
		//IL_3b6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b71: Expected Obj, but got Unknown
		//IL_1457: Unknown result type (might be due to invalid IL or missing references)
		//IL_145e: Expected Obj, but got Unknown
		//IL_147c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1483: Expected Obj, but got Unknown
		//IL_307c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3083: Expected Obj, but got Unknown
		//IL_3bdf: Unknown result type (might be due to invalid IL or missing references)
		//IL_3be6: Expected Obj, but got Unknown
		//IL_3c04: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c0b: Expected Obj, but got Unknown
		//IL_170e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1715: Expected Obj, but got Unknown
		//IL_1699: Unknown result type (might be due to invalid IL or missing references)
		//IL_16a0: Expected Obj, but got Unknown
		//IL_163a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1641: Expected Obj, but got Unknown
		//IL_158e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1595: Expected Obj, but got Unknown
		//IL_15b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_15ba: Expected Obj, but got Unknown
		//IL_30ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_30f3: Expected Obj, but got Unknown
		//IL_3c79: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c80: Expected Obj, but got Unknown
		//IL_3c9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ca5: Expected Obj, but got Unknown
		//IL_3d13: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d1a: Expected Obj, but got Unknown
		//IL_3d38: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d3f: Expected Obj, but got Unknown
		//IL_3dad: Unknown result type (might be due to invalid IL or missing references)
		//IL_3db4: Expected Obj, but got Unknown
		//IL_3dd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_3dd9: Expected Obj, but got Unknown
		//IL_3e47: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e4e: Expected Obj, but got Unknown
		//IL_3e6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e73: Expected Obj, but got Unknown
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
		DataSet dataSet = new DataSet();
		sqlDataAdapter.SelectCommand = new SqlCommand();
		sqlDataAdapter.SelectCommand.CommandText = strReportSql;
		sqlCommand.CommandText = "SELECT Company_Profile.code, business_name, nature_business, rod_code, phone, email, Province.name, City.name, street, zip_code, last_name, first_name, middle_name, suffix, tin, sss, philhealth, pagibig, admin_signatory, admin_title, paymaster_signatory, paymaster_title, taxpayer_type, bir_form_signatory, bir_form_title FROM Company_Profile INNER JOIN Province ON Company_Profile.province = Province.code INNER JOIN City ON Company_Profile.city = City.code";
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			strBusinessName = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1)));
			strBusinessNature = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2)));
			strBusinessAddress = Strings.Trim(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(8))) + " " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(7))) + ", " + Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(6))));
			strOwnerLastName = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(10)));
			strOwnerFirstName = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(11)));
			strOwnerMiddleName = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(12)));
			strOwnerSuffix = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(13)));
			strOwnerRDOCode = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3)));
			strOwnerZIPCode = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(9)));
			strOwnerTIN = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(14)));
			strOwnerSSSNo = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(15)));
			strOwnerPhilhealthNo = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(16)));
			strOwnerPagibigNo = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(17)));
			strAdminSignatory = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(18)));
			strAdminTitle = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(19)));
			strPaymasterSignatory = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(20)));
			strPaymasterTitle = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(21)));
			strTaxPayerType = Conversions.ToString(sqlDataReader.GetValue(22));
			strBIRSignatory = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(23)));
			strBIRTitle = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(24)));
		}
		else
		{
			strBusinessName = "";
			strBusinessAddress = "";
			strOwnerLastName = "";
			strOwnerFirstName = "";
			strOwnerMiddleName = "";
			strOwnerSuffix = "";
		}
		sqlDataReader.Close();
		sqlCommand.CommandText = "SELECT dole_header, dole_sender_name, dole_sender_address, dole_sender_position, dole_sender_number FROM Company_Report_Display WHERE code = 1";
		sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			strDoleHeader = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0)));
			strDoleName = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1)));
			strDoleAddress = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2)));
			strDolePosition = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3)));
			strDoleNumber = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4)));
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		if (blnNeedRunSQL)
		{
			sqlDataAdapter.SelectCommand.Connection = sqlConnection;
			sqlConnection.Open();
			if (decimal.Compare(dblReportArrayNumber, 0m) > 0)
			{
				int num = Convert.ToInt32(dblReportArrayNumber);
				for (int i = 0; i <= num; i = checked(i + 1))
				{
					sqlDataAdapter.SelectCommand.CommandText = strReportArraySql[i];
					sqlDataAdapter.SelectCommand.ExecuteNonQuery();
					sqlDataAdapter.Fill(dataSet, strReportArrayTable[i]);
				}
			}
			else
			{
				sqlDataAdapter.SelectCommand.ExecuteNonQuery();
				sqlDataAdapter.Fill(dataSet, strReportTable);
			}
			sqlConnection.Close();
		}
		switch (strReportForm)
		{
		case "frmRPAdjustment":
			if (Operators.CompareString(strReportType, "SUMMARY", TextCompare: false) == 0)
			{
				crpAdjustmentSummary crpAdjustmentSummary2 = new crpAdjustmentSummary();
				Section val = ((ReportDocument)crpAdjustmentSummary2).ReportDefinition.Sections["Section2"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpAdjustmentSummary2).SetDataSource(dataSet);
				crpViewer.ReportSource = crpAdjustmentSummary2;
			}
			else
			{
				crpAdjustmentDetail crpAdjustmentDetail2 = new crpAdjustmentDetail();
				Section val = ((ReportDocument)crpAdjustmentDetail2).ReportDefinition.Sections["Section2"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpAdjustmentDetail2).SetDataSource(dataSet);
				crpViewer.ReportSource = crpAdjustmentDetail2;
			}
			break;
		case "frmRPAlphalist":
			if (Operators.CompareString(strReportType, "7.1", TextCompare: false) == 0)
			{
				crpIncomeTaxAnnual71Short crpIncomeTaxAnnual71Short2 = new crpIncomeTaxAnnual71Short();
				Section val = ((ReportDocument)crpIncomeTaxAnnual71Short2).ReportDefinition.Sections["Section1"];
				TextObject val2 = (TextObject)val.ReportObjects["txtEmployer"];
				string left = strTaxPayerType;
				if (Operators.CompareString(left, "I", TextCompare: false) != 0)
				{
					if (Operators.CompareString(left, "N", TextCompare: false) == 0)
					{
						val2.Text = strBusinessName;
					}
				}
				else
				{
					val2.Text = strOwnerFirstName + " " + strOwnerMiddleName + " " + strOwnerLastName + " " + strOwnerSuffix;
				}
				val2 = (TextObject)val.ReportObjects["txtEmployerTin"];
				val2.Text = strOwnerTIN;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpIncomeTaxAnnual71Short2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpIncomeTaxAnnual71Short2;
			}
			else if (Operators.CompareString(strReportType, "7.3", TextCompare: false) == 0)
			{
				crpIncomeTaxAnnual73Short crpIncomeTaxAnnual73Short2 = new crpIncomeTaxAnnual73Short();
				Section val = ((ReportDocument)crpIncomeTaxAnnual73Short2).ReportDefinition.Sections["Section1"];
				TextObject val2 = (TextObject)val.ReportObjects["txtEmployer"];
				string left2 = strTaxPayerType;
				if (Operators.CompareString(left2, "I", TextCompare: false) != 0)
				{
					if (Operators.CompareString(left2, "N", TextCompare: false) == 0)
					{
						val2.Text = strBusinessName;
					}
				}
				else
				{
					val2.Text = strOwnerFirstName + " " + strOwnerMiddleName + " " + strOwnerLastName + " " + strOwnerSuffix;
				}
				val2 = (TextObject)val.ReportObjects["txtEmployerTin"];
				val2.Text = strOwnerTIN;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpIncomeTaxAnnual73Short2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpIncomeTaxAnnual73Short2;
			}
			else if (Operators.CompareString(strReportType, "7.4Left", TextCompare: false) == 0)
			{
				crpIncomeTaxAnnual74Left crpIncomeTaxAnnual74Left2 = new crpIncomeTaxAnnual74Left();
				Section val = ((ReportDocument)crpIncomeTaxAnnual74Left2).ReportDefinition.Sections["Section1"];
				TextObject val2 = (TextObject)val.ReportObjects["txtEmployer"];
				string left3 = strTaxPayerType;
				if (Operators.CompareString(left3, "I", TextCompare: false) != 0)
				{
					if (Operators.CompareString(left3, "N", TextCompare: false) == 0)
					{
						val2.Text = strBusinessName;
					}
				}
				else
				{
					val2.Text = strOwnerFirstName + " " + strOwnerMiddleName + " " + strOwnerLastName + " " + strOwnerSuffix;
				}
				val2 = (TextObject)val.ReportObjects["txtEmployerTin"];
				val2.Text = strOwnerTIN;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpIncomeTaxAnnual74Left2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpIncomeTaxAnnual74Left2;
			}
			else if (Operators.CompareString(strReportType, "7.4Right", TextCompare: false) == 0)
			{
				crpIncomeTaxAnnual74Right crpIncomeTaxAnnual74Right2 = new crpIncomeTaxAnnual74Right();
				Section val = ((ReportDocument)crpIncomeTaxAnnual74Right2).ReportDefinition.Sections["Section1"];
				TextObject val2 = (TextObject)val.ReportObjects["txtEmployer"];
				string left4 = strTaxPayerType;
				if (Operators.CompareString(left4, "I", TextCompare: false) != 0)
				{
					if (Operators.CompareString(left4, "N", TextCompare: false) == 0)
					{
						val2.Text = strBusinessName;
					}
				}
				else
				{
					val2.Text = strOwnerFirstName + " " + strOwnerMiddleName + " " + strOwnerLastName + " " + strOwnerSuffix;
				}
				val2 = (TextObject)val.ReportObjects["txtEmployerTin"];
				val2.Text = strOwnerTIN;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpIncomeTaxAnnual74Right2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpIncomeTaxAnnual74Right2;
			}
			else if (Operators.CompareString(strReportType, "7.5Left", TextCompare: false) == 0)
			{
				crpIncomeTaxAnnual75Left crpIncomeTaxAnnual75Left2 = new crpIncomeTaxAnnual75Left();
				Section val = ((ReportDocument)crpIncomeTaxAnnual75Left2).ReportDefinition.Sections["Section1"];
				TextObject val2 = (TextObject)val.ReportObjects["txtEmployer"];
				string left5 = strTaxPayerType;
				if (Operators.CompareString(left5, "I", TextCompare: false) != 0)
				{
					if (Operators.CompareString(left5, "N", TextCompare: false) == 0)
					{
						val2.Text = strBusinessName;
					}
				}
				else
				{
					val2.Text = strOwnerFirstName + " " + strOwnerMiddleName + " " + strOwnerLastName + " " + strOwnerSuffix;
				}
				val2 = (TextObject)val.ReportObjects["txtEmployerTin"];
				val2.Text = strOwnerTIN;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpIncomeTaxAnnual75Left2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpIncomeTaxAnnual75Left2;
			}
			else if (Operators.CompareString(strReportType, "7.5Right", TextCompare: false) == 0)
			{
				crpIncomeTaxAnnual75Right crpIncomeTaxAnnual75Right2 = new crpIncomeTaxAnnual75Right();
				Section val = ((ReportDocument)crpIncomeTaxAnnual75Right2).ReportDefinition.Sections["Section1"];
				TextObject val2 = (TextObject)val.ReportObjects["txtEmployer"];
				string left6 = strTaxPayerType;
				if (Operators.CompareString(left6, "I", TextCompare: false) != 0)
				{
					if (Operators.CompareString(left6, "N", TextCompare: false) == 0)
					{
						val2.Text = strBusinessName;
					}
				}
				else
				{
					val2.Text = strOwnerFirstName + " " + strOwnerMiddleName + " " + strOwnerLastName + " " + strOwnerSuffix;
				}
				val2 = (TextObject)val.ReportObjects["txtEmployerTin"];
				val2.Text = strOwnerTIN;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpIncomeTaxAnnual75Right2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpIncomeTaxAnnual75Right2;
			}
			else if (Operators.CompareString(strReportType, "1Left", TextCompare: false) == 0)
			{
				crpIncomeTaxAnnual1Left crpIncomeTaxAnnual1Left2 = new crpIncomeTaxAnnual1Left();
				Section val = ((ReportDocument)crpIncomeTaxAnnual1Left2).ReportDefinition.Sections["Section1"];
				TextObject val2 = (TextObject)val.ReportObjects["txtEmployer"];
				string left7 = strTaxPayerType;
				if (Operators.CompareString(left7, "I", TextCompare: false) != 0)
				{
					if (Operators.CompareString(left7, "N", TextCompare: false) == 0)
					{
						val2.Text = strBusinessName;
					}
				}
				else
				{
					val2.Text = strOwnerFirstName + " " + strOwnerMiddleName + " " + strOwnerLastName + " " + strOwnerSuffix;
				}
				val2 = (TextObject)val.ReportObjects["txtEmployerTin"];
				val2.Text = strOwnerTIN;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpIncomeTaxAnnual1Left2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpIncomeTaxAnnual1Left2;
			}
			else if (Operators.CompareString(strReportType, "1Right", TextCompare: false) == 0)
			{
				crpIncomeTaxAnnual1Right crpIncomeTaxAnnual1Right2 = new crpIncomeTaxAnnual1Right();
				Section val = ((ReportDocument)crpIncomeTaxAnnual1Right2).ReportDefinition.Sections["Section1"];
				TextObject val2 = (TextObject)val.ReportObjects["txtEmployer"];
				string left8 = strTaxPayerType;
				if (Operators.CompareString(left8, "I", TextCompare: false) != 0)
				{
					if (Operators.CompareString(left8, "N", TextCompare: false) == 0)
					{
						val2.Text = strBusinessName;
					}
				}
				else
				{
					val2.Text = strOwnerFirstName + " " + strOwnerMiddleName + " " + strOwnerLastName + " " + strOwnerSuffix;
				}
				val2 = (TextObject)val.ReportObjects["txtEmployerTin"];
				val2.Text = strOwnerTIN;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpIncomeTaxAnnual1Right2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpIncomeTaxAnnual1Right2;
			}
			else if (Operators.CompareString(strReportType, "2Left", TextCompare: false) == 0)
			{
				crpIncomeTaxAnnual2Left crpIncomeTaxAnnual2Left2 = new crpIncomeTaxAnnual2Left();
				Section val = ((ReportDocument)crpIncomeTaxAnnual2Left2).ReportDefinition.Sections["Section1"];
				TextObject val2 = (TextObject)val.ReportObjects["txtEmployer"];
				string left9 = strTaxPayerType;
				if (Operators.CompareString(left9, "I", TextCompare: false) != 0)
				{
					if (Operators.CompareString(left9, "N", TextCompare: false) == 0)
					{
						val2.Text = strBusinessName;
					}
				}
				else
				{
					val2.Text = strOwnerFirstName + " " + strOwnerMiddleName + " " + strOwnerLastName + " " + strOwnerSuffix;
				}
				val2 = (TextObject)val.ReportObjects["txtEmployerTin"];
				val2.Text = strOwnerTIN;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpIncomeTaxAnnual2Left2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpIncomeTaxAnnual2Left2;
			}
			else if (Operators.CompareString(strReportType, "2Right", TextCompare: false) == 0)
			{
				crpIncomeTaxAnnual2Right crpIncomeTaxAnnual2Right2 = new crpIncomeTaxAnnual2Right();
				Section val = ((ReportDocument)crpIncomeTaxAnnual2Right2).ReportDefinition.Sections["Section1"];
				TextObject val2 = (TextObject)val.ReportObjects["txtEmployer"];
				string left10 = strTaxPayerType;
				if (Operators.CompareString(left10, "I", TextCompare: false) != 0)
				{
					if (Operators.CompareString(left10, "N", TextCompare: false) == 0)
					{
						val2.Text = strBusinessName;
					}
				}
				else
				{
					val2.Text = strOwnerFirstName + " " + strOwnerMiddleName + " " + strOwnerLastName + " " + strOwnerSuffix;
				}
				val2 = (TextObject)val.ReportObjects["txtEmployerTin"];
				val2.Text = strOwnerTIN;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpIncomeTaxAnnual2Right2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpIncomeTaxAnnual2Right2;
			}
			else if (Operators.CompareString(strReportType, "Annex", TextCompare: false) == 0)
			{
				if (Operators.CompareString(modVariable.strShareCompanyConnectionName, "Astron", TextCompare: false) == 0)
				{
					crpAnnexF crpAnnexF2 = new crpAnnexF();
					Section val = ((ReportDocument)crpAnnexF2).ReportDefinition.Sections["Section4"];
					TextObject val2 = (TextObject)val.ReportObjects["txtIndividual"];
					val2.Text = strBIRSignatory;
					((ReportDocument)crpAnnexF2).SetDataSource(myPublicDS);
					crpViewer.ReportSource = crpAnnexF2;
				}
				else
				{
					crpAnnexFNoLimit crpAnnexFNoLimit2 = new crpAnnexFNoLimit();
					Section val = ((ReportDocument)crpAnnexFNoLimit2).ReportDefinition.Sections["Section4"];
					TextObject val2 = (TextObject)val.ReportObjects["txtIndividual"];
					val2.Text = strBIRSignatory;
					((ReportDocument)crpAnnexFNoLimit2).SetDataSource(myPublicDS);
					crpViewer.ReportSource = crpAnnexFNoLimit2;
				}
			}
			else if (Operators.CompareString(strReportType, "2316 List", TextCompare: false) == 0)
			{
				crpSummary2316 crpSummary2317 = new crpSummary2316();
				Section val = ((ReportDocument)crpSummary2317).ReportDefinition.Sections["Section1"];
				TextObject val2 = (TextObject)val.ReportObjects["txtSubTitle"];
				val2.Text = "For Year " + strReportSubTitle;
				((ReportDocument)crpSummary2317).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpSummary2317;
			}
			break;
		case "frmRPAlphalistPD851":
		{
			crpPD851 crpPD852 = new crpPD851();
			Section val = ((ReportDocument)crpPD852).ReportDefinition.Sections["Section1"];
			TextObject val2 = (TextObject)val.ReportObjects["txtYear"];
			val2.Text = Conversions.ToString(intPD851Year);
			val2 = (TextObject)val.ReportObjects["txtBusinessName"];
			val2.Text = Strings.UCase(strBusinessName);
			val2 = (TextObject)val.ReportObjects["txtAddress"];
			val2.Text = Strings.UCase(strBusinessAddress);
			val2 = (TextObject)val.ReportObjects["txtLineBusiness"];
			val2.Text = Strings.UCase(strBusinessNature);
			val2 = (TextObject)val.ReportObjects["txtHeader"];
			val2.Text = strDoleHeader;
			val2 = (TextObject)val.ReportObjects["txtName"];
			val2.Text = strDoleName;
			val2 = (TextObject)val.ReportObjects["txtNameAddress"];
			val2.Text = strDoleAddress;
			val2 = (TextObject)val.ReportObjects["txtNumber"];
			val2.Text = strDoleNumber;
			val2 = (TextObject)val.ReportObjects["txtSignatoree"];
			val2.Text = strDoleName;
			val2 = (TextObject)val.ReportObjects["txtPosition"];
			val2.Text = strDolePosition;
			val2 = (TextObject)val.ReportObjects["txtTotalEmployee"];
			val2.Text = Conversions.ToString(intPD851TotalEmployee);
			val2 = (TextObject)val.ReportObjects["txtTotalEmployeeReceived"];
			val2.Text = Conversions.ToString(intPD851TotalEmployeeReceived);
			val2 = (TextObject)val.ReportObjects["txt13thMonthPay"];
			val2.Text = Strings.Format(decPD85113thMonthPay, "#,##0.00");
			crpViewer.ReportSource = crpPD852;
			break;
		}
		case "frmRPAttendance":
			if ((Operators.CompareString(strReportType, "ALL EMPLOYEE SUMMARY", TextCompare: false) == 0) | (Operators.CompareString(strReportType, "EMPLOYEE SUMMARY", TextCompare: false) == 0))
			{
				crpRPAttendanceAllSummary crpRPAttendanceAllSummary2 = new crpRPAttendanceAllSummary();
				Section val = ((ReportDocument)crpRPAttendanceAllSummary2).ReportDefinition.Sections["Section1"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPAttendanceAllSummary2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpRPAttendanceAllSummary2;
			}
			else if (Operators.CompareString(strReportType, "DATE SUMMARY", TextCompare: false) == 0)
			{
				crpRPAttendanceDateSummary crpRPAttendanceDateSummary2 = new crpRPAttendanceDateSummary();
				Section val = ((ReportDocument)crpRPAttendanceDateSummary2).ReportDefinition.Sections["Section1"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPAttendanceDateSummary2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpRPAttendanceDateSummary2;
			}
			else if (Operators.CompareString(strReportType, "EMPLOYEE DETAIL", TextCompare: false) == 0)
			{
				crpRPAttendanceIndividualDetail crpRPAttendanceIndividualDetail2 = new crpRPAttendanceIndividualDetail();
				Section val = ((ReportDocument)crpRPAttendanceIndividualDetail2).ReportDefinition.Sections["Section1"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPAttendanceIndividualDetail2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpRPAttendanceIndividualDetail2;
			}
			break;
		case "frmRPBasicSalary":
		{
			crpRPBasicSalarySortEmployee crpRPBasicSalarySortEmployee2 = new crpRPBasicSalarySortEmployee();
			crpRPBasicSalarySortDepartment crpRPBasicSalarySortDepartment2 = new crpRPBasicSalarySortDepartment();
			if (Operators.CompareString(strReportType, "EMPLOYEE", TextCompare: false) == 0)
			{
				Section val = ((ReportDocument)crpRPBasicSalarySortEmployee2).ReportDefinition.Sections["Section1"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPBasicSalarySortEmployee2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpRPBasicSalarySortEmployee2;
			}
			else
			{
				Section val = ((ReportDocument)crpRPBasicSalarySortDepartment2).ReportDefinition.Sections["Section1"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPBasicSalarySortDepartment2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpRPBasicSalarySortDepartment2;
			}
			break;
		}
		case "frmRPBenefitOFC":
		{
			crpRPBenefitCompensation crpRPBenefitCompensation2 = new crpRPBenefitCompensation();
			Section val = ((ReportDocument)crpRPBenefitCompensation2).ReportDefinition.Sections["Section2"];
			TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
			val2.Text = strBusinessName;
			val2 = (TextObject)val.ReportObjects["txtTitle"];
			val2.Text = strReportTitle;
			val2 = (TextObject)val.ReportObjects["txtSubtitle"];
			val2.Text = strReportSubTitle;
			((ReportDocument)crpRPBenefitCompensation2).SetDataSource(dataSet);
			crpViewer.ReportSource = crpRPBenefitCompensation2;
			break;
		}
		case "frmRPCurrentPreviousEmployment":
			if (Operators.CompareString(strReportType, "CURRENT", TextCompare: false) == 0)
			{
				crpRPCurrent crpRPCurrent2 = new crpRPCurrent();
				Section val = ((ReportDocument)crpRPCurrent2).ReportDefinition.Sections["Section1"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPCurrent2).SetDataSource(dataSet);
				crpViewer.ReportSource = crpRPCurrent2;
			}
			else if (Operators.CompareString(strReportType, "CURRENT DETAIL", TextCompare: false) == 0)
			{
				crpRPCurrentDetail crpRPCurrentDetail2 = new crpRPCurrentDetail();
				Section val = ((ReportDocument)crpRPCurrentDetail2).ReportDefinition.Sections["Section1"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPCurrentDetail2).SetDataSource(dataSet);
				crpViewer.ReportSource = crpRPCurrentDetail2;
			}
			else if (Operators.CompareString(strReportType, "PREVIOUS", TextCompare: false) == 0)
			{
				crpRPPrevious crpRPPrevious2 = new crpRPPrevious();
				Section val = ((ReportDocument)crpRPPrevious2).ReportDefinition.Sections["Section1"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPPrevious2).SetDataSource(dataSet);
				crpViewer.ReportSource = crpRPPrevious2;
			}
			else if (Operators.CompareString(strReportType, "PREVIOUS DETAIL", TextCompare: false) == 0)
			{
				crpRPPreviousDetail crpRPPreviousDetail2 = new crpRPPreviousDetail();
				Section val = ((ReportDocument)crpRPPreviousDetail2).ReportDefinition.Sections["Section1"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPPreviousDetail2).SetDataSource(dataSet);
				crpViewer.ReportSource = crpRPPreviousDetail2;
			}
			break;
		case "frmRPEmployeeLoan":
			if (Operators.CompareString(strReportType, "Employee Outstanding Loan Summary", TextCompare: false) == 0)
			{
				crpRPEmployeeOutstandingLoanSummary crpRPEmployeeOutstandingLoanSummary2 = new crpRPEmployeeOutstandingLoanSummary();
				Section val = ((ReportDocument)crpRPEmployeeOutstandingLoanSummary2).ReportDefinition.Sections["Section1"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtTitle"];
				val2.Text = strReportTitle;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				if (!blnNeedRunSQL)
				{
					((ReportDocument)crpRPEmployeeOutstandingLoanSummary2).SetDataSource(myPublicDS);
				}
				else
				{
					((ReportDocument)crpRPEmployeeOutstandingLoanSummary2).SetDataSource(dataSet);
				}
				crpViewer.ReportSource = crpRPEmployeeOutstandingLoanSummary2;
			}
			else if (Operators.CompareString(strReportType, "Individual Loan Detail", TextCompare: false) == 0)
			{
				crpRPIndividualLoanDetail crpRPIndividualLoanDetail2 = new crpRPIndividualLoanDetail();
				Section val = ((ReportDocument)crpRPIndividualLoanDetail2).ReportDefinition.Sections["Section1"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtTitle"];
				val2.Text = strReportTitle;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				if (!blnNeedRunSQL)
				{
					((ReportDocument)crpRPIndividualLoanDetail2).SetDataSource(myPublicDS);
				}
				else
				{
					((ReportDocument)crpRPIndividualLoanDetail2).SetDataSource(dataSet);
				}
				crpViewer.ReportSource = crpRPIndividualLoanDetail2;
			}
			else if (Operators.CompareString(strReportType, "Individual Outstanding Loan Detail", TextCompare: false) == 0)
			{
				crpRPIndividualOutstandingLoanDetail crpRPIndividualOutstandingLoanDetail2 = new crpRPIndividualOutstandingLoanDetail();
				Section val = ((ReportDocument)crpRPIndividualOutstandingLoanDetail2).ReportDefinition.Sections["Section1"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtTitle"];
				val2.Text = strReportTitle;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				if (!blnNeedRunSQL)
				{
					((ReportDocument)crpRPIndividualOutstandingLoanDetail2).SetDataSource(myPublicDS);
				}
				else
				{
					((ReportDocument)crpRPIndividualOutstandingLoanDetail2).SetDataSource(dataSet);
				}
				crpViewer.ReportSource = crpRPIndividualOutstandingLoanDetail2;
			}
			else if (Operators.CompareString(strReportType, "Individual Outstanding Loan Summary", TextCompare: false) == 0)
			{
				crpRPIndividualOutstandingLoanSummary crpRPIndividualOutstandingLoanSummary2 = new crpRPIndividualOutstandingLoanSummary();
				Section val = ((ReportDocument)crpRPIndividualOutstandingLoanSummary2).ReportDefinition.Sections["Section1"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtTitle"];
				val2.Text = strReportTitle;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				if (!blnNeedRunSQL)
				{
					((ReportDocument)crpRPIndividualOutstandingLoanSummary2).SetDataSource(myPublicDS);
				}
				else
				{
					((ReportDocument)crpRPIndividualOutstandingLoanSummary2).SetDataSource(dataSet);
				}
				crpViewer.ReportSource = crpRPIndividualOutstandingLoanSummary2;
			}
			break;
		case "frmRPExpenses":
		{
			crpRPExpenses crpRPExpenses2 = new crpRPExpenses();
			Section val = ((ReportDocument)crpRPExpenses2).ReportDefinition.Sections["Section2"];
			TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
			val2.Text = strBusinessName;
			val2 = (TextObject)val.ReportObjects["txtSubtitle"];
			val2.Text = strReportSubTitle;
			((ReportDocument)crpRPExpenses2).SetDataSource(myPublicDS);
			crpViewer.ReportSource = crpRPExpenses2;
			break;
		}
		case "frmRPIncompleteAttendance":
			if (Operators.CompareString(strReportType, "ALL EMPLOYEE SUMMARY", TextCompare: false) == 0)
			{
				crpRPIncompleteAttendanceAllTypeSummary crpRPIncompleteAttendanceAllTypeSummary2 = new crpRPIncompleteAttendanceAllTypeSummary();
				Section val = ((ReportDocument)crpRPIncompleteAttendanceAllTypeSummary2).ReportDefinition.Sections["Section1"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPIncompleteAttendanceAllTypeSummary2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpRPIncompleteAttendanceAllTypeSummary2;
			}
			else if (Operators.CompareString(strReportType, "DATE SUMMARY", TextCompare: false) == 0)
			{
				crpRPIncompleteAttendanceDateSummary crpRPIncompleteAttendanceDateSummary2 = new crpRPIncompleteAttendanceDateSummary();
				Section val = ((ReportDocument)crpRPIncompleteAttendanceDateSummary2).ReportDefinition.Sections["Section1"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPIncompleteAttendanceDateSummary2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpRPIncompleteAttendanceDateSummary2;
			}
			else if (Operators.CompareString(strReportType, "EMPLOYEE SUMMARY", TextCompare: false) == 0)
			{
				crpRPIncompleteAttendanceAllTypeIndividualSummary crpRPIncompleteAttendanceAllTypeIndividualSummary2 = new crpRPIncompleteAttendanceAllTypeIndividualSummary();
				Section val = ((ReportDocument)crpRPIncompleteAttendanceAllTypeIndividualSummary2).ReportDefinition.Sections["Section1"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPIncompleteAttendanceAllTypeIndividualSummary2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpRPIncompleteAttendanceAllTypeIndividualSummary2;
			}
			else if (Operators.CompareString(strReportType, "EMPLOYEE DETAIL", TextCompare: false) == 0)
			{
				crpRPIncompleteAttendanceAllTypeIndividualDetail crpRPIncompleteAttendanceAllTypeIndividualDetail2 = new crpRPIncompleteAttendanceAllTypeIndividualDetail();
				Section val = ((ReportDocument)crpRPIncompleteAttendanceAllTypeIndividualDetail2).ReportDefinition.Sections["Section1"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPIncompleteAttendanceAllTypeIndividualDetail2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpRPIncompleteAttendanceAllTypeIndividualDetail2;
			}
			break;
		case "frmRPIssuedItem":
			if (Operators.CompareString(strReportType, "DATE", TextCompare: false) == 0)
			{
				crpRPIssuedItemByDate crpRPIssuedItemByDate2 = new crpRPIssuedItemByDate();
				Section val = ((ReportDocument)crpRPIssuedItemByDate2).ReportDefinition.Sections["Section2"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPIssuedItemByDate2).SetDataSource(dataSet);
				crpViewer.ReportSource = crpRPIssuedItemByDate2;
			}
			else if (Operators.CompareString(strReportType, "EMPLOYEE", TextCompare: false) == 0)
			{
				crpRPIssuedItemByEmployee crpRPIssuedItemByEmployee2 = new crpRPIssuedItemByEmployee();
				Section val = ((ReportDocument)crpRPIssuedItemByEmployee2).ReportDefinition.Sections["Section2"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPIssuedItemByEmployee2).SetDataSource(dataSet);
				crpViewer.ReportSource = crpRPIssuedItemByEmployee2;
			}
			else
			{
				crpRPIssuedItemByItem crpRPIssuedItemByItem2 = new crpRPIssuedItemByItem();
				Section val = ((ReportDocument)crpRPIssuedItemByItem2).ReportDefinition.Sections["Section2"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPIssuedItemByItem2).SetDataSource(dataSet);
				crpViewer.ReportSource = crpRPIssuedItemByItem2;
			}
			break;
		case "frmRPLeave":
			if ((Operators.CompareString(strReportType, "SUMMARY BY EMPLOYEE", TextCompare: false) == 0) | (Operators.CompareString(strReportType, "INDIVIDUAL SUMMARY", TextCompare: false) == 0))
			{
				crpRPLeaveSummaryByEmployee crpRPLeaveSummaryByEmployee2 = new crpRPLeaveSummaryByEmployee();
				Section val = ((ReportDocument)crpRPLeaveSummaryByEmployee2).ReportDefinition.Sections["Section1"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				if (Operators.CompareString(strReportOther, "DAY", TextCompare: false) == 0)
				{
					val = ((ReportDocument)crpRPLeaveSummaryByEmployee2).ReportDefinition.Sections["GroupHeaderSection1"];
					val2 = (TextObject)val.ReportObjects["txtLWOP"];
					val2.Text = "NO OF DAY (W/OUT PAY)";
					val2 = (TextObject)val.ReportObjects["txtLWP"];
					val2.Text = "NO OF DAY (WITH PAY)";
				}
				((ReportDocument)crpRPLeaveSummaryByEmployee2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpRPLeaveSummaryByEmployee2;
			}
			else if (Operators.CompareString(strReportType, "SUMMARY BY DATE", TextCompare: false) == 0)
			{
				crpRPLeaveSummaryByDate crpRPLeaveSummaryByDate2 = new crpRPLeaveSummaryByDate();
				Section val = ((ReportDocument)crpRPLeaveSummaryByDate2).ReportDefinition.Sections["Section1"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				if (Operators.CompareString(strReportOther, "DAY", TextCompare: false) == 0)
				{
					val = ((ReportDocument)crpRPLeaveSummaryByDate2).ReportDefinition.Sections["GroupHeaderSection2"];
					val2 = (TextObject)val.ReportObjects["txtLWOP"];
					val2.Text = "NO OF DAY (W/OUT PAY)";
					val2 = (TextObject)val.ReportObjects["txtLWP"];
					val2.Text = "NO OF DAY (WITH PAY)";
				}
				((ReportDocument)crpRPLeaveSummaryByDate2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpRPLeaveSummaryByDate2;
			}
			else if (Operators.CompareString(strReportType, "EMPLOYEE DETAIL", TextCompare: false) == 0)
			{
				crpRPLeaveIndividualDetail crpRPLeaveIndividualDetail2 = new crpRPLeaveIndividualDetail();
				Section val = ((ReportDocument)crpRPLeaveIndividualDetail2).ReportDefinition.Sections["Section1"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				if (Operators.CompareString(strReportOther, "DAY", TextCompare: false) == 0)
				{
					val = ((ReportDocument)crpRPLeaveIndividualDetail2).ReportDefinition.Sections["GroupHeaderSection1"];
					val2 = (TextObject)val.ReportObjects["txtLWOP"];
					val2.Text = "NO OF DAY (W/OUT PAY)";
					val2 = (TextObject)val.ReportObjects["txtLWP"];
					val2.Text = "NO OF DAY (WITH PAY)";
				}
				((ReportDocument)crpRPLeaveIndividualDetail2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpRPLeaveIndividualDetail2;
			}
			else if (Operators.CompareString(strReportType, "ANNUAL LEAVE YEAR TO DATE ALL", TextCompare: false) == 0)
			{
				crpRPLeaveAnnualLeaveYTDAll crpRPLeaveAnnualLeaveYTDAll2 = new crpRPLeaveAnnualLeaveYTDAll();
				Section val = ((ReportDocument)crpRPLeaveAnnualLeaveYTDAll2).ReportDefinition.Sections["Section1"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPLeaveAnnualLeaveYTDAll2).SetDataSource(dataSet);
				crpViewer.ReportSource = crpRPLeaveAnnualLeaveYTDAll2;
			}
			else if (Operators.CompareString(strReportType, "ANNUAL LEAVE YEAR TO DATE INDIVIDUAL", TextCompare: false) == 0)
			{
				crpRPLeaveAnnualYTDIndividual crpRPLeaveAnnualYTDIndividual2 = new crpRPLeaveAnnualYTDIndividual();
				Section val = ((ReportDocument)crpRPLeaveAnnualYTDIndividual2).ReportDefinition.Sections["Section1"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPLeaveAnnualYTDIndividual2).SetDataSource(dataSet);
				crpViewer.ReportSource = crpRPLeaveAnnualYTDIndividual2;
			}
			break;
		case "frmRPListing":
			if (Operators.CompareString(strReportType, "Adjustment", TextCompare: false) == 0)
			{
				crpRPAdjustment crpRPAdjustment2 = new crpRPAdjustment();
				Section val = ((ReportDocument)crpRPAdjustment2).ReportDefinition.Sections["Section2"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				((ReportDocument)crpRPAdjustment2).SetDataSource(dataSet);
				crpViewer.ReportSource = crpRPAdjustment2;
			}
			else if (Operators.CompareString(strReportType, "Benefit", TextCompare: false) == 0)
			{
				crpRPBenefit crpRPBenefit2 = new crpRPBenefit();
				Section val = ((ReportDocument)crpRPBenefit2).ReportDefinition.Sections["Section2"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				((ReportDocument)crpRPBenefit2).SetDataSource(dataSet);
				crpViewer.ReportSource = crpRPBenefit2;
			}
			else if (Operators.CompareString(strReportType, "Birthdate", TextCompare: false) == 0)
			{
				crpRPBirthdate crpRPBirthdate2 = new crpRPBirthdate();
				Section val = ((ReportDocument)crpRPBirthdate2).ReportDefinition.Sections["Section2"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPBirthdate2).SetDataSource(dataSet);
				crpViewer.ReportSource = crpRPBirthdate2;
			}
			else if (Operators.CompareString(strReportType, "Employee Employment History List", TextCompare: false) == 0)
			{
				crpRPEmployeeEmploymentHistoryList crpRPEmployeeEmploymentHistoryList2 = new crpRPEmployeeEmploymentHistoryList();
				Section val = ((ReportDocument)crpRPEmployeeEmploymentHistoryList2).ReportDefinition.Sections["Section2"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				((ReportDocument)crpRPEmployeeEmploymentHistoryList2).SetDataSource(dataSet);
				crpViewer.ReportSource = crpRPEmployeeEmploymentHistoryList2;
			}
			else if (Operators.CompareString(strReportType, "Employee Salary Rate List", TextCompare: false) == 0)
			{
				crpRPEmployeeSalaryRateList crpRPEmployeeSalaryRateList2 = new crpRPEmployeeSalaryRateList();
				Section val = ((ReportDocument)crpRPEmployeeSalaryRateList2).ReportDefinition.Sections["Section2"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPEmployeeSalaryRateList2).SetDataSource(dataSet);
				crpViewer.ReportSource = crpRPEmployeeSalaryRateList2;
			}
			else if (Operators.CompareString(strReportType, "Employee Summary Style 1", TextCompare: false) == 0)
			{
				crpRPEmployeeSummaryStyle1 crpRPEmployeeSummaryStyle3 = new crpRPEmployeeSummaryStyle1();
				Section val = ((ReportDocument)crpRPEmployeeSummaryStyle3).ReportDefinition.Sections["Section2"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPEmployeeSummaryStyle3).SetDataSource(dataSet);
				crpViewer.ReportSource = crpRPEmployeeSummaryStyle3;
			}
			else if (Operators.CompareString(strReportType, "Employee Summary Style 2", TextCompare: false) == 0)
			{
				crpRPEmployeeSummaryStyle2 crpRPEmployeeSummaryStyle4 = new crpRPEmployeeSummaryStyle2();
				Section val = ((ReportDocument)crpRPEmployeeSummaryStyle4).ReportDefinition.Sections["Section2"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPEmployeeSummaryStyle4).SetDataSource(dataSet);
				crpViewer.ReportSource = crpRPEmployeeSummaryStyle4;
			}
			else if (Operators.CompareString(strReportType, "Employee Summary Style Excel", TextCompare: false) == 0)
			{
				crpRPEmployeeSummaryStyleExcel crpRPEmployeeSummaryStyleExcel2 = new crpRPEmployeeSummaryStyleExcel();
				Section val = ((ReportDocument)crpRPEmployeeSummaryStyleExcel2).ReportDefinition.Sections["Section2"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPEmployeeSummaryStyleExcel2).SetDataSource(dataSet);
				crpViewer.ReportSource = crpRPEmployeeSummaryStyleExcel2;
			}
			else if (Operators.CompareString(strReportType, "Employee Detail", TextCompare: false) == 0)
			{
				crpRPEmployeeDetail crpRPEmployeeDetail2 = new crpRPEmployeeDetail();
				Section val = ((ReportDocument)crpRPEmployeeDetail2).ReportDefinition.Sections["Section2"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				((ReportDocument)crpRPEmployeeDetail2).SetDataSource(dataSet);
				crpViewer.ReportSource = crpRPEmployeeDetail2;
			}
			else if (Operators.CompareString(strReportType, "Employee Reference", TextCompare: false) == 0)
			{
				crpRPEmployeeReference crpRPEmployeeReference2 = new crpRPEmployeeReference();
				Section val = ((ReportDocument)crpRPEmployeeReference2).ReportDefinition.Sections["Section2"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				((ReportDocument)crpRPEmployeeReference2).SetDataSource(dataSet);
				crpViewer.ReportSource = crpRPEmployeeReference2;
			}
			else if (Operators.CompareString(strReportType, "Item", TextCompare: false) == 0)
			{
				crpRPItem crpRPItem2 = new crpRPItem();
				Section val = ((ReportDocument)crpRPItem2).ReportDefinition.Sections["Section2"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				((ReportDocument)crpRPItem2).SetDataSource(dataSet);
				crpViewer.ReportSource = crpRPItem2;
			}
			break;
		case "frmRPManagementIncentive":
			if (Operators.CompareString(strReportType, "LISTING", TextCompare: false) == 0)
			{
				crpRPManagementIncentive crpRPManagementIncentive2 = new crpRPManagementIncentive();
				Section val = ((ReportDocument)crpRPManagementIncentive2).ReportDefinition.Sections["Section2"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPManagementIncentive2).SetDataSource(dataSet);
				crpViewer.ReportSource = crpRPManagementIncentive2;
			}
			else if (Operators.CompareString(strReportType, "LISTING YEAR", TextCompare: false) == 0)
			{
				crpRPManagementIncentiveYear crpRPManagementIncentiveYear2 = new crpRPManagementIncentiveYear();
				Section val = ((ReportDocument)crpRPManagementIncentiveYear2).ReportDefinition.Sections["Section2"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPManagementIncentiveYear2).SetDataSource(dataSet);
				crpViewer.ReportSource = crpRPManagementIncentiveYear2;
			}
			else if (Operators.CompareString(strReportType, "LISTING WHOLE YEAR", TextCompare: false) == 0)
			{
				crpRPManagementSortDepartment crpRPManagementSortDepartment2 = new crpRPManagementSortDepartment();
				Section val = ((ReportDocument)crpRPManagementSortDepartment2).ReportDefinition.Sections["Section2"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPManagementSortDepartment2).SetDataSource(dataSet);
				crpViewer.ReportSource = crpRPManagementSortDepartment2;
			}
			else if (Operators.CompareString(strReportType, "PAYSLIP", TextCompare: false) == 0)
			{
				crpRPManagementIncentiveVertical crpRPManagementIncentiveVertical2 = new crpRPManagementIncentiveVertical();
				Section val = ((ReportDocument)crpRPManagementIncentiveVertical2).ReportDefinition.Sections["Section3"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPManagementIncentiveVertical2).SetDataSource(dataSet);
				crpViewer.ReportSource = crpRPManagementIncentiveVertical2;
			}
			else
			{
				crpRPManagementIncentiveHorizontal crpRPManagementIncentiveHorizontal2 = new crpRPManagementIncentiveHorizontal();
				Section val = ((ReportDocument)crpRPManagementIncentiveHorizontal2).ReportDefinition.Sections["Section2"];
				TextObject val2 = (TextObject)val.ReportObjects["txtCompanyName"];
				val2.Text = strBusinessName;
				val = ((ReportDocument)crpRPManagementIncentiveHorizontal2).ReportDefinition.Sections["Section3"];
				val2 = (TextObject)val.ReportObjects["txtPeriodDate"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPManagementIncentiveHorizontal2).SetDataSource(dataSet);
				crpViewer.ReportSource = crpRPManagementIncentiveHorizontal2;
			}
			break;
		case "frmRPPagibig":
		{
			crpRPPagibig crpRPPagibig2 = new crpRPPagibig();
			Section val = ((ReportDocument)crpRPPagibig2).ReportDefinition.Sections["Section2"];
			TextObject val2 = (TextObject)val.ReportObjects["txtEmployerID"];
			val2.Text = strOwnerPagibigNo;
			val2 = (TextObject)val.ReportObjects["txtEmployerName"];
			string left13 = strTaxPayerType;
			if (Operators.CompareString(left13, "I", TextCompare: false) != 0)
			{
				if (Operators.CompareString(left13, "N", TextCompare: false) == 0)
				{
					val2.Text = strBusinessName;
				}
			}
			else
			{
				val2.Text = strOwnerFirstName + " " + strOwnerMiddleName + " " + strOwnerLastName + " " + strOwnerSuffix;
			}
			val2 = (TextObject)val.ReportObjects["txtEmployerAddress"];
			val2.Text = strBusinessAddress;
			((ReportDocument)crpRPPagibig2).SetDataSource(myPublicDS);
			crpViewer.ReportSource = crpRPPagibig2;
			break;
		}
		case "frmRPPagibigLoan":
		{
			crpRPPagibigLoan crpRPPagibigLoan2 = new crpRPPagibigLoan();
			Section val = ((ReportDocument)crpRPPagibigLoan2).ReportDefinition.Sections["Section2"];
			TextObject val2 = (TextObject)val.ReportObjects["txtEmployerID"];
			val2.Text = strOwnerPagibigNo;
			val2 = (TextObject)val.ReportObjects["txtEmployerName"];
			string left12 = strTaxPayerType;
			if (Operators.CompareString(left12, "I", TextCompare: false) != 0)
			{
				if (Operators.CompareString(left12, "N", TextCompare: false) == 0)
				{
					val2.Text = strBusinessName;
				}
			}
			else
			{
				val2.Text = strOwnerFirstName + " " + strOwnerMiddleName + " " + strOwnerLastName + " " + strOwnerSuffix;
			}
			val2 = (TextObject)val.ReportObjects["txtEmployerAddress"];
			val2.Text = strBusinessAddress;
			((ReportDocument)crpRPPagibigLoan2).SetDataSource(myPublicDS);
			crpViewer.ReportSource = crpRPPagibigLoan2;
			break;
		}
		case "frmRPPayment":
			if (Operators.CompareString(strReportType, "Contribution", TextCompare: false) == 0)
			{
				crpRPPaymentContribution crpRPPaymentContribution2 = new crpRPPaymentContribution();
				Section val = ((ReportDocument)crpRPPaymentContribution2).ReportDefinition.Sections["Section2"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPPaymentContribution2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpRPPaymentContribution2;
			}
			else if (Operators.CompareString(strReportType, "Loan", TextCompare: false) == 0)
			{
				crpRPPaymentLoan crpRPPaymentLoan2 = new crpRPPaymentLoan();
				Section val = ((ReportDocument)crpRPPaymentLoan2).ReportDefinition.Sections["Section2"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPPaymentLoan2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpRPPaymentLoan2;
			}
			else if (Operators.CompareString(strReportType, "Withholding Tax", TextCompare: false) == 0)
			{
				crpRPPaymentWithholdingTax crpRPPaymentWithholdingTax2 = new crpRPPaymentWithholdingTax();
				Section val = ((ReportDocument)crpRPPaymentWithholdingTax2).ReportDefinition.Sections["Section2"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPPaymentWithholdingTax2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpRPPaymentWithholdingTax2;
			}
			else if (Operators.CompareString(strReportType, "Payment Contribution List", TextCompare: false) == 0)
			{
				crpRPPaymenContributionList crpRPPaymenContributionList2 = new crpRPPaymenContributionList();
				Section val = ((ReportDocument)crpRPPaymenContributionList2).ReportDefinition.Sections["Section2"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPPaymenContributionList2).SetDataSource(dataSet);
				crpViewer.ReportSource = crpRPPaymenContributionList2;
			}
			else if (Operators.CompareString(strReportType, "Contribution Individual Employee", TextCompare: false) == 0)
			{
				crpRPPaymentContributionIndividualEmployee crpRPPaymentContributionIndividualEmployee2 = new crpRPPaymentContributionIndividualEmployee();
				Section val = ((ReportDocument)crpRPPaymentContributionIndividualEmployee2).ReportDefinition.Sections["Section2"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPPaymentContributionIndividualEmployee2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpRPPaymentContributionIndividualEmployee2;
			}
			else if (Operators.CompareString(strReportType, "Contribution Individual Employee Detail", TextCompare: false) == 0)
			{
				crpRPPaymentContributionIndividualEmployeeEEER crpRPPaymentContributionIndividualEmployeeEEER2 = new crpRPPaymentContributionIndividualEmployeeEEER();
				Section val = ((ReportDocument)crpRPPaymentContributionIndividualEmployeeEEER2).ReportDefinition.Sections["Section2"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPPaymentContributionIndividualEmployeeEEER2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpRPPaymentContributionIndividualEmployeeEEER2;
			}
			else if (Operators.CompareString(strReportType, "Contribution Individual Employee Style 2", TextCompare: false) == 0)
			{
				crpRPPaymentContributionIndividualEmployeeStyle2 crpRPPaymentContributionIndividualEmployeeStyle3 = new crpRPPaymentContributionIndividualEmployeeStyle2();
				Section val = ((ReportDocument)crpRPPaymentContributionIndividualEmployeeStyle3).ReportDefinition.Sections["Section2"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPPaymentContributionIndividualEmployeeStyle3).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpRPPaymentContributionIndividualEmployeeStyle3;
			}
			else if (Operators.CompareString(strReportType, "Contribution Individual Date", TextCompare: false) == 0)
			{
				crpRPPaymentContributionIndividualDate crpRPPaymentContributionIndividualDate2 = new crpRPPaymentContributionIndividualDate();
				Section val = ((ReportDocument)crpRPPaymentContributionIndividualDate2).ReportDefinition.Sections["Section2"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPPaymentContributionIndividualDate2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpRPPaymentContributionIndividualDate2;
			}
			else if (Operators.CompareString(strReportType, "Contribution Individual Pagibig", TextCompare: false) == 0)
			{
				crpRPPaymentContributionPagibig crpRPPaymentContributionPagibig2 = new crpRPPaymentContributionPagibig();
				Section val = ((ReportDocument)crpRPPaymentContributionPagibig2).ReportDefinition.Sections["Section2"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPPaymentContributionPagibig2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpRPPaymentContributionPagibig2;
			}
			else if (Operators.CompareString(strReportType, "Contribution Individual Philhealth", TextCompare: false) == 0)
			{
				crpRPPaymentContributionPhilhealth crpRPPaymentContributionPhilhealth2 = new crpRPPaymentContributionPhilhealth();
				Section val = ((ReportDocument)crpRPPaymentContributionPhilhealth2).ReportDefinition.Sections["Section2"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPPaymentContributionPhilhealth2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpRPPaymentContributionPhilhealth2;
			}
			else if (Operators.CompareString(strReportType, "Contribution Individual SSS", TextCompare: false) == 0)
			{
				crpRPPaymentContributionSSS crpRPPaymentContributionSSS2 = new crpRPPaymentContributionSSS();
				Section val = ((ReportDocument)crpRPPaymentContributionSSS2).ReportDefinition.Sections["Section2"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPPaymentContributionSSS2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpRPPaymentContributionSSS2;
			}
			else if (Operators.CompareString(strReportType, "Contribution Individual Pagibig Loan", TextCompare: false) == 0)
			{
				crpRPPaymentContributionPagibigLoan crpRPPaymentContributionPagibigLoan2 = new crpRPPaymentContributionPagibigLoan();
				Section val = ((ReportDocument)crpRPPaymentContributionPagibigLoan2).ReportDefinition.Sections["Section2"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPPaymentContributionPagibigLoan2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpRPPaymentContributionPagibigLoan2;
			}
			else if (Operators.CompareString(strReportType, "Contribution Individual SSS Loan", TextCompare: false) == 0)
			{
				crpRPPaymentContributionSSSLoan crpRPPaymentContributionSSSLoan2 = new crpRPPaymentContributionSSSLoan();
				Section val = ((ReportDocument)crpRPPaymentContributionSSSLoan2).ReportDefinition.Sections["Section2"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPPaymentContributionSSSLoan2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpRPPaymentContributionSSSLoan2;
			}
			else if (Operators.CompareString(strReportType, "Contribution Individual Withheld Tax", TextCompare: false) == 0)
			{
				crpRPPaymentContributionWithheldTax crpRPPaymentContributionWithheldTax2 = new crpRPPaymentContributionWithheldTax();
				Section val = ((ReportDocument)crpRPPaymentContributionWithheldTax2).ReportDefinition.Sections["Section2"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSubtitle"];
				val2.Text = strReportSubTitle;
				((ReportDocument)crpRPPaymentContributionWithheldTax2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpRPPaymentContributionWithheldTax2;
			}
			break;
		case "frmRPOffPayroll":
			if (Operators.CompareString(strReportType, "Style Vertical", TextCompare: false) == 0)
			{
				crpRPPayrollVertical crpRPPayrollVertical3 = new crpRPPayrollVertical();
				crpRPPayrollVerticalPerDay crpRPPayrollVerticalPerDay3 = new crpRPPayrollVerticalPerDay();
				if (modFunctions.GetCompanyShowAttendancePerDay() == 1)
				{
					Section val = ((ReportDocument)crpRPPayrollVerticalPerDay3).ReportDefinition.Sections["Section2"];
					TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
					val2.Text = strBusinessName;
					val2 = (TextObject)val.ReportObjects["txtPeriod"];
					val2.Text = strReportSubTitle;
					((ReportDocument)crpRPPayrollVerticalPerDay3).SetDataSource(myPublicDS);
					crpViewer.ReportSource = crpRPPayrollVerticalPerDay3;
				}
				else
				{
					Section val = ((ReportDocument)crpRPPayrollVertical3).ReportDefinition.Sections["Section2"];
					TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
					val2.Text = strBusinessName;
					val2 = (TextObject)val.ReportObjects["txtPeriod"];
					val2.Text = strReportSubTitle;
					((ReportDocument)crpRPPayrollVertical3).SetDataSource(myPublicDS);
					crpViewer.ReportSource = crpRPPayrollVertical3;
				}
			}
			else if (Operators.CompareString(strReportType, "Style Horizontal Basic", TextCompare: false) == 0)
			{
				crpRPOffPayrollHorizontalBasic crpRPOffPayrollHorizontalBasic2 = new crpRPOffPayrollHorizontalBasic();
				crpRPOffPayrollHorizontalBasicPerDay crpRPOffPayrollHorizontalBasicPerDay2 = new crpRPOffPayrollHorizontalBasicPerDay();
				if (modFunctions.GetCompanyShowAttendancePerDay() == 1)
				{
					Section val = ((ReportDocument)crpRPOffPayrollHorizontalBasicPerDay2).ReportDefinition.Sections["Section2"];
					TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
					val2.Text = strBusinessName;
					val2 = (TextObject)val.ReportObjects["txtBusinessAddress"];
					val2.Text = strBusinessAddress;
					val2 = (TextObject)val.ReportObjects["txtPeriod"];
					val2.Text = strReportSubTitle;
					val = ((ReportDocument)crpRPOffPayrollHorizontalBasicPerDay2).ReportDefinition.Sections["Section5"];
					val2 = (TextObject)val.ReportObjects["txtAdminName"];
					val2.Text = strAdminSignatory;
					val2 = (TextObject)val.ReportObjects["txtAdminTitle"];
					val2.Text = strAdminTitle;
					val2 = (TextObject)val.ReportObjects["txtPaymasterName"];
					val2.Text = strPaymasterSignatory;
					val2 = (TextObject)val.ReportObjects["txtPaymasterTitle"];
					val2.Text = strPaymasterTitle;
					val2 = (TextObject)val.ReportObjects["txtPaymentDate"];
					val2.Text = Strings.Format(datClaimDate, "MM/dd/yyyy");
					((ReportDocument)crpRPOffPayrollHorizontalBasicPerDay2).SetDataSource(myPublicDS);
					crpViewer.ReportSource = crpRPOffPayrollHorizontalBasicPerDay2;
				}
				else
				{
					Section val = ((ReportDocument)crpRPOffPayrollHorizontalBasic2).ReportDefinition.Sections["Section2"];
					TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
					val2.Text = strBusinessName;
					val2 = (TextObject)val.ReportObjects["txtBusinessAddress"];
					val2.Text = strBusinessAddress;
					val2 = (TextObject)val.ReportObjects["txtPeriod"];
					val2.Text = strReportSubTitle;
					val = ((ReportDocument)crpRPOffPayrollHorizontalBasic2).ReportDefinition.Sections["Section5"];
					val2 = (TextObject)val.ReportObjects["txtAdminName"];
					val2.Text = strAdminSignatory;
					val2 = (TextObject)val.ReportObjects["txtAdminTitle"];
					val2.Text = strAdminTitle;
					val2 = (TextObject)val.ReportObjects["txtPaymasterName"];
					val2.Text = strPaymasterSignatory;
					val2 = (TextObject)val.ReportObjects["txtPaymasterTitle"];
					val2.Text = strPaymasterTitle;
					val2 = (TextObject)val.ReportObjects["txtPaymentDate"];
					val2.Text = Strings.Format(datClaimDate, "MM/dd/yyyy");
					((ReportDocument)crpRPOffPayrollHorizontalBasic2).SetDataSource(myPublicDS);
					crpViewer.ReportSource = crpRPOffPayrollHorizontalBasic2;
				}
			}
			else if (Operators.CompareString(strReportType, "Style Horizontal Other Benefit", TextCompare: false) == 0)
			{
				crpRPPayrollHorizontalOtherBenefit crpRPPayrollHorizontalOtherBenefit3 = new crpRPPayrollHorizontalOtherBenefit();
				crpRPPayrollHorizontalOtherBenefitPerDay crpRPPayrollHorizontalOtherBenefitPerDay3 = new crpRPPayrollHorizontalOtherBenefitPerDay();
				if (modFunctions.GetCompanyShowAttendancePerDay() == 1)
				{
					Section val = ((ReportDocument)crpRPPayrollHorizontalOtherBenefitPerDay3).ReportDefinition.Sections["Section2"];
					TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
					val2.Text = strBusinessName;
					val2 = (TextObject)val.ReportObjects["txtBusinessAddress"];
					val2.Text = strBusinessAddress;
					val2 = (TextObject)val.ReportObjects["txtPeriod"];
					val2.Text = strReportSubTitle;
					val = ((ReportDocument)crpRPPayrollHorizontalOtherBenefitPerDay3).ReportDefinition.Sections["Section5"];
					val2 = (TextObject)val.ReportObjects["txtAdminName"];
					val2.Text = strAdminSignatory;
					val2 = (TextObject)val.ReportObjects["txtAdminTitle"];
					val2.Text = strAdminTitle;
					val2 = (TextObject)val.ReportObjects["txtPaymasterName"];
					val2.Text = strPaymasterSignatory;
					val2 = (TextObject)val.ReportObjects["txtPaymasterTitle"];
					val2.Text = strPaymasterTitle;
					val2 = (TextObject)val.ReportObjects["txtPaymentDate"];
					val2.Text = Strings.Format(datClaimDate, "MM/dd/yyyy");
					((ReportDocument)crpRPPayrollHorizontalOtherBenefitPerDay3).SetDataSource(myPublicDS);
					crpViewer.ReportSource = crpRPPayrollHorizontalOtherBenefitPerDay3;
				}
				else
				{
					Section val = ((ReportDocument)crpRPPayrollHorizontalOtherBenefit3).ReportDefinition.Sections["Section2"];
					TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
					val2.Text = strBusinessName;
					val2 = (TextObject)val.ReportObjects["txtBusinessAddress"];
					val2.Text = strBusinessAddress;
					val2 = (TextObject)val.ReportObjects["txtPeriod"];
					val2.Text = strReportSubTitle;
					val = ((ReportDocument)crpRPPayrollHorizontalOtherBenefit3).ReportDefinition.Sections["Section5"];
					val2 = (TextObject)val.ReportObjects["txtAdminName"];
					val2.Text = strAdminSignatory;
					val2 = (TextObject)val.ReportObjects["txtAdminTitle"];
					val2.Text = strAdminTitle;
					val2 = (TextObject)val.ReportObjects["txtPaymasterName"];
					val2.Text = strPaymasterSignatory;
					val2 = (TextObject)val.ReportObjects["txtPaymasterTitle"];
					val2.Text = strPaymasterTitle;
					val2 = (TextObject)val.ReportObjects["txtPaymentDate"];
					val2.Text = Strings.Format(datClaimDate, "MM/dd/yyyy");
					((ReportDocument)crpRPPayrollHorizontalOtherBenefit3).SetDataSource(myPublicDS);
					crpViewer.ReportSource = crpRPPayrollHorizontalOtherBenefit3;
				}
			}
			else if (Operators.CompareString(strReportType, "Style Horizontal 13th Month Pay", TextCompare: false) == 0)
			{
				crpRPPayrollHorizontal13th crpRPPayrollHorizontal13th3 = new crpRPPayrollHorizontal13th();
				Section val = ((ReportDocument)crpRPPayrollHorizontal13th3).ReportDefinition.Sections["Section2"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtBusinessAddress"];
				val2.Text = strBusinessAddress;
				val2 = (TextObject)val.ReportObjects["txtPeriod"];
				val2.Text = strReportSubTitle;
				val = ((ReportDocument)crpRPPayrollHorizontal13th3).ReportDefinition.Sections["Section5"];
				val2 = (TextObject)val.ReportObjects["txtAdminName"];
				val2.Text = strAdminSignatory;
				val2 = (TextObject)val.ReportObjects["txtAdminTitle"];
				val2.Text = strAdminTitle;
				val2 = (TextObject)val.ReportObjects["txtPaymasterName"];
				val2.Text = strPaymasterSignatory;
				val2 = (TextObject)val.ReportObjects["txtPaymasterTitle"];
				val2.Text = strPaymasterTitle;
				((ReportDocument)crpRPPayrollHorizontal13th3).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpRPPayrollHorizontal13th3;
			}
			break;
		case "frmRPOffPayslip":
			if (Operators.CompareString(strReportType, "Vertical", TextCompare: false) == 0)
			{
				crpRPOffPayslipVertical crpRPOffPayslipVertical2 = new crpRPOffPayslipVertical();
				crpRPOffPayslipVerticalPerDay crpRPOffPayslipVerticalPerDay2 = new crpRPOffPayslipVerticalPerDay();
				if (modFunctions.GetCompanyShowAttendancePerDay() == 1)
				{
					Section val = ((ReportDocument)crpRPOffPayslipVerticalPerDay2).ReportDefinition.Sections["GroupHeaderSection1"];
					TextObject val2 = (TextObject)val.ReportObjects["txtPeriodDate"];
					val2.Text = Strings.Format(datStartDate, "MM/dd/yyyy") + " - " + Strings.Format(datEndDate, "MM/dd/yyyy");
					val2 = (TextObject)val.ReportObjects["txtPaySlipNo"];
					val2.Text = Conversions.ToString(intPaySlipNo);
					val2 = (TextObject)val.ReportObjects["txtClaimDate"];
					val2.Text = Strings.Format(datClaimDate, "MM/dd/yyyy");
					val2 = (TextObject)val.ReportObjects["txtFooter"];
					val2.Text = strFooterRemark;
					val2 = (TextObject)val.ReportObjects["txtCompanyName"];
					val2.Text = strBusinessName;
					((ReportDocument)crpRPOffPayslipVerticalPerDay2).SetDataSource(myPublicDS);
					crpViewer.ReportSource = crpRPOffPayslipVerticalPerDay2;
				}
				else
				{
					Section val = ((ReportDocument)crpRPOffPayslipVertical2).ReportDefinition.Sections["GroupHeaderSection1"];
					TextObject val2 = (TextObject)val.ReportObjects["txtPeriodDate"];
					val2.Text = Strings.Format(datStartDate, "MM/dd/yyyy") + " - " + Strings.Format(datEndDate, "MM/dd/yyyy");
					val2 = (TextObject)val.ReportObjects["txtPaySlipNo"];
					val2.Text = Conversions.ToString(intPaySlipNo);
					val2 = (TextObject)val.ReportObjects["txtClaimDate"];
					val2.Text = Strings.Format(datClaimDate, "MM/dd/yyyy");
					val2 = (TextObject)val.ReportObjects["txtFooter"];
					val2.Text = strFooterRemark;
					val2 = (TextObject)val.ReportObjects["txtCompanyName"];
					val2.Text = strBusinessName;
					((ReportDocument)crpRPOffPayslipVertical2).SetDataSource(myPublicDS);
					crpViewer.ReportSource = crpRPOffPayslipVertical2;
				}
			}
			else if (Operators.CompareString(strReportType, "Vertical 2C", TextCompare: false) == 0)
			{
				crpRPOffPayslipVertical2Column crpRPOffPayslipVertical2Column2 = new crpRPOffPayslipVertical2Column();
				crpRPOffPayslipVerticalPerDay2Column crpRPOffPayslipVerticalPerDay2Column2 = new crpRPOffPayslipVerticalPerDay2Column();
				if (modFunctions.GetCompanyShowAttendancePerDay() == 1)
				{
					Section val = ((ReportDocument)crpRPOffPayslipVerticalPerDay2Column2).ReportDefinition.Sections["GroupHeaderSection1"];
					TextObject val2 = (TextObject)val.ReportObjects["txtPeriodDate"];
					val2.Text = Strings.Format(datStartDate, "MM/dd/yyyy") + " - " + Strings.Format(datEndDate, "MM/dd/yyyy");
					val2 = (TextObject)val.ReportObjects["txtPaySlipNo"];
					val2.Text = Conversions.ToString(intPaySlipNo);
					val2 = (TextObject)val.ReportObjects["txtClaimDate"];
					val2.Text = Strings.Format(datClaimDate, "MM/dd/yyyy");
					val2 = (TextObject)val.ReportObjects["txtFooter"];
					val2.Text = strFooterRemark;
					val2 = (TextObject)val.ReportObjects["txtCompanyName"];
					val2.Text = strBusinessName;
					((ReportDocument)crpRPOffPayslipVerticalPerDay2Column2).SetDataSource(myPublicDS);
					crpViewer.ReportSource = crpRPOffPayslipVerticalPerDay2Column2;
				}
				else
				{
					Section val = ((ReportDocument)crpRPOffPayslipVertical2Column2).ReportDefinition.Sections["GroupHeaderSection1"];
					TextObject val2 = (TextObject)val.ReportObjects["txtPeriodDate"];
					val2.Text = Strings.Format(datStartDate, "MM/dd/yyyy") + " - " + Strings.Format(datEndDate, "MM/dd/yyyy");
					val2 = (TextObject)val.ReportObjects["txtPaySlipNo"];
					val2.Text = Conversions.ToString(intPaySlipNo);
					val2 = (TextObject)val.ReportObjects["txtClaimDate"];
					val2.Text = Strings.Format(datClaimDate, "MM/dd/yyyy");
					val2 = (TextObject)val.ReportObjects["txtFooter"];
					val2.Text = strFooterRemark;
					val2 = (TextObject)val.ReportObjects["txtCompanyName"];
					val2.Text = strBusinessName;
					((ReportDocument)crpRPOffPayslipVertical2Column2).SetDataSource(myPublicDS);
					crpViewer.ReportSource = crpRPOffPayslipVertical2Column2;
				}
			}
			else if (Operators.CompareString(strReportType, "Half", TextCompare: false) == 0)
			{
				crpRPOffPayslipHalf crpRPOffPayslipHalf2 = new crpRPOffPayslipHalf();
				crpRPOffPayslipHalfPerDay crpRPOffPayslipHalfPerDay2 = new crpRPOffPayslipHalfPerDay();
				if (modFunctions.GetCompanyShowAttendancePerDay() == 1)
				{
					Section val = ((ReportDocument)crpRPOffPayslipHalfPerDay2).ReportDefinition.Sections["Section1"];
					TextObject val2 = (TextObject)val.ReportObjects["txtPeriodDate"];
					val2.Text = Strings.Format(datStartDate, "MM/dd/yyyy") + " - " + Strings.Format(datEndDate, "MM/dd/yyyy");
					val2 = (TextObject)val.ReportObjects["txtPaySlipNo"];
					val2.Text = Conversions.ToString(intPaySlipNo);
					val2 = (TextObject)val.ReportObjects["txtClaimDate"];
					val2.Text = Strings.Format(datClaimDate, "MM/dd/yyyy");
					val2 = (TextObject)val.ReportObjects["txtCompanyName"];
					val2.Text = strBusinessName;
					((ReportDocument)crpRPOffPayslipHalfPerDay2).SetDataSource(myPublicDS);
					crpViewer.ReportSource = crpRPOffPayslipHalfPerDay2;
				}
				else
				{
					Section val = ((ReportDocument)crpRPOffPayslipHalf2).ReportDefinition.Sections["Section1"];
					TextObject val2 = (TextObject)val.ReportObjects["txtPeriodDate"];
					val2.Text = Strings.Format(datStartDate, "MM/dd/yyyy") + " - " + Strings.Format(datEndDate, "MM/dd/yyyy");
					val2 = (TextObject)val.ReportObjects["txtPaySlipNo"];
					val2.Text = Conversions.ToString(intPaySlipNo);
					val2 = (TextObject)val.ReportObjects["txtClaimDate"];
					val2.Text = Strings.Format(datClaimDate, "MM/dd/yyyy");
					val2 = (TextObject)val.ReportObjects["txtCompanyName"];
					val2.Text = strBusinessName;
					((ReportDocument)crpRPOffPayslipHalf2).SetDataSource(myPublicDS);
					crpViewer.ReportSource = crpRPOffPayslipHalf2;
				}
			}
			break;
		case "frmRPOffPayrollPayslip":
			if (Operators.CompareString(strReportType, "Vertical 2C", TextCompare: false) == 0)
			{
				crpRPOffPayrollPayslipVertical2Column crpRPOffPayrollPayslipVertical2Column2 = new crpRPOffPayrollPayslipVertical2Column();
				crpRPOffPayrollPayslipVerticalPerDay2Column crpRPOffPayrollPayslipVerticalPerDay2Column2 = new crpRPOffPayrollPayslipVerticalPerDay2Column();
				if (modFunctions.GetCompanyShowAttendancePerDay() == 1)
				{
					Section val = ((ReportDocument)crpRPOffPayrollPayslipVerticalPerDay2Column2).ReportDefinition.Sections["GroupHeaderSection1"];
					TextObject val2 = (TextObject)val.ReportObjects["txtPeriodDate"];
					val2.Text = Strings.Format(datStartDate, "MM/dd/yyyy") + " - " + Strings.Format(datEndDate, "MM/dd/yyyy");
					val2 = (TextObject)val.ReportObjects["txtFooter"];
					val2.Text = strFooterRemark;
					val2 = (TextObject)val.ReportObjects["txtCompanyName"];
					val2.Text = strBusinessName;
					((ReportDocument)crpRPOffPayrollPayslipVerticalPerDay2Column2).SetDataSource(myPublicDS);
					crpViewer.ReportSource = crpRPOffPayrollPayslipVerticalPerDay2Column2;
				}
				else
				{
					Section val = ((ReportDocument)crpRPOffPayrollPayslipVertical2Column2).ReportDefinition.Sections["GroupHeaderSection1"];
					TextObject val2 = (TextObject)val.ReportObjects["txtPeriodDate"];
					val2.Text = Strings.Format(datStartDate, "MM/dd/yyyy") + " - " + Strings.Format(datEndDate, "MM/dd/yyyy");
					val2 = (TextObject)val.ReportObjects["txtFooter"];
					val2.Text = strFooterRemark;
					val2 = (TextObject)val.ReportObjects["txtCompanyName"];
					val2.Text = strBusinessName;
					((ReportDocument)crpRPOffPayrollPayslipVertical2Column2).SetDataSource(myPublicDS);
					crpViewer.ReportSource = crpRPOffPayrollPayslipVertical2Column2;
				}
			}
			else if (Operators.CompareString(strReportType, "Half", TextCompare: false) == 0)
			{
				crpRPOffPayrollPayslipHalf crpRPOffPayrollPayslipHalf2 = new crpRPOffPayrollPayslipHalf();
				crpRPOffPayrollPayslipHalfPerDay crpRPOffPayrollPayslipHalfPerDay2 = new crpRPOffPayrollPayslipHalfPerDay();
				if (modFunctions.GetCompanyShowAttendancePerDay() == 1)
				{
					Section val = ((ReportDocument)crpRPOffPayrollPayslipHalfPerDay2).ReportDefinition.Sections["Section1"];
					TextObject val2 = (TextObject)val.ReportObjects["txtPeriodDate"];
					val2.Text = Strings.Format(datStartDate, "MM/dd/yyyy") + " - " + Strings.Format(datEndDate, "MM/dd/yyyy");
					val2 = (TextObject)val.ReportObjects["txtCompanyName"];
					val2.Text = strBusinessName;
					((ReportDocument)crpRPOffPayrollPayslipHalfPerDay2).SetDataSource(myPublicDS);
					crpViewer.ReportSource = crpRPOffPayrollPayslipHalfPerDay2;
				}
				else
				{
					Section val = ((ReportDocument)crpRPOffPayrollPayslipHalf2).ReportDefinition.Sections["Section1"];
					TextObject val2 = (TextObject)val.ReportObjects["txtPeriodDate"];
					val2.Text = Strings.Format(datStartDate, "MM/dd/yyyy") + " - " + Strings.Format(datEndDate, "MM/dd/yyyy");
					val2 = (TextObject)val.ReportObjects["txtCompanyName"];
					val2.Text = strBusinessName;
					((ReportDocument)crpRPOffPayrollPayslipHalf2).SetDataSource(myPublicDS);
					crpViewer.ReportSource = crpRPOffPayrollPayslipHalf2;
				}
			}
			break;
		case "frmRPPayroll":
			if (Operators.CompareString(strReportType, "Style Vertical", TextCompare: false) == 0)
			{
				crpRPPayrollVertical crpRPPayrollVertical2 = new crpRPPayrollVertical();
				crpRPPayrollVerticalPerDay crpRPPayrollVerticalPerDay2 = new crpRPPayrollVerticalPerDay();
				if (modFunctions.GetCompanyShowAttendancePerDay() == 1)
				{
					Section val = ((ReportDocument)crpRPPayrollVerticalPerDay2).ReportDefinition.Sections["Section2"];
					TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
					val2.Text = strBusinessName;
					val2 = (TextObject)val.ReportObjects["txtPeriod"];
					val2.Text = strReportSubTitle;
					((ReportDocument)crpRPPayrollVerticalPerDay2).SetDataSource(myPublicDS);
					crpViewer.ReportSource = crpRPPayrollVerticalPerDay2;
				}
				else
				{
					Section val = ((ReportDocument)crpRPPayrollVertical2).ReportDefinition.Sections["Section2"];
					TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
					val2.Text = strBusinessName;
					val2 = (TextObject)val.ReportObjects["txtPeriod"];
					val2.Text = strReportSubTitle;
					((ReportDocument)crpRPPayrollVertical2).SetDataSource(myPublicDS);
					crpViewer.ReportSource = crpRPPayrollVertical2;
				}
			}
			else if (Operators.CompareString(strReportType, "Style Horizontal Basic", TextCompare: false) == 0)
			{
				crpRPPayrollHorizontalBasic crpRPPayrollHorizontalBasic2 = new crpRPPayrollHorizontalBasic();
				crpRPPayrollHorizontalBasicPerDay crpRPPayrollHorizontalBasicPerDay2 = new crpRPPayrollHorizontalBasicPerDay();
				if (modFunctions.GetCompanyShowAttendancePerDay() == 1)
				{
					Section val = ((ReportDocument)crpRPPayrollHorizontalBasicPerDay2).ReportDefinition.Sections["Section2"];
					TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
					val2.Text = strBusinessName;
					val2 = (TextObject)val.ReportObjects["txtBusinessAddress"];
					val2.Text = strBusinessAddress;
					val2 = (TextObject)val.ReportObjects["txtPeriod"];
					val2.Text = strReportSubTitle;
					val = ((ReportDocument)crpRPPayrollHorizontalBasicPerDay2).ReportDefinition.Sections["Section5"];
					val2 = (TextObject)val.ReportObjects["txtAdminName"];
					val2.Text = strAdminSignatory;
					val2 = (TextObject)val.ReportObjects["txtAdminTitle"];
					val2.Text = strAdminTitle;
					val2 = (TextObject)val.ReportObjects["txtPaymasterName"];
					val2.Text = strPaymasterSignatory;
					val2 = (TextObject)val.ReportObjects["txtPaymasterTitle"];
					val2.Text = strPaymasterTitle;
					val2 = (TextObject)val.ReportObjects["txtPaymentDate"];
					val2.Text = Strings.Format(datClaimDate, "MM/dd/yyyy");
					((ReportDocument)crpRPPayrollHorizontalBasicPerDay2).SetDataSource(myPublicDS);
					crpViewer.ReportSource = crpRPPayrollHorizontalBasicPerDay2;
				}
				else
				{
					Section val = ((ReportDocument)crpRPPayrollHorizontalBasic2).ReportDefinition.Sections["Section2"];
					TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
					val2.Text = strBusinessName;
					val2 = (TextObject)val.ReportObjects["txtBusinessAddress"];
					val2.Text = strBusinessAddress;
					val2 = (TextObject)val.ReportObjects["txtPeriod"];
					val2.Text = strReportSubTitle;
					val = ((ReportDocument)crpRPPayrollHorizontalBasic2).ReportDefinition.Sections["Section5"];
					val2 = (TextObject)val.ReportObjects["txtAdminName"];
					val2.Text = strAdminSignatory;
					val2 = (TextObject)val.ReportObjects["txtAdminTitle"];
					val2.Text = strAdminTitle;
					val2 = (TextObject)val.ReportObjects["txtPaymasterName"];
					val2.Text = strPaymasterSignatory;
					val2 = (TextObject)val.ReportObjects["txtPaymasterTitle"];
					val2.Text = strPaymasterTitle;
					val2 = (TextObject)val.ReportObjects["txtPaymentDate"];
					val2.Text = Strings.Format(datClaimDate, "MM/dd/yyyy");
					((ReportDocument)crpRPPayrollHorizontalBasic2).SetDataSource(myPublicDS);
					crpViewer.ReportSource = crpRPPayrollHorizontalBasic2;
				}
			}
			else if (Operators.CompareString(strReportType, "Style Horizontal Other Benefit", TextCompare: false) == 0)
			{
				crpRPPayrollHorizontalOtherBenefit crpRPPayrollHorizontalOtherBenefit2 = new crpRPPayrollHorizontalOtherBenefit();
				crpRPPayrollHorizontalOtherBenefitPerDay crpRPPayrollHorizontalOtherBenefitPerDay2 = new crpRPPayrollHorizontalOtherBenefitPerDay();
				if (modFunctions.GetCompanyShowAttendancePerDay() == 1)
				{
					Section val = ((ReportDocument)crpRPPayrollHorizontalOtherBenefitPerDay2).ReportDefinition.Sections["Section2"];
					TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
					val2.Text = strBusinessName;
					val2 = (TextObject)val.ReportObjects["txtBusinessAddress"];
					val2.Text = strBusinessAddress;
					val2 = (TextObject)val.ReportObjects["txtPeriod"];
					val2.Text = strReportSubTitle;
					val = ((ReportDocument)crpRPPayrollHorizontalOtherBenefitPerDay2).ReportDefinition.Sections["Section5"];
					val2 = (TextObject)val.ReportObjects["txtAdminName"];
					val2.Text = strAdminSignatory;
					val2 = (TextObject)val.ReportObjects["txtAdminTitle"];
					val2.Text = strAdminTitle;
					val2 = (TextObject)val.ReportObjects["txtPaymasterName"];
					val2.Text = strPaymasterSignatory;
					val2 = (TextObject)val.ReportObjects["txtPaymasterTitle"];
					val2.Text = strPaymasterTitle;
					val2 = (TextObject)val.ReportObjects["txtPaymentDate"];
					val2.Text = Strings.Format(datClaimDate, "MM/dd/yyyy");
					((ReportDocument)crpRPPayrollHorizontalOtherBenefitPerDay2).SetDataSource(myPublicDS);
					crpViewer.ReportSource = crpRPPayrollHorizontalOtherBenefitPerDay2;
				}
				else
				{
					Section val = ((ReportDocument)crpRPPayrollHorizontalOtherBenefit2).ReportDefinition.Sections["Section2"];
					TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
					val2.Text = strBusinessName;
					val2 = (TextObject)val.ReportObjects["txtBusinessAddress"];
					val2.Text = strBusinessAddress;
					val2 = (TextObject)val.ReportObjects["txtPeriod"];
					val2.Text = strReportSubTitle;
					val = ((ReportDocument)crpRPPayrollHorizontalOtherBenefit2).ReportDefinition.Sections["Section5"];
					val2 = (TextObject)val.ReportObjects["txtAdminName"];
					val2.Text = strAdminSignatory;
					val2 = (TextObject)val.ReportObjects["txtAdminTitle"];
					val2.Text = strAdminTitle;
					val2 = (TextObject)val.ReportObjects["txtPaymasterName"];
					val2.Text = strPaymasterSignatory;
					val2 = (TextObject)val.ReportObjects["txtPaymasterTitle"];
					val2.Text = strPaymasterTitle;
					val2 = (TextObject)val.ReportObjects["txtPaymentDate"];
					val2.Text = Strings.Format(datClaimDate, "MM/dd/yyyy");
					((ReportDocument)crpRPPayrollHorizontalOtherBenefit2).SetDataSource(myPublicDS);
					crpViewer.ReportSource = crpRPPayrollHorizontalOtherBenefit2;
				}
			}
			else if (Operators.CompareString(strReportType, "Style Horizontal 13th Month Pay", TextCompare: false) == 0)
			{
				crpRPPayrollHorizontal13th crpRPPayrollHorizontal13th2 = new crpRPPayrollHorizontal13th();
				Section val = ((ReportDocument)crpRPPayrollHorizontal13th2).ReportDefinition.Sections["Section2"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtBusinessAddress"];
				val2.Text = strBusinessAddress;
				val2 = (TextObject)val.ReportObjects["txtPeriod"];
				val2.Text = strReportSubTitle;
				val = ((ReportDocument)crpRPPayrollHorizontal13th2).ReportDefinition.Sections["Section5"];
				val2 = (TextObject)val.ReportObjects["txtAdminName"];
				val2.Text = strAdminSignatory;
				val2 = (TextObject)val.ReportObjects["txtAdminTitle"];
				val2.Text = strAdminTitle;
				val2 = (TextObject)val.ReportObjects["txtPaymasterName"];
				val2.Text = strPaymasterSignatory;
				val2 = (TextObject)val.ReportObjects["txtPaymasterTitle"];
				val2.Text = strPaymasterTitle;
				((ReportDocument)crpRPPayrollHorizontal13th2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpRPPayrollHorizontal13th2;
			}
			else if (Operators.CompareString(strReportType, "Style Horizontal Separation", TextCompare: false) == 0)
			{
				crpRPPayrollHorizontalSeparation crpRPPayrollHorizontalSeparation2 = new crpRPPayrollHorizontalSeparation();
				Section val = ((ReportDocument)crpRPPayrollHorizontalSeparation2).ReportDefinition.Sections["Section2"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtBusinessAddress"];
				val2.Text = strBusinessAddress;
				val2 = (TextObject)val.ReportObjects["txtPeriod"];
				val2.Text = strReportSubTitle;
				val = ((ReportDocument)crpRPPayrollHorizontalSeparation2).ReportDefinition.Sections["Section5"];
				val2 = (TextObject)val.ReportObjects["txtAdminName"];
				val2.Text = strAdminSignatory;
				val2 = (TextObject)val.ReportObjects["txtAdminTitle"];
				val2.Text = strAdminTitle;
				val2 = (TextObject)val.ReportObjects["txtPaymasterName"];
				val2.Text = strPaymasterSignatory;
				val2 = (TextObject)val.ReportObjects["txtPaymasterTitle"];
				val2.Text = strPaymasterTitle;
				val2 = (TextObject)val.ReportObjects["txtPaymentDate"];
				val2.Text = Strings.Format(datClaimDate, "MM/dd/yyyy");
				((ReportDocument)crpRPPayrollHorizontalSeparation2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpRPPayrollHorizontalSeparation2;
			}
			else if (Operators.CompareString(strReportType, "Style Horizontal SIL", TextCompare: false) == 0)
			{
				crpRPPayrollHorizontalSIL crpRPPayrollHorizontalSIL2 = new crpRPPayrollHorizontalSIL();
				Section val = ((ReportDocument)crpRPPayrollHorizontalSIL2).ReportDefinition.Sections["Section2"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtBusinessAddress"];
				val2.Text = strBusinessAddress;
				val2 = (TextObject)val.ReportObjects["txtPeriod"];
				val2.Text = strReportSubTitle;
				val = ((ReportDocument)crpRPPayrollHorizontalSIL2).ReportDefinition.Sections["Section5"];
				val2 = (TextObject)val.ReportObjects["txtAdminName"];
				val2.Text = strAdminSignatory;
				val2 = (TextObject)val.ReportObjects["txtAdminTitle"];
				val2.Text = strAdminTitle;
				val2 = (TextObject)val.ReportObjects["txtPaymasterName"];
				val2.Text = strPaymasterSignatory;
				val2 = (TextObject)val.ReportObjects["txtPaymasterTitle"];
				val2.Text = strPaymasterTitle;
				val2 = (TextObject)val.ReportObjects["txtPaymentDate"];
				val2.Text = Strings.Format(datClaimDate, "MM/dd/yyyy");
				((ReportDocument)crpRPPayrollHorizontalSIL2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpRPPayrollHorizontalSIL2;
			}
			else if (Operators.CompareString(strReportType, "Style Horizontal Basic No Signature", TextCompare: false) == 0)
			{
				crpRPPayrollHorizontalBasic crpRPPayrollHorizontalBasic3 = new crpRPPayrollHorizontalBasic();
				crpRPPayrollHorizontalBasicPerDayNoSignature crpRPPayrollHorizontalBasicPerDayNoSignature2 = new crpRPPayrollHorizontalBasicPerDayNoSignature();
				if (modFunctions.GetCompanyShowAttendancePerDay() == 1)
				{
					Section val = ((ReportDocument)crpRPPayrollHorizontalBasicPerDayNoSignature2).ReportDefinition.Sections["Section2"];
					TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
					val2.Text = strBusinessName;
					val2 = (TextObject)val.ReportObjects["txtBusinessAddress"];
					val2.Text = strBusinessAddress;
					val2 = (TextObject)val.ReportObjects["txtPeriod"];
					val2.Text = strReportSubTitle;
					val = ((ReportDocument)crpRPPayrollHorizontalBasicPerDayNoSignature2).ReportDefinition.Sections["Section5"];
					val2 = (TextObject)val.ReportObjects["txtAdminName"];
					val2.Text = strAdminSignatory;
					val2 = (TextObject)val.ReportObjects["txtAdminTitle"];
					val2.Text = strAdminTitle;
					val2 = (TextObject)val.ReportObjects["txtPaymasterName"];
					val2.Text = strPaymasterSignatory;
					val2 = (TextObject)val.ReportObjects["txtPaymasterTitle"];
					val2.Text = strPaymasterTitle;
					val2 = (TextObject)val.ReportObjects["txtPaymentDate"];
					val2.Text = Strings.Format(datClaimDate, "MM/dd/yyyy");
					((ReportDocument)crpRPPayrollHorizontalBasicPerDayNoSignature2).SetDataSource(myPublicDS);
					crpViewer.ReportSource = crpRPPayrollHorizontalBasicPerDayNoSignature2;
				}
				else
				{
					Section val = ((ReportDocument)crpRPPayrollHorizontalBasic3).ReportDefinition.Sections["Section2"];
					TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
					val2.Text = strBusinessName;
					val2 = (TextObject)val.ReportObjects["txtBusinessAddress"];
					val2.Text = strBusinessAddress;
					val2 = (TextObject)val.ReportObjects["txtPeriod"];
					val2.Text = strReportSubTitle;
					val = ((ReportDocument)crpRPPayrollHorizontalBasic3).ReportDefinition.Sections["Section5"];
					val2 = (TextObject)val.ReportObjects["txtAdminName"];
					val2.Text = strAdminSignatory;
					val2 = (TextObject)val.ReportObjects["txtAdminTitle"];
					val2.Text = strAdminTitle;
					val2 = (TextObject)val.ReportObjects["txtPaymasterName"];
					val2.Text = strPaymasterSignatory;
					val2 = (TextObject)val.ReportObjects["txtPaymasterTitle"];
					val2.Text = strPaymasterTitle;
					val2 = (TextObject)val.ReportObjects["txtPaymentDate"];
					val2.Text = Strings.Format(datClaimDate, "MM/dd/yyyy");
					((ReportDocument)crpRPPayrollHorizontalBasic3).SetDataSource(myPublicDS);
					crpViewer.ReportSource = crpRPPayrollHorizontalBasic3;
				}
			}
			break;
		case "frmRPPayrollPayslip":
			if (Operators.CompareString(strReportType, "Vertical 2C", TextCompare: false) == 0)
			{
				crpRPPayrollPayslipVertical2Column crpRPPayrollPayslipVertical2Column2 = new crpRPPayrollPayslipVertical2Column();
				crpRPPayrollPayslipVerticalPerDay2Column crpRPPayrollPayslipVerticalPerDay2Column2 = new crpRPPayrollPayslipVerticalPerDay2Column();
				if (modFunctions.GetCompanyShowAttendancePerDay() == 1)
				{
					Section val = ((ReportDocument)crpRPPayrollPayslipVerticalPerDay2Column2).ReportDefinition.Sections["GroupHeaderSection1"];
					TextObject val2 = (TextObject)val.ReportObjects["txtPeriodDate"];
					val2.Text = Strings.Format(datStartDate, "MM/dd/yyyy") + " - " + Strings.Format(datEndDate, "MM/dd/yyyy");
					val2 = (TextObject)val.ReportObjects["txtFooter"];
					val2.Text = strFooterRemark;
					val2 = (TextObject)val.ReportObjects["txtCompanyName"];
					val2.Text = strBusinessName;
					((ReportDocument)crpRPPayrollPayslipVerticalPerDay2Column2).SetDataSource(myPublicDS);
					crpViewer.ReportSource = crpRPPayrollPayslipVerticalPerDay2Column2;
				}
				else
				{
					Section val = ((ReportDocument)crpRPPayrollPayslipVertical2Column2).ReportDefinition.Sections["GroupHeaderSection1"];
					TextObject val2 = (TextObject)val.ReportObjects["txtPeriodDate"];
					val2.Text = Strings.Format(datStartDate, "MM/dd/yyyy") + " - " + Strings.Format(datEndDate, "MM/dd/yyyy");
					val2 = (TextObject)val.ReportObjects["txtFooter"];
					val2.Text = strFooterRemark;
					val2 = (TextObject)val.ReportObjects["txtCompanyName"];
					val2.Text = strBusinessName;
					((ReportDocument)crpRPPayrollPayslipVertical2Column2).SetDataSource(myPublicDS);
					crpViewer.ReportSource = crpRPPayrollPayslipVertical2Column2;
				}
			}
			else if (Operators.CompareString(strReportType, "Half", TextCompare: false) == 0)
			{
				crpRPPayrollPayslipHalf crpRPPayrollPayslipHalf2 = new crpRPPayrollPayslipHalf();
				crpRPPayrollPayslipHalfPPerDay crpRPPayrollPayslipHalfPPerDay2 = new crpRPPayrollPayslipHalfPPerDay();
				if (modFunctions.GetCompanyShowAttendancePerDay() == 1)
				{
					Section val = ((ReportDocument)crpRPPayrollPayslipHalfPPerDay2).ReportDefinition.Sections["Section1"];
					TextObject val2 = (TextObject)val.ReportObjects["txtPeriodDate"];
					val2.Text = Strings.Format(datStartDate, "MM/dd/yyyy") + " - " + Strings.Format(datEndDate, "MM/dd/yyyy");
					val2 = (TextObject)val.ReportObjects["txtCompanyName"];
					val2.Text = strBusinessName;
					((ReportDocument)crpRPPayrollPayslipHalfPPerDay2).SetDataSource(myPublicDS);
					crpViewer.ReportSource = crpRPPayrollPayslipHalfPPerDay2;
				}
				else
				{
					Section val = ((ReportDocument)crpRPPayrollPayslipHalf2).ReportDefinition.Sections["Section1"];
					TextObject val2 = (TextObject)val.ReportObjects["txtPeriodDate"];
					val2.Text = Strings.Format(datStartDate, "MM/dd/yyyy") + " - " + Strings.Format(datEndDate, "MM/dd/yyyy");
					val2 = (TextObject)val.ReportObjects["txtCompanyName"];
					val2.Text = strBusinessName;
					((ReportDocument)crpRPPayrollPayslipHalf2).SetDataSource(myPublicDS);
					crpViewer.ReportSource = crpRPPayrollPayslipHalf2;
				}
			}
			break;
		case "frmRPPayslip":
			if (Operators.CompareString(strReportType, "Vertical", TextCompare: false) == 0)
			{
				crpRPPayslipVertical crpRPPayslipVertical2 = new crpRPPayslipVertical();
				crpRPPayslipVerticalPerDay crpRPPayslipVerticalPerDay2 = new crpRPPayslipVerticalPerDay();
				if (modFunctions.GetCompanyShowAttendancePerDay() == 1)
				{
					Section val = ((ReportDocument)crpRPPayslipVerticalPerDay2).ReportDefinition.Sections["GroupHeaderSection1"];
					TextObject val2 = (TextObject)val.ReportObjects["txtPeriodDate"];
					val2.Text = Strings.Format(datStartDate, "MM/dd/yyyy") + " - " + Strings.Format(datEndDate, "MM/dd/yyyy");
					val2 = (TextObject)val.ReportObjects["txtPaySlipNo"];
					val2.Text = Conversions.ToString(intPaySlipNo);
					val2 = (TextObject)val.ReportObjects["txtClaimDate"];
					val2.Text = Strings.Format(datClaimDate, "MM/dd/yyyy");
					val2 = (TextObject)val.ReportObjects["txtFooter"];
					val2.Text = strFooterRemark;
					val2 = (TextObject)val.ReportObjects["txtCompanyName"];
					val2.Text = strBusinessName;
					((ReportDocument)crpRPPayslipVerticalPerDay2).SetDataSource(myPublicDS);
					crpViewer.ReportSource = crpRPPayslipVerticalPerDay2;
				}
				else
				{
					Section val = ((ReportDocument)crpRPPayslipVertical2).ReportDefinition.Sections["GroupHeaderSection1"];
					TextObject val2 = (TextObject)val.ReportObjects["txtPeriodDate"];
					val2.Text = Strings.Format(datStartDate, "MM/dd/yyyy") + " - " + Strings.Format(datEndDate, "MM/dd/yyyy");
					val2 = (TextObject)val.ReportObjects["txtPaySlipNo"];
					val2.Text = Conversions.ToString(intPaySlipNo);
					val2 = (TextObject)val.ReportObjects["txtClaimDate"];
					val2.Text = Strings.Format(datClaimDate, "MM/dd/yyyy");
					val2 = (TextObject)val.ReportObjects["txtFooter"];
					val2.Text = strFooterRemark;
					val2 = (TextObject)val.ReportObjects["txtCompanyName"];
					val2.Text = strBusinessName;
					((ReportDocument)crpRPPayslipVertical2).SetDataSource(myPublicDS);
					crpViewer.ReportSource = crpRPPayslipVertical2;
				}
			}
			else if (Operators.CompareString(strReportType, "Vertical 2C", TextCompare: false) == 0)
			{
				crpRPPayslipVertical2Column crpRPPayslipVertical2Column2 = new crpRPPayslipVertical2Column();
				crpRPPayslipVerticalPerDay2Column crpRPPayslipVerticalPerDay2Column2 = new crpRPPayslipVerticalPerDay2Column();
				if (modFunctions.GetCompanyShowAttendancePerDay() == 1)
				{
					Section val = ((ReportDocument)crpRPPayslipVerticalPerDay2Column2).ReportDefinition.Sections["GroupHeaderSection1"];
					TextObject val2 = (TextObject)val.ReportObjects["txtPeriodDate"];
					val2.Text = Strings.Format(datStartDate, "MM/dd/yyyy") + " - " + Strings.Format(datEndDate, "MM/dd/yyyy");
					val2 = (TextObject)val.ReportObjects["txtPaySlipNo"];
					val2.Text = Conversions.ToString(intPaySlipNo);
					val2 = (TextObject)val.ReportObjects["txtClaimDate"];
					val2.Text = Strings.Format(datClaimDate, "MM/dd/yyyy");
					val2 = (TextObject)val.ReportObjects["txtFooter"];
					val2.Text = strFooterRemark;
					val2 = (TextObject)val.ReportObjects["txtCompanyName"];
					val2.Text = strBusinessName;
					((ReportDocument)crpRPPayslipVerticalPerDay2Column2).SetDataSource(myPublicDS);
					crpViewer.ReportSource = crpRPPayslipVerticalPerDay2Column2;
				}
				else
				{
					Section val = ((ReportDocument)crpRPPayslipVertical2Column2).ReportDefinition.Sections["GroupHeaderSection1"];
					TextObject val2 = (TextObject)val.ReportObjects["txtPeriodDate"];
					val2.Text = Strings.Format(datStartDate, "MM/dd/yyyy") + " - " + Strings.Format(datEndDate, "MM/dd/yyyy");
					val2 = (TextObject)val.ReportObjects["txtPaySlipNo"];
					val2.Text = Conversions.ToString(intPaySlipNo);
					val2 = (TextObject)val.ReportObjects["txtClaimDate"];
					val2.Text = Strings.Format(datClaimDate, "MM/dd/yyyy");
					val2 = (TextObject)val.ReportObjects["txtFooter"];
					val2.Text = strFooterRemark;
					val2 = (TextObject)val.ReportObjects["txtCompanyName"];
					val2.Text = strBusinessName;
					((ReportDocument)crpRPPayslipVertical2Column2).SetDataSource(myPublicDS);
					crpViewer.ReportSource = crpRPPayslipVertical2Column2;
				}
			}
			else if (Operators.CompareString(strReportType, "Half", TextCompare: false) == 0)
			{
				crpRPPayslipHalf crpRPPayslipHalf2 = new crpRPPayslipHalf();
				crpRPPayslipHalfPPerDay crpRPPayslipHalfPPerDay2 = new crpRPPayslipHalfPPerDay();
				if (modFunctions.GetCompanyShowAttendancePerDay() == 1)
				{
					Section val = ((ReportDocument)crpRPPayslipHalfPPerDay2).ReportDefinition.Sections["Section1"];
					TextObject val2 = (TextObject)val.ReportObjects["txtPeriodDate"];
					val2.Text = Strings.Format(datStartDate, "MM/dd/yyyy") + " - " + Strings.Format(datEndDate, "MM/dd/yyyy");
					val2 = (TextObject)val.ReportObjects["txtPaySlipNo"];
					val2.Text = Conversions.ToString(intPaySlipNo);
					val2 = (TextObject)val.ReportObjects["txtClaimDate"];
					val2.Text = Strings.Format(datClaimDate, "MM/dd/yyyy");
					val2 = (TextObject)val.ReportObjects["txtCompanyName"];
					val2.Text = strBusinessName;
					((ReportDocument)crpRPPayslipHalfPPerDay2).SetDataSource(myPublicDS);
					crpViewer.ReportSource = crpRPPayslipHalfPPerDay2;
				}
				else
				{
					Section val = ((ReportDocument)crpRPPayslipHalf2).ReportDefinition.Sections["Section1"];
					TextObject val2 = (TextObject)val.ReportObjects["txtPeriodDate"];
					val2.Text = Strings.Format(datStartDate, "MM/dd/yyyy") + " - " + Strings.Format(datEndDate, "MM/dd/yyyy");
					val2 = (TextObject)val.ReportObjects["txtPaySlipNo"];
					val2.Text = Conversions.ToString(intPaySlipNo);
					val2 = (TextObject)val.ReportObjects["txtClaimDate"];
					val2.Text = Strings.Format(datClaimDate, "MM/dd/yyyy");
					val2 = (TextObject)val.ReportObjects["txtCompanyName"];
					val2.Text = strBusinessName;
					((ReportDocument)crpRPPayslipHalf2).SetDataSource(myPublicDS);
					crpViewer.ReportSource = crpRPPayslipHalf2;
				}
			}
			break;
		case "frmRPPhilhealth":
		{
			crpRPPhilhealth crpRPPhilhealth2 = new crpRPPhilhealth();
			Section val = ((ReportDocument)crpRPPhilhealth2).ReportDefinition.Sections["Section1"];
			TextObject val2 = (TextObject)val.ReportObjects["txtPhilhealthNo"];
			val2.Text = strOwnerPhilhealthNo;
			val2 = (TextObject)val.ReportObjects["txtTIN"];
			val2.Text = strOwnerTIN;
			val2 = (TextObject)val.ReportObjects["txtBusinessName"];
			val2.Text = strBusinessName;
			val2 = (TextObject)val.ReportObjects["txtBusinessAddress"];
			val2.Text = strBusinessAddress;
			val2 = (TextObject)val.ReportObjects["txtApplicablePeriod"];
			val2.Text = strApplicablePeriod;
			val = ((ReportDocument)crpRPPhilhealth2).ReportDefinition.Sections["Section4"];
			val2 = (TextObject)val.ReportObjects["txtPaymentApplicablePeriod"];
			val2.Text = strPaymentApplicablePeriod;
			val2 = (TextObject)val.ReportObjects["txtAcknowledgementReceiptNo"];
			val2.Text = strAcknowledgementReceiptNo;
			val2 = (TextObject)val.ReportObjects["txtTransactionDate"];
			if (Operators.CompareString(strPaymentApplicablePeriod, "", TextCompare: false) == 0)
			{
				val2.Text = "";
			}
			else
			{
				val2.Text = Strings.Format(datTransactionDate, "MMM , yyyy");
			}
			val2 = (TextObject)val.ReportObjects["txtRemittedAmount"];
			if (decimal.Compare(decRemittedAmount, 0m) == 0)
			{
				val2.Text = "";
			}
			else
			{
				val2.Text = Strings.Format(decRemittedAmount, "#,##0.00");
			}
			val2 = (TextObject)val.ReportObjects["txtAdminName"];
			val2.Text = strAdminSignatory;
			val2 = (TextObject)val.ReportObjects["txtAdminTitle"];
			val2.Text = strAdminTitle;
			((ReportDocument)crpRPPhilhealth2).SetDataSource(myPublicDS);
			crpViewer.ReportSource = crpRPPhilhealth2;
			break;
		}
		case "frmRPSSS":
		{
			crpRPSSSCertificate crpRPSSSCertificate2 = new crpRPSSSCertificate();
			crpRPSSS crpRPSSS2 = new crpRPSSS();
			crpRPSSSContributionSalary crpRPSSSContributionSalary2 = new crpRPSSSContributionSalary();
			if (Operators.CompareString(strReportType, "CONTRIBUTION & SALARY", TextCompare: false) == 0)
			{
				Section val = ((ReportDocument)crpRPSSSContributionSalary2).ReportDefinition.Sections["Section1"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				((ReportDocument)crpRPSSSContributionSalary2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpRPSSSContributionSalary2;
			}
			else if (Operators.CompareString(strReportType, "CERTIFICATE", TextCompare: false) == 0)
			{
				Section val = ((ReportDocument)crpRPSSSCertificate2).ReportDefinition.Sections["Section4"];
				TextObject val2 = (TextObject)val.ReportObjects["txtSSSFileName"];
				val2.Text = strSSSFileName;
				val2 = (TextObject)val.ReportObjects["txtSSSBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtSSSNo"];
				val2.Text = strSSSNo;
				val2 = (TextObject)val.ReportObjects["txtSSSPeriod"];
				val2.Text = strApplicablePeriod;
				val2 = (TextObject)val.ReportObjects["txtSSSSBRNo"];
				val2.Text = strSSSSBRNo;
				val2 = (TextObject)val.ReportObjects["txtDatePaid"];
				val2.Text = Conversions.ToString(datSSSDatePaid);
				val2 = (TextObject)val.ReportObjects["txtSSSAmount"];
				val2.Text = Strings.Format(decSSSAmount, "#,##0.00");
				((ReportDocument)crpRPSSSCertificate2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpRPSSSCertificate2;
			}
			else
			{
				Section val = ((ReportDocument)crpRPSSS2).ReportDefinition.Sections["Section1"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtFilename"];
				val2.Text = strSSSFileName;
				((ReportDocument)crpRPSSS2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpRPSSS2;
			}
			break;
		}
		case "frmRPSSSLoan":
		{
			Section val;
			TextObject val2;
			if (Operators.CompareString(strReportType, "ML1 Individual", TextCompare: false) == 0)
			{
				crpRPSSSLoanML1Individual crpRPSSSLoanML1Individual2 = new crpRPSSSLoanML1Individual();
				val = ((ReportDocument)crpRPSSSLoanML1Individual2).ReportDefinition.Sections["Section1"];
				val2 = (TextObject)val.ReportObjects["txtERIDNumber"];
				val2.Text = strOwnerSSSNo;
				val2 = (TextObject)val.ReportObjects["txtBillingMonth"];
				val2.Text = strApplicablePeriod;
				val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtAddress"];
				val2.Text = strBusinessAddress;
				val2 = (TextObject)val.ReportObjects["txtERName"];
				val2.Text = Strings.Trim(strAdminSignatory);
				val2 = (TextObject)val.ReportObjects["txtERTitle"];
				val2.Text = Strings.Trim(strAdminTitle);
				((ReportDocument)crpRPSSSLoanML1Individual2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpRPSSSLoanML1Individual2;
				break;
			}
			if (Operators.CompareString(strReportType, "ML1 All", TextCompare: false) == 0)
			{
				crpRPSSSLoanML1All crpRPSSSLoanML1All2 = new crpRPSSSLoanML1All();
				val = ((ReportDocument)crpRPSSSLoanML1All2).ReportDefinition.Sections["Section1"];
				val2 = (TextObject)val.ReportObjects["txtERIDNumber"];
				val2.Text = strOwnerSSSNo;
				val2 = (TextObject)val.ReportObjects["txtBillingMonth"];
				val2.Text = strApplicablePeriod;
				val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtAddress"];
				val2.Text = strBusinessAddress;
				val2 = (TextObject)val.ReportObjects["txtERName"];
				val2.Text = Strings.Trim(strAdminSignatory);
				val2 = (TextObject)val.ReportObjects["txtERTitle"];
				val2.Text = Strings.Trim(strAdminTitle);
				((ReportDocument)crpRPSSSLoanML1All2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpRPSSSLoanML1All2;
				break;
			}
			crpRPSSSLoan crpRPSSSLoan2 = new crpRPSSSLoan();
			val = ((ReportDocument)crpRPSSSLoan2).ReportDefinition.Sections["Section1"];
			val2 = (TextObject)val.ReportObjects["txtERIDNumber"];
			val2.Text = strOwnerSSSNo;
			val2 = (TextObject)val.ReportObjects["txtBillingMonth"];
			val2.Text = strApplicablePeriod;
			val2 = (TextObject)val.ReportObjects["txtERName"];
			string left11 = strTaxPayerType;
			if (Operators.CompareString(left11, "I", TextCompare: false) != 0)
			{
				if (Operators.CompareString(left11, "N", TextCompare: false) == 0)
				{
					val2.Text = strBusinessName;
				}
			}
			else
			{
				val2.Text = strOwnerFirstName + " " + strOwnerMiddleName + " " + strOwnerLastName + " / " + strBusinessName;
			}
			val2 = (TextObject)val.ReportObjects["txtERCount"];
			val2.Text = Conversions.ToString(intSSSLoanTotalCount);
			val2 = (TextObject)val.ReportObjects["txtAmountDue"];
			val2.Text = Strings.Format(decSSSLoanAmountDue, "#,##0.00");
			val2 = (TextObject)val.ReportObjects["txtAmountPaid"];
			val2.Text = Strings.Format(decSSSLoanAmountPaid, "#,##0.00");
			((ReportDocument)crpRPSSSLoan2).SetDataSource(myPublicDS);
			crpViewer.ReportSource = crpRPSSSLoan2;
			break;
		}
		case "frmRPTrip":
		{
			crpTripSummary crpTripSummary2 = new crpTripSummary();
			Section val = ((ReportDocument)crpTripSummary2).ReportDefinition.Sections["Section1"];
			((ReportDocument)crpTripSummary2).SetDataSource(myPublicDS);
			crpViewer.ReportSource = crpTripSummary2;
			break;
		}
		case "frmRPWithholdingTax":
			if (Operators.CompareString(strReportType, "Withholding Tax List", TextCompare: false) == 0)
			{
				crpRPWithholdingTaxMonthly crpRPWithholdingTaxMonthly2 = new crpRPWithholdingTaxMonthly();
				Section val = ((ReportDocument)crpRPWithholdingTaxMonthly2).ReportDefinition.Sections["PageHeaderSection2"];
				TextObject val2 = (TextObject)val.ReportObjects["txtBusinessName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtPeriod"];
				val2.Text = "Alphabetical List of Employee from whom taxes were withheld for the " + strReportSubTitle;
				val2 = (TextObject)val.ReportObjects["txtOwnerTIN"];
				val2.Text = strOwnerTIN;
				val = ((ReportDocument)crpRPWithholdingTaxMonthly2).ReportDefinition.Sections["Section4"];
				val2 = (TextObject)val.ReportObjects["txtAdminName"];
				val2.Text = strAdminSignatory;
				val2 = (TextObject)val.ReportObjects["txtAdminTitle"];
				val2.Text = strAdminTitle;
				((ReportDocument)crpRPWithholdingTaxMonthly2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpRPWithholdingTaxMonthly2;
			}
			else if (Operators.CompareString(strReportType, "1601-C Form", TextCompare: false) == 0)
			{
				crpRPBIR1601C crpRPBIR1601C2 = new crpRPBIR1601C();
				string expression = strOwnerTIN;
				expression = Strings.Replace(expression, "-", "");
				Section val = ((ReportDocument)crpRPBIR1601C2).ReportDefinition.Sections["Section1"];
				TextObject val2 = (TextObject)val.ReportObjects["txtTin1"];
				val2.Text = Strings.Mid(expression, 1, 3);
				val2 = (TextObject)val.ReportObjects["txtTin2"];
				val2.Text = Strings.Mid(expression, 4, 3);
				val2 = (TextObject)val.ReportObjects["txtTin3"];
				val2.Text = Strings.Mid(expression, 7, 3);
				val2 = (TextObject)val.ReportObjects["txtRDOCode"];
				val2.Text = strOwnerRDOCode;
				val2 = (TextObject)val.ReportObjects["txtZIPCode"];
				val2.Text = strOwnerZIPCode;
				val2 = (TextObject)val.ReportObjects["txtName"];
				val2.Text = strBusinessName;
				val2 = (TextObject)val.ReportObjects["txtAddress"];
				val2.Text = strBusinessAddress;
				if (Operators.CompareString(strTaxPayerType, "N", TextCompare: false) == 0)
				{
					val2 = (TextObject)val.ReportObjects["txtIndividual"];
					val2.Text = "";
					val2 = (TextObject)val.ReportObjects["txtNonIndividual"];
					val2.Text = strBIRSignatory;
				}
				else
				{
					val2 = (TextObject)val.ReportObjects["txtIndividual"];
					val2.Text = strBIRSignatory;
					val2 = (TextObject)val.ReportObjects["txtNonIndividual"];
					val2.Text = "";
				}
				((ReportDocument)crpRPBIR1601C2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpRPBIR1601C2;
			}
			else if (Operators.CompareString(strReportType, "1601-C Form Summary 1", TextCompare: false) == 0)
			{
				crpRPBIR1601CSummary crpRPBIR1601CSummary2 = new crpRPBIR1601CSummary();
				_ = strOwnerTIN;
				((ReportDocument)crpRPBIR1601CSummary2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpRPBIR1601CSummary2;
			}
			else if (Operators.CompareString(strReportType, "1601-C Form Summary 2", TextCompare: false) == 0)
			{
				crpRPBIR1601CSummaryFlip crpRPBIR1601CSummaryFlip2 = new crpRPBIR1601CSummaryFlip();
				_ = strOwnerTIN;
				((ReportDocument)crpRPBIR1601CSummaryFlip2).SetDataSource(myPublicDS);
				crpViewer.ReportSource = crpRPBIR1601CSummaryFlip2;
			}
			break;
		default:
			modMessages.ReportError();
			Close();
			break;
		}
	}

	private void frmRPReportViewer_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmRPReportViewer_Load(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = "SELECT * FROM Company_Profile";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		sqlDataReader.Read();
		sqlDataReader.Close();
		sqlConnection.Close();
		WindowState = FormWindowState.Maximized;
	}

	private void frmRPReportViewer_Resize(object sender, EventArgs e)
	{
		checked
		{
			((Control)(object)crpViewer).Height = Height - 60;
			((Control)(object)crpViewer).Width = Width - 25;
			btnMinimize.Left = btnClose.Left - 30;
			btnTitle.Width = btnMinimize.Left - 18;
		}
	}
}
