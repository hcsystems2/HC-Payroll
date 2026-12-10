using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Payroll_App.My.Resources;

namespace Payroll_App;

[DesignerGenerated]
public class frmMain : Form
{
	private bool blnPass;

	private string strPayslipType;

	private bool drag;

	private int mousex;

	private int mousey;

	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("btnUTCompanyProfile")]
	private Button _btnUTCompanyProfile;

	[CompilerGenerated]
	[AccessedThroughProperty("Button3")]
	private Button _Button3;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRFTablePagibig")]
	private Button _btnRFTablePagibig;

	[CompilerGenerated]
	[AccessedThroughProperty("btnUTModule")]
	private Button _btnUTModule;

	[CompilerGenerated]
	[AccessedThroughProperty("btnUTPosition")]
	private Button _btnUTPosition;

	[CompilerGenerated]
	[AccessedThroughProperty("btnUTUser")]
	private Button _btnUTUser;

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
	[AccessedThroughProperty("btnUTDatabaseBackUp")]
	private Button _btnUTDatabaseBackUp;

	[CompilerGenerated]
	[AccessedThroughProperty("btnUTDatabaseRestore")]
	private Button _btnUTDatabaseRestore;

	[CompilerGenerated]
	[AccessedThroughProperty("btnUTTransactionPost")]
	private Button _btnUTTransactionPost;

	[CompilerGenerated]
	[AccessedThroughProperty("btnUTTransactionUnpost")]
	private Button _btnUTTransactionUnpost;

	[CompilerGenerated]
	[AccessedThroughProperty("btnUTProvince")]
	private Button _btnUTProvince;

	[CompilerGenerated]
	[AccessedThroughProperty("btnUTCity")]
	private Button _btnUTCity;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRFTableSSS")]
	private Button _btnRFTableSSS;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRFPhilhealth")]
	private Button _btnRFPhilhealth;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRFTableAnnualIncomeTax")]
	private Button _btnRFTableAnnualIncomeTax;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRFTableWithholdingTax")]
	private Button _btnRFTableWithholdingTax;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRFTaxStatus")]
	private Button _btnRFTaxStatus;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRFEmployee")]
	private Button _btnRFEmployee;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRFDayTypeRate")]
	private Button _btnRFDayTypeRate;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRFDeparment")]
	private Button _btnRFDeparment;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRFGrouping")]
	private Button _btnRFGrouping;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlReference")]
	private Panel _pnlReference;

	[CompilerGenerated]
	[AccessedThroughProperty("btnPnlReference")]
	private Button _btnPnlReference;

	[CompilerGenerated]
	[AccessedThroughProperty("btnPnlUtility")]
	private Button _btnPnlUtility;

	[CompilerGenerated]
	[AccessedThroughProperty("btnPnlReport")]
	private Button _btnPnlReport;

	[CompilerGenerated]
	[AccessedThroughProperty("btnPnlTransaction")]
	private Button _btnPnlTransaction;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlUtility")]
	private Panel _pnlUtility;

	[CompilerGenerated]
	[AccessedThroughProperty("btnUTMonitor")]
	private Button _btnUTMonitor;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlTransaction")]
	private Panel _pnlTransaction;

	[CompilerGenerated]
	[AccessedThroughProperty("btnTSPagibigLoan")]
	private Button _btnTSPagibigLoan;

	[CompilerGenerated]
	[AccessedThroughProperty("btnTSSSSLoan")]
	private Button _btnTSSSSLoan;

	[CompilerGenerated]
	[AccessedThroughProperty("btnTSCompanyLoan")]
	private Button _btnTSCompanyLoan;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRFAdjustment")]
	private Button _btnRFAdjustment;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRFBenefit")]
	private Button _btnRFBenefit;

	[CompilerGenerated]
	[AccessedThroughProperty("btnSSSPayment")]
	private Button _btnSSSPayment;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRFTableBenefit")]
	private Button _btnRFTableBenefit;

	[CompilerGenerated]
	[AccessedThroughProperty("btnUTDayType")]
	private Button _btnUTDayType;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRFOtherFormCompensation")]
	private Button _btnRFOtherFormCompensation;

	[CompilerGenerated]
	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[CompilerGenerated]
	[AccessedThroughProperty("btnTSPayroll")]
	private Button _btnTSPayroll;

	[CompilerGenerated]
	[AccessedThroughProperty("Button4")]
	private Button _Button4;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlReport")]
	private Panel _pnlReport;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRPPayroll")]
	private Button _btnRPPayroll;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRPPagibig")]
	private Button _btnRPPagibig;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRPSSS")]
	private Button _btnRPSSS;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRPPhilhealth")]
	private Button _btnRPPhilhealth;

	[CompilerGenerated]
	[AccessedThroughProperty("Button5")]
	private Button _Button5;

	[CompilerGenerated]
	[AccessedThroughProperty("btnTSPayslip")]
	private Button _btnTSPayslip;

	[CompilerGenerated]
	[AccessedThroughProperty("btnPhilhealthPayment")]
	private Button _btnPhilhealthPayment;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRPSSSLoan")]
	private Button _btnRPSSSLoan;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRPPagibigLoan")]
	private Button _btnRPPagibigLoan;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRPBIR1601C")]
	private Button _btnRPBIR1601C;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRPBIRAlphalist")]
	private Button _btnRPBIRAlphalist;

	[CompilerGenerated]
	[AccessedThroughProperty("btnTSPreviousEmployment")]
	private Button _btnTSPreviousEmployment;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRPPayrollIndividual")]
	private Button _btnRPPayrollIndividual;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRFServiceIncentiveLeave")]
	private Button _btnRFServiceIncentiveLeave;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRPPayment")]
	private Button _btnRPPayment;

	[CompilerGenerated]
	[AccessedThroughProperty("btnPagibigPayment")]
	private Button _btnPagibigPayment;

	[CompilerGenerated]
	[AccessedThroughProperty("btnWithholdingTaxPayment")]
	private Button _btnWithholdingTaxPayment;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRPIncompleteAttendance")]
	private Button _btnRPIncompleteAttendance;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRPAttendance")]
	private Button _btnRPAttendance;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRPLeave")]
	private Button _btnRPLeave;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRPListing")]
	private Button _btnRPListing;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRPEmployeeLoan")]
	private Button _btnRPEmployeeLoan;

	[CompilerGenerated]
	[AccessedThroughProperty("btnTSPayrollPosting")]
	private Button _btnTSPayrollPosting;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRPExpenses")]
	private Button _btnRPExpenses;

	[CompilerGenerated]
	[AccessedThroughProperty("btnLoanApproval")]
	private Button _btnLoanApproval;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRFDefaultAttendance")]
	private Button _btnRFDefaultAttendance;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCompanyName")]
	private Label _lblCompanyName;

	[CompilerGenerated]
	[AccessedThroughProperty("lblVersion")]
	private Label _lblVersion;

	[CompilerGenerated]
	[AccessedThroughProperty("picDefault")]
	private PictureBox _picDefault;

	[CompilerGenerated]
	[AccessedThroughProperty("picProfile")]
	private PictureBox _picProfile;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRFItem")]
	private Button _btnRFItem;

	[CompilerGenerated]
	[AccessedThroughProperty("btnTSIssueItem")]
	private Button _btnTSIssueItem;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRPIssuedItem")]
	private Button _btnRPIssuedItem;

	[CompilerGenerated]
	[AccessedThroughProperty("btnTSOffPayroll")]
	private Button _btnTSOffPayroll;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRPOffPayroll")]
	private Button _btnRPOffPayroll;

	[CompilerGenerated]
	[AccessedThroughProperty("btnTSOffPayslip")]
	private Button _btnTSOffPayslip;

	[CompilerGenerated]
	[AccessedThroughProperty("btnTSOffPayrollPosting")]
	private Button _btnTSOffPayrollPosting;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRPOffPayrollIndividual")]
	private Button _btnRPOffPayrollIndividual;

	[CompilerGenerated]
	[AccessedThroughProperty("btnTSCurrentEmployment")]
	private Button _btnTSCurrentEmployment;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRPManagementIncentive")]
	private Button _btnRPManagementIncentive;

	[CompilerGenerated]
	[AccessedThroughProperty("btnUTChangePassword")]
	private Button _btnUTChangePassword;

	[CompilerGenerated]
	[AccessedThroughProperty("lblSubTitle")]
	private Label _lblSubTitle;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRPBasicSalary")]
	private Button _btnRPBasicSalary;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRPBenefitOFC")]
	private Button _btnRPBenefitOFC;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRPCurrentPreviousEmployment")]
	private Button _btnRPCurrentPreviousEmployment;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRPAdjustment")]
	private Button _btnRPAdjustment;

	[CompilerGenerated]
	[AccessedThroughProperty("btnTSEmployeeStatus")]
	private Button _btnTSEmployeeStatus;

	[CompilerGenerated]
	[AccessedThroughProperty("btnTSBatchAdjustment")]
	private Button _btnTSBatchAdjustment;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRFOtherCompany")]
	private Button _btnRFOtherCompany;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRFUOBenefit")]
	private Button _btnRFUOBenefit;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRFDestination")]
	private Button _btnRFDestination;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRFTripTypeRate")]
	private Button _btnRFTripTypeRate;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRPTrip")]
	private Button _btnRPTrip;

	[CompilerGenerated]
	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[CompilerGenerated]
	[AccessedThroughProperty("btnTSBatchAdjustmentSalaryRate")]
	private Button _btnTSBatchAdjustmentSalaryRate;

	[CompilerGenerated]
	[AccessedThroughProperty("btnTSPayslip13th")]
	private Button _btnTSPayslip13th;

	[CompilerGenerated]
	[AccessedThroughProperty("btnTSPayslipSIL")]
	private Button _btnTSPayslipSIL;

	[CompilerGenerated]
	[AccessedThroughProperty("btnRFUODayTypeRate")]
	private Button _btnRFUODayTypeRate;

	[CompilerGenerated]
	[AccessedThroughProperty("btnTSOffPayslip13th")]
	private Button _btnTSOffPayslip13th;

	[CompilerGenerated]
	[AccessedThroughProperty("btnTSOffPayslipSIL")]
	private Button _btnTSOffPayslipSIL;

	[CompilerGenerated]
	[AccessedThroughProperty("btnTSMemo")]
	private Button _btnTSMemo;

	[CompilerGenerated]
	[AccessedThroughProperty("bnUtilityMemoWriter")]
	private Button _bnUtilityMemoWriter;

	[CompilerGenerated]
	[AccessedThroughProperty("btnTSEmployeeExplanation")]
	private Button _btnTSEmployeeExplanation;

	[CompilerGenerated]
	[AccessedThroughProperty("btnTSMenuPayment")]
	private Button _btnTSMenuPayment;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlTSOther")]
	private Panel _pnlTSOther;

	[CompilerGenerated]
	[AccessedThroughProperty("btnTSMenuOther")]
	private Button _btnTSMenuOther;

	[CompilerGenerated]
	[AccessedThroughProperty("btnTSMenuPayslip")]
	private Button _btnTSMenuPayslip;

	[CompilerGenerated]
	[AccessedThroughProperty("btnTSMenuPayroll")]
	private Button _btnTSMenuPayroll;

	[CompilerGenerated]
	[AccessedThroughProperty("btnTSMenuMemo")]
	private Button _btnTSMenuMemo;

	[CompilerGenerated]
	[AccessedThroughProperty("btnTSMenuLoan")]
	private Button _btnTSMenuLoan;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlTSLoan")]
	private Panel _pnlTSLoan;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlTSMemo")]
	private Panel _pnlTSMemo;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlTSPayslip")]
	private Panel _pnlTSPayslip;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlTSPayroll")]
	private Panel _pnlTSPayroll;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlTSPayment")]
	private Panel _pnlTSPayment;

	[CompilerGenerated]
	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[CompilerGenerated]
	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[CompilerGenerated]
	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[CompilerGenerated]
	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[CompilerGenerated]
	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[CompilerGenerated]
	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[CompilerGenerated]
	[AccessedThroughProperty("btnTSPayslipExcelConsolidation")]
	private Button _btnTSPayslipExcelConsolidation;

	[CompilerGenerated]
	[AccessedThroughProperty("lblRemote")]
	private Label _lblRemote;

	internal virtual Button btnUTCompanyProfile
	{
		[CompilerGenerated]
		get
		{
			return _btnUTCompanyProfile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnUTCompanyProfile_Click;
			Button button = _btnUTCompanyProfile;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnUTCompanyProfile = value;
			button = _btnUTCompanyProfile;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button Button3
	{
		[CompilerGenerated]
		get
		{
			return _Button3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Button3 = value;
		}
	}

	internal virtual Button btnRFTablePagibig
	{
		[CompilerGenerated]
		get
		{
			return _btnRFTablePagibig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRFTablePagibig_Click;
			Button button = _btnRFTablePagibig;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRFTablePagibig = value;
			button = _btnRFTablePagibig;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnUTModule
	{
		[CompilerGenerated]
		get
		{
			return _btnUTModule;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnUTModule_Click;
			Button button = _btnUTModule;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnUTModule = value;
			button = _btnUTModule;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnUTPosition
	{
		[CompilerGenerated]
		get
		{
			return _btnUTPosition;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnUTPosition_Click;
			Button button = _btnUTPosition;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnUTPosition = value;
			button = _btnUTPosition;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnUTUser
	{
		[CompilerGenerated]
		get
		{
			return _btnUTUser;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnUTUser_Click;
			Button button = _btnUTUser;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnUTUser = value;
			button = _btnUTUser;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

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

	internal virtual Button btnUTDatabaseBackUp
	{
		[CompilerGenerated]
		get
		{
			return _btnUTDatabaseBackUp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnUTDatabaseBackUp_Click;
			Button button = _btnUTDatabaseBackUp;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnUTDatabaseBackUp = value;
			button = _btnUTDatabaseBackUp;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnUTDatabaseRestore
	{
		[CompilerGenerated]
		get
		{
			return _btnUTDatabaseRestore;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnUTDatabaseRestore_Click;
			Button button = _btnUTDatabaseRestore;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnUTDatabaseRestore = value;
			button = _btnUTDatabaseRestore;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnUTTransactionPost
	{
		[CompilerGenerated]
		get
		{
			return _btnUTTransactionPost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnUTTransactionPost_Click;
			Button button = _btnUTTransactionPost;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnUTTransactionPost = value;
			button = _btnUTTransactionPost;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnUTTransactionUnpost
	{
		[CompilerGenerated]
		get
		{
			return _btnUTTransactionUnpost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnUTTransactionUnpost_Click;
			Button button = _btnUTTransactionUnpost;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnUTTransactionUnpost = value;
			button = _btnUTTransactionUnpost;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnUTProvince
	{
		[CompilerGenerated]
		get
		{
			return _btnUTProvince;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnUTProvince_Click;
			Button button = _btnUTProvince;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnUTProvince = value;
			button = _btnUTProvince;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnUTCity
	{
		[CompilerGenerated]
		get
		{
			return _btnUTCity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnUTCity_Click;
			Button button = _btnUTCity;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnUTCity = value;
			button = _btnUTCity;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRFTableSSS
	{
		[CompilerGenerated]
		get
		{
			return _btnRFTableSSS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRFTableSSS_Click;
			Button button = _btnRFTableSSS;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRFTableSSS = value;
			button = _btnRFTableSSS;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRFPhilhealth
	{
		[CompilerGenerated]
		get
		{
			return _btnRFPhilhealth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRFPhilhealth_Click;
			Button button = _btnRFPhilhealth;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRFPhilhealth = value;
			button = _btnRFPhilhealth;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRFTableAnnualIncomeTax
	{
		[CompilerGenerated]
		get
		{
			return _btnRFTableAnnualIncomeTax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRFTableAnnualIncomeTax_Click;
			Button button = _btnRFTableAnnualIncomeTax;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRFTableAnnualIncomeTax = value;
			button = _btnRFTableAnnualIncomeTax;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRFTableWithholdingTax
	{
		[CompilerGenerated]
		get
		{
			return _btnRFTableWithholdingTax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRFTableWithholdingTax_Click;
			Button button = _btnRFTableWithholdingTax;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRFTableWithholdingTax = value;
			button = _btnRFTableWithholdingTax;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRFTaxStatus
	{
		[CompilerGenerated]
		get
		{
			return _btnRFTaxStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRFTaxStatus_Click;
			Button button = _btnRFTaxStatus;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRFTaxStatus = value;
			button = _btnRFTaxStatus;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRFEmployee
	{
		[CompilerGenerated]
		get
		{
			return _btnRFEmployee;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRFEmployee_Click;
			Button button = _btnRFEmployee;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRFEmployee = value;
			button = _btnRFEmployee;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRFDayTypeRate
	{
		[CompilerGenerated]
		get
		{
			return _btnRFDayTypeRate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRFDayTypeRate_Click;
			Button button = _btnRFDayTypeRate;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRFDayTypeRate = value;
			button = _btnRFDayTypeRate;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRFDeparment
	{
		[CompilerGenerated]
		get
		{
			return _btnRFDeparment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRFDeparment_Click;
			Button button = _btnRFDeparment;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRFDeparment = value;
			button = _btnRFDeparment;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRFGrouping
	{
		[CompilerGenerated]
		get
		{
			return _btnRFGrouping;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRFGrouping_Click;
			Button button = _btnRFGrouping;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRFGrouping = value;
			button = _btnRFGrouping;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Panel pnlReference
	{
		[CompilerGenerated]
		get
		{
			return _pnlReference;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlReference = value;
		}
	}

	internal virtual Button btnPnlReference
	{
		[CompilerGenerated]
		get
		{
			return _btnPnlReference;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnPnlReference_Click;
			Button button = _btnPnlReference;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnPnlReference = value;
			button = _btnPnlReference;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnPnlUtility
	{
		[CompilerGenerated]
		get
		{
			return _btnPnlUtility;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnPnlUtility_Click;
			Button button = _btnPnlUtility;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnPnlUtility = value;
			button = _btnPnlUtility;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnPnlReport
	{
		[CompilerGenerated]
		get
		{
			return _btnPnlReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnPnlReport_Click;
			Button button = _btnPnlReport;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnPnlReport = value;
			button = _btnPnlReport;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnPnlTransaction
	{
		[CompilerGenerated]
		get
		{
			return _btnPnlTransaction;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnPnlTransaction_Click;
			Button button = _btnPnlTransaction;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnPnlTransaction = value;
			button = _btnPnlTransaction;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Panel pnlUtility
	{
		[CompilerGenerated]
		get
		{
			return _pnlUtility;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlUtility = value;
		}
	}

	internal virtual Button btnUTMonitor
	{
		[CompilerGenerated]
		get
		{
			return _btnUTMonitor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnUTMonitor_Click;
			Button button = _btnUTMonitor;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnUTMonitor = value;
			button = _btnUTMonitor;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Panel pnlTransaction
	{
		[CompilerGenerated]
		get
		{
			return _pnlTransaction;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlTransaction = value;
		}
	}

	internal virtual Button btnTSPagibigLoan
	{
		[CompilerGenerated]
		get
		{
			return _btnTSPagibigLoan;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnTSPagibigLoan_Click;
			Button button = _btnTSPagibigLoan;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnTSPagibigLoan = value;
			button = _btnTSPagibigLoan;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnTSSSSLoan
	{
		[CompilerGenerated]
		get
		{
			return _btnTSSSSLoan;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnTSSSSLoan_Click;
			Button button = _btnTSSSSLoan;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnTSSSSLoan = value;
			button = _btnTSSSSLoan;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnTSCompanyLoan
	{
		[CompilerGenerated]
		get
		{
			return _btnTSCompanyLoan;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnTSCompanyLoan_Click;
			Button button = _btnTSCompanyLoan;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnTSCompanyLoan = value;
			button = _btnTSCompanyLoan;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRFAdjustment
	{
		[CompilerGenerated]
		get
		{
			return _btnRFAdjustment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRFSalaryAdjustment_Click;
			Button button = _btnRFAdjustment;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRFAdjustment = value;
			button = _btnRFAdjustment;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRFBenefit
	{
		[CompilerGenerated]
		get
		{
			return _btnRFBenefit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRFBenefit_Click;
			Button button = _btnRFBenefit;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRFBenefit = value;
			button = _btnRFBenefit;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnSSSPayment
	{
		[CompilerGenerated]
		get
		{
			return _btnSSSPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnSSSPayment_Click;
			Button button = _btnSSSPayment;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnSSSPayment = value;
			button = _btnSSSPayment;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRFTableBenefit
	{
		[CompilerGenerated]
		get
		{
			return _btnRFTableBenefit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRFTableBenefit_Click;
			Button button = _btnRFTableBenefit;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRFTableBenefit = value;
			button = _btnRFTableBenefit;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnUTDayType
	{
		[CompilerGenerated]
		get
		{
			return _btnUTDayType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnUTDayType_Click;
			Button button = _btnUTDayType;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnUTDayType = value;
			button = _btnUTDayType;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRFOtherFormCompensation
	{
		[CompilerGenerated]
		get
		{
			return _btnRFOtherFormCompensation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRFOtherFormCompensation_Click;
			Button button = _btnRFOtherFormCompensation;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRFOtherFormCompensation = value;
			button = _btnRFOtherFormCompensation;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button Button2
	{
		[CompilerGenerated]
		get
		{
			return _Button2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = Button2_Click;
			Button button = _Button2;
			if (button != null)
			{
				button.Click -= value2;
			}
			_Button2 = value;
			button = _Button2;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnTSPayroll
	{
		[CompilerGenerated]
		get
		{
			return _btnTSPayroll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnTSPayroll_Click;
			Button button = _btnTSPayroll;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnTSPayroll = value;
			button = _btnTSPayroll;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button Button4
	{
		[CompilerGenerated]
		get
		{
			return _Button4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = Button4_Click;
			Button button = _Button4;
			if (button != null)
			{
				button.Click -= value2;
			}
			_Button4 = value;
			button = _Button4;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Panel pnlReport
	{
		[CompilerGenerated]
		get
		{
			return _pnlReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlReport = value;
		}
	}

	internal virtual Button btnRPPayroll
	{
		[CompilerGenerated]
		get
		{
			return _btnRPPayroll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRPPayroll_Click;
			Button button = _btnRPPayroll;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRPPayroll = value;
			button = _btnRPPayroll;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRPPagibig
	{
		[CompilerGenerated]
		get
		{
			return _btnRPPagibig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRPPagibig_Click;
			Button button = _btnRPPagibig;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRPPagibig = value;
			button = _btnRPPagibig;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRPSSS
	{
		[CompilerGenerated]
		get
		{
			return _btnRPSSS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRPSSS_Click;
			Button button = _btnRPSSS;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRPSSS = value;
			button = _btnRPSSS;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRPPhilhealth
	{
		[CompilerGenerated]
		get
		{
			return _btnRPPhilhealth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRPPhilhealth_Click;
			Button button = _btnRPPhilhealth;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRPPhilhealth = value;
			button = _btnRPPhilhealth;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button Button5
	{
		[CompilerGenerated]
		get
		{
			return _Button5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = Button5_Click;
			Button button = _Button5;
			if (button != null)
			{
				button.Click -= value2;
			}
			_Button5 = value;
			button = _Button5;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnTSPayslip
	{
		[CompilerGenerated]
		get
		{
			return _btnTSPayslip;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnTSPayslip_Click;
			Button button = _btnTSPayslip;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnTSPayslip = value;
			button = _btnTSPayslip;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnPhilhealthPayment
	{
		[CompilerGenerated]
		get
		{
			return _btnPhilhealthPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnPhilhealthPayment_Click;
			Button button = _btnPhilhealthPayment;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnPhilhealthPayment = value;
			button = _btnPhilhealthPayment;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRPSSSLoan
	{
		[CompilerGenerated]
		get
		{
			return _btnRPSSSLoan;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRPSSSLoan_Click;
			Button button = _btnRPSSSLoan;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRPSSSLoan = value;
			button = _btnRPSSSLoan;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRPPagibigLoan
	{
		[CompilerGenerated]
		get
		{
			return _btnRPPagibigLoan;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRPPagibigLoan_Click;
			Button button = _btnRPPagibigLoan;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRPPagibigLoan = value;
			button = _btnRPPagibigLoan;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRPBIR1601C
	{
		[CompilerGenerated]
		get
		{
			return _btnRPBIR1601C;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRPBIR1601C_Click;
			Button button = _btnRPBIR1601C;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRPBIR1601C = value;
			button = _btnRPBIR1601C;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRPBIRAlphalist
	{
		[CompilerGenerated]
		get
		{
			return _btnRPBIRAlphalist;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRPBIRAlphalist_Click;
			Button button = _btnRPBIRAlphalist;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRPBIRAlphalist = value;
			button = _btnRPBIRAlphalist;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnTSPreviousEmployment
	{
		[CompilerGenerated]
		get
		{
			return _btnTSPreviousEmployment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnTSPreviousEmployment_Click;
			Button button = _btnTSPreviousEmployment;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnTSPreviousEmployment = value;
			button = _btnTSPreviousEmployment;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRPPayrollIndividual
	{
		[CompilerGenerated]
		get
		{
			return _btnRPPayrollIndividual;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRPPayrollIndividual_Click;
			Button button = _btnRPPayrollIndividual;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRPPayrollIndividual = value;
			button = _btnRPPayrollIndividual;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRFServiceIncentiveLeave
	{
		[CompilerGenerated]
		get
		{
			return _btnRFServiceIncentiveLeave;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRFServiceIncentiveLeave_Click;
			Button button = _btnRFServiceIncentiveLeave;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRFServiceIncentiveLeave = value;
			button = _btnRFServiceIncentiveLeave;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRPPayment
	{
		[CompilerGenerated]
		get
		{
			return _btnRPPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRPPayment_Click;
			Button button = _btnRPPayment;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRPPayment = value;
			button = _btnRPPayment;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnPagibigPayment
	{
		[CompilerGenerated]
		get
		{
			return _btnPagibigPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnPagibigPayment_Click;
			Button button = _btnPagibigPayment;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnPagibigPayment = value;
			button = _btnPagibigPayment;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnWithholdingTaxPayment
	{
		[CompilerGenerated]
		get
		{
			return _btnWithholdingTaxPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnWithholdingTaxPayment_Click;
			Button button = _btnWithholdingTaxPayment;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnWithholdingTaxPayment = value;
			button = _btnWithholdingTaxPayment;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRPIncompleteAttendance
	{
		[CompilerGenerated]
		get
		{
			return _btnRPIncompleteAttendance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRPIncompleteAttendance_Click;
			Button button = _btnRPIncompleteAttendance;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRPIncompleteAttendance = value;
			button = _btnRPIncompleteAttendance;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRPAttendance
	{
		[CompilerGenerated]
		get
		{
			return _btnRPAttendance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRPAttendance_Click;
			Button button = _btnRPAttendance;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRPAttendance = value;
			button = _btnRPAttendance;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRPLeave
	{
		[CompilerGenerated]
		get
		{
			return _btnRPLeave;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRPLeave_Click;
			Button button = _btnRPLeave;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRPLeave = value;
			button = _btnRPLeave;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRPListing
	{
		[CompilerGenerated]
		get
		{
			return _btnRPListing;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRPListing_Click;
			Button button = _btnRPListing;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRPListing = value;
			button = _btnRPListing;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRPEmployeeLoan
	{
		[CompilerGenerated]
		get
		{
			return _btnRPEmployeeLoan;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRPEmployeeLoan_Click;
			Button button = _btnRPEmployeeLoan;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRPEmployeeLoan = value;
			button = _btnRPEmployeeLoan;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnTSPayrollPosting
	{
		[CompilerGenerated]
		get
		{
			return _btnTSPayrollPosting;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnTSPayrollPosting_Click;
			Button button = _btnTSPayrollPosting;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnTSPayrollPosting = value;
			button = _btnTSPayrollPosting;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRPExpenses
	{
		[CompilerGenerated]
		get
		{
			return _btnRPExpenses;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRPExpenses_Click;
			Button button = _btnRPExpenses;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRPExpenses = value;
			button = _btnRPExpenses;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnLoanApproval
	{
		[CompilerGenerated]
		get
		{
			return _btnLoanApproval;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnLoanApproval_Click;
			Button button = _btnLoanApproval;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnLoanApproval = value;
			button = _btnLoanApproval;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRFDefaultAttendance
	{
		[CompilerGenerated]
		get
		{
			return _btnRFDefaultAttendance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRFDefaultAttendance_Click;
			Button button = _btnRFDefaultAttendance;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRFDefaultAttendance = value;
			button = _btnRFDefaultAttendance;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Label lblCompanyName
	{
		[CompilerGenerated]
		get
		{
			return _lblCompanyName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblCompanyName = value;
		}
	}

	internal virtual Label lblVersion
	{
		[CompilerGenerated]
		get
		{
			return _lblVersion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblVersion = value;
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
			_picDefault = value;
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
			_picProfile = value;
		}
	}

	internal virtual Button btnRFItem
	{
		[CompilerGenerated]
		get
		{
			return _btnRFItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRFItem_Click;
			Button button = _btnRFItem;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRFItem = value;
			button = _btnRFItem;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnTSIssueItem
	{
		[CompilerGenerated]
		get
		{
			return _btnTSIssueItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnTSIssueItem_Click;
			Button button = _btnTSIssueItem;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnTSIssueItem = value;
			button = _btnTSIssueItem;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRPIssuedItem
	{
		[CompilerGenerated]
		get
		{
			return _btnRPIssuedItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRPIssuedItem_Click;
			Button button = _btnRPIssuedItem;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRPIssuedItem = value;
			button = _btnRPIssuedItem;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnTSOffPayroll
	{
		[CompilerGenerated]
		get
		{
			return _btnTSOffPayroll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnTSOffPayroll_Click;
			Button button = _btnTSOffPayroll;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnTSOffPayroll = value;
			button = _btnTSOffPayroll;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRPOffPayroll
	{
		[CompilerGenerated]
		get
		{
			return _btnRPOffPayroll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRPOffPayroll_Click;
			Button button = _btnRPOffPayroll;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRPOffPayroll = value;
			button = _btnRPOffPayroll;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnTSOffPayslip
	{
		[CompilerGenerated]
		get
		{
			return _btnTSOffPayslip;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnTSOffPayslip_Click;
			Button button = _btnTSOffPayslip;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnTSOffPayslip = value;
			button = _btnTSOffPayslip;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnTSOffPayrollPosting
	{
		[CompilerGenerated]
		get
		{
			return _btnTSOffPayrollPosting;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnTSOffPayrollPosting_Click;
			Button button = _btnTSOffPayrollPosting;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnTSOffPayrollPosting = value;
			button = _btnTSOffPayrollPosting;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRPOffPayrollIndividual
	{
		[CompilerGenerated]
		get
		{
			return _btnRPOffPayrollIndividual;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRPOffPayrollIndividual_Click;
			Button button = _btnRPOffPayrollIndividual;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRPOffPayrollIndividual = value;
			button = _btnRPOffPayrollIndividual;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnTSCurrentEmployment
	{
		[CompilerGenerated]
		get
		{
			return _btnTSCurrentEmployment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnTSCurrentEmployment_Click;
			Button button = _btnTSCurrentEmployment;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnTSCurrentEmployment = value;
			button = _btnTSCurrentEmployment;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRPManagementIncentive
	{
		[CompilerGenerated]
		get
		{
			return _btnRPManagementIncentive;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRPManagementIncentive_Click;
			Button button = _btnRPManagementIncentive;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRPManagementIncentive = value;
			button = _btnRPManagementIncentive;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnUTChangePassword
	{
		[CompilerGenerated]
		get
		{
			return _btnUTChangePassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnUTChangePassword_Click;
			Button button = _btnUTChangePassword;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnUTChangePassword = value;
			button = _btnUTChangePassword;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Label lblSubTitle
	{
		[CompilerGenerated]
		get
		{
			return _lblSubTitle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblSubTitle = value;
		}
	}

	internal virtual Button btnRPBasicSalary
	{
		[CompilerGenerated]
		get
		{
			return _btnRPBasicSalary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRPBasicSalary_Click;
			Button button = _btnRPBasicSalary;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRPBasicSalary = value;
			button = _btnRPBasicSalary;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRPBenefitOFC
	{
		[CompilerGenerated]
		get
		{
			return _btnRPBenefitOFC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRPBenefitOFC_Click;
			Button button = _btnRPBenefitOFC;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRPBenefitOFC = value;
			button = _btnRPBenefitOFC;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRPCurrentPreviousEmployment
	{
		[CompilerGenerated]
		get
		{
			return _btnRPCurrentPreviousEmployment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRPCurrentPreviousEmployment_Click;
			Button button = _btnRPCurrentPreviousEmployment;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRPCurrentPreviousEmployment = value;
			button = _btnRPCurrentPreviousEmployment;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRPAdjustment
	{
		[CompilerGenerated]
		get
		{
			return _btnRPAdjustment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRPAdjustment_Click;
			Button button = _btnRPAdjustment;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRPAdjustment = value;
			button = _btnRPAdjustment;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnTSEmployeeStatus
	{
		[CompilerGenerated]
		get
		{
			return _btnTSEmployeeStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnTSEmployeeStatus_Click;
			Button button = _btnTSEmployeeStatus;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnTSEmployeeStatus = value;
			button = _btnTSEmployeeStatus;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnTSBatchAdjustment
	{
		[CompilerGenerated]
		get
		{
			return _btnTSBatchAdjustment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnTSBatchAdjustment_Click;
			Button button = _btnTSBatchAdjustment;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnTSBatchAdjustment = value;
			button = _btnTSBatchAdjustment;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRFOtherCompany
	{
		[CompilerGenerated]
		get
		{
			return _btnRFOtherCompany;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRFOtherCompany_Click;
			Button button = _btnRFOtherCompany;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRFOtherCompany = value;
			button = _btnRFOtherCompany;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRFUOBenefit
	{
		[CompilerGenerated]
		get
		{
			return _btnRFUOBenefit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRFUOBenefit_Click;
			Button button = _btnRFUOBenefit;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRFUOBenefit = value;
			button = _btnRFUOBenefit;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRFDestination
	{
		[CompilerGenerated]
		get
		{
			return _btnRFDestination;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRFDestination_Click;
			Button button = _btnRFDestination;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRFDestination = value;
			button = _btnRFDestination;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRFTripTypeRate
	{
		[CompilerGenerated]
		get
		{
			return _btnRFTripTypeRate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRFTripTypeRate_Click;
			Button button = _btnRFTripTypeRate;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRFTripTypeRate = value;
			button = _btnRFTripTypeRate;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRPTrip
	{
		[CompilerGenerated]
		get
		{
			return _btnRPTrip;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRPTrip_Click;
			Button button = _btnRPTrip;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRPTrip = value;
			button = _btnRPTrip;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button Button1
	{
		[CompilerGenerated]
		get
		{
			return _Button1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = Button1_Click;
			Button button = _Button1;
			if (button != null)
			{
				button.Click -= value2;
			}
			_Button1 = value;
			button = _Button1;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnTSBatchAdjustmentSalaryRate
	{
		[CompilerGenerated]
		get
		{
			return _btnTSBatchAdjustmentSalaryRate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnTSBatchAdjustmentSalaryRate_Click;
			Button button = _btnTSBatchAdjustmentSalaryRate;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnTSBatchAdjustmentSalaryRate = value;
			button = _btnTSBatchAdjustmentSalaryRate;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnTSPayslip13th
	{
		[CompilerGenerated]
		get
		{
			return _btnTSPayslip13th;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnTSPayslipOther_Click;
			Button button = _btnTSPayslip13th;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnTSPayslip13th = value;
			button = _btnTSPayslip13th;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnTSPayslipSIL
	{
		[CompilerGenerated]
		get
		{
			return _btnTSPayslipSIL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnTSPayslipSIL_Click;
			Button button = _btnTSPayslipSIL;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnTSPayslipSIL = value;
			button = _btnTSPayslipSIL;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnRFUODayTypeRate
	{
		[CompilerGenerated]
		get
		{
			return _btnRFUODayTypeRate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRFUODayTypeRate_Click;
			Button button = _btnRFUODayTypeRate;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRFUODayTypeRate = value;
			button = _btnRFUODayTypeRate;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnTSOffPayslip13th
	{
		[CompilerGenerated]
		get
		{
			return _btnTSOffPayslip13th;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnTSOffPayslip13th_Click;
			Button button = _btnTSOffPayslip13th;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnTSOffPayslip13th = value;
			button = _btnTSOffPayslip13th;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnTSOffPayslipSIL
	{
		[CompilerGenerated]
		get
		{
			return _btnTSOffPayslipSIL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnTSOffPayslipSIL_Click;
			Button button = _btnTSOffPayslipSIL;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnTSOffPayslipSIL = value;
			button = _btnTSOffPayslipSIL;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnTSMemo
	{
		[CompilerGenerated]
		get
		{
			return _btnTSMemo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnTSMemo_Click;
			Button button = _btnTSMemo;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnTSMemo = value;
			button = _btnTSMemo;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button bnUtilityMemoWriter
	{
		[CompilerGenerated]
		get
		{
			return _bnUtilityMemoWriter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = bnUtilityMemoWriter_Click;
			Button button = _bnUtilityMemoWriter;
			if (button != null)
			{
				button.Click -= value2;
			}
			_bnUtilityMemoWriter = value;
			button = _bnUtilityMemoWriter;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnTSEmployeeExplanation
	{
		[CompilerGenerated]
		get
		{
			return _btnTSEmployeeExplanation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnTSEmployeeExplanation_Click;
			Button button = _btnTSEmployeeExplanation;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnTSEmployeeExplanation = value;
			button = _btnTSEmployeeExplanation;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnTSMenuPayment
	{
		[CompilerGenerated]
		get
		{
			return _btnTSMenuPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnTSMenuPayment_Click;
			Button button = _btnTSMenuPayment;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnTSMenuPayment = value;
			button = _btnTSMenuPayment;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Panel pnlTSOther
	{
		[CompilerGenerated]
		get
		{
			return _pnlTSOther;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlTSOther = value;
		}
	}

	internal virtual Button btnTSMenuOther
	{
		[CompilerGenerated]
		get
		{
			return _btnTSMenuOther;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnTSMenuOther_Click;
			Button button = _btnTSMenuOther;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnTSMenuOther = value;
			button = _btnTSMenuOther;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnTSMenuPayslip
	{
		[CompilerGenerated]
		get
		{
			return _btnTSMenuPayslip;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnTSMenuPayslip_Click;
			Button button = _btnTSMenuPayslip;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnTSMenuPayslip = value;
			button = _btnTSMenuPayslip;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnTSMenuPayroll
	{
		[CompilerGenerated]
		get
		{
			return _btnTSMenuPayroll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnTSMenuPayroll_Click;
			Button button = _btnTSMenuPayroll;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnTSMenuPayroll = value;
			button = _btnTSMenuPayroll;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnTSMenuMemo
	{
		[CompilerGenerated]
		get
		{
			return _btnTSMenuMemo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnTSMenuMemo_Click;
			Button button = _btnTSMenuMemo;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnTSMenuMemo = value;
			button = _btnTSMenuMemo;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnTSMenuLoan
	{
		[CompilerGenerated]
		get
		{
			return _btnTSMenuLoan;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnTSMenuLoan_Click;
			Button button = _btnTSMenuLoan;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnTSMenuLoan = value;
			button = _btnTSMenuLoan;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Panel pnlTSLoan
	{
		[CompilerGenerated]
		get
		{
			return _pnlTSLoan;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlTSLoan = value;
		}
	}

	internal virtual Panel pnlTSMemo
	{
		[CompilerGenerated]
		get
		{
			return _pnlTSMemo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlTSMemo = value;
		}
	}

	internal virtual Panel pnlTSPayslip
	{
		[CompilerGenerated]
		get
		{
			return _pnlTSPayslip;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlTSPayslip = value;
		}
	}

	internal virtual Panel pnlTSPayroll
	{
		[CompilerGenerated]
		get
		{
			return _pnlTSPayroll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlTSPayroll = value;
		}
	}

	internal virtual Panel pnlTSPayment
	{
		[CompilerGenerated]
		get
		{
			return _pnlTSPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlTSPayment = value;
		}
	}

	internal virtual Label Label6
	{
		[CompilerGenerated]
		get
		{
			return _Label6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label6 = value;
		}
	}

	internal virtual Label Label5
	{
		[CompilerGenerated]
		get
		{
			return _Label5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label5 = value;
		}
	}

	internal virtual Label Label4
	{
		[CompilerGenerated]
		get
		{
			return _Label4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label4 = value;
		}
	}

	internal virtual Label Label3
	{
		[CompilerGenerated]
		get
		{
			return _Label3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label3 = value;
		}
	}

	internal virtual Label Label2
	{
		[CompilerGenerated]
		get
		{
			return _Label2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label2 = value;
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

	internal virtual Button btnTSPayslipExcelConsolidation
	{
		[CompilerGenerated]
		get
		{
			return _btnTSPayslipExcelConsolidation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnTSPayslipExcelCombine_Click;
			Button button = _btnTSPayslipExcelConsolidation;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnTSPayslipExcelConsolidation = value;
			button = _btnTSPayslipExcelConsolidation;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Label lblRemote
	{
		[CompilerGenerated]
		get
		{
			return _lblRemote;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblRemote = value;
		}
	}

	public frmMain()
	{
		Load += frmMain_Load;
		VisibleChanged += frmMain_VisibleChanged;
		Paint += frmMain_Paint;
		InitializeComponent();
	}

	private void ClearPanel()
	{
		pnlReference.Visible = false;
		pnlTransaction.Visible = false;
		pnlReport.Visible = false;
		pnlUtility.Visible = false;
	}

	private void ClearPanelTransaction()
	{
		pnlTSPayroll.Visible = false;
		pnlTSPayslip.Visible = false;
		pnlTSLoan.Visible = false;
		pnlTSPayment.Visible = false;
		pnlTSMemo.Visible = false;
		pnlTSOther.Visible = false;
	}

	private void CheckTable(string strTableName, string strTable, string strCondition)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT * FROM " + strTable + strCondition;
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (!sqlDataReader.Read())
		{
			blnPass = false;
			modMessages.SetTableInfo(strTableName);
		}
		sqlDataReader.Close();
		sqlConnection.Close();
	}

	private void ProcessForm(ref Form Forms, string strAccessForm)
	{
		if ((Operators.CompareString(modCipher.FindAccess(modVariable.strShareCurrentPosition, strAccessForm, "ADD"), "Y", TextCompare: false) == 0) | (Operators.CompareString(modCipher.FindAccess(modVariable.strShareCurrentPosition, strAccessForm, "UPDATE"), "Y", TextCompare: false) == 0) | (Operators.CompareString(modCipher.FindAccess(modVariable.strShareCurrentPosition, strAccessForm, "DELETE"), "Y", TextCompare: false) == 0))
		{
			AddOwnedForm(Forms);
			Forms.Show();
			Hide();
			return;
		}
		frmPasswordAccess frmPasswordAccess2 = new frmPasswordAccess();
		modVariable.strShareOverwriteAccess = "";
		AddOwnedForm(Forms);
		Forms.AddOwnedForm(frmPasswordAccess2);
		frmPasswordAccess2.strForm = strAccessForm;
		frmPasswordAccess2.strAccess = "ADD";
		frmPasswordAccess2.Show();
		Hide();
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

	private void btnRFSalaryAdjustment_Click(object sender, EventArgs e)
	{
		frmRFAdjustment frmRFAdjustment2 = new frmRFAdjustment();
		frmRFAdjustment2.strCurrentForm = "ADJUSTMENT";
		frmRFAdjustment2.strAccessForm = "Reference - Adjustment";
		Form Forms = frmRFAdjustment2;
		ProcessForm(ref Forms, frmRFAdjustment2.strAccessForm);
		frmRFAdjustment2 = (frmRFAdjustment)Forms;
	}

	private void btnRFBenefit_Click(object sender, EventArgs e)
	{
		frmRFBenefit frmRFBenefit2 = new frmRFBenefit();
		frmRFBenefit2.strCurrentForm = "BENEFIT";
		frmRFBenefit2.strAccessForm = "Reference - Benefit";
		Form Forms = frmRFBenefit2;
		ProcessForm(ref Forms, frmRFBenefit2.strAccessForm);
		frmRFBenefit2 = (frmRFBenefit)Forms;
	}

	private void btnRFUOBenefit_Click(object sender, EventArgs e)
	{
		frmRFBenefitUO frmRFBenefitUO2 = new frmRFBenefitUO();
		frmRFBenefitUO2.strCurrentForm = "BENEFIT UO";
		frmRFBenefitUO2.strAccessForm = "Reference - Benefit UO";
		Form Forms = frmRFBenefitUO2;
		ProcessForm(ref Forms, frmRFBenefitUO2.strAccessForm);
		frmRFBenefitUO2 = (frmRFBenefitUO)Forms;
	}

	private void btnRFDayTypeRate_Click(object sender, EventArgs e)
	{
		frmRFDayTypeRate frmRFDayTypeRate2 = new frmRFDayTypeRate();
		frmRFDayTypeRate2.strCurrentForm = "DAY TYPE RATE";
		frmRFDayTypeRate2.strAccessForm = "Reference - Day Type Rate";
		Form Forms = frmRFDayTypeRate2;
		ProcessForm(ref Forms, frmRFDayTypeRate2.strAccessForm);
		frmRFDayTypeRate2 = (frmRFDayTypeRate)Forms;
	}

	private void btnRFUODayTypeRate_Click(object sender, EventArgs e)
	{
		frmRFDayTypeRateUO frmRFDayTypeRateUO2 = new frmRFDayTypeRateUO();
		frmRFDayTypeRateUO2.strCurrentForm = "DAY TYPE RATE UO";
		frmRFDayTypeRateUO2.strAccessForm = "Reference - Day Type Rate";
		Form Forms = frmRFDayTypeRateUO2;
		ProcessForm(ref Forms, frmRFDayTypeRateUO2.strAccessForm);
		frmRFDayTypeRateUO2 = (frmRFDayTypeRateUO)Forms;
	}

	private void btnRFDefaultAttendance_Click(object sender, EventArgs e)
	{
		frmRFDefaultAttendance frmRFDefaultAttendance2 = new frmRFDefaultAttendance();
		frmRFDefaultAttendance2.strCurrentForm = "DEFAULT ATTENDANCE";
		frmRFDefaultAttendance2.strAccessForm = "Reference - Default Attendance";
		Form Forms = frmRFDefaultAttendance2;
		ProcessForm(ref Forms, frmRFDefaultAttendance2.strAccessForm);
		frmRFDefaultAttendance2 = (frmRFDefaultAttendance)Forms;
	}

	private void btnRFDeparment_Click(object sender, EventArgs e)
	{
		frmRFDepartment frmRFDepartment2 = new frmRFDepartment();
		frmRFDepartment2.strCurrentForm = "DEPARTMENT";
		frmRFDepartment2.strAccessForm = "Reference - Department";
		Form Forms = frmRFDepartment2;
		ProcessForm(ref Forms, frmRFDepartment2.strAccessForm);
		frmRFDepartment2 = (frmRFDepartment)Forms;
	}

	private void btnRFDestination_Click(object sender, EventArgs e)
	{
		frmRFDestination frmRFDestination2 = new frmRFDestination();
		frmRFDestination2.strCurrentForm = "DESTINATION";
		frmRFDestination2.strAccessForm = "Reference - Destination";
		Form Forms = frmRFDestination2;
		ProcessForm(ref Forms, frmRFDestination2.strAccessForm);
		frmRFDestination2 = (frmRFDestination)Forms;
	}

	private void btnRFGrouping_Click(object sender, EventArgs e)
	{
		frmRFGrouping frmRFGrouping2 = new frmRFGrouping();
		frmRFGrouping2.strCurrentForm = "GROUPING";
		frmRFGrouping2.strAccessForm = "Reference - Grouping";
		Form Forms = frmRFGrouping2;
		ProcessForm(ref Forms, frmRFGrouping2.strAccessForm);
		frmRFGrouping2 = (frmRFGrouping)Forms;
	}

	private void btnRFEmployee_Click(object sender, EventArgs e)
	{
		frmRFEmployee frmRFEmployee2 = new frmRFEmployee();
		frmRFEmployee2.strCurrentForm = "EMPLOYEE";
		frmRFEmployee2.strAccessForm = "Reference - Employee";
		string[] array = new string[4] { "Department", "Grouping", "Tax_Status", "Benefit" };
		string[] array2 = new string[4] { "DEPARTMENT", "Grouping", "TAX STATUS", "Benefit" };
		string[] array3 = new string[4] { " ", " ", " ", " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 3);
		if (blnPass)
		{
			Form Forms = frmRFEmployee2;
			ProcessForm(ref Forms, frmRFEmployee2.strAccessForm);
			frmRFEmployee2 = (frmRFEmployee)Forms;
		}
	}

	private void btnRFItem_Click(object sender, EventArgs e)
	{
		frmRFItem frmRFItem2 = new frmRFItem();
		frmRFItem2.strCurrentForm = "ITEM";
		frmRFItem2.strAccessForm = "Reference - Item";
		Form Forms = frmRFItem2;
		ProcessForm(ref Forms, frmRFItem2.strAccessForm);
		frmRFItem2 = (frmRFItem)Forms;
	}

	private void btnRFOtherCompany_Click(object sender, EventArgs e)
	{
		frmRFOtherCompany frmRFOtherCompany2 = new frmRFOtherCompany();
		frmRFOtherCompany2.strCurrentForm = "OTHER COMPANY";
		frmRFOtherCompany2.strAccessForm = "Reference - Other Company";
		Form Forms = frmRFOtherCompany2;
		ProcessForm(ref Forms, frmRFOtherCompany2.strAccessForm);
		frmRFOtherCompany2 = (frmRFOtherCompany)Forms;
	}

	private void btnRFOtherFormCompensation_Click(object sender, EventArgs e)
	{
		frmRFOtherFormCompensation frmRFOtherFormCompensation2 = new frmRFOtherFormCompensation();
		frmRFOtherFormCompensation2.strCurrentForm = "OTHER FORM COMPENSATION";
		frmRFOtherFormCompensation2.strAccessForm = "Reference - Other Form Compensation";
		Form Forms = frmRFOtherFormCompensation2;
		ProcessForm(ref Forms, frmRFOtherFormCompensation2.strAccessForm);
		frmRFOtherFormCompensation2 = (frmRFOtherFormCompensation)Forms;
	}

	private void btnRFServiceIncentiveLeave_Click(object sender, EventArgs e)
	{
		frmRFServiceIncentiveLeave frmRFServiceIncentiveLeave2 = new frmRFServiceIncentiveLeave();
		frmRFServiceIncentiveLeave2.strCurrentForm = "SERVICE INCENTIVE LEAVE";
		frmRFServiceIncentiveLeave2.strAccessForm = "Reference - Service Incentive Leave";
		Form Forms = frmRFServiceIncentiveLeave2;
		ProcessForm(ref Forms, frmRFServiceIncentiveLeave2.strAccessForm);
		frmRFServiceIncentiveLeave2 = (frmRFServiceIncentiveLeave)Forms;
	}

	private void btnRFTableAnnualIncomeTax_Click(object sender, EventArgs e)
	{
		frmRFTableAnnualIncomeTax frmRFTableAnnualIncomeTax2 = new frmRFTableAnnualIncomeTax();
		frmRFTableAnnualIncomeTax2.strCurrentForm = "TABLE ANNUAL INCOME TAX";
		frmRFTableAnnualIncomeTax2.strAccessForm = "Reference - Table Annual Income Tax";
		Form Forms = frmRFTableAnnualIncomeTax2;
		ProcessForm(ref Forms, frmRFTableAnnualIncomeTax2.strAccessForm);
		frmRFTableAnnualIncomeTax2 = (frmRFTableAnnualIncomeTax)Forms;
	}

	private void btnRFTableBenefit_Click(object sender, EventArgs e)
	{
		frmRFTableBenefit frmRFTableBenefit2 = new frmRFTableBenefit();
		frmRFTableBenefit2.strCurrentForm = "TABLE BENEFIT";
		frmRFTableBenefit2.strAccessForm = "Reference - Table Benefit";
		Form Forms = frmRFTableBenefit2;
		ProcessForm(ref Forms, frmRFTableBenefit2.strAccessForm);
		frmRFTableBenefit2 = (frmRFTableBenefit)Forms;
	}

	private void btnRFTablePagibig_Click(object sender, EventArgs e)
	{
		frmRFTablePagibig2 frmRFTablePagibig3 = new frmRFTablePagibig2();
		frmRFTablePagibig3.strCurrentForm = "TABLE PAGIBIG";
		frmRFTablePagibig3.strAccessForm = "Reference - Table Pagibig";
		Form Forms = frmRFTablePagibig3;
		ProcessForm(ref Forms, frmRFTablePagibig3.strAccessForm);
		frmRFTablePagibig3 = (frmRFTablePagibig2)Forms;
	}

	private void btnRFPhilhealth_Click(object sender, EventArgs e)
	{
		frmRFTablePhilhealth frmRFTablePhilhealth2 = new frmRFTablePhilhealth();
		frmRFTablePhilhealth2.strCurrentForm = "TABLE PHILHEALTH";
		frmRFTablePhilhealth2.strAccessForm = "Reference - Table Philhealth";
		Form Forms = frmRFTablePhilhealth2;
		ProcessForm(ref Forms, frmRFTablePhilhealth2.strAccessForm);
		frmRFTablePhilhealth2 = (frmRFTablePhilhealth)Forms;
	}

	private void btnRFTableSSS_Click(object sender, EventArgs e)
	{
		frmRFTableSSS frmRFTableSSS2 = new frmRFTableSSS();
		frmRFTableSSS2.strCurrentForm = "TABLE SSS";
		frmRFTableSSS2.strAccessForm = "Reference - Table SSS";
		Form Forms = frmRFTableSSS2;
		ProcessForm(ref Forms, frmRFTableSSS2.strAccessForm);
		frmRFTableSSS2 = (frmRFTableSSS)Forms;
	}

	private void btnRFTableWithholdingTax_Click(object sender, EventArgs e)
	{
		frmRFTableWithholdingTaxType frmRFTableWithholdingTaxType2 = new frmRFTableWithholdingTaxType();
		frmRFTableWithholdingTaxType2.strCurrentForm = "TABLE WITHHOLDING TAX";
		frmRFTableWithholdingTaxType2.strAccessForm = "Reference - Table Withholding Tax";
		string[] array = new string[1] { "Tax_Status" };
		string[] array2 = new string[1] { "TAX STATUS" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmRFTableWithholdingTaxType2;
			ProcessForm(ref Forms, frmRFTableWithholdingTaxType2.strAccessForm);
			frmRFTableWithholdingTaxType2 = (frmRFTableWithholdingTaxType)Forms;
		}
	}

	private void btnRFTaxStatus_Click(object sender, EventArgs e)
	{
		frmRFTaxStatus frmRFTaxStatus2 = new frmRFTaxStatus();
		frmRFTaxStatus2.strCurrentForm = "TAX STATUS";
		frmRFTaxStatus2.strAccessForm = "Reference - Tax Status";
		Form Forms = frmRFTaxStatus2;
		ProcessForm(ref Forms, frmRFTaxStatus2.strAccessForm);
		frmRFTaxStatus2 = (frmRFTaxStatus)Forms;
	}

	private void btnRFTripTypeRate_Click(object sender, EventArgs e)
	{
		frmRFTripRate frmRFTripRate2 = new frmRFTripRate();
		frmRFTripRate2.strCurrentForm = "TRIP TYPE RATE";
		frmRFTripRate2.strAccessForm = "Reference - Trip Type Rate";
		string[] array = new string[1] { "Destination" };
		string[] array2 = new string[1] { "DESTINATION" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmRFTripRate2;
			ProcessForm(ref Forms, frmRFTripRate2.strAccessForm);
			frmRFTripRate2 = (frmRFTripRate)Forms;
		}
	}

	private void btnTSCurrentEmployment_Click(object sender, EventArgs e)
	{
		frmTSCurrentEmploymentYear frmTSCurrentEmploymentYear2 = new frmTSCurrentEmploymentYear();
		frmTSCurrentEmploymentYear2.strCurrentForm = "CURRENT EMPLOYMENT";
		frmTSCurrentEmploymentYear2.strAccessForm = "Transaction - Current Employment";
		string[] array = new string[1] { "Employee" };
		string[] array2 = new string[1] { "EMPLOYEE" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmTSCurrentEmploymentYear2;
			ProcessForm(ref Forms, frmTSCurrentEmploymentYear2.strAccessForm);
			frmTSCurrentEmploymentYear2 = (frmTSCurrentEmploymentYear)Forms;
		}
	}

	private void btnTSEmployeeStatus_Click(object sender, EventArgs e)
	{
		frmTSEmployeeStatus frmTSEmployeeStatus2 = new frmTSEmployeeStatus();
		frmTSEmployeeStatus2.strCurrentForm = "EMPLOYEE STATUS";
		frmTSEmployeeStatus2.strAccessForm = "Transaction - Employee Status";
		string[] array = new string[1] { "Employee" };
		string[] array2 = new string[1] { "EMPLOYEE" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmTSEmployeeStatus2;
			ProcessForm(ref Forms, frmTSEmployeeStatus2.strAccessForm);
			frmTSEmployeeStatus2 = (frmTSEmployeeStatus)Forms;
		}
	}

	private void btnTSEmployeeExplanation_Click(object sender, EventArgs e)
	{
		frmTSEmployeeExplanation frmTSEmployeeExplanation2 = new frmTSEmployeeExplanation();
		frmTSEmployeeExplanation2.strCurrentForm = "EMPLOYEE EXPLANATION";
		frmTSEmployeeExplanation2.strAccessForm = "Transaction - Employee Explanation";
		Form Forms = frmTSEmployeeExplanation2;
		ProcessForm(ref Forms, frmTSEmployeeExplanation2.strAccessForm);
		frmTSEmployeeExplanation2 = (frmTSEmployeeExplanation)Forms;
	}

	private void btnTSIssueItem_Click(object sender, EventArgs e)
	{
		frmTSIssueItem frmTSIssueItem2 = new frmTSIssueItem();
		frmTSIssueItem2.strCurrentForm = "ISSUE ITEM";
		frmTSIssueItem2.strAccessForm = "Transaction - Issue Item";
		string[] array = new string[2] { "Employee", "Item" };
		string[] array2 = new string[2] { "EMPLOYEE", "ITEM" };
		string[] array3 = new string[2] { " ", " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 1);
		if (blnPass)
		{
			Form Forms = frmTSIssueItem2;
			ProcessForm(ref Forms, frmTSIssueItem2.strAccessForm);
			frmTSIssueItem2 = (frmTSIssueItem)Forms;
		}
	}

	private void btnTSOffPayroll_Click(object sender, EventArgs e)
	{
		frmTSOffPayrollDate frmTSOffPayrollDate2 = new frmTSOffPayrollDate();
		frmTSOffPayrollDate2.strCurrentForm = "OFF PAYROLL";
		frmTSOffPayrollDate2.strAccessForm = "Transaction - Unofficial Payroll";
		string[] array = new string[1] { "Employee" };
		string[] array2 = new string[1] { "EMPLOYEE" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmTSOffPayrollDate2;
			ProcessForm(ref Forms, frmTSOffPayrollDate2.strAccessForm);
			frmTSOffPayrollDate2 = (frmTSOffPayrollDate)Forms;
		}
	}

	private void btnTSOffPayrollPosting_Click(object sender, EventArgs e)
	{
		frmTSOffPayrollPost frmTSOffPayrollPost2 = new frmTSOffPayrollPost();
		frmTSOffPayrollPost2.strCurrentForm = "OFF PAYROLL POSTING";
		frmTSOffPayrollPost2.strAccessForm = "Transaction - Unofficial Payroll Posting";
		string[] array = new string[1] { "Employee" };
		string[] array2 = new string[1] { "EMPLOYEE" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmTSOffPayrollPost2;
			ProcessForm(ref Forms, frmTSOffPayrollPost2.strAccessForm);
			frmTSOffPayrollPost2 = (frmTSOffPayrollPost)Forms;
		}
	}

	private void btnTSOffPayslip_Click(object sender, EventArgs e)
	{
		frmTSOffPayslipDate frmTSOffPayslipDate2 = new frmTSOffPayslipDate();
		frmTSOffPayslipDate2.strCurrentForm = "OFF PAYSLIP";
		frmTSOffPayslipDate2.strAccessForm = "Transaction - Unofficial Payslip";
		string[] array = new string[1] { "Employee" };
		string[] array2 = new string[1] { "EMPLOYEE" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmTSOffPayslipDate2;
			ProcessForm(ref Forms, frmTSOffPayslipDate2.strAccessForm);
			frmTSOffPayslipDate2 = (frmTSOffPayslipDate)Forms;
		}
	}

	private void btnTSOffPayslip13th_Click(object sender, EventArgs e)
	{
		frmTSOffPayslip13thMonthDate frmTSOffPayslip13thMonthDate2 = new frmTSOffPayslip13thMonthDate();
		frmTSOffPayslip13thMonthDate2.strCurrentForm = "OFF PAYSLIP 13TH";
		frmTSOffPayslip13thMonthDate2.strAccessForm = "Transaction - Unofficial PaySlip 13th";
		string[] array = new string[1] { "Employee" };
		string[] array2 = new string[1] { "EMPLOYEE" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmTSOffPayslip13thMonthDate2;
			ProcessForm(ref Forms, frmTSOffPayslip13thMonthDate2.strAccessForm);
			frmTSOffPayslip13thMonthDate2 = (frmTSOffPayslip13thMonthDate)Forms;
		}
	}

	private void btnTSOffPayslipSIL_Click(object sender, EventArgs e)
	{
		frmTSOffPayslipSILMonthDate frmTSOffPayslipSILMonthDate2 = new frmTSOffPayslipSILMonthDate();
		frmTSOffPayslipSILMonthDate2.strCurrentForm = "OFF PAYSLIP SIL";
		frmTSOffPayslipSILMonthDate2.strAccessForm = "Transaction - Unofficial Payslip SIL";
		string[] array = new string[1] { "Employee" };
		string[] array2 = new string[1] { "EMPLOYEE" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmTSOffPayslipSILMonthDate2;
			ProcessForm(ref Forms, frmTSOffPayslipSILMonthDate2.strAccessForm);
			frmTSOffPayslipSILMonthDate2 = (frmTSOffPayslipSILMonthDate)Forms;
		}
	}

	private void btnTSPayslipExcelCombine_Click(object sender, EventArgs e)
	{
		frmTSPayslipExcelConsolidation frmTSPayslipExcelConsolidation2 = new frmTSPayslipExcelConsolidation();
		frmTSPayslipExcelConsolidation2.strCurrentForm = "PAYSLIP EXCEL CONSOLIDATION";
		frmTSPayslipExcelConsolidation2.strAccessForm = "Transaction - Payslip Excel Consolidation";
		Form Forms = frmTSPayslipExcelConsolidation2;
		ProcessForm(ref Forms, frmTSPayslipExcelConsolidation2.strAccessForm);
		frmTSPayslipExcelConsolidation2 = (frmTSPayslipExcelConsolidation)Forms;
	}

	private void btnLoanApproval_Click(object sender, EventArgs e)
	{
		frmTSLoanApproval frmTSLoanApproval2 = new frmTSLoanApproval();
		frmTSLoanApproval2.strCurrentForm = "LOAN APPROVAL";
		frmTSLoanApproval2.strAccessForm = "Transaction - Loan Approval";
		Form Forms = frmTSLoanApproval2;
		ProcessForm(ref Forms, frmTSLoanApproval2.strAccessForm);
		frmTSLoanApproval2 = (frmTSLoanApproval)Forms;
	}

	private void btnTSCompanyLoan_Click(object sender, EventArgs e)
	{
		frmTSDate frmTSDate2 = new frmTSDate();
		frmTSDate2.strCurrentForm = "COMPANY LOAN";
		frmTSDate2.strAccessForm = "Transaction - Company Loan";
		string[] array = new string[1] { "Employee" };
		string[] array2 = new string[1] { "EMPLOYEE" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmTSDate2;
			ProcessForm(ref Forms, frmTSDate2.strAccessForm);
			frmTSDate2 = (frmTSDate)Forms;
		}
	}

	private void btnTSPagibigLoan_Click(object sender, EventArgs e)
	{
		frmTSDate frmTSDate2 = new frmTSDate();
		frmTSDate2.strCurrentForm = "PAGIBIG LOAN";
		frmTSDate2.strAccessForm = "Transaction - Pagibig Loan";
		string[] array = new string[1] { "Employee" };
		string[] array2 = new string[1] { "EMPLOYEE" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmTSDate2;
			ProcessForm(ref Forms, frmTSDate2.strAccessForm);
			frmTSDate2 = (frmTSDate)Forms;
		}
	}

	private void btnTSSSSLoan_Click(object sender, EventArgs e)
	{
		frmTSDate frmTSDate2 = new frmTSDate();
		frmTSDate2.strCurrentForm = "SSS LOAN";
		frmTSDate2.strAccessForm = "Transaction - SSS Loan";
		string[] array = new string[1] { "Employee" };
		string[] array2 = new string[1] { "EMPLOYEE" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmTSDate2;
			ProcessForm(ref Forms, frmTSDate2.strAccessForm);
			frmTSDate2 = (frmTSDate)Forms;
		}
	}

	private void btnTSMemo_Click(object sender, EventArgs e)
	{
		frmTSMemo frmTSMemo2 = new frmTSMemo();
		frmTSMemo2.strCurrentForm = "MEMO";
		frmTSMemo2.strAccessForm = "Transaction - Memo";
		Form Forms = frmTSMemo2;
		ProcessForm(ref Forms, frmTSMemo2.strAccessForm);
		frmTSMemo2 = (frmTSMemo)Forms;
	}

	private void btnPagibigPayment_Click(object sender, EventArgs e)
	{
		frmTSPagibigPayment frmTSPagibigPayment2 = new frmTSPagibigPayment();
		frmTSPagibigPayment2.strCurrentForm = "PAGIBIG PAYMENT";
		frmTSPagibigPayment2.strAccessForm = "Transaction - Pagibig Payment";
		Form Forms = frmTSPagibigPayment2;
		ProcessForm(ref Forms, frmTSPagibigPayment2.strAccessForm);
		frmTSPagibigPayment2 = (frmTSPagibigPayment)Forms;
	}

	private void btnPhilhealthPayment_Click(object sender, EventArgs e)
	{
		frmTSPhilhealthPayment frmTSPhilhealthPayment2 = new frmTSPhilhealthPayment();
		frmTSPhilhealthPayment2.strCurrentForm = "PHILHEALTH PAYMENT";
		frmTSPhilhealthPayment2.strAccessForm = "Transaction - Philhealth Payment";
		Form Forms = frmTSPhilhealthPayment2;
		ProcessForm(ref Forms, frmTSPhilhealthPayment2.strAccessForm);
		frmTSPhilhealthPayment2 = (frmTSPhilhealthPayment)Forms;
	}

	private void btnSSSPayment_Click(object sender, EventArgs e)
	{
		frmTSSSSPayment frmTSSSSPayment2 = new frmTSSSSPayment();
		frmTSSSSPayment2.strCurrentForm = "SSS PAYMENT";
		frmTSSSSPayment2.strAccessForm = "Transaction - SSS Payment";
		Form Forms = frmTSSSSPayment2;
		ProcessForm(ref Forms, frmTSSSSPayment2.strAccessForm);
		frmTSSSSPayment2 = (frmTSSSSPayment)Forms;
	}

	private void btnWithholdingTaxPayment_Click(object sender, EventArgs e)
	{
		frmTSWithholdingTaxPayment frmTSWithholdingTaxPayment2 = new frmTSWithholdingTaxPayment();
		frmTSWithholdingTaxPayment2.strCurrentForm = "WITHHOLDING TAX PAYMENT";
		frmTSWithholdingTaxPayment2.strAccessForm = "Transaction - Withholding Tax Payment";
		Form Forms = frmTSWithholdingTaxPayment2;
		ProcessForm(ref Forms, frmTSWithholdingTaxPayment2.strAccessForm);
		frmTSWithholdingTaxPayment2 = (frmTSWithholdingTaxPayment)Forms;
	}

	private void btnTSPayslip_Click(object sender, EventArgs e)
	{
		frmTSPayslipDate frmTSPayslipDate2 = new frmTSPayslipDate();
		frmTSPayslipDate2.strCurrentForm = "PAYSLIP";
		frmTSPayslipDate2.strAccessForm = "Transaction - Payslip";
		string[] array = new string[1] { "Employee" };
		string[] array2 = new string[1] { "EMPLOYEE" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmTSPayslipDate2;
			ProcessForm(ref Forms, frmTSPayslipDate2.strAccessForm);
			frmTSPayslipDate2 = (frmTSPayslipDate)Forms;
		}
	}

	private void btnTSPayslipOther_Click(object sender, EventArgs e)
	{
		frmTSPayslip13thMonthDate frmTSPayslip13thMonthDate2 = new frmTSPayslip13thMonthDate();
		frmTSPayslip13thMonthDate2.strCurrentForm = "PAYSLIP 13TH";
		frmTSPayslip13thMonthDate2.strAccessForm = "Transaction - Payslip 13th";
		string[] array = new string[1] { "Employee" };
		string[] array2 = new string[1] { "EMPLOYEE" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmTSPayslip13thMonthDate2;
			ProcessForm(ref Forms, frmTSPayslip13thMonthDate2.strAccessForm);
			frmTSPayslip13thMonthDate2 = (frmTSPayslip13thMonthDate)Forms;
		}
	}

	private void btnTSPayslipSIL_Click(object sender, EventArgs e)
	{
		frmTSPayslipSILMonthDate frmTSPayslipSILMonthDate2 = new frmTSPayslipSILMonthDate();
		frmTSPayslipSILMonthDate2.strCurrentForm = "PAYSLIP SIL";
		frmTSPayslipSILMonthDate2.strAccessForm = "Transaction - Payslip SIL";
		string[] array = new string[1] { "Employee" };
		string[] array2 = new string[1] { "EMPLOYEE" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmTSPayslipSILMonthDate2;
			ProcessForm(ref Forms, frmTSPayslipSILMonthDate2.strAccessForm);
			frmTSPayslipSILMonthDate2 = (frmTSPayslipSILMonthDate)Forms;
		}
	}

	private void btnTSPreviousEmployment_Click(object sender, EventArgs e)
	{
		frmTSPreviousEmploymentYear frmTSPreviousEmploymentYear2 = new frmTSPreviousEmploymentYear();
		frmTSPreviousEmploymentYear2.strCurrentForm = "PREVIOUS EMPLOYMENT";
		frmTSPreviousEmploymentYear2.strAccessForm = "Transaction - Previous Employment";
		string[] array = new string[1] { "Employee" };
		string[] array2 = new string[1] { "EMPLOYEE" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmTSPreviousEmploymentYear2;
			ProcessForm(ref Forms, frmTSPreviousEmploymentYear2.strAccessForm);
			frmTSPreviousEmploymentYear2 = (frmTSPreviousEmploymentYear)Forms;
		}
	}

	private void btnTSPayroll_Click(object sender, EventArgs e)
	{
		frmTSPayrollDate frmTSPayrollDate2 = new frmTSPayrollDate();
		frmTSPayrollDate2.strCurrentForm = "PAYROLL";
		frmTSPayrollDate2.strAccessForm = "Transaction - Payroll";
		string[] array = new string[1] { "Employee" };
		string[] array2 = new string[1] { "EMPLOYEE" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmTSPayrollDate2;
			ProcessForm(ref Forms, frmTSPayrollDate2.strAccessForm);
			frmTSPayrollDate2 = (frmTSPayrollDate)Forms;
		}
	}

	private void btnTSPayrollPosting_Click(object sender, EventArgs e)
	{
		frmTSPayrollPost frmTSPayrollPost2 = new frmTSPayrollPost();
		frmTSPayrollPost2.strCurrentForm = "PAYROLL POSTING";
		frmTSPayrollPost2.strAccessForm = "Transaction - Payroll Posting";
		string[] array = new string[1] { "Employee" };
		string[] array2 = new string[1] { "EMPLOYEE" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmTSPayrollPost2;
			ProcessForm(ref Forms, frmTSPayrollPost2.strAccessForm);
			frmTSPayrollPost2 = (frmTSPayrollPost)Forms;
		}
	}

	private void btnRPAdjustment_Click(object sender, EventArgs e)
	{
		frmRPAdjustment frmRPAdjustment2 = new frmRPAdjustment();
		frmRPAdjustment2.strCurrentForm = "REPORT - ADJUSTMENT";
		frmRPAdjustment2.strAccessForm = "Report - Adjustment";
		string[] array = new string[1] { "Employee" };
		string[] array2 = new string[1] { "EMPLOYEE" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmRPAdjustment2;
			ProcessForm(ref Forms, frmRPAdjustment2.strAccessForm);
			frmRPAdjustment2 = (frmRPAdjustment)Forms;
		}
	}

	private void btnRPAttendance_Click(object sender, EventArgs e)
	{
		frmRPAttendance frmRPAttendance2 = new frmRPAttendance();
		frmRPAttendance2.strCurrentForm = "REPORT - ATTENDANCE";
		frmRPAttendance2.strAccessForm = "Report - Attendance";
		string[] array = new string[1] { "Employee" };
		string[] array2 = new string[1] { "EMPLOYEE" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmRPAttendance2;
			ProcessForm(ref Forms, frmRPAttendance2.strAccessForm);
			frmRPAttendance2 = (frmRPAttendance)Forms;
		}
	}

	private void btnRPBasicSalary_Click(object sender, EventArgs e)
	{
		frmRPBasicSalary frmRPBasicSalary2 = new frmRPBasicSalary();
		frmRPBasicSalary2.strCurrentForm = "REPORT - BASIC SALARY";
		frmRPBasicSalary2.strAccessForm = "Report - Basic Salary";
		string[] array = new string[1] { "Employee" };
		string[] array2 = new string[1] { "EMPLOYEE" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmRPBasicSalary2;
			ProcessForm(ref Forms, frmRPBasicSalary2.strAccessForm);
			frmRPBasicSalary2 = (frmRPBasicSalary)Forms;
		}
	}

	private void btnRPBenefitOFC_Click(object sender, EventArgs e)
	{
		frmRPBenefitOFC frmRPBenefitOFC2 = new frmRPBenefitOFC();
		frmRPBenefitOFC2.strCurrentForm = "REPORT - BENEFIT & OTHER FORM COMPENSATION";
		frmRPBenefitOFC2.strAccessForm = "Report - Benefit & Other Form Compensation";
		string[] array = new string[1] { "Employee" };
		string[] array2 = new string[1] { "EMPLOYEE" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmRPBenefitOFC2;
			ProcessForm(ref Forms, frmRPBenefitOFC2.strAccessForm);
			frmRPBenefitOFC2 = (frmRPBenefitOFC)Forms;
		}
	}

	private void btnRPBIRAlphalist_Click(object sender, EventArgs e)
	{
		frmRPBIRAlphalist1604CF frmRPBIRAlphalist1604CF2 = new frmRPBIRAlphalist1604CF();
		frmRPBIRAlphalist1604CF2.strCurrentForm = "REPORT - BIR ALPHALIST";
		frmRPBIRAlphalist1604CF2.strAccessForm = "Report - BIR Alphalist";
		string[] array = new string[1] { "Employee" };
		string[] array2 = new string[1] { "EMPLOYEE" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmRPBIRAlphalist1604CF2;
			ProcessForm(ref Forms, frmRPBIRAlphalist1604CF2.strAccessForm);
			frmRPBIRAlphalist1604CF2 = (frmRPBIRAlphalist1604CF)Forms;
		}
	}

	private void btnRPBIR1601C_Click(object sender, EventArgs e)
	{
		frmRPBIR1601C frmRPBIR1601C2 = new frmRPBIR1601C();
		frmRPBIR1601C2.strCurrentForm = "REPORT - BIR 1601-C";
		frmRPBIR1601C2.strAccessForm = "Report - BIR 1601-C";
		string[] array = new string[1] { "Employee" };
		string[] array2 = new string[1] { "EMPLOYEE" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmRPBIR1601C2;
			ProcessForm(ref Forms, frmRPBIR1601C2.strAccessForm);
			frmRPBIR1601C2 = (frmRPBIR1601C)Forms;
		}
	}

	private void btnRPCurrentPreviousEmployment_Click(object sender, EventArgs e)
	{
		frmRPCurrentPreviousEmployment frmRPCurrentPreviousEmployment2 = new frmRPCurrentPreviousEmployment();
		frmRPCurrentPreviousEmployment2.strCurrentForm = "REPORT - CURRENT & PREVIOUS EMPLOYMENT";
		frmRPCurrentPreviousEmployment2.strAccessForm = "Report - Current & Previous Employment";
		Form Forms = frmRPCurrentPreviousEmployment2;
		ProcessForm(ref Forms, frmRPCurrentPreviousEmployment2.strAccessForm);
		frmRPCurrentPreviousEmployment2 = (frmRPCurrentPreviousEmployment)Forms;
	}

	private void btnRPEmployeeLoan_Click(object sender, EventArgs e)
	{
		frmRPEmployeeLoan frmRPEmployeeLoan2 = new frmRPEmployeeLoan();
		frmRPEmployeeLoan2.strCurrentForm = "REPORT - EMPLOYEE LOAN";
		frmRPEmployeeLoan2.strAccessForm = "Report - Employee Loan";
		string[] array = new string[1] { "Employee" };
		string[] array2 = new string[1] { "EMPLOYEE" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmRPEmployeeLoan2;
			ProcessForm(ref Forms, frmRPEmployeeLoan2.strAccessForm);
			frmRPEmployeeLoan2 = (frmRPEmployeeLoan)Forms;
		}
	}

	private void btnRPExpenses_Click(object sender, EventArgs e)
	{
		frmRPExpenses frmRPExpenses2 = new frmRPExpenses();
		frmRPExpenses2.strCurrentForm = "REPORT - EXPENSES";
		frmRPExpenses2.strAccessForm = "Report - Expenses";
		Form Forms = frmRPExpenses2;
		ProcessForm(ref Forms, frmRPExpenses2.strAccessForm);
		frmRPExpenses2 = (frmRPExpenses)Forms;
	}

	private void btnRPIncompleteAttendance_Click(object sender, EventArgs e)
	{
		frmRPIncompleteAttendance frmRPIncompleteAttendance2 = new frmRPIncompleteAttendance();
		frmRPIncompleteAttendance2.strCurrentForm = "REPORT - INCOMPLETE ATTENDANCE";
		frmRPIncompleteAttendance2.strAccessForm = "Report - Incomplete Attendance";
		string[] array = new string[1] { "Employee" };
		string[] array2 = new string[1] { "EMPLOYEE" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmRPIncompleteAttendance2;
			ProcessForm(ref Forms, frmRPIncompleteAttendance2.strAccessForm);
			frmRPIncompleteAttendance2 = (frmRPIncompleteAttendance)Forms;
		}
	}

	private void btnRPIssuedItem_Click(object sender, EventArgs e)
	{
		frmRPIssuedItem frmRPIssuedItem2 = new frmRPIssuedItem();
		frmRPIssuedItem2.strCurrentForm = "REPORT - ISSUED ITEM";
		frmRPIssuedItem2.strAccessForm = "Report - Issued Item";
		string[] array = new string[1] { "Employee" };
		string[] array2 = new string[1] { "EMPLOYEE" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmRPIssuedItem2;
			ProcessForm(ref Forms, frmRPIssuedItem2.strAccessForm);
			frmRPIssuedItem2 = (frmRPIssuedItem)Forms;
		}
	}

	private void btnRPLeave_Click(object sender, EventArgs e)
	{
		frmRPLeave frmRPLeave2 = new frmRPLeave();
		frmRPLeave2.strCurrentForm = "REPORT - LEAVE";
		frmRPLeave2.strAccessForm = "Report - Leave";
		string[] array = new string[1] { "Employee" };
		string[] array2 = new string[1] { "EMPLOYEE" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmRPLeave2;
			ProcessForm(ref Forms, frmRPLeave2.strAccessForm);
			frmRPLeave2 = (frmRPLeave)Forms;
		}
	}

	private void btnRPListing_Click(object sender, EventArgs e)
	{
		frmRPListing frmRPListing2 = new frmRPListing();
		frmRPListing2.strCurrentForm = "REPORT - LISTING";
		frmRPListing2.strAccessForm = "Report - Listing";
		Form Forms = frmRPListing2;
		ProcessForm(ref Forms, frmRPListing2.strAccessForm);
		frmRPListing2 = (frmRPListing)Forms;
	}

	private void btnRPManagementIncentive_Click(object sender, EventArgs e)
	{
		frmRPManagementIncentive frmRPManagementIncentive2 = new frmRPManagementIncentive();
		frmRPManagementIncentive2.strCurrentForm = "REPORT - MANAGEMENT INCENTIVE";
		frmRPManagementIncentive2.strAccessForm = "Report - Management Incentive";
		Form Forms = frmRPManagementIncentive2;
		ProcessForm(ref Forms, frmRPManagementIncentive2.strAccessForm);
		frmRPManagementIncentive2 = (frmRPManagementIncentive)Forms;
	}

	private void btnRPPagibig_Click(object sender, EventArgs e)
	{
		frmRPPagibig frmRPPagibig2 = new frmRPPagibig();
		frmRPPagibig2.strCurrentForm = "REPORT - PAGIBIG";
		frmRPPagibig2.strAccessForm = "Report - Pagibig";
		string[] array = new string[1] { "Employee" };
		string[] array2 = new string[1] { "EMPLOYEE" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmRPPagibig2;
			ProcessForm(ref Forms, frmRPPagibig2.strAccessForm);
			frmRPPagibig2 = (frmRPPagibig)Forms;
		}
	}

	private void btnRPPagibigLoan_Click(object sender, EventArgs e)
	{
		frmRPPagibigLoan frmRPPagibigLoan2 = new frmRPPagibigLoan();
		frmRPPagibigLoan2.strCurrentForm = "REPORT - PAGIBIG LOAN";
		frmRPPagibigLoan2.strAccessForm = "Report - Pagibig Loan";
		string[] array = new string[1] { "Employee" };
		string[] array2 = new string[1] { "EMPLOYEE" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmRPPagibigLoan2;
			ProcessForm(ref Forms, frmRPPagibigLoan2.strAccessForm);
			frmRPPagibigLoan2 = (frmRPPagibigLoan)Forms;
		}
	}

	private void btnRPPayroll_Click(object sender, EventArgs e)
	{
		frmRPPayroll frmRPPayroll2 = new frmRPPayroll();
		frmRPPayroll2.strCurrentForm = "REPORT - PAYROLL";
		frmRPPayroll2.strAccessForm = "Report - Payroll";
		string[] array = new string[1] { "Employee" };
		string[] array2 = new string[1] { "EMPLOYEE" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmRPPayroll2;
			ProcessForm(ref Forms, frmRPPayroll2.strAccessForm);
			frmRPPayroll2 = (frmRPPayroll)Forms;
		}
	}

	private void btnRPPayrollIndividual_Click(object sender, EventArgs e)
	{
		frmRPPayrollIndividual frmRPPayrollIndividual2 = new frmRPPayrollIndividual();
		frmRPPayrollIndividual2.strCurrentForm = "REPORT - PAYROLL";
		frmRPPayrollIndividual2.strAccessForm = "Report - Payroll";
		string[] array = new string[1] { "Employee" };
		string[] array2 = new string[1] { "EMPLOYEE" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmRPPayrollIndividual2;
			ProcessForm(ref Forms, frmRPPayrollIndividual2.strAccessForm);
			frmRPPayrollIndividual2 = (frmRPPayrollIndividual)Forms;
		}
	}

	private void btnRPPayment_Click(object sender, EventArgs e)
	{
		frmRPPayment frmRPPayment2 = new frmRPPayment();
		frmRPPayment2.strCurrentForm = "REPORT - PAYMENT";
		frmRPPayment2.strAccessForm = "Report - Contribution & Payment";
		Form Forms = frmRPPayment2;
		ProcessForm(ref Forms, frmRPPayment2.strAccessForm);
		frmRPPayment2 = (frmRPPayment)Forms;
	}

	private void btnRPPhilhealth_Click(object sender, EventArgs e)
	{
		frmRPPhilhealth frmRPPhilhealth2 = new frmRPPhilhealth();
		frmRPPhilhealth2.strCurrentForm = "REPORT - Philhealth";
		frmRPPhilhealth2.strAccessForm = "Report - Philhealth";
		string[] array = new string[1] { "Employee" };
		string[] array2 = new string[1] { "EMPLOYEE" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmRPPhilhealth2;
			ProcessForm(ref Forms, frmRPPhilhealth2.strAccessForm);
			frmRPPhilhealth2 = (frmRPPhilhealth)Forms;
		}
	}

	private void btnRPSSS_Click(object sender, EventArgs e)
	{
		frmRPSSS frmRPSSS2 = new frmRPSSS();
		frmRPSSS2.strCurrentForm = "REPORT - SSS";
		frmRPSSS2.strAccessForm = "Report - SSS";
		string[] array = new string[1] { "Employee" };
		string[] array2 = new string[1] { "EMPLOYEE" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmRPSSS2;
			ProcessForm(ref Forms, frmRPSSS2.strAccessForm);
			frmRPSSS2 = (frmRPSSS)Forms;
		}
	}

	private void btnRPSSSLoan_Click(object sender, EventArgs e)
	{
		frmRPSSSLoan frmRPSSSLoan2 = new frmRPSSSLoan();
		frmRPSSSLoan2.strCurrentForm = "REPORT - SSS LOAN";
		frmRPSSSLoan2.strAccessForm = "Report - SSS Loan";
		string[] array = new string[1] { "Employee" };
		string[] array2 = new string[1] { "EMPLOYEE" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmRPSSSLoan2;
			ProcessForm(ref Forms, frmRPSSSLoan2.strAccessForm);
			frmRPSSSLoan2 = (frmRPSSSLoan)Forms;
		}
	}

	private void btnRPTrip_Click(object sender, EventArgs e)
	{
		frmRPTrip frmRPTrip2 = new frmRPTrip();
		frmRPTrip2.strCurrentForm = "REPORT - TRIP";
		frmRPTrip2.strAccessForm = "Report - Trip";
		string[] array = new string[3] { "Employee", "Department", "Grouping" };
		string[] array2 = new string[3] { "EMPLOYEE", "DEPARTMENT", "GROUPING" };
		string[] array3 = new string[3] { " ", " ", " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 2);
		if (blnPass)
		{
			Form Forms = frmRPTrip2;
			ProcessForm(ref Forms, frmRPTrip2.strAccessForm);
			frmRPTrip2 = (frmRPTrip)Forms;
		}
	}

	private void btnRPOffPayroll_Click(object sender, EventArgs e)
	{
		frmRPOffPayroll frmRPOffPayroll2 = new frmRPOffPayroll();
		frmRPOffPayroll2.strCurrentForm = "REPORT - OFF PAYROLL";
		frmRPOffPayroll2.strAccessForm = "Report - Unofficial Payroll";
		string[] array = new string[1] { "Employee" };
		string[] array2 = new string[1] { "EMPLOYEE" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmRPOffPayroll2;
			ProcessForm(ref Forms, frmRPOffPayroll2.strAccessForm);
			frmRPOffPayroll2 = (frmRPOffPayroll)Forms;
		}
	}

	private void btnRPOffPayrollIndividual_Click(object sender, EventArgs e)
	{
		frmRPOffPayrollIndividual frmRPOffPayrollIndividual2 = new frmRPOffPayrollIndividual();
		frmRPOffPayrollIndividual2.strCurrentForm = "REPORT - OFF PAYROLL";
		frmRPOffPayrollIndividual2.strAccessForm = "Report - Unofficial Payroll";
		string[] array = new string[1] { "Employee" };
		string[] array2 = new string[1] { "EMPLOYEE" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmRPOffPayrollIndividual2;
			ProcessForm(ref Forms, frmRPOffPayrollIndividual2.strAccessForm);
			frmRPOffPayrollIndividual2 = (frmRPOffPayrollIndividual)Forms;
		}
	}

	private void btnUTChangePassword_Click(object sender, EventArgs e)
	{
		frmUTChangePassword frmUTChangePassword2 = new frmUTChangePassword();
		frmUTChangePassword2.strCurrentForm = "CHANGE PASSWORD";
		frmUTChangePassword2.strAccessForm = "Utility - Change Password";
		AddOwnedForm(frmUTChangePassword2);
		frmUTChangePassword2.Show();
		Hide();
	}

	private void btnUTCity_Click(object sender, EventArgs e)
	{
		frmUTCity frmUTCity2 = new frmUTCity();
		frmUTCity2.strCurrentForm = "CITY";
		frmUTCity2.strAccessForm = "Utility - City";
		string[] array = new string[1] { "Province" };
		string[] array2 = new string[1] { "PROVINCE" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmUTCity2;
			ProcessForm(ref Forms, frmUTCity2.strAccessForm);
			frmUTCity2 = (frmUTCity)Forms;
		}
	}

	private void btnUTCompanyProfile_Click(object sender, EventArgs e)
	{
		frmUTCompanyProfile frmUTCompanyProfile2 = new frmUTCompanyProfile();
		frmUTCompanyProfile2.strCurrentForm = "COMPANY PROFILE";
		frmUTCompanyProfile2.strAccessForm = "Utility - Company Profile";
		Form Forms = frmUTCompanyProfile2;
		ProcessForm(ref Forms, frmUTCompanyProfile2.strAccessForm);
		frmUTCompanyProfile2 = (frmUTCompanyProfile)Forms;
	}

	private void btnUTDatabaseBackUp_Click(object sender, EventArgs e)
	{
		frmUTDatabaseBackUp frmUTDatabaseBackUp2 = new frmUTDatabaseBackUp();
		frmUTDatabaseBackUp2.strCurrentForm = "UTILITY - DATABASE BACKUP";
		frmUTDatabaseBackUp2.strAccessForm = "Utility - Database Backup";
		Form Forms = frmUTDatabaseBackUp2;
		ProcessForm(ref Forms, frmUTDatabaseBackUp2.strAccessForm);
		frmUTDatabaseBackUp2 = (frmUTDatabaseBackUp)Forms;
	}

	private void btnUTDatabaseRestore_Click(object sender, EventArgs e)
	{
		frmUTDatabaseRestore frmUTDatabaseRestore2 = new frmUTDatabaseRestore();
		frmUTDatabaseRestore2.strCurrentForm = "UTILITY - DATABASE RESTORE";
		frmUTDatabaseRestore2.strAccessForm = "Utility - Database Restore";
		Form Forms = frmUTDatabaseRestore2;
		ProcessForm(ref Forms, frmUTDatabaseRestore2.strAccessForm);
		frmUTDatabaseRestore2 = (frmUTDatabaseRestore)Forms;
	}

	private void bnUtilityMemoWriter_Click(object sender, EventArgs e)
	{
		frmUTMemoWriter frmUTMemoWriter2 = new frmUTMemoWriter();
		frmUTMemoWriter2.strCurrentForm = "MEMO WRITER";
		frmUTMemoWriter2.strAccessForm = "Utility - Memo Writer";
		Form Forms = frmUTMemoWriter2;
		ProcessForm(ref Forms, frmUTMemoWriter2.strAccessForm);
		frmUTMemoWriter2 = (frmUTMemoWriter)Forms;
	}

	private void btnUTModule_Click(object sender, EventArgs e)
	{
		frmUTModule frmUTModule2 = new frmUTModule();
		frmUTModule2.strCurrentForm = "MODULE";
		frmUTModule2.strAccessForm = "Utility - Module";
		Form Forms = frmUTModule2;
		ProcessForm(ref Forms, frmUTModule2.strAccessForm);
		frmUTModule2 = (frmUTModule)Forms;
	}

	private void btnUTMonitor_Click(object sender, EventArgs e)
	{
		frmUTMonitor frmUTMonitor2 = new frmUTMonitor();
		frmUTMonitor2.strCurrentForm = "MONITOR";
		frmUTMonitor2.strAccessForm = "Utility - Monitor";
		string[] array = new string[2] { "[User]", "Module" };
		string[] array2 = new string[2] { "USER", "MODULE" };
		string[] array3 = new string[2] { " ", " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 1);
		if (blnPass)
		{
			Form Forms = frmUTMonitor2;
			ProcessForm(ref Forms, frmUTMonitor2.strAccessForm);
			frmUTMonitor2 = (frmUTMonitor)Forms;
		}
	}

	private void btnUTPosition_Click(object sender, EventArgs e)
	{
		frmUTPosition frmUTPosition2 = new frmUTPosition();
		frmUTPosition2.strCurrentForm = "POSITION";
		frmUTPosition2.strAccessForm = "Utility - Position";
		string[] array = new string[1] { "Module" };
		string[] array2 = new string[1] { "MODULE" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmUTPosition2;
			ProcessForm(ref Forms, frmUTPosition2.strAccessForm);
			frmUTPosition2 = (frmUTPosition)Forms;
		}
	}

	private void btnUTProvince_Click(object sender, EventArgs e)
	{
		frmUTProvince frmUTProvince2 = new frmUTProvince();
		frmUTProvince2.strCurrentForm = "PROVINCE";
		frmUTProvince2.strAccessForm = "Utility - Province";
		Form Forms = frmUTProvince2;
		ProcessForm(ref Forms, frmUTProvince2.strAccessForm);
		frmUTProvince2 = (frmUTProvince)Forms;
	}

	private void btnUTDayType_Click(object sender, EventArgs e)
	{
		frmUTDayType frmUTDayType2 = new frmUTDayType();
		frmUTDayType2.strCurrentForm = "DAY TYPE";
		frmUTDayType2.strAccessForm = "Utility - Day Type";
		Form Forms = frmUTDayType2;
		ProcessForm(ref Forms, frmUTDayType2.strAccessForm);
		frmUTDayType2 = (frmUTDayType)Forms;
	}

	private void btnUTTransactionPost_Click(object sender, EventArgs e)
	{
		frmUTTransactionPost frmUTTransactionPost2 = new frmUTTransactionPost();
		frmUTTransactionPost2.strCurrentForm = "TRANSACTION POST";
		frmUTTransactionPost2.strAccessForm = "Utility - Transaction Post";
		Form Forms = frmUTTransactionPost2;
		ProcessForm(ref Forms, frmUTTransactionPost2.strAccessForm);
		frmUTTransactionPost2 = (frmUTTransactionPost)Forms;
	}

	private void btnUTTransactionUnpost_Click(object sender, EventArgs e)
	{
		frmUTTransactionUnpost frmUTTransactionUnpost2 = new frmUTTransactionUnpost();
		frmUTTransactionUnpost2.strCurrentForm = "TRANSACTION UNPOST";
		frmUTTransactionUnpost2.strAccessForm = "Utility - Transaction Unpost";
		Form Forms = frmUTTransactionUnpost2;
		ProcessForm(ref Forms, frmUTTransactionUnpost2.strAccessForm);
		frmUTTransactionUnpost2 = (frmUTTransactionUnpost)Forms;
	}

	private void btnUTUser_Click(object sender, EventArgs e)
	{
		frmUTUser frmUTUser2 = new frmUTUser();
		frmUTUser2.strCurrentForm = "USER";
		frmUTUser2.strAccessForm = "Utility - User";
		string[] array = new string[2] { "Position", "Department" };
		string[] array2 = new string[2] { "POSITION", "DEPARTMENT" };
		string[] array3 = new string[2] { " ", " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 1);
		if (blnPass)
		{
			Form Forms = frmUTUser2;
			ProcessForm(ref Forms, frmUTUser2.strAccessForm);
			frmUTUser2 = (frmUTUser)Forms;
		}
	}

	private void btnPnlReference_Click(object sender, EventArgs e)
	{
		ClearPanel();
		lblSubTitle.Text = "REFERENCE";
		pnlReference.Visible = true;
	}

	private void btnPnlTransaction_Click(object sender, EventArgs e)
	{
		ClearPanel();
		lblSubTitle.Text = "TRANSACTION";
		pnlTransaction.Visible = true;
	}

	private void btnPnlReport_Click(object sender, EventArgs e)
	{
		ClearPanel();
		lblSubTitle.Text = "REPORT";
		pnlReport.Visible = true;
	}

	private void btnPnlUtility_Click(object sender, EventArgs e)
	{
		ClearPanel();
		lblSubTitle.Text = "UTILITY";
		pnlUtility.Visible = true;
	}

	private void frmMain_Load(object sender, EventArgs e)
	{
		frmPassword frmPassword2 = new frmPassword();
		modVariable.blnShareFirstPasswordClose = false;
		modVariable.strPrimary = "PayrollApp";
		modVariable.strPrimaryDatabase = modVariable.strPrimary + ".dbo.";
		modVariable.strCurrentMachine = Dns.GetHostName();
		modVariable.strMasterConnection = "server=SQL2014;database=master;integrated security=true;";
		modVariable.strConnection = "server=SQL2014;database=" + modVariable.strPrimary + ";integrated security=true;";
		AddOwnedForm(frmPassword2);
		frmPassword2.Show();
	}

	private void frmMain_VisibleChanged(object sender, EventArgs e)
	{
		string text = "";
		if (Operators.CompareString(modVariable.strShareCurrentPosition, "", TextCompare: false) == 0)
		{
			if (modVariable.blnShareFirstPasswordClose)
			{
				Close();
			}
			else
			{
				Hide();
			}
		}
		if (!Visible)
		{
			return;
		}
		lblCompanyName.Text = modVariable.strShareCompanyName;
		text = modFunctions.GetCompanyLogoPath();
		string strMode = modVariable.strMode;
		if (Operators.CompareString(strMode, "Local", TextCompare: false) != 0)
		{
			if (Operators.CompareString(strMode, "Remote", TextCompare: false) == 0)
			{
				lblRemote.Visible = true;
			}
		}
		else
		{
			lblRemote.Visible = false;
		}
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = "SELECT payslip_type FROM Company_Policy WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			strPayslipType = Conversions.ToString(sqlDataReader.GetValue(0));
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		switch (strPayslipType)
		{
		case "1":
			btnTSPayslip13th.Enabled = false;
			btnTSPayslipSIL.Enabled = false;
			btnTSOffPayslip13th.Enabled = false;
			btnTSOffPayslipSIL.Enabled = false;
			break;
		case "2":
			btnTSPayslip13th.Enabled = true;
			btnTSPayslipSIL.Enabled = false;
			btnTSOffPayslip13th.Enabled = true;
			btnTSOffPayslipSIL.Enabled = false;
			break;
		case "3":
			btnTSPayslip13th.Enabled = true;
			btnTSPayslipSIL.Enabled = true;
			btnTSOffPayslip13th.Enabled = true;
			btnTSOffPayslipSIL.Enabled = true;
			break;
		}
		if (modFileProperty.IsExistFilename(text))
		{
			FileStream fileStream = new FileStream(text, FileMode.Open, FileAccess.Read);
			picProfile.Image = Image.FromStream(fileStream);
			fileStream.Close();
			picDefault.Visible = false;
		}
		else
		{
			picDefault.Visible = true;
		}
	}

	private void frmMain_Paint(object sender, PaintEventArgs e)
	{
		Pen pen = new Pen(Color.Black, 1f);
		int num = Size.Width;
		int num2 = Size.Height;
		checked
		{
			CreateGraphics().DrawRectangle(pen, 0, 0, num - 1, num2 - 1);
		}
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		blnPass = true;
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		string[] array = new string[38]
		{
			"Batch_Adjustment", "Destination", "Issue_Item", "Current_Employment", "Company_Loan", "Employee_Explanation", "Memo", "Memo_Writer", "Monitor", "Other_Company",
			"Pagibig_Loan", "SSS_Loan", "Payroll", "Payroll_Posting", "PaySlip", "Previous_Employment", "Pagibig_Payment", "Philhealth_Payment", "SSS_Payment", "Withholding_Tax_Payment",
			"Issue_Item_Detail", "Memo_Employee", "Payroll_Adjustment", "Payroll_Adjustment_13th", "Payroll_Attendance", "Payroll_Benefit_UO", "Payroll_DeMinimis_Benefit", "Payroll_Other_Benefit", "Payroll_Hidden_Benefit", "Payroll_Insurance",
			"Payroll_Leave", "Payroll_Loan", "Payroll_Other_Form_Compensation", "Payroll_Trip", "Payslip_Advance", "Payslip_Detail", "Post_Transaction", "Employee_Status"
		};
		int num = 0;
		checked
		{
			do
			{
				sqlCommand.CommandText = "DELETE FROM " + array[num];
				sqlCommand.ExecuteNonQuery();
				num++;
			}
			while (num <= 37);
			num = 0;
			do
			{
				sqlCommand.CommandText = "DBCC checkident ('" + array[num] + "', RESEED, 1)";
				sqlCommand.ExecuteNonQuery();
				num++;
			}
			while (num <= 19);
			string[] array2 = new string[16]
			{
				"Off_Payroll", "Off_Payroll_Posting", "Off_PaySlip", "Off_Payroll_Adjustment", "Off_Payroll_Adjustment", "Off_Payroll_Attendance", "Off_Payroll_DeMinimis_Benefit", "Off_Payroll_Other_Benefit", "Off_Payroll_Hidden_Benefit", "Off_Payroll_Insurance",
				"Off_Payroll_Leave", "Off_Payroll_Loan", "Off_Payroll_Other_Form_Compensation", "Off_Payroll_Trip", "Off_Payslip_Advance", "Off_Payslip_Detail"
			};
			num = 0;
			do
			{
				sqlCommand.CommandText = "DELETE FROM " + array2[num];
				sqlCommand.ExecuteNonQuery();
				num++;
			}
			while (num <= 15);
			num = 0;
			do
			{
				sqlCommand.CommandText = "DBCC checkident ('" + array2[num] + "', RESEED, 1)";
				sqlCommand.ExecuteNonQuery();
				num++;
			}
			while (num <= 2);
			string[] array3 = new string[12]
			{
				"PaySlip_13th", "PaySlip_SIL", "Off_PaySlip_13th", "Off_PaySlip_SIL", "PaySlip_13th_Advance", "PaySlip_13th_Detail", "PaySlip_SIL_Advance", "PaySlip_SIL_Detail", "Off_PaySlip_13th_Advance", "Off_PaySlip_13th_Detail",
				"Off_PaySlip_SIL_Advance", "Off_PaySlip_SIL_Detail"
			};
			num = 0;
			do
			{
				sqlCommand.CommandText = "DELETE FROM " + array3[num];
				sqlCommand.ExecuteNonQuery();
				num++;
			}
			while (num <= 11);
			num = 0;
			do
			{
				sqlCommand.CommandText = "DBCC checkident ('" + array3[num] + "', RESEED, 1)";
				sqlCommand.ExecuteNonQuery();
				num++;
			}
			while (num <= 3);
			sqlConnection.Close();
			Interaction.MsgBox("ok");
		}
	}

	private void Button4_Click(object sender, EventArgs e)
	{
		blnPass = true;
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		string[] array = new string[7] { "Benefit", "Adjustment", "Other_Form_Compensation", "Benefit_UO", "Department", "Grouping", "Item" };
		string[] array2 = new string[3] { "Trip_Type_Rate", "Trip_Type_Rate_Detail", "Trip_Type_Rate_Location" };
		sqlCommand.CommandText = "DELETE FROM Benefit WHERE code >=11";
		sqlCommand.ExecuteNonQuery();
		sqlCommand.CommandText = "DELETE FROM Adjustment WHERE code >=11";
		sqlCommand.ExecuteNonQuery();
		sqlCommand.CommandText = "DELETE FROM Other_Form_Compensation WHERE code >=6";
		sqlCommand.ExecuteNonQuery();
		sqlCommand.CommandText = "DELETE FROM [User] WHERE code <> 1000";
		sqlCommand.ExecuteNonQuery();
		sqlCommand.CommandText = "DELETE FROM User_Department";
		sqlCommand.ExecuteNonQuery();
		int num = 3;
		checked
		{
			do
			{
				sqlCommand.CommandText = "DELETE FROM " + array[num];
				sqlCommand.ExecuteNonQuery();
				num++;
			}
			while (num <= 6);
			int num2 = 1;
			do
			{
				sqlCommand.CommandText = "DBCC checkident ('" + array[num2] + "', RESEED, 11)";
				sqlCommand.ExecuteNonQuery();
				num2++;
			}
			while (num2 <= 1);
			int num3 = 2;
			do
			{
				sqlCommand.CommandText = "DBCC checkident ('" + array[num3] + "', RESEED, 5)";
				sqlCommand.ExecuteNonQuery();
				num3++;
			}
			while (num3 <= 2);
			int num4 = 3;
			do
			{
				sqlCommand.CommandText = "DBCC checkident ('" + array[num4] + "', RESEED, 1)";
				sqlCommand.ExecuteNonQuery();
				num4++;
			}
			while (num4 <= 6);
			int num5 = 0;
			do
			{
				sqlCommand.CommandText = "DELETE FROM " + array2[num5];
				sqlCommand.ExecuteNonQuery();
				num5++;
			}
			while (num5 <= 2);
			int num6 = 0;
			do
			{
				sqlCommand.CommandText = "DBCC checkident ('" + array2[num6] + "', RESEED, 1)";
				sqlCommand.ExecuteNonQuery();
				num6++;
			}
			while (num6 <= 0);
			sqlConnection.Close();
			Interaction.MsgBox("ok");
		}
	}

	private void Button5_Click(object sender, EventArgs e)
	{
		blnPass = true;
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		string[] array = new string[22]
		{
			"Employee", "Employee_Benefit", "Employee_Benefit_UO", "Employee_Character", "Employee_Child", "Employee_Children", "Employee_DeMinimis_Benefit", "Employee_Education", "Employee_Employment", "Employee_File",
			"Employee_Insurance", "Employee_Manual_Base", "Employee_Next_Kin", "Employee_Other", "Employee_Other_ID", "Employee_Past_Employment", "Employee_Reference", "Employee_Leave", "Employee_Salary_Rate", "Employee_Status",
			"Employee_Tax_Status", "ZZ_Fingerprint"
		};
		int num = 0;
		checked
		{
			do
			{
				sqlCommand.CommandText = "DELETE FROM " + array[num];
				sqlCommand.ExecuteNonQuery();
				num++;
			}
			while (num <= 21);
			num = 0;
			do
			{
				sqlCommand.CommandText = "DBCC checkident ('" + array[num] + "', RESEED, 1)";
				sqlCommand.ExecuteNonQuery();
				num++;
			}
			while (num <= 0);
			sqlConnection.Close();
			Interaction.MsgBox("ok");
		}
	}

	private void btnTSBatchAdjustment_Click(object sender, EventArgs e)
	{
		frmTSBatchAdjustmentDate frmTSBatchAdjustmentDate2 = new frmTSBatchAdjustmentDate();
		frmTSBatchAdjustmentDate2.strCurrentForm = "BATCH ADJUSTMENT";
		frmTSBatchAdjustmentDate2.strAccessForm = "Transaction - Batch Adjustment";
		string[] array = new string[1] { "Employee" };
		string[] array2 = new string[1] { "EMPLOYEE" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmTSBatchAdjustmentDate2;
			ProcessForm(ref Forms, frmTSBatchAdjustmentDate2.strAccessForm);
			frmTSBatchAdjustmentDate2 = (frmTSBatchAdjustmentDate)Forms;
		}
	}

	private void btnTSBatchAdjustmentSalaryRate_Click(object sender, EventArgs e)
	{
		frmTSBatchAdjustmentSalaryRateDate frmTSBatchAdjustmentSalaryRateDate2 = new frmTSBatchAdjustmentSalaryRateDate();
		frmTSBatchAdjustmentSalaryRateDate2.strCurrentForm = "BATCH ADJUSTMENT SALARY RATE";
		frmTSBatchAdjustmentSalaryRateDate2.strAccessForm = "Transaction - Batch Adjustment Salary Rate";
		string[] array = new string[1] { "Employee" };
		string[] array2 = new string[1] { "EMPLOYEE" };
		string[] array3 = new string[1] { " " };
		blnPass = true;
		int num = 0;
		do
		{
			CheckTable(array2[num], array[num], array3[num]);
			num = checked(num + 1);
		}
		while (num <= 0);
		if (blnPass)
		{
			Form Forms = frmTSBatchAdjustmentSalaryRateDate2;
			ProcessForm(ref Forms, frmTSBatchAdjustmentSalaryRateDate2.strAccessForm);
			frmTSBatchAdjustmentSalaryRateDate2 = (frmTSBatchAdjustmentSalaryRateDate)Forms;
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		blnPass = true;
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		string[] array = new string[17]
		{
			"ZZ_Calendar", "ZZ_Schedule", "ZZ_Shift", "ZZ_Holiday", "ZZ_Location", "ZZ_Machine", "ZZ_Monitor", "ZZ_Monitor_Attendance", "ZZ_Monitor_DTR", "ZZ_Travel_Pass",
			"ZZ_Attendance", "ZZ_DTR", " ZZ_DTR_Condition", "ZZ_Firebase_Attendance", "ZZ_Post_Transaction", "ZZ_Remote_Attendance", "ZZ_Travel_Pass_Detail"
		};
		int num = 0;
		checked
		{
			do
			{
				sqlCommand.CommandText = "DELETE FROM " + array[num];
				sqlCommand.ExecuteNonQuery();
				num++;
			}
			while (num <= 15);
			num = 2;
			do
			{
				sqlCommand.CommandText = "DBCC checkident ('" + array[num] + "', RESEED, 1)";
				sqlCommand.ExecuteNonQuery();
				num++;
			}
			while (num <= 9);
			sqlConnection.Close();
			Interaction.MsgBox("ok");
			sqlConnection.Close();
			Interaction.MsgBox("ok");
		}
	}

	private void btnTSMenuLoan_Click(object sender, EventArgs e)
	{
		ClearPanelTransaction();
		pnlTSLoan.Visible = true;
	}

	private void btnTSMenuMemo_Click(object sender, EventArgs e)
	{
		ClearPanelTransaction();
		pnlTSMemo.Visible = true;
	}

	private void btnTSMenuPayroll_Click(object sender, EventArgs e)
	{
		ClearPanelTransaction();
		pnlTSPayroll.Visible = true;
	}

	private void btnTSMenuPayslip_Click(object sender, EventArgs e)
	{
		ClearPanelTransaction();
		pnlTSPayslip.Visible = true;
	}

	private void btnTSMenuPayment_Click(object sender, EventArgs e)
	{
		ClearPanelTransaction();
		pnlTSPayment.Visible = true;
	}

	private void btnTSMenuOther_Click(object sender, EventArgs e)
	{
		ClearPanelTransaction();
		pnlTSOther.Visible = true;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Payroll_App.frmMain));
		this._btnUTCompanyProfile = new System.Windows.Forms.Button();
		this._Button3 = new System.Windows.Forms.Button();
		this._btnRFTablePagibig = new System.Windows.Forms.Button();
		this._btnUTModule = new System.Windows.Forms.Button();
		this._btnUTPosition = new System.Windows.Forms.Button();
		this._btnUTUser = new System.Windows.Forms.Button();
		this._btnTitle = new System.Windows.Forms.Button();
		this._btnUTDatabaseBackUp = new System.Windows.Forms.Button();
		this._btnUTDatabaseRestore = new System.Windows.Forms.Button();
		this._btnUTTransactionPost = new System.Windows.Forms.Button();
		this._btnUTTransactionUnpost = new System.Windows.Forms.Button();
		this._btnUTProvince = new System.Windows.Forms.Button();
		this._btnUTCity = new System.Windows.Forms.Button();
		this._btnRFTableSSS = new System.Windows.Forms.Button();
		this._btnRFPhilhealth = new System.Windows.Forms.Button();
		this._btnRFTableAnnualIncomeTax = new System.Windows.Forms.Button();
		this._btnRFTableWithholdingTax = new System.Windows.Forms.Button();
		this._btnRFTaxStatus = new System.Windows.Forms.Button();
		this._btnRFEmployee = new System.Windows.Forms.Button();
		this._btnRFDayTypeRate = new System.Windows.Forms.Button();
		this._btnRFDeparment = new System.Windows.Forms.Button();
		this._btnRFGrouping = new System.Windows.Forms.Button();
		this._pnlReference = new System.Windows.Forms.Panel();
		this._btnRFUODayTypeRate = new System.Windows.Forms.Button();
		this._btnRFTripTypeRate = new System.Windows.Forms.Button();
		this._btnRFDestination = new System.Windows.Forms.Button();
		this._btnRFUOBenefit = new System.Windows.Forms.Button();
		this._btnRFOtherCompany = new System.Windows.Forms.Button();
		this._btnRFItem = new System.Windows.Forms.Button();
		this._btnRFDefaultAttendance = new System.Windows.Forms.Button();
		this._btnRFOtherFormCompensation = new System.Windows.Forms.Button();
		this._btnRFTableBenefit = new System.Windows.Forms.Button();
		this._btnRFBenefit = new System.Windows.Forms.Button();
		this._btnRFAdjustment = new System.Windows.Forms.Button();
		this._btnRFServiceIncentiveLeave = new System.Windows.Forms.Button();
		this._Button5 = new System.Windows.Forms.Button();
		this._Button4 = new System.Windows.Forms.Button();
		this._Button2 = new System.Windows.Forms.Button();
		this._btnPnlReference = new System.Windows.Forms.Button();
		this._btnPnlUtility = new System.Windows.Forms.Button();
		this._btnPnlReport = new System.Windows.Forms.Button();
		this._btnPnlTransaction = new System.Windows.Forms.Button();
		this._pnlUtility = new System.Windows.Forms.Panel();
		this._bnUtilityMemoWriter = new System.Windows.Forms.Button();
		this._Button1 = new System.Windows.Forms.Button();
		this._btnUTChangePassword = new System.Windows.Forms.Button();
		this._btnUTDayType = new System.Windows.Forms.Button();
		this._btnUTMonitor = new System.Windows.Forms.Button();
		this._pnlTransaction = new System.Windows.Forms.Panel();
		this._Label6 = new System.Windows.Forms.Label();
		this._Label5 = new System.Windows.Forms.Label();
		this._Label4 = new System.Windows.Forms.Label();
		this._Label3 = new System.Windows.Forms.Label();
		this._Label2 = new System.Windows.Forms.Label();
		this._Label1 = new System.Windows.Forms.Label();
		this._btnTSMenuPayment = new System.Windows.Forms.Button();
		this._pnlTSPayslip = new System.Windows.Forms.Panel();
		this._btnTSPayslipExcelConsolidation = new System.Windows.Forms.Button();
		this._btnTSPayslip = new System.Windows.Forms.Button();
		this._btnTSPayslip13th = new System.Windows.Forms.Button();
		this._btnTSPayslipSIL = new System.Windows.Forms.Button();
		this._btnTSOffPayslip = new System.Windows.Forms.Button();
		this._btnTSOffPayslip13th = new System.Windows.Forms.Button();
		this._btnTSOffPayslipSIL = new System.Windows.Forms.Button();
		this._btnTSMenuOther = new System.Windows.Forms.Button();
		this._pnlTSLoan = new System.Windows.Forms.Panel();
		this._btnLoanApproval = new System.Windows.Forms.Button();
		this._btnTSCompanyLoan = new System.Windows.Forms.Button();
		this._btnTSPagibigLoan = new System.Windows.Forms.Button();
		this._btnTSSSSLoan = new System.Windows.Forms.Button();
		this._pnlTSMemo = new System.Windows.Forms.Panel();
		this._btnTSMemo = new System.Windows.Forms.Button();
		this._btnTSEmployeeExplanation = new System.Windows.Forms.Button();
		this._btnTSMenuPayslip = new System.Windows.Forms.Button();
		this._btnTSMenuPayroll = new System.Windows.Forms.Button();
		this._btnTSMenuMemo = new System.Windows.Forms.Button();
		this._btnTSMenuLoan = new System.Windows.Forms.Button();
		this._pnlTSPayroll = new System.Windows.Forms.Panel();
		this._btnTSPayroll = new System.Windows.Forms.Button();
		this._btnTSPayrollPosting = new System.Windows.Forms.Button();
		this._btnTSOffPayroll = new System.Windows.Forms.Button();
		this._btnTSOffPayrollPosting = new System.Windows.Forms.Button();
		this._pnlTSPayment = new System.Windows.Forms.Panel();
		this._btnPagibigPayment = new System.Windows.Forms.Button();
		this._btnSSSPayment = new System.Windows.Forms.Button();
		this._btnPhilhealthPayment = new System.Windows.Forms.Button();
		this._btnWithholdingTaxPayment = new System.Windows.Forms.Button();
		this._pnlTSOther = new System.Windows.Forms.Panel();
		this._btnTSCurrentEmployment = new System.Windows.Forms.Button();
		this._btnTSPreviousEmployment = new System.Windows.Forms.Button();
		this._btnTSBatchAdjustment = new System.Windows.Forms.Button();
		this._btnTSIssueItem = new System.Windows.Forms.Button();
		this._btnTSEmployeeStatus = new System.Windows.Forms.Button();
		this._btnTSBatchAdjustmentSalaryRate = new System.Windows.Forms.Button();
		this._btnRPBasicSalary = new System.Windows.Forms.Button();
		this._pnlReport = new System.Windows.Forms.Panel();
		this._btnRPTrip = new System.Windows.Forms.Button();
		this._btnRPAdjustment = new System.Windows.Forms.Button();
		this._btnRPCurrentPreviousEmployment = new System.Windows.Forms.Button();
		this._btnRPBenefitOFC = new System.Windows.Forms.Button();
		this._btnRPManagementIncentive = new System.Windows.Forms.Button();
		this._btnRPOffPayrollIndividual = new System.Windows.Forms.Button();
		this._btnRPOffPayroll = new System.Windows.Forms.Button();
		this._btnRPIssuedItem = new System.Windows.Forms.Button();
		this._btnRPExpenses = new System.Windows.Forms.Button();
		this._btnRPEmployeeLoan = new System.Windows.Forms.Button();
		this._btnRPListing = new System.Windows.Forms.Button();
		this._btnRPLeave = new System.Windows.Forms.Button();
		this._btnRPIncompleteAttendance = new System.Windows.Forms.Button();
		this._btnRPPayment = new System.Windows.Forms.Button();
		this._btnRPPayrollIndividual = new System.Windows.Forms.Button();
		this._btnRPBIRAlphalist = new System.Windows.Forms.Button();
		this._btnRPPagibigLoan = new System.Windows.Forms.Button();
		this._btnRPSSSLoan = new System.Windows.Forms.Button();
		this._btnRPPhilhealth = new System.Windows.Forms.Button();
		this._btnRPPayroll = new System.Windows.Forms.Button();
		this._btnRPPagibig = new System.Windows.Forms.Button();
		this._btnRPBIR1601C = new System.Windows.Forms.Button();
		this._btnRPSSS = new System.Windows.Forms.Button();
		this._btnRPAttendance = new System.Windows.Forms.Button();
		this._lblCompanyName = new System.Windows.Forms.Label();
		this._lblVersion = new System.Windows.Forms.Label();
		this._lblSubTitle = new System.Windows.Forms.Label();
		this._btnMinimize = new System.Windows.Forms.Button();
		this._btnClose = new System.Windows.Forms.Button();
		this._picDefault = new System.Windows.Forms.PictureBox();
		this._picProfile = new System.Windows.Forms.PictureBox();
		this._lblRemote = new System.Windows.Forms.Label();
		this._pnlReference.SuspendLayout();
		this._pnlUtility.SuspendLayout();
		this._pnlTransaction.SuspendLayout();
		this._pnlTSPayslip.SuspendLayout();
		this._pnlTSLoan.SuspendLayout();
		this._pnlTSMemo.SuspendLayout();
		this._pnlTSPayroll.SuspendLayout();
		this._pnlTSPayment.SuspendLayout();
		this._pnlTSOther.SuspendLayout();
		this._pnlReport.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._picDefault).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._picProfile).BeginInit();
		base.SuspendLayout();
		this._btnUTCompanyProfile.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnUTCompanyProfile.FlatAppearance.BorderSize = 0;
		this._btnUTCompanyProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnUTCompanyProfile.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnUTCompanyProfile.Location = new System.Drawing.Point(80, 110);
		this._btnUTCompanyProfile.Name = "btnUTCompanyProfile";
		this._btnUTCompanyProfile.Size = new System.Drawing.Size(160, 23);
		this._btnUTCompanyProfile.TabIndex = 2;
		this._btnUTCompanyProfile.Text = "COMPANY PROFILE";
		this._btnUTCompanyProfile.UseVisualStyleBackColor = false;
		this._Button3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._Button3.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this._Button3.FlatAppearance.BorderSize = 0;
		this._Button3.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this._Button3.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this._Button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._Button3.Location = new System.Drawing.Point(806, 11);
		this._Button3.Name = "Button3";
		this._Button3.Size = new System.Drawing.Size(24, 24);
		this._Button3.TabIndex = 3;
		this._Button3.UseVisualStyleBackColor = true;
		this._btnRFTablePagibig.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRFTablePagibig.FlatAppearance.BorderSize = 0;
		this._btnRFTablePagibig.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRFTablePagibig.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRFTablePagibig.ForeColor = System.Drawing.Color.Black;
		this._btnRFTablePagibig.Location = new System.Drawing.Point(252, 167);
		this._btnRFTablePagibig.Name = "btnRFTablePagibig";
		this._btnRFTablePagibig.Size = new System.Drawing.Size(180, 23);
		this._btnRFTablePagibig.TabIndex = 15;
		this._btnRFTablePagibig.Text = "TABLE - PAGIBIG";
		this._btnRFTablePagibig.UseVisualStyleBackColor = false;
		this._btnUTModule.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnUTModule.FlatAppearance.BorderSize = 0;
		this._btnUTModule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnUTModule.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnUTModule.ForeColor = System.Drawing.Color.Black;
		this._btnUTModule.Location = new System.Drawing.Point(80, 197);
		this._btnUTModule.Name = "btnUTModule";
		this._btnUTModule.Size = new System.Drawing.Size(160, 23);
		this._btnUTModule.TabIndex = 5;
		this._btnUTModule.Text = "MODULE";
		this._btnUTModule.UseVisualStyleBackColor = false;
		this._btnUTPosition.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnUTPosition.FlatAppearance.BorderSize = 0;
		this._btnUTPosition.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnUTPosition.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnUTPosition.ForeColor = System.Drawing.Color.Black;
		this._btnUTPosition.Location = new System.Drawing.Point(259, 54);
		this._btnUTPosition.Name = "btnUTPosition";
		this._btnUTPosition.Size = new System.Drawing.Size(160, 23);
		this._btnUTPosition.TabIndex = 7;
		this._btnUTPosition.Text = "POSITION";
		this._btnUTPosition.UseVisualStyleBackColor = false;
		this._btnUTUser.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnUTUser.FlatAppearance.BorderSize = 0;
		this._btnUTUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnUTUser.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnUTUser.ForeColor = System.Drawing.Color.Black;
		this._btnUTUser.Location = new System.Drawing.Point(259, 169);
		this._btnUTUser.Name = "btnUTUser";
		this._btnUTUser.Size = new System.Drawing.Size(160, 23);
		this._btnUTUser.TabIndex = 11;
		this._btnUTUser.Text = "USER";
		this._btnUTUser.UseVisualStyleBackColor = false;
		this._btnTitle.BackColor = System.Drawing.Color.White;
		this._btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this._btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this._btnTitle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnTitle.Font = new System.Drawing.Font("Century Gothic", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnTitle.ForeColor = System.Drawing.Color.Black;
		this._btnTitle.Location = new System.Drawing.Point(12, 11);
		this._btnTitle.Name = "btnTitle";
		this._btnTitle.Size = new System.Drawing.Size(441, 24);
		this._btnTitle.TabIndex = 79;
		this._btnTitle.TabStop = false;
		this._btnTitle.Text = " PAYROLL";
		this._btnTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._btnTitle.UseVisualStyleBackColor = false;
		this._btnUTDatabaseBackUp.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnUTDatabaseBackUp.FlatAppearance.BorderSize = 0;
		this._btnUTDatabaseBackUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnUTDatabaseBackUp.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnUTDatabaseBackUp.ForeColor = System.Drawing.Color.Black;
		this._btnUTDatabaseBackUp.Location = new System.Drawing.Point(80, 168);
		this._btnUTDatabaseBackUp.Name = "btnUTDatabaseBackUp";
		this._btnUTDatabaseBackUp.Size = new System.Drawing.Size(160, 23);
		this._btnUTDatabaseBackUp.TabIndex = 4;
		this._btnUTDatabaseBackUp.Text = "DATABASE BACK UP";
		this._btnUTDatabaseBackUp.UseVisualStyleBackColor = false;
		this._btnUTDatabaseRestore.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnUTDatabaseRestore.FlatAppearance.BorderSize = 0;
		this._btnUTDatabaseRestore.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnUTDatabaseRestore.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnUTDatabaseRestore.ForeColor = System.Drawing.Color.Black;
		this._btnUTDatabaseRestore.Location = new System.Drawing.Point(80, 139);
		this._btnUTDatabaseRestore.Name = "btnUTDatabaseRestore";
		this._btnUTDatabaseRestore.Size = new System.Drawing.Size(160, 23);
		this._btnUTDatabaseRestore.TabIndex = 3;
		this._btnUTDatabaseRestore.Text = "DATABASE RESTORE";
		this._btnUTDatabaseRestore.UseVisualStyleBackColor = false;
		this._btnUTTransactionPost.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnUTTransactionPost.FlatAppearance.BorderSize = 0;
		this._btnUTTransactionPost.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnUTTransactionPost.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnUTTransactionPost.ForeColor = System.Drawing.Color.Black;
		this._btnUTTransactionPost.Location = new System.Drawing.Point(259, 111);
		this._btnUTTransactionPost.Name = "btnUTTransactionPost";
		this._btnUTTransactionPost.Size = new System.Drawing.Size(160, 23);
		this._btnUTTransactionPost.TabIndex = 9;
		this._btnUTTransactionPost.Text = "TRANSACTION POST";
		this._btnUTTransactionPost.UseVisualStyleBackColor = false;
		this._btnUTTransactionUnpost.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnUTTransactionUnpost.FlatAppearance.BorderSize = 0;
		this._btnUTTransactionUnpost.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnUTTransactionUnpost.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnUTTransactionUnpost.ForeColor = System.Drawing.Color.Black;
		this._btnUTTransactionUnpost.Location = new System.Drawing.Point(259, 140);
		this._btnUTTransactionUnpost.Name = "btnUTTransactionUnpost";
		this._btnUTTransactionUnpost.Size = new System.Drawing.Size(160, 23);
		this._btnUTTransactionUnpost.TabIndex = 10;
		this._btnUTTransactionUnpost.Text = "TRANSACTION UNPOST";
		this._btnUTTransactionUnpost.UseVisualStyleBackColor = false;
		this._btnUTProvince.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnUTProvince.FlatAppearance.BorderSize = 0;
		this._btnUTProvince.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnUTProvince.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnUTProvince.ForeColor = System.Drawing.Color.Black;
		this._btnUTProvince.Location = new System.Drawing.Point(259, 198);
		this._btnUTProvince.Name = "btnUTProvince";
		this._btnUTProvince.Size = new System.Drawing.Size(160, 23);
		this._btnUTProvince.TabIndex = 12;
		this._btnUTProvince.Text = "PROVINCE";
		this._btnUTProvince.UseVisualStyleBackColor = false;
		this._btnUTCity.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnUTCity.FlatAppearance.BorderSize = 0;
		this._btnUTCity.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnUTCity.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnUTCity.ForeColor = System.Drawing.Color.Black;
		this._btnUTCity.Location = new System.Drawing.Point(80, 82);
		this._btnUTCity.Name = "btnUTCity";
		this._btnUTCity.Size = new System.Drawing.Size(160, 23);
		this._btnUTCity.TabIndex = 1;
		this._btnUTCity.Text = "CITY";
		this._btnUTCity.UseVisualStyleBackColor = false;
		this._btnRFTableSSS.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRFTableSSS.FlatAppearance.BorderSize = 0;
		this._btnRFTableSSS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRFTableSSS.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRFTableSSS.ForeColor = System.Drawing.Color.Black;
		this._btnRFTableSSS.Location = new System.Drawing.Point(252, 225);
		this._btnRFTableSSS.Name = "btnRFTableSSS";
		this._btnRFTableSSS.Size = new System.Drawing.Size(180, 23);
		this._btnRFTableSSS.TabIndex = 17;
		this._btnRFTableSSS.Text = "TABLE - SSS";
		this._btnRFTableSSS.UseVisualStyleBackColor = false;
		this._btnRFPhilhealth.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRFPhilhealth.FlatAppearance.BorderSize = 0;
		this._btnRFPhilhealth.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRFPhilhealth.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRFPhilhealth.ForeColor = System.Drawing.Color.Black;
		this._btnRFPhilhealth.Location = new System.Drawing.Point(252, 196);
		this._btnRFPhilhealth.Name = "btnRFPhilhealth";
		this._btnRFPhilhealth.Size = new System.Drawing.Size(180, 23);
		this._btnRFPhilhealth.TabIndex = 16;
		this._btnRFPhilhealth.Text = "TABLE - PHILHEALTH";
		this._btnRFPhilhealth.UseVisualStyleBackColor = false;
		this._btnRFTableAnnualIncomeTax.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRFTableAnnualIncomeTax.FlatAppearance.BorderSize = 0;
		this._btnRFTableAnnualIncomeTax.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRFTableAnnualIncomeTax.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRFTableAnnualIncomeTax.ForeColor = System.Drawing.Color.Black;
		this._btnRFTableAnnualIncomeTax.Location = new System.Drawing.Point(252, 110);
		this._btnRFTableAnnualIncomeTax.Name = "btnRFTableAnnualIncomeTax";
		this._btnRFTableAnnualIncomeTax.Size = new System.Drawing.Size(180, 23);
		this._btnRFTableAnnualIncomeTax.TabIndex = 13;
		this._btnRFTableAnnualIncomeTax.Text = "TABLE - ANNUAL INCOME TAX";
		this._btnRFTableAnnualIncomeTax.UseVisualStyleBackColor = false;
		this._btnRFTableWithholdingTax.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRFTableWithholdingTax.FlatAppearance.BorderSize = 0;
		this._btnRFTableWithholdingTax.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRFTableWithholdingTax.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRFTableWithholdingTax.ForeColor = System.Drawing.Color.Black;
		this._btnRFTableWithholdingTax.Location = new System.Drawing.Point(252, 254);
		this._btnRFTableWithholdingTax.Name = "btnRFTableWithholdingTax";
		this._btnRFTableWithholdingTax.Size = new System.Drawing.Size(180, 23);
		this._btnRFTableWithholdingTax.TabIndex = 18;
		this._btnRFTableWithholdingTax.Text = "TABLE - WITHHOLDING TAX";
		this._btnRFTableWithholdingTax.UseVisualStyleBackColor = false;
		this._btnRFTaxStatus.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRFTaxStatus.FlatAppearance.BorderSize = 0;
		this._btnRFTaxStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRFTaxStatus.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRFTaxStatus.ForeColor = System.Drawing.Color.Black;
		this._btnRFTaxStatus.Location = new System.Drawing.Point(252, 281);
		this._btnRFTaxStatus.Name = "btnRFTaxStatus";
		this._btnRFTaxStatus.Size = new System.Drawing.Size(180, 23);
		this._btnRFTaxStatus.TabIndex = 19;
		this._btnRFTaxStatus.Text = "TAX STATUS";
		this._btnRFTaxStatus.UseVisualStyleBackColor = false;
		this._btnRFEmployee.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRFEmployee.FlatAppearance.BorderSize = 0;
		this._btnRFEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRFEmployee.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRFEmployee.ForeColor = System.Drawing.Color.Black;
		this._btnRFEmployee.Location = new System.Drawing.Point(59, 284);
		this._btnRFEmployee.Name = "btnRFEmployee";
		this._btnRFEmployee.Size = new System.Drawing.Size(180, 23);
		this._btnRFEmployee.TabIndex = 8;
		this._btnRFEmployee.Text = "EMPLOYEE";
		this._btnRFEmployee.UseVisualStyleBackColor = false;
		this._btnRFDayTypeRate.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRFDayTypeRate.FlatAppearance.BorderSize = 0;
		this._btnRFDayTypeRate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRFDayTypeRate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRFDayTypeRate.ForeColor = System.Drawing.Color.Black;
		this._btnRFDayTypeRate.Location = new System.Drawing.Point(59, 110);
		this._btnRFDayTypeRate.Name = "btnRFDayTypeRate";
		this._btnRFDayTypeRate.Size = new System.Drawing.Size(180, 23);
		this._btnRFDayTypeRate.TabIndex = 3;
		this._btnRFDayTypeRate.Text = "DAY TYPE RATE";
		this._btnRFDayTypeRate.UseVisualStyleBackColor = false;
		this._btnRFDeparment.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRFDeparment.FlatAppearance.BorderSize = 0;
		this._btnRFDeparment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRFDeparment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRFDeparment.ForeColor = System.Drawing.Color.Black;
		this._btnRFDeparment.Location = new System.Drawing.Point(59, 197);
		this._btnRFDeparment.Name = "btnRFDeparment";
		this._btnRFDeparment.Size = new System.Drawing.Size(180, 23);
		this._btnRFDeparment.TabIndex = 5;
		this._btnRFDeparment.Text = "DEPARTMENT";
		this._btnRFDeparment.UseVisualStyleBackColor = false;
		this._btnRFGrouping.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRFGrouping.FlatAppearance.BorderSize = 0;
		this._btnRFGrouping.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRFGrouping.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRFGrouping.ForeColor = System.Drawing.Color.Black;
		this._btnRFGrouping.Location = new System.Drawing.Point(59, 255);
		this._btnRFGrouping.Name = "btnRFGrouping";
		this._btnRFGrouping.Size = new System.Drawing.Size(180, 23);
		this._btnRFGrouping.TabIndex = 7;
		this._btnRFGrouping.Text = "GROUPING";
		this._btnRFGrouping.UseVisualStyleBackColor = false;
		this._pnlReference.Controls.Add(this._btnRFUODayTypeRate);
		this._pnlReference.Controls.Add(this._btnRFTripTypeRate);
		this._pnlReference.Controls.Add(this._btnRFDestination);
		this._pnlReference.Controls.Add(this._btnRFUOBenefit);
		this._pnlReference.Controls.Add(this._btnRFOtherCompany);
		this._pnlReference.Controls.Add(this._btnRFItem);
		this._pnlReference.Controls.Add(this._btnRFDefaultAttendance);
		this._pnlReference.Controls.Add(this._btnRFOtherFormCompensation);
		this._pnlReference.Controls.Add(this._btnRFTableBenefit);
		this._pnlReference.Controls.Add(this._btnRFDeparment);
		this._pnlReference.Controls.Add(this._btnRFGrouping);
		this._pnlReference.Controls.Add(this._btnRFTablePagibig);
		this._pnlReference.Controls.Add(this._btnRFTableSSS);
		this._pnlReference.Controls.Add(this._btnRFDayTypeRate);
		this._pnlReference.Controls.Add(this._btnRFPhilhealth);
		this._pnlReference.Controls.Add(this._btnRFEmployee);
		this._pnlReference.Controls.Add(this._btnRFTableAnnualIncomeTax);
		this._pnlReference.Controls.Add(this._btnRFTaxStatus);
		this._pnlReference.Controls.Add(this._btnRFTableWithholdingTax);
		this._pnlReference.Controls.Add(this._btnRFBenefit);
		this._pnlReference.Controls.Add(this._btnRFAdjustment);
		this._pnlReference.Controls.Add(this._btnRFServiceIncentiveLeave);
		this._pnlReference.Location = new System.Drawing.Point(10, 129);
		this._pnlReference.Name = "pnlReference";
		this._pnlReference.Size = new System.Drawing.Size(498, 403);
		this._pnlReference.TabIndex = 4;
		this._btnRFUODayTypeRate.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRFUODayTypeRate.FlatAppearance.BorderSize = 0;
		this._btnRFUODayTypeRate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRFUODayTypeRate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRFUODayTypeRate.ForeColor = System.Drawing.Color.Black;
		this._btnRFUODayTypeRate.Location = new System.Drawing.Point(59, 139);
		this._btnRFUODayTypeRate.Name = "btnRFUODayTypeRate";
		this._btnRFUODayTypeRate.Size = new System.Drawing.Size(180, 23);
		this._btnRFUODayTypeRate.TabIndex = 21;
		this._btnRFUODayTypeRate.Text = "DAY TYPE RATE - UO";
		this._btnRFUODayTypeRate.UseVisualStyleBackColor = false;
		this._btnRFTripTypeRate.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRFTripTypeRate.FlatAppearance.BorderSize = 0;
		this._btnRFTripTypeRate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRFTripTypeRate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRFTripTypeRate.ForeColor = System.Drawing.Color.Black;
		this._btnRFTripTypeRate.Location = new System.Drawing.Point(252, 309);
		this._btnRFTripTypeRate.Name = "btnRFTripTypeRate";
		this._btnRFTripTypeRate.Size = new System.Drawing.Size(180, 23);
		this._btnRFTripTypeRate.TabIndex = 20;
		this._btnRFTripTypeRate.Text = "TRIP TYPE RATE";
		this._btnRFTripTypeRate.UseVisualStyleBackColor = false;
		this._btnRFDestination.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRFDestination.FlatAppearance.BorderSize = 0;
		this._btnRFDestination.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRFDestination.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRFDestination.ForeColor = System.Drawing.Color.Black;
		this._btnRFDestination.Location = new System.Drawing.Point(59, 226);
		this._btnRFDestination.Name = "btnRFDestination";
		this._btnRFDestination.Size = new System.Drawing.Size(180, 23);
		this._btnRFDestination.TabIndex = 6;
		this._btnRFDestination.Text = "DESTINATION";
		this._btnRFDestination.UseVisualStyleBackColor = false;
		this._btnRFUOBenefit.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRFUOBenefit.FlatAppearance.BorderSize = 0;
		this._btnRFUOBenefit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRFUOBenefit.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRFUOBenefit.ForeColor = System.Drawing.Color.Black;
		this._btnRFUOBenefit.Location = new System.Drawing.Point(59, 81);
		this._btnRFUOBenefit.Name = "btnRFUOBenefit";
		this._btnRFUOBenefit.Size = new System.Drawing.Size(180, 23);
		this._btnRFUOBenefit.TabIndex = 2;
		this._btnRFUOBenefit.Text = "BENEFIT - UO";
		this._btnRFUOBenefit.UseVisualStyleBackColor = false;
		this._btnRFOtherCompany.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRFOtherCompany.FlatAppearance.BorderSize = 0;
		this._btnRFOtherCompany.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRFOtherCompany.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRFOtherCompany.ForeColor = System.Drawing.Color.Black;
		this._btnRFOtherCompany.Location = new System.Drawing.Point(252, 23);
		this._btnRFOtherCompany.Name = "btnRFOtherCompany";
		this._btnRFOtherCompany.Size = new System.Drawing.Size(180, 23);
		this._btnRFOtherCompany.TabIndex = 10;
		this._btnRFOtherCompany.Text = "OTHER COMPANY";
		this._btnRFOtherCompany.UseVisualStyleBackColor = false;
		this._btnRFItem.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRFItem.FlatAppearance.BorderSize = 0;
		this._btnRFItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRFItem.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRFItem.ForeColor = System.Drawing.Color.Black;
		this._btnRFItem.Location = new System.Drawing.Point(59, 311);
		this._btnRFItem.Name = "btnRFItem";
		this._btnRFItem.Size = new System.Drawing.Size(180, 23);
		this._btnRFItem.TabIndex = 9;
		this._btnRFItem.Text = "ITEM";
		this._btnRFItem.UseVisualStyleBackColor = false;
		this._btnRFDefaultAttendance.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRFDefaultAttendance.FlatAppearance.BorderSize = 0;
		this._btnRFDefaultAttendance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRFDefaultAttendance.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRFDefaultAttendance.ForeColor = System.Drawing.Color.Black;
		this._btnRFDefaultAttendance.Location = new System.Drawing.Point(59, 168);
		this._btnRFDefaultAttendance.Name = "btnRFDefaultAttendance";
		this._btnRFDefaultAttendance.Size = new System.Drawing.Size(180, 23);
		this._btnRFDefaultAttendance.TabIndex = 4;
		this._btnRFDefaultAttendance.Text = "DEFAULT ATTENDANCE";
		this._btnRFDefaultAttendance.UseVisualStyleBackColor = false;
		this._btnRFOtherFormCompensation.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRFOtherFormCompensation.FlatAppearance.BorderSize = 0;
		this._btnRFOtherFormCompensation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRFOtherFormCompensation.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRFOtherFormCompensation.ForeColor = System.Drawing.Color.Black;
		this._btnRFOtherFormCompensation.Location = new System.Drawing.Point(252, 52);
		this._btnRFOtherFormCompensation.Name = "btnRFOtherFormCompensation";
		this._btnRFOtherFormCompensation.Size = new System.Drawing.Size(180, 23);
		this._btnRFOtherFormCompensation.TabIndex = 11;
		this._btnRFOtherFormCompensation.Text = "OTHER FORM COMPENSATION";
		this._btnRFOtherFormCompensation.UseVisualStyleBackColor = false;
		this._btnRFTableBenefit.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRFTableBenefit.FlatAppearance.BorderSize = 0;
		this._btnRFTableBenefit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRFTableBenefit.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRFTableBenefit.ForeColor = System.Drawing.Color.Black;
		this._btnRFTableBenefit.Location = new System.Drawing.Point(252, 139);
		this._btnRFTableBenefit.Name = "btnRFTableBenefit";
		this._btnRFTableBenefit.Size = new System.Drawing.Size(180, 23);
		this._btnRFTableBenefit.TabIndex = 14;
		this._btnRFTableBenefit.Text = "TABLE - BENEFIT";
		this._btnRFTableBenefit.UseVisualStyleBackColor = false;
		this._btnRFBenefit.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRFBenefit.FlatAppearance.BorderSize = 0;
		this._btnRFBenefit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRFBenefit.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRFBenefit.ForeColor = System.Drawing.Color.Black;
		this._btnRFBenefit.Location = new System.Drawing.Point(59, 53);
		this._btnRFBenefit.Name = "btnRFBenefit";
		this._btnRFBenefit.Size = new System.Drawing.Size(180, 23);
		this._btnRFBenefit.TabIndex = 1;
		this._btnRFBenefit.Text = "BENEFIT";
		this._btnRFBenefit.UseVisualStyleBackColor = false;
		this._btnRFAdjustment.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRFAdjustment.FlatAppearance.BorderSize = 0;
		this._btnRFAdjustment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRFAdjustment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRFAdjustment.ForeColor = System.Drawing.Color.Black;
		this._btnRFAdjustment.Location = new System.Drawing.Point(59, 25);
		this._btnRFAdjustment.Name = "btnRFAdjustment";
		this._btnRFAdjustment.Size = new System.Drawing.Size(180, 23);
		this._btnRFAdjustment.TabIndex = 0;
		this._btnRFAdjustment.Text = "ADJUSTMENT";
		this._btnRFAdjustment.UseVisualStyleBackColor = false;
		this._btnRFServiceIncentiveLeave.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRFServiceIncentiveLeave.FlatAppearance.BorderSize = 0;
		this._btnRFServiceIncentiveLeave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRFServiceIncentiveLeave.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRFServiceIncentiveLeave.ForeColor = System.Drawing.Color.Black;
		this._btnRFServiceIncentiveLeave.Location = new System.Drawing.Point(252, 81);
		this._btnRFServiceIncentiveLeave.Name = "btnRFServiceIncentiveLeave";
		this._btnRFServiceIncentiveLeave.Size = new System.Drawing.Size(180, 23);
		this._btnRFServiceIncentiveLeave.TabIndex = 12;
		this._btnRFServiceIncentiveLeave.Text = "SERVICE INCENTIVE LEAVE";
		this._btnRFServiceIncentiveLeave.UseVisualStyleBackColor = false;
		this._Button5.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._Button5.FlatAppearance.BorderSize = 0;
		this._Button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._Button5.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._Button5.ForeColor = System.Drawing.Color.Black;
		this._Button5.Location = new System.Drawing.Point(153, 329);
		this._Button5.Name = "Button5";
		this._Button5.Size = new System.Drawing.Size(100, 22);
		this._Button5.TabIndex = 16;
		this._Button5.Text = "EMPLOYEE";
		this._Button5.UseVisualStyleBackColor = false;
		this._Button5.Visible = false;
		this._Button4.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._Button4.FlatAppearance.BorderSize = 0;
		this._Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._Button4.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._Button4.ForeColor = System.Drawing.Color.Black;
		this._Button4.Location = new System.Drawing.Point(259, 329);
		this._Button4.Name = "Button4";
		this._Button4.Size = new System.Drawing.Size(100, 24);
		this._Button4.TabIndex = 15;
		this._Button4.Text = "ACCOUNTS";
		this._Button4.UseVisualStyleBackColor = false;
		this._Button4.Visible = false;
		this._Button2.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._Button2.FlatAppearance.BorderSize = 0;
		this._Button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._Button2.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._Button2.ForeColor = System.Drawing.Color.Black;
		this._Button2.Location = new System.Drawing.Point(365, 331);
		this._Button2.Name = "Button2";
		this._Button2.Size = new System.Drawing.Size(100, 22);
		this._Button2.TabIndex = 14;
		this._Button2.Text = "TRANSACTION";
		this._Button2.UseVisualStyleBackColor = false;
		this._Button2.Visible = false;
		this._btnPnlReference.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._btnPnlReference.FlatAppearance.BorderSize = 0;
		this._btnPnlReference.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnPnlReference.Font = new System.Drawing.Font("Century Gothic", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnPnlReference.ForeColor = System.Drawing.Color.White;
		this._btnPnlReference.Location = new System.Drawing.Point(12, 97);
		this._btnPnlReference.Name = "btnPnlReference";
		this._btnPnlReference.Size = new System.Drawing.Size(120, 26);
		this._btnPnlReference.TabIndex = 0;
		this._btnPnlReference.Text = "REFERENCE";
		this._btnPnlReference.UseVisualStyleBackColor = false;
		this._btnPnlUtility.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._btnPnlUtility.FlatAppearance.BorderSize = 0;
		this._btnPnlUtility.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnPnlUtility.Font = new System.Drawing.Font("Century Gothic", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnPnlUtility.ForeColor = System.Drawing.Color.White;
		this._btnPnlUtility.Location = new System.Drawing.Point(388, 97);
		this._btnPnlUtility.Name = "btnPnlUtility";
		this._btnPnlUtility.Size = new System.Drawing.Size(120, 26);
		this._btnPnlUtility.TabIndex = 3;
		this._btnPnlUtility.Text = "UTILITY";
		this._btnPnlUtility.UseVisualStyleBackColor = false;
		this._btnPnlReport.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._btnPnlReport.FlatAppearance.BorderSize = 0;
		this._btnPnlReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnPnlReport.Font = new System.Drawing.Font("Century Gothic", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnPnlReport.ForeColor = System.Drawing.Color.White;
		this._btnPnlReport.Location = new System.Drawing.Point(262, 97);
		this._btnPnlReport.Name = "btnPnlReport";
		this._btnPnlReport.Size = new System.Drawing.Size(120, 26);
		this._btnPnlReport.TabIndex = 2;
		this._btnPnlReport.Text = "REPORT";
		this._btnPnlReport.UseVisualStyleBackColor = false;
		this._btnPnlTransaction.BackColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._btnPnlTransaction.FlatAppearance.BorderSize = 0;
		this._btnPnlTransaction.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnPnlTransaction.Font = new System.Drawing.Font("Century Gothic", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnPnlTransaction.ForeColor = System.Drawing.Color.White;
		this._btnPnlTransaction.Location = new System.Drawing.Point(138, 97);
		this._btnPnlTransaction.Name = "btnPnlTransaction";
		this._btnPnlTransaction.Size = new System.Drawing.Size(120, 26);
		this._btnPnlTransaction.TabIndex = 1;
		this._btnPnlTransaction.Text = "TRANSACTION";
		this._btnPnlTransaction.UseVisualStyleBackColor = false;
		this._pnlUtility.Controls.Add(this._bnUtilityMemoWriter);
		this._pnlUtility.Controls.Add(this._Button1);
		this._pnlUtility.Controls.Add(this._btnUTChangePassword);
		this._pnlUtility.Controls.Add(this._btnUTDayType);
		this._pnlUtility.Controls.Add(this._Button4);
		this._pnlUtility.Controls.Add(this._btnUTMonitor);
		this._pnlUtility.Controls.Add(this._Button5);
		this._pnlUtility.Controls.Add(this._btnUTCity);
		this._pnlUtility.Controls.Add(this._Button2);
		this._pnlUtility.Controls.Add(this._btnUTModule);
		this._pnlUtility.Controls.Add(this._btnUTPosition);
		this._pnlUtility.Controls.Add(this._btnUTUser);
		this._pnlUtility.Controls.Add(this._btnUTDatabaseBackUp);
		this._pnlUtility.Controls.Add(this._btnUTProvince);
		this._pnlUtility.Controls.Add(this._btnUTDatabaseRestore);
		this._pnlUtility.Controls.Add(this._btnUTTransactionUnpost);
		this._pnlUtility.Controls.Add(this._btnUTCompanyProfile);
		this._pnlUtility.Controls.Add(this._btnUTTransactionPost);
		this._pnlUtility.Location = new System.Drawing.Point(10, 129);
		this._pnlUtility.Name = "pnlUtility";
		this._pnlUtility.Size = new System.Drawing.Size(498, 403);
		this._pnlUtility.TabIndex = 4;
		this._pnlUtility.Visible = false;
		this._bnUtilityMemoWriter.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._bnUtilityMemoWriter.FlatAppearance.BorderSize = 0;
		this._bnUtilityMemoWriter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._bnUtilityMemoWriter.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._bnUtilityMemoWriter.ForeColor = System.Drawing.Color.Black;
		this._bnUtilityMemoWriter.Location = new System.Drawing.Point(259, 226);
		this._bnUtilityMemoWriter.Name = "bnUtilityMemoWriter";
		this._bnUtilityMemoWriter.Size = new System.Drawing.Size(160, 23);
		this._bnUtilityMemoWriter.TabIndex = 25;
		this._bnUtilityMemoWriter.Text = "MEMO WRITER";
		this._bnUtilityMemoWriter.UseVisualStyleBackColor = false;
		this._Button1.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._Button1.FlatAppearance.BorderSize = 0;
		this._Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._Button1.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._Button1.ForeColor = System.Drawing.Color.Black;
		this._Button1.Location = new System.Drawing.Point(259, 358);
		this._Button1.Name = "Button1";
		this._Button1.Size = new System.Drawing.Size(100, 22);
		this._Button1.TabIndex = 17;
		this._Button1.Text = "SUNNY TRANSACTION";
		this._Button1.UseVisualStyleBackColor = false;
		this._Button1.Visible = false;
		this._btnUTChangePassword.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnUTChangePassword.FlatAppearance.BorderSize = 0;
		this._btnUTChangePassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnUTChangePassword.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnUTChangePassword.ForeColor = System.Drawing.Color.Black;
		this._btnUTChangePassword.Location = new System.Drawing.Point(79, 54);
		this._btnUTChangePassword.Name = "btnUTChangePassword";
		this._btnUTChangePassword.Size = new System.Drawing.Size(160, 23);
		this._btnUTChangePassword.TabIndex = 0;
		this._btnUTChangePassword.Text = "CHANGE PASSWORD";
		this._btnUTChangePassword.UseVisualStyleBackColor = false;
		this._btnUTDayType.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnUTDayType.FlatAppearance.BorderSize = 0;
		this._btnUTDayType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnUTDayType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnUTDayType.ForeColor = System.Drawing.Color.Black;
		this._btnUTDayType.Location = new System.Drawing.Point(259, 82);
		this._btnUTDayType.Name = "btnUTDayType";
		this._btnUTDayType.Size = new System.Drawing.Size(160, 23);
		this._btnUTDayType.TabIndex = 8;
		this._btnUTDayType.Text = "DAY TYPE";
		this._btnUTDayType.UseVisualStyleBackColor = false;
		this._btnUTMonitor.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnUTMonitor.FlatAppearance.BorderSize = 0;
		this._btnUTMonitor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnUTMonitor.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnUTMonitor.ForeColor = System.Drawing.Color.Black;
		this._btnUTMonitor.Location = new System.Drawing.Point(80, 226);
		this._btnUTMonitor.Name = "btnUTMonitor";
		this._btnUTMonitor.Size = new System.Drawing.Size(160, 23);
		this._btnUTMonitor.TabIndex = 6;
		this._btnUTMonitor.Text = "MONITOR";
		this._btnUTMonitor.UseVisualStyleBackColor = false;
		this._pnlTransaction.Controls.Add(this._Label6);
		this._pnlTransaction.Controls.Add(this._Label5);
		this._pnlTransaction.Controls.Add(this._Label4);
		this._pnlTransaction.Controls.Add(this._Label3);
		this._pnlTransaction.Controls.Add(this._Label2);
		this._pnlTransaction.Controls.Add(this._Label1);
		this._pnlTransaction.Controls.Add(this._btnTSMenuPayment);
		this._pnlTransaction.Controls.Add(this._pnlTSPayslip);
		this._pnlTransaction.Controls.Add(this._btnTSMenuOther);
		this._pnlTransaction.Controls.Add(this._pnlTSLoan);
		this._pnlTransaction.Controls.Add(this._pnlTSMemo);
		this._pnlTransaction.Controls.Add(this._btnTSMenuPayslip);
		this._pnlTransaction.Controls.Add(this._btnTSMenuPayroll);
		this._pnlTransaction.Controls.Add(this._btnTSMenuMemo);
		this._pnlTransaction.Controls.Add(this._btnTSMenuLoan);
		this._pnlTransaction.Controls.Add(this._pnlTSPayroll);
		this._pnlTransaction.Controls.Add(this._pnlTSPayment);
		this._pnlTransaction.Controls.Add(this._pnlTSOther);
		this._pnlTransaction.Location = new System.Drawing.Point(10, 129);
		this._pnlTransaction.Name = "pnlTransaction";
		this._pnlTransaction.Size = new System.Drawing.Size(498, 403);
		this._pnlTransaction.TabIndex = 4;
		this._pnlTransaction.Visible = false;
		this._Label6.BackColor = System.Drawing.Color.White;
		this._Label6.Font = new System.Drawing.Font("Courier New", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._Label6.ForeColor = System.Drawing.Color.Black;
		this._Label6.Location = new System.Drawing.Point(368, 32);
		this._Label6.Name = "Label6";
		this._Label6.Size = new System.Drawing.Size(57, 14);
		this._Label6.TabIndex = 405;
		this._Label6.Text = "OTHER";
		this._Label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._Label5.BackColor = System.Drawing.Color.White;
		this._Label5.Font = new System.Drawing.Font("Courier New", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._Label5.ForeColor = System.Drawing.Color.Black;
		this._Label5.Location = new System.Drawing.Point(307, 32);
		this._Label5.Name = "Label5";
		this._Label5.Size = new System.Drawing.Size(57, 14);
		this._Label5.TabIndex = 404;
		this._Label5.Text = "PAYMENT";
		this._Label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._Label4.BackColor = System.Drawing.Color.White;
		this._Label4.Font = new System.Drawing.Font("Courier New", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._Label4.ForeColor = System.Drawing.Color.Black;
		this._Label4.Location = new System.Drawing.Point(244, 32);
		this._Label4.Name = "Label4";
		this._Label4.Size = new System.Drawing.Size(57, 14);
		this._Label4.TabIndex = 403;
		this._Label4.Text = "MEMO";
		this._Label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._Label3.BackColor = System.Drawing.Color.White;
		this._Label3.Font = new System.Drawing.Font("Courier New", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._Label3.ForeColor = System.Drawing.Color.Black;
		this._Label3.Location = new System.Drawing.Point(183, 32);
		this._Label3.Name = "Label3";
		this._Label3.Size = new System.Drawing.Size(57, 14);
		this._Label3.TabIndex = 402;
		this._Label3.Text = "LOAN";
		this._Label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._Label2.BackColor = System.Drawing.Color.White;
		this._Label2.Font = new System.Drawing.Font("Courier New", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._Label2.ForeColor = System.Drawing.Color.Black;
		this._Label2.Location = new System.Drawing.Point(120, 32);
		this._Label2.Name = "Label2";
		this._Label2.Size = new System.Drawing.Size(57, 14);
		this._Label2.TabIndex = 401;
		this._Label2.Text = "PAYSLIP";
		this._Label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._Label1.BackColor = System.Drawing.Color.White;
		this._Label1.Font = new System.Drawing.Font("Courier New", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._Label1.ForeColor = System.Drawing.Color.Black;
		this._Label1.Location = new System.Drawing.Point(59, 32);
		this._Label1.Name = "Label1";
		this._Label1.Size = new System.Drawing.Size(57, 14);
		this._Label1.TabIndex = 400;
		this._Label1.Text = "PAYROLL";
		this._Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._btnTSMenuPayment.BackColor = System.Drawing.Color.White;
		this._btnTSMenuPayment.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnTSMenuPayment.BackgroundImage");
		this._btnTSMenuPayment.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnTSMenuPayment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnTSMenuPayment.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnTSMenuPayment.Location = new System.Drawing.Point(307, 47);
		this._btnTSMenuPayment.Name = "btnTSMenuPayment";
		this._btnTSMenuPayment.Size = new System.Drawing.Size(56, 56);
		this._btnTSMenuPayment.TabIndex = 4;
		this._btnTSMenuPayment.UseVisualStyleBackColor = false;
		this._pnlTSPayslip.Controls.Add(this._btnTSPayslipExcelConsolidation);
		this._pnlTSPayslip.Controls.Add(this._btnTSPayslip);
		this._pnlTSPayslip.Controls.Add(this._btnTSPayslip13th);
		this._pnlTSPayslip.Controls.Add(this._btnTSPayslipSIL);
		this._pnlTSPayslip.Controls.Add(this._btnTSOffPayslip);
		this._pnlTSPayslip.Controls.Add(this._btnTSOffPayslip13th);
		this._pnlTSPayslip.Controls.Add(this._btnTSOffPayslipSIL);
		this._pnlTSPayslip.Location = new System.Drawing.Point(163, 123);
		this._pnlTSPayslip.Name = "pnlTSPayslip";
		this._pnlTSPayslip.Size = new System.Drawing.Size(160, 200);
		this._pnlTSPayslip.TabIndex = 395;
		this._pnlTSPayslip.Visible = false;
		this._btnTSPayslipExcelConsolidation.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnTSPayslipExcelConsolidation.FlatAppearance.BorderSize = 0;
		this._btnTSPayslipExcelConsolidation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnTSPayslipExcelConsolidation.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnTSPayslipExcelConsolidation.ForeColor = System.Drawing.Color.Black;
		this._btnTSPayslipExcelConsolidation.Location = new System.Drawing.Point(0, 172);
		this._btnTSPayslipExcelConsolidation.Name = "btnTSPayslipExcelConsolidation";
		this._btnTSPayslipExcelConsolidation.Size = new System.Drawing.Size(160, 23);
		this._btnTSPayslipExcelConsolidation.TabIndex = 21;
		this._btnTSPayslipExcelConsolidation.Text = "PAYSLIP EXCEL CONSOLIDATION";
		this._btnTSPayslipExcelConsolidation.UseVisualStyleBackColor = false;
		this._btnTSPayslip.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnTSPayslip.FlatAppearance.BorderSize = 0;
		this._btnTSPayslip.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnTSPayslip.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnTSPayslip.ForeColor = System.Drawing.Color.Black;
		this._btnTSPayslip.Location = new System.Drawing.Point(0, 0);
		this._btnTSPayslip.Name = "btnTSPayslip";
		this._btnTSPayslip.Size = new System.Drawing.Size(160, 23);
		this._btnTSPayslip.TabIndex = 15;
		this._btnTSPayslip.Text = "PAYSLIP*";
		this._btnTSPayslip.UseVisualStyleBackColor = false;
		this._btnTSPayslip13th.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnTSPayslip13th.FlatAppearance.BorderSize = 0;
		this._btnTSPayslip13th.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnTSPayslip13th.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnTSPayslip13th.ForeColor = System.Drawing.Color.Black;
		this._btnTSPayslip13th.Location = new System.Drawing.Point(0, 27);
		this._btnTSPayslip13th.Name = "btnTSPayslip13th";
		this._btnTSPayslip13th.Size = new System.Drawing.Size(160, 23);
		this._btnTSPayslip13th.TabIndex = 16;
		this._btnTSPayslip13th.Text = "PAYSLIP 13th";
		this._btnTSPayslip13th.UseVisualStyleBackColor = false;
		this._btnTSPayslipSIL.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnTSPayslipSIL.FlatAppearance.BorderSize = 0;
		this._btnTSPayslipSIL.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnTSPayslipSIL.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnTSPayslipSIL.ForeColor = System.Drawing.Color.Black;
		this._btnTSPayslipSIL.Location = new System.Drawing.Point(0, 56);
		this._btnTSPayslipSIL.Name = "btnTSPayslipSIL";
		this._btnTSPayslipSIL.Size = new System.Drawing.Size(160, 23);
		this._btnTSPayslipSIL.TabIndex = 17;
		this._btnTSPayslipSIL.Text = "PAYSLIP SIL";
		this._btnTSPayslipSIL.UseVisualStyleBackColor = false;
		this._btnTSOffPayslip.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnTSOffPayslip.FlatAppearance.BorderSize = 0;
		this._btnTSOffPayslip.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnTSOffPayslip.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnTSOffPayslip.ForeColor = System.Drawing.Color.Black;
		this._btnTSOffPayslip.Location = new System.Drawing.Point(0, 85);
		this._btnTSOffPayslip.Name = "btnTSOffPayslip";
		this._btnTSOffPayslip.Size = new System.Drawing.Size(160, 23);
		this._btnTSOffPayslip.TabIndex = 18;
		this._btnTSOffPayslip.Text = "UNOFFICIAL PAYSLIP*";
		this._btnTSOffPayslip.UseVisualStyleBackColor = false;
		this._btnTSOffPayslip13th.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnTSOffPayslip13th.FlatAppearance.BorderSize = 0;
		this._btnTSOffPayslip13th.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnTSOffPayslip13th.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnTSOffPayslip13th.ForeColor = System.Drawing.Color.Black;
		this._btnTSOffPayslip13th.Location = new System.Drawing.Point(0, 114);
		this._btnTSOffPayslip13th.Name = "btnTSOffPayslip13th";
		this._btnTSOffPayslip13th.Size = new System.Drawing.Size(160, 23);
		this._btnTSOffPayslip13th.TabIndex = 19;
		this._btnTSOffPayslip13th.Text = "UNOFFICIAL PAYSLIP 13th";
		this._btnTSOffPayslip13th.UseVisualStyleBackColor = false;
		this._btnTSOffPayslipSIL.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnTSOffPayslipSIL.FlatAppearance.BorderSize = 0;
		this._btnTSOffPayslipSIL.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnTSOffPayslipSIL.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnTSOffPayslipSIL.ForeColor = System.Drawing.Color.Black;
		this._btnTSOffPayslipSIL.Location = new System.Drawing.Point(0, 143);
		this._btnTSOffPayslipSIL.Name = "btnTSOffPayslipSIL";
		this._btnTSOffPayslipSIL.Size = new System.Drawing.Size(160, 23);
		this._btnTSOffPayslipSIL.TabIndex = 20;
		this._btnTSOffPayslipSIL.Text = "UNOFFICIAL PAYSLIP SIL";
		this._btnTSOffPayslipSIL.UseVisualStyleBackColor = false;
		this._btnTSMenuOther.BackColor = System.Drawing.Color.White;
		this._btnTSMenuOther.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnTSMenuOther.BackgroundImage");
		this._btnTSMenuOther.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnTSMenuOther.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnTSMenuOther.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnTSMenuOther.Location = new System.Drawing.Point(369, 47);
		this._btnTSMenuOther.Name = "btnTSMenuOther";
		this._btnTSMenuOther.Size = new System.Drawing.Size(56, 56);
		this._btnTSMenuOther.TabIndex = 5;
		this._btnTSMenuOther.UseVisualStyleBackColor = false;
		this._pnlTSLoan.Controls.Add(this._btnLoanApproval);
		this._pnlTSLoan.Controls.Add(this._btnTSCompanyLoan);
		this._pnlTSLoan.Controls.Add(this._btnTSPagibigLoan);
		this._pnlTSLoan.Controls.Add(this._btnTSSSSLoan);
		this._pnlTSLoan.Location = new System.Drawing.Point(163, 123);
		this._pnlTSLoan.Name = "pnlTSLoan";
		this._pnlTSLoan.Size = new System.Drawing.Size(160, 131);
		this._pnlTSLoan.TabIndex = 393;
		this._pnlTSLoan.Visible = false;
		this._btnLoanApproval.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnLoanApproval.FlatAppearance.BorderSize = 0;
		this._btnLoanApproval.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnLoanApproval.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnLoanApproval.ForeColor = System.Drawing.Color.Black;
		this._btnLoanApproval.Location = new System.Drawing.Point(0, 0);
		this._btnLoanApproval.Name = "btnLoanApproval";
		this._btnLoanApproval.Size = new System.Drawing.Size(160, 23);
		this._btnLoanApproval.TabIndex = 5;
		this._btnLoanApproval.Text = "LOAN APPROVAL";
		this._btnLoanApproval.UseVisualStyleBackColor = false;
		this._btnTSCompanyLoan.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnTSCompanyLoan.FlatAppearance.BorderSize = 0;
		this._btnTSCompanyLoan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnTSCompanyLoan.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnTSCompanyLoan.ForeColor = System.Drawing.Color.Black;
		this._btnTSCompanyLoan.Location = new System.Drawing.Point(0, 27);
		this._btnTSCompanyLoan.Name = "btnTSCompanyLoan";
		this._btnTSCompanyLoan.Size = new System.Drawing.Size(160, 23);
		this._btnTSCompanyLoan.TabIndex = 6;
		this._btnTSCompanyLoan.Text = "LOAN - COMPANY*";
		this._btnTSCompanyLoan.UseVisualStyleBackColor = false;
		this._btnTSPagibigLoan.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnTSPagibigLoan.FlatAppearance.BorderSize = 0;
		this._btnTSPagibigLoan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnTSPagibigLoan.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnTSPagibigLoan.ForeColor = System.Drawing.Color.Black;
		this._btnTSPagibigLoan.Location = new System.Drawing.Point(0, 54);
		this._btnTSPagibigLoan.Name = "btnTSPagibigLoan";
		this._btnTSPagibigLoan.Size = new System.Drawing.Size(160, 23);
		this._btnTSPagibigLoan.TabIndex = 7;
		this._btnTSPagibigLoan.Text = "LOAN - PAGIBIG*";
		this._btnTSPagibigLoan.UseVisualStyleBackColor = false;
		this._btnTSSSSLoan.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnTSSSSLoan.FlatAppearance.BorderSize = 0;
		this._btnTSSSSLoan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnTSSSSLoan.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnTSSSSLoan.ForeColor = System.Drawing.Color.Black;
		this._btnTSSSSLoan.Location = new System.Drawing.Point(0, 83);
		this._btnTSSSSLoan.Name = "btnTSSSSLoan";
		this._btnTSSSSLoan.Size = new System.Drawing.Size(160, 23);
		this._btnTSSSSLoan.TabIndex = 8;
		this._btnTSSSSLoan.Text = "LOAN - SSS*";
		this._btnTSSSSLoan.UseVisualStyleBackColor = false;
		this._pnlTSMemo.Controls.Add(this._btnTSMemo);
		this._pnlTSMemo.Controls.Add(this._btnTSEmployeeExplanation);
		this._pnlTSMemo.Location = new System.Drawing.Point(163, 123);
		this._pnlTSMemo.Name = "pnlTSMemo";
		this._pnlTSMemo.Size = new System.Drawing.Size(160, 131);
		this._pnlTSMemo.TabIndex = 394;
		this._pnlTSMemo.Visible = false;
		this._btnTSMemo.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnTSMemo.FlatAppearance.BorderSize = 0;
		this._btnTSMemo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnTSMemo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnTSMemo.ForeColor = System.Drawing.Color.Black;
		this._btnTSMemo.Location = new System.Drawing.Point(0, 0);
		this._btnTSMemo.Name = "btnTSMemo";
		this._btnTSMemo.Size = new System.Drawing.Size(160, 23);
		this._btnTSMemo.TabIndex = 24;
		this._btnTSMemo.Text = "MEMO";
		this._btnTSMemo.UseVisualStyleBackColor = false;
		this._btnTSEmployeeExplanation.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnTSEmployeeExplanation.FlatAppearance.BorderSize = 0;
		this._btnTSEmployeeExplanation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnTSEmployeeExplanation.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnTSEmployeeExplanation.ForeColor = System.Drawing.Color.Black;
		this._btnTSEmployeeExplanation.Location = new System.Drawing.Point(0, 29);
		this._btnTSEmployeeExplanation.Name = "btnTSEmployeeExplanation";
		this._btnTSEmployeeExplanation.Size = new System.Drawing.Size(160, 23);
		this._btnTSEmployeeExplanation.TabIndex = 25;
		this._btnTSEmployeeExplanation.Text = "EMPLOYEE EXPLANATION";
		this._btnTSEmployeeExplanation.UseVisualStyleBackColor = false;
		this._btnTSMenuPayslip.BackColor = System.Drawing.Color.White;
		this._btnTSMenuPayslip.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnTSMenuPayslip.BackgroundImage");
		this._btnTSMenuPayslip.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnTSMenuPayslip.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnTSMenuPayslip.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnTSMenuPayslip.Location = new System.Drawing.Point(121, 47);
		this._btnTSMenuPayslip.Name = "btnTSMenuPayslip";
		this._btnTSMenuPayslip.Size = new System.Drawing.Size(56, 56);
		this._btnTSMenuPayslip.TabIndex = 1;
		this._btnTSMenuPayslip.UseVisualStyleBackColor = false;
		this._btnTSMenuPayroll.BackColor = System.Drawing.Color.White;
		this._btnTSMenuPayroll.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnTSMenuPayroll.BackgroundImage");
		this._btnTSMenuPayroll.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnTSMenuPayroll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnTSMenuPayroll.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnTSMenuPayroll.Location = new System.Drawing.Point(60, 47);
		this._btnTSMenuPayroll.Name = "btnTSMenuPayroll";
		this._btnTSMenuPayroll.Size = new System.Drawing.Size(56, 56);
		this._btnTSMenuPayroll.TabIndex = 0;
		this._btnTSMenuPayroll.UseVisualStyleBackColor = false;
		this._btnTSMenuMemo.BackColor = System.Drawing.Color.White;
		this._btnTSMenuMemo.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnTSMenuMemo.BackgroundImage");
		this._btnTSMenuMemo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnTSMenuMemo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnTSMenuMemo.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnTSMenuMemo.Location = new System.Drawing.Point(245, 47);
		this._btnTSMenuMemo.Name = "btnTSMenuMemo";
		this._btnTSMenuMemo.Size = new System.Drawing.Size(56, 56);
		this._btnTSMenuMemo.TabIndex = 3;
		this._btnTSMenuMemo.UseVisualStyleBackColor = false;
		this._btnTSMenuLoan.BackColor = System.Drawing.Color.White;
		this._btnTSMenuLoan.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnTSMenuLoan.BackgroundImage");
		this._btnTSMenuLoan.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnTSMenuLoan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnTSMenuLoan.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnTSMenuLoan.Location = new System.Drawing.Point(183, 47);
		this._btnTSMenuLoan.Name = "btnTSMenuLoan";
		this._btnTSMenuLoan.Size = new System.Drawing.Size(56, 56);
		this._btnTSMenuLoan.TabIndex = 2;
		this._btnTSMenuLoan.UseVisualStyleBackColor = false;
		this._pnlTSPayroll.Controls.Add(this._btnTSPayroll);
		this._pnlTSPayroll.Controls.Add(this._btnTSPayrollPosting);
		this._pnlTSPayroll.Controls.Add(this._btnTSOffPayroll);
		this._pnlTSPayroll.Controls.Add(this._btnTSOffPayrollPosting);
		this._pnlTSPayroll.Location = new System.Drawing.Point(163, 123);
		this._pnlTSPayroll.Name = "pnlTSPayroll";
		this._pnlTSPayroll.Size = new System.Drawing.Size(160, 204);
		this._pnlTSPayroll.TabIndex = 396;
		this._btnTSPayroll.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnTSPayroll.FlatAppearance.BorderSize = 0;
		this._btnTSPayroll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnTSPayroll.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnTSPayroll.ForeColor = System.Drawing.Color.Black;
		this._btnTSPayroll.Location = new System.Drawing.Point(0, 0);
		this._btnTSPayroll.Name = "btnTSPayroll";
		this._btnTSPayroll.Size = new System.Drawing.Size(160, 23);
		this._btnTSPayroll.TabIndex = 13;
		this._btnTSPayroll.Text = "PAYROLL*";
		this._btnTSPayroll.UseVisualStyleBackColor = false;
		this._btnTSPayrollPosting.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnTSPayrollPosting.FlatAppearance.BorderSize = 0;
		this._btnTSPayrollPosting.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnTSPayrollPosting.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnTSPayrollPosting.ForeColor = System.Drawing.Color.Black;
		this._btnTSPayrollPosting.Location = new System.Drawing.Point(0, 26);
		this._btnTSPayrollPosting.Name = "btnTSPayrollPosting";
		this._btnTSPayrollPosting.Size = new System.Drawing.Size(160, 23);
		this._btnTSPayrollPosting.TabIndex = 14;
		this._btnTSPayrollPosting.Text = "PAYROLL POSTING*";
		this._btnTSPayrollPosting.UseVisualStyleBackColor = false;
		this._btnTSOffPayroll.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnTSOffPayroll.FlatAppearance.BorderSize = 0;
		this._btnTSOffPayroll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnTSOffPayroll.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnTSOffPayroll.ForeColor = System.Drawing.Color.Black;
		this._btnTSOffPayroll.Location = new System.Drawing.Point(0, 55);
		this._btnTSOffPayroll.Name = "btnTSOffPayroll";
		this._btnTSOffPayroll.Size = new System.Drawing.Size(160, 23);
		this._btnTSOffPayroll.TabIndex = 17;
		this._btnTSOffPayroll.Text = "UNOFFICIAL PAYROLL*";
		this._btnTSOffPayroll.UseVisualStyleBackColor = false;
		this._btnTSOffPayrollPosting.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnTSOffPayrollPosting.FlatAppearance.BorderSize = 0;
		this._btnTSOffPayrollPosting.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnTSOffPayrollPosting.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnTSOffPayrollPosting.ForeColor = System.Drawing.Color.Black;
		this._btnTSOffPayrollPosting.Location = new System.Drawing.Point(0, 84);
		this._btnTSOffPayrollPosting.Name = "btnTSOffPayrollPosting";
		this._btnTSOffPayrollPosting.Size = new System.Drawing.Size(160, 23);
		this._btnTSOffPayrollPosting.TabIndex = 18;
		this._btnTSOffPayrollPosting.Text = "UNOFFICIAL PAYROLL POSTING*";
		this._btnTSOffPayrollPosting.UseVisualStyleBackColor = false;
		this._pnlTSPayment.Controls.Add(this._btnPagibigPayment);
		this._pnlTSPayment.Controls.Add(this._btnSSSPayment);
		this._pnlTSPayment.Controls.Add(this._btnPhilhealthPayment);
		this._pnlTSPayment.Controls.Add(this._btnWithholdingTaxPayment);
		this._pnlTSPayment.Location = new System.Drawing.Point(163, 123);
		this._pnlTSPayment.Name = "pnlTSPayment";
		this._pnlTSPayment.Size = new System.Drawing.Size(160, 131);
		this._pnlTSPayment.TabIndex = 397;
		this._pnlTSPayment.Visible = false;
		this._btnPagibigPayment.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnPagibigPayment.FlatAppearance.BorderSize = 0;
		this._btnPagibigPayment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnPagibigPayment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnPagibigPayment.ForeColor = System.Drawing.Color.Black;
		this._btnPagibigPayment.Location = new System.Drawing.Point(0, -3);
		this._btnPagibigPayment.Name = "btnPagibigPayment";
		this._btnPagibigPayment.Size = new System.Drawing.Size(160, 23);
		this._btnPagibigPayment.TabIndex = 9;
		this._btnPagibigPayment.Text = "PAYMENT - PAGIBIG";
		this._btnPagibigPayment.UseVisualStyleBackColor = false;
		this._btnSSSPayment.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnSSSPayment.FlatAppearance.BorderSize = 0;
		this._btnSSSPayment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnSSSPayment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnSSSPayment.ForeColor = System.Drawing.Color.Black;
		this._btnSSSPayment.Location = new System.Drawing.Point(0, 55);
		this._btnSSSPayment.Name = "btnSSSPayment";
		this._btnSSSPayment.Size = new System.Drawing.Size(160, 23);
		this._btnSSSPayment.TabIndex = 11;
		this._btnSSSPayment.Text = "PAYMENT - SSS";
		this._btnSSSPayment.UseVisualStyleBackColor = false;
		this._btnPhilhealthPayment.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnPhilhealthPayment.FlatAppearance.BorderSize = 0;
		this._btnPhilhealthPayment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnPhilhealthPayment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnPhilhealthPayment.ForeColor = System.Drawing.Color.Black;
		this._btnPhilhealthPayment.Location = new System.Drawing.Point(-1, 26);
		this._btnPhilhealthPayment.Name = "btnPhilhealthPayment";
		this._btnPhilhealthPayment.Size = new System.Drawing.Size(160, 23);
		this._btnPhilhealthPayment.TabIndex = 10;
		this._btnPhilhealthPayment.Text = "PAYMENT - PHILHEALTH";
		this._btnPhilhealthPayment.UseVisualStyleBackColor = false;
		this._btnWithholdingTaxPayment.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnWithholdingTaxPayment.FlatAppearance.BorderSize = 0;
		this._btnWithholdingTaxPayment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnWithholdingTaxPayment.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnWithholdingTaxPayment.ForeColor = System.Drawing.Color.Black;
		this._btnWithholdingTaxPayment.Location = new System.Drawing.Point(-1, 84);
		this._btnWithholdingTaxPayment.Name = "btnWithholdingTaxPayment";
		this._btnWithholdingTaxPayment.Size = new System.Drawing.Size(160, 23);
		this._btnWithholdingTaxPayment.TabIndex = 12;
		this._btnWithholdingTaxPayment.Text = "PAYMENT - WITHHOLDING TAX";
		this._btnWithholdingTaxPayment.UseVisualStyleBackColor = false;
		this._pnlTSOther.Controls.Add(this._btnTSCurrentEmployment);
		this._pnlTSOther.Controls.Add(this._btnTSPreviousEmployment);
		this._pnlTSOther.Controls.Add(this._btnTSBatchAdjustment);
		this._pnlTSOther.Controls.Add(this._btnTSIssueItem);
		this._pnlTSOther.Controls.Add(this._btnTSEmployeeStatus);
		this._pnlTSOther.Controls.Add(this._btnTSBatchAdjustmentSalaryRate);
		this._pnlTSOther.Location = new System.Drawing.Point(163, 123);
		this._pnlTSOther.Name = "pnlTSOther";
		this._pnlTSOther.Size = new System.Drawing.Size(160, 177);
		this._pnlTSOther.TabIndex = 398;
		this._pnlTSOther.Visible = false;
		this._btnTSCurrentEmployment.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnTSCurrentEmployment.FlatAppearance.BorderSize = 0;
		this._btnTSCurrentEmployment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnTSCurrentEmployment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnTSCurrentEmployment.ForeColor = System.Drawing.Color.Black;
		this._btnTSCurrentEmployment.Location = new System.Drawing.Point(0, 1);
		this._btnTSCurrentEmployment.Name = "btnTSCurrentEmployment";
		this._btnTSCurrentEmployment.Size = new System.Drawing.Size(160, 23);
		this._btnTSCurrentEmployment.TabIndex = 0;
		this._btnTSCurrentEmployment.Text = "CURRENT EMPLOYMENT";
		this._btnTSCurrentEmployment.UseVisualStyleBackColor = false;
		this._btnTSPreviousEmployment.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnTSPreviousEmployment.FlatAppearance.BorderSize = 0;
		this._btnTSPreviousEmployment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnTSPreviousEmployment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnTSPreviousEmployment.ForeColor = System.Drawing.Color.Black;
		this._btnTSPreviousEmployment.Location = new System.Drawing.Point(0, 30);
		this._btnTSPreviousEmployment.Name = "btnTSPreviousEmployment";
		this._btnTSPreviousEmployment.Size = new System.Drawing.Size(160, 23);
		this._btnTSPreviousEmployment.TabIndex = 16;
		this._btnTSPreviousEmployment.Text = "PREVIOUS EMPLOYMENT";
		this._btnTSPreviousEmployment.UseVisualStyleBackColor = false;
		this._btnTSBatchAdjustment.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnTSBatchAdjustment.FlatAppearance.BorderSize = 0;
		this._btnTSBatchAdjustment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnTSBatchAdjustment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnTSBatchAdjustment.ForeColor = System.Drawing.Color.Black;
		this._btnTSBatchAdjustment.Location = new System.Drawing.Point(0, 59);
		this._btnTSBatchAdjustment.Name = "btnTSBatchAdjustment";
		this._btnTSBatchAdjustment.Size = new System.Drawing.Size(160, 23);
		this._btnTSBatchAdjustment.TabIndex = 1;
		this._btnTSBatchAdjustment.Text = "BATCH ADJUSTMENT";
		this._btnTSBatchAdjustment.UseVisualStyleBackColor = false;
		this._btnTSIssueItem.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnTSIssueItem.FlatAppearance.BorderSize = 0;
		this._btnTSIssueItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnTSIssueItem.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnTSIssueItem.ForeColor = System.Drawing.Color.Black;
		this._btnTSIssueItem.Location = new System.Drawing.Point(0, 139);
		this._btnTSIssueItem.Name = "btnTSIssueItem";
		this._btnTSIssueItem.Size = new System.Drawing.Size(160, 23);
		this._btnTSIssueItem.TabIndex = 4;
		this._btnTSIssueItem.Text = "ISSUE ITEM";
		this._btnTSIssueItem.UseVisualStyleBackColor = false;
		this._btnTSEmployeeStatus.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnTSEmployeeStatus.FlatAppearance.BorderSize = 0;
		this._btnTSEmployeeStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnTSEmployeeStatus.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnTSEmployeeStatus.ForeColor = System.Drawing.Color.Black;
		this._btnTSEmployeeStatus.Location = new System.Drawing.Point(0, 112);
		this._btnTSEmployeeStatus.Name = "btnTSEmployeeStatus";
		this._btnTSEmployeeStatus.Size = new System.Drawing.Size(160, 23);
		this._btnTSEmployeeStatus.TabIndex = 3;
		this._btnTSEmployeeStatus.Text = "EMPLOYEE STATUS";
		this._btnTSEmployeeStatus.UseVisualStyleBackColor = false;
		this._btnTSBatchAdjustmentSalaryRate.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnTSBatchAdjustmentSalaryRate.FlatAppearance.BorderSize = 0;
		this._btnTSBatchAdjustmentSalaryRate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnTSBatchAdjustmentSalaryRate.Font = new System.Drawing.Font("Calibri", 6.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnTSBatchAdjustmentSalaryRate.ForeColor = System.Drawing.Color.Black;
		this._btnTSBatchAdjustmentSalaryRate.Location = new System.Drawing.Point(0, 85);
		this._btnTSBatchAdjustmentSalaryRate.Name = "btnTSBatchAdjustmentSalaryRate";
		this._btnTSBatchAdjustmentSalaryRate.Size = new System.Drawing.Size(160, 23);
		this._btnTSBatchAdjustmentSalaryRate.TabIndex = 2;
		this._btnTSBatchAdjustmentSalaryRate.Text = "BATCH ADJUSTMENT SALARY RATE";
		this._btnTSBatchAdjustmentSalaryRate.UseVisualStyleBackColor = false;
		this._btnRPBasicSalary.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRPBasicSalary.FlatAppearance.BorderSize = 0;
		this._btnRPBasicSalary.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRPBasicSalary.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRPBasicSalary.ForeColor = System.Drawing.Color.Black;
		this._btnRPBasicSalary.Location = new System.Drawing.Point(79, 82);
		this._btnRPBasicSalary.Name = "btnRPBasicSalary";
		this._btnRPBasicSalary.Size = new System.Drawing.Size(160, 23);
		this._btnRPBasicSalary.TabIndex = 2;
		this._btnRPBasicSalary.Text = "BASIC SALARY**";
		this._btnRPBasicSalary.UseVisualStyleBackColor = false;
		this._pnlReport.Controls.Add(this._btnRPTrip);
		this._pnlReport.Controls.Add(this._btnRPAdjustment);
		this._pnlReport.Controls.Add(this._btnRPCurrentPreviousEmployment);
		this._pnlReport.Controls.Add(this._btnRPBenefitOFC);
		this._pnlReport.Controls.Add(this._btnRPBasicSalary);
		this._pnlReport.Controls.Add(this._btnRPManagementIncentive);
		this._pnlReport.Controls.Add(this._btnRPOffPayrollIndividual);
		this._pnlReport.Controls.Add(this._btnRPOffPayroll);
		this._pnlReport.Controls.Add(this._btnRPIssuedItem);
		this._pnlReport.Controls.Add(this._btnRPExpenses);
		this._pnlReport.Controls.Add(this._btnRPEmployeeLoan);
		this._pnlReport.Controls.Add(this._btnRPListing);
		this._pnlReport.Controls.Add(this._btnRPLeave);
		this._pnlReport.Controls.Add(this._btnRPIncompleteAttendance);
		this._pnlReport.Controls.Add(this._btnRPPayment);
		this._pnlReport.Controls.Add(this._btnRPPayrollIndividual);
		this._pnlReport.Controls.Add(this._btnRPBIRAlphalist);
		this._pnlReport.Controls.Add(this._btnRPPagibigLoan);
		this._pnlReport.Controls.Add(this._btnRPSSSLoan);
		this._pnlReport.Controls.Add(this._btnRPPhilhealth);
		this._pnlReport.Controls.Add(this._btnRPPayroll);
		this._pnlReport.Controls.Add(this._btnRPPagibig);
		this._pnlReport.Controls.Add(this._btnRPBIR1601C);
		this._pnlReport.Controls.Add(this._btnRPSSS);
		this._pnlReport.Controls.Add(this._btnRPAttendance);
		this._pnlReport.Location = new System.Drawing.Point(10, 129);
		this._pnlReport.Name = "pnlReport";
		this._pnlReport.Size = new System.Drawing.Size(498, 403);
		this._pnlReport.TabIndex = 4;
		this._pnlReport.Visible = false;
		this._btnRPTrip.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRPTrip.FlatAppearance.BorderSize = 0;
		this._btnRPTrip.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRPTrip.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRPTrip.ForeColor = System.Drawing.Color.Black;
		this._btnRPTrip.Location = new System.Drawing.Point(259, 289);
		this._btnRPTrip.Name = "btnRPTrip";
		this._btnRPTrip.Size = new System.Drawing.Size(160, 23);
		this._btnRPTrip.TabIndex = 22;
		this._btnRPTrip.Text = "TRIP";
		this._btnRPTrip.UseVisualStyleBackColor = false;
		this._btnRPAdjustment.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRPAdjustment.FlatAppearance.BorderSize = 0;
		this._btnRPAdjustment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRPAdjustment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRPAdjustment.ForeColor = System.Drawing.Color.Black;
		this._btnRPAdjustment.Location = new System.Drawing.Point(80, 26);
		this._btnRPAdjustment.Name = "btnRPAdjustment";
		this._btnRPAdjustment.Size = new System.Drawing.Size(160, 23);
		this._btnRPAdjustment.TabIndex = 0;
		this._btnRPAdjustment.Text = "ADJUSTMENT**";
		this._btnRPAdjustment.UseVisualStyleBackColor = false;
		this._btnRPCurrentPreviousEmployment.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRPCurrentPreviousEmployment.FlatAppearance.BorderSize = 0;
		this._btnRPCurrentPreviousEmployment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRPCurrentPreviousEmployment.Font = new System.Drawing.Font("Calibri", 6.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRPCurrentPreviousEmployment.ForeColor = System.Drawing.Color.Black;
		this._btnRPCurrentPreviousEmployment.Location = new System.Drawing.Point(78, 198);
		this._btnRPCurrentPreviousEmployment.Name = "btnRPCurrentPreviousEmployment";
		this._btnRPCurrentPreviousEmployment.Size = new System.Drawing.Size(160, 23);
		this._btnRPCurrentPreviousEmployment.TabIndex = 6;
		this._btnRPCurrentPreviousEmployment.Text = "CURRENT && PREVIOUS EMPLOYMENT**";
		this._btnRPCurrentPreviousEmployment.UseVisualStyleBackColor = false;
		this._btnRPBenefitOFC.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRPBenefitOFC.FlatAppearance.BorderSize = 0;
		this._btnRPBenefitOFC.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRPBenefitOFC.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold);
		this._btnRPBenefitOFC.ForeColor = System.Drawing.Color.Black;
		this._btnRPBenefitOFC.Location = new System.Drawing.Point(79, 110);
		this._btnRPBenefitOFC.Name = "btnRPBenefitOFC";
		this._btnRPBenefitOFC.Size = new System.Drawing.Size(160, 23);
		this._btnRPBenefitOFC.TabIndex = 3;
		this._btnRPBenefitOFC.Text = "BENEFIT**";
		this._btnRPBenefitOFC.UseVisualStyleBackColor = false;
		this._btnRPManagementIncentive.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRPManagementIncentive.FlatAppearance.BorderSize = 0;
		this._btnRPManagementIncentive.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRPManagementIncentive.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRPManagementIncentive.ForeColor = System.Drawing.Color.Black;
		this._btnRPManagementIncentive.Location = new System.Drawing.Point(259, 28);
		this._btnRPManagementIncentive.Name = "btnRPManagementIncentive";
		this._btnRPManagementIncentive.Size = new System.Drawing.Size(160, 23);
		this._btnRPManagementIncentive.TabIndex = 13;
		this._btnRPManagementIncentive.Text = "MANAGEMENT INCENTIVE";
		this._btnRPManagementIncentive.UseVisualStyleBackColor = false;
		this._btnRPOffPayrollIndividual.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRPOffPayrollIndividual.FlatAppearance.BorderSize = 0;
		this._btnRPOffPayrollIndividual.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRPOffPayrollIndividual.Font = new System.Drawing.Font("Calibri", 6.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRPOffPayrollIndividual.ForeColor = System.Drawing.Color.Black;
		this._btnRPOffPayrollIndividual.Location = new System.Drawing.Point(259, 346);
		this._btnRPOffPayrollIndividual.Name = "btnRPOffPayrollIndividual";
		this._btnRPOffPayrollIndividual.Size = new System.Drawing.Size(160, 23);
		this._btnRPOffPayrollIndividual.TabIndex = 24;
		this._btnRPOffPayrollIndividual.Text = "UNOFFICIAL PAYROLL - INDIVIDUAL*";
		this._btnRPOffPayrollIndividual.UseVisualStyleBackColor = false;
		this._btnRPOffPayroll.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRPOffPayroll.FlatAppearance.BorderSize = 0;
		this._btnRPOffPayroll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRPOffPayroll.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRPOffPayroll.ForeColor = System.Drawing.Color.Black;
		this._btnRPOffPayroll.Location = new System.Drawing.Point(259, 318);
		this._btnRPOffPayroll.Name = "btnRPOffPayroll";
		this._btnRPOffPayroll.Size = new System.Drawing.Size(160, 23);
		this._btnRPOffPayroll.TabIndex = 23;
		this._btnRPOffPayroll.Text = "UNOFFICIAL PAYROLL*";
		this._btnRPOffPayroll.UseVisualStyleBackColor = false;
		this._btnRPIssuedItem.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRPIssuedItem.FlatAppearance.BorderSize = 0;
		this._btnRPIssuedItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRPIssuedItem.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRPIssuedItem.ForeColor = System.Drawing.Color.Black;
		this._btnRPIssuedItem.Location = new System.Drawing.Point(78, 314);
		this._btnRPIssuedItem.Name = "btnRPIssuedItem";
		this._btnRPIssuedItem.Size = new System.Drawing.Size(160, 23);
		this._btnRPIssuedItem.TabIndex = 10;
		this._btnRPIssuedItem.Text = "ISSUED ITEM";
		this._btnRPIssuedItem.UseVisualStyleBackColor = false;
		this._btnRPExpenses.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRPExpenses.FlatAppearance.BorderSize = 0;
		this._btnRPExpenses.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRPExpenses.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRPExpenses.ForeColor = System.Drawing.Color.Black;
		this._btnRPExpenses.Location = new System.Drawing.Point(78, 256);
		this._btnRPExpenses.Name = "btnRPExpenses";
		this._btnRPExpenses.Size = new System.Drawing.Size(160, 23);
		this._btnRPExpenses.TabIndex = 8;
		this._btnRPExpenses.Text = "EXPENSES";
		this._btnRPExpenses.UseVisualStyleBackColor = false;
		this._btnRPEmployeeLoan.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRPEmployeeLoan.FlatAppearance.BorderSize = 0;
		this._btnRPEmployeeLoan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRPEmployeeLoan.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRPEmployeeLoan.ForeColor = System.Drawing.Color.Black;
		this._btnRPEmployeeLoan.Location = new System.Drawing.Point(78, 227);
		this._btnRPEmployeeLoan.Name = "btnRPEmployeeLoan";
		this._btnRPEmployeeLoan.Size = new System.Drawing.Size(160, 23);
		this._btnRPEmployeeLoan.TabIndex = 7;
		this._btnRPEmployeeLoan.Text = "EMPLOYEE LOAN";
		this._btnRPEmployeeLoan.UseVisualStyleBackColor = false;
		this._btnRPListing.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRPListing.FlatAppearance.BorderSize = 0;
		this._btnRPListing.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRPListing.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRPListing.ForeColor = System.Drawing.Color.Black;
		this._btnRPListing.Location = new System.Drawing.Point(78, 372);
		this._btnRPListing.Name = "btnRPListing";
		this._btnRPListing.Size = new System.Drawing.Size(160, 23);
		this._btnRPListing.TabIndex = 12;
		this._btnRPListing.Text = "LISTING*";
		this._btnRPListing.UseVisualStyleBackColor = false;
		this._btnRPLeave.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRPLeave.FlatAppearance.BorderSize = 0;
		this._btnRPLeave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRPLeave.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRPLeave.ForeColor = System.Drawing.Color.Black;
		this._btnRPLeave.Location = new System.Drawing.Point(78, 343);
		this._btnRPLeave.Name = "btnRPLeave";
		this._btnRPLeave.Size = new System.Drawing.Size(160, 23);
		this._btnRPLeave.TabIndex = 11;
		this._btnRPLeave.Text = "LEAVE**";
		this._btnRPLeave.UseVisualStyleBackColor = false;
		this._btnRPIncompleteAttendance.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRPIncompleteAttendance.FlatAppearance.BorderSize = 0;
		this._btnRPIncompleteAttendance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRPIncompleteAttendance.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRPIncompleteAttendance.ForeColor = System.Drawing.Color.Black;
		this._btnRPIncompleteAttendance.Location = new System.Drawing.Point(78, 285);
		this._btnRPIncompleteAttendance.Name = "btnRPIncompleteAttendance";
		this._btnRPIncompleteAttendance.Size = new System.Drawing.Size(160, 23);
		this._btnRPIncompleteAttendance.TabIndex = 9;
		this._btnRPIncompleteAttendance.Text = "INCOMPLETE ATTENDANCE**";
		this._btnRPIncompleteAttendance.UseVisualStyleBackColor = false;
		this._btnRPPayment.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRPPayment.FlatAppearance.BorderSize = 0;
		this._btnRPPayment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRPPayment.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRPPayment.ForeColor = System.Drawing.Color.Black;
		this._btnRPPayment.Location = new System.Drawing.Point(259, 173);
		this._btnRPPayment.Name = "btnRPPayment";
		this._btnRPPayment.Size = new System.Drawing.Size(160, 23);
		this._btnRPPayment.TabIndex = 18;
		this._btnRPPayment.Text = "PAYMENT && CONTRIBUTION";
		this._btnRPPayment.UseVisualStyleBackColor = false;
		this._btnRPPayrollIndividual.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRPPayrollIndividual.FlatAppearance.BorderSize = 0;
		this._btnRPPayrollIndividual.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRPPayrollIndividual.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRPPayrollIndividual.ForeColor = System.Drawing.Color.Black;
		this._btnRPPayrollIndividual.Location = new System.Drawing.Point(259, 144);
		this._btnRPPayrollIndividual.Name = "btnRPPayrollIndividual";
		this._btnRPPayrollIndividual.Size = new System.Drawing.Size(160, 23);
		this._btnRPPayrollIndividual.TabIndex = 17;
		this._btnRPPayrollIndividual.Text = "PAYROLL - INDIVIDUAL*";
		this._btnRPPayrollIndividual.UseVisualStyleBackColor = false;
		this._btnRPBIRAlphalist.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRPBIRAlphalist.FlatAppearance.BorderSize = 0;
		this._btnRPBIRAlphalist.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRPBIRAlphalist.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRPBIRAlphalist.ForeColor = System.Drawing.Color.Black;
		this._btnRPBIRAlphalist.Location = new System.Drawing.Point(79, 169);
		this._btnRPBIRAlphalist.Name = "btnRPBIRAlphalist";
		this._btnRPBIRAlphalist.Size = new System.Drawing.Size(160, 23);
		this._btnRPBIRAlphalist.TabIndex = 5;
		this._btnRPBIRAlphalist.Text = "BIR ALPHALIST 1604CF**";
		this._btnRPBIRAlphalist.UseVisualStyleBackColor = false;
		this._btnRPPagibigLoan.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRPPagibigLoan.FlatAppearance.BorderSize = 0;
		this._btnRPPagibigLoan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRPPagibigLoan.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRPPagibigLoan.ForeColor = System.Drawing.Color.Black;
		this._btnRPPagibigLoan.Location = new System.Drawing.Point(259, 86);
		this._btnRPPagibigLoan.Name = "btnRPPagibigLoan";
		this._btnRPPagibigLoan.Size = new System.Drawing.Size(160, 23);
		this._btnRPPagibigLoan.TabIndex = 15;
		this._btnRPPagibigLoan.Text = "PAGIBIG LOAN";
		this._btnRPPagibigLoan.UseVisualStyleBackColor = false;
		this._btnRPSSSLoan.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRPSSSLoan.FlatAppearance.BorderSize = 0;
		this._btnRPSSSLoan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRPSSSLoan.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRPSSSLoan.ForeColor = System.Drawing.Color.Black;
		this._btnRPSSSLoan.Location = new System.Drawing.Point(259, 260);
		this._btnRPSSSLoan.Name = "btnRPSSSLoan";
		this._btnRPSSSLoan.Size = new System.Drawing.Size(160, 23);
		this._btnRPSSSLoan.TabIndex = 21;
		this._btnRPSSSLoan.Text = "SSS LOAN";
		this._btnRPSSSLoan.UseVisualStyleBackColor = false;
		this._btnRPPhilhealth.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRPPhilhealth.FlatAppearance.BorderSize = 0;
		this._btnRPPhilhealth.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRPPhilhealth.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRPPhilhealth.ForeColor = System.Drawing.Color.Black;
		this._btnRPPhilhealth.Location = new System.Drawing.Point(259, 202);
		this._btnRPPhilhealth.Name = "btnRPPhilhealth";
		this._btnRPPhilhealth.Size = new System.Drawing.Size(160, 23);
		this._btnRPPhilhealth.TabIndex = 19;
		this._btnRPPhilhealth.Text = "PHILHEALTH**";
		this._btnRPPhilhealth.UseVisualStyleBackColor = false;
		this._btnRPPayroll.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRPPayroll.FlatAppearance.BorderSize = 0;
		this._btnRPPayroll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRPPayroll.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRPPayroll.ForeColor = System.Drawing.Color.Black;
		this._btnRPPayroll.Location = new System.Drawing.Point(259, 115);
		this._btnRPPayroll.Name = "btnRPPayroll";
		this._btnRPPayroll.Size = new System.Drawing.Size(160, 23);
		this._btnRPPayroll.TabIndex = 16;
		this._btnRPPayroll.Text = "PAYROLL*";
		this._btnRPPayroll.UseVisualStyleBackColor = false;
		this._btnRPPagibig.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRPPagibig.FlatAppearance.BorderSize = 0;
		this._btnRPPagibig.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRPPagibig.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRPPagibig.ForeColor = System.Drawing.Color.Black;
		this._btnRPPagibig.Location = new System.Drawing.Point(259, 57);
		this._btnRPPagibig.Name = "btnRPPagibig";
		this._btnRPPagibig.Size = new System.Drawing.Size(160, 23);
		this._btnRPPagibig.TabIndex = 14;
		this._btnRPPagibig.Text = "PAGIBIG";
		this._btnRPPagibig.UseVisualStyleBackColor = false;
		this._btnRPBIR1601C.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRPBIR1601C.FlatAppearance.BorderSize = 0;
		this._btnRPBIR1601C.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRPBIR1601C.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRPBIR1601C.ForeColor = System.Drawing.Color.Black;
		this._btnRPBIR1601C.Location = new System.Drawing.Point(79, 140);
		this._btnRPBIR1601C.Name = "btnRPBIR1601C";
		this._btnRPBIR1601C.Size = new System.Drawing.Size(160, 23);
		this._btnRPBIR1601C.TabIndex = 4;
		this._btnRPBIR1601C.Text = "BIR 1601-C";
		this._btnRPBIR1601C.UseVisualStyleBackColor = false;
		this._btnRPSSS.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRPSSS.FlatAppearance.BorderSize = 0;
		this._btnRPSSS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRPSSS.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRPSSS.ForeColor = System.Drawing.Color.Black;
		this._btnRPSSS.Location = new System.Drawing.Point(259, 231);
		this._btnRPSSS.Name = "btnRPSSS";
		this._btnRPSSS.Size = new System.Drawing.Size(160, 23);
		this._btnRPSSS.TabIndex = 20;
		this._btnRPSSS.Text = "SSS**";
		this._btnRPSSS.UseVisualStyleBackColor = false;
		this._btnRPAttendance.BackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._btnRPAttendance.FlatAppearance.BorderSize = 0;
		this._btnRPAttendance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRPAttendance.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRPAttendance.ForeColor = System.Drawing.Color.Black;
		this._btnRPAttendance.Location = new System.Drawing.Point(80, 55);
		this._btnRPAttendance.Name = "btnRPAttendance";
		this._btnRPAttendance.Size = new System.Drawing.Size(160, 23);
		this._btnRPAttendance.TabIndex = 1;
		this._btnRPAttendance.Text = "ATTENDANCE**";
		this._btnRPAttendance.UseVisualStyleBackColor = false;
		this._lblCompanyName.BackColor = System.Drawing.Color.White;
		this._lblCompanyName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblCompanyName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCompanyName.ForeColor = System.Drawing.Color.Black;
		this._lblCompanyName.Location = new System.Drawing.Point(66, 56);
		this._lblCompanyName.Name = "lblCompanyName";
		this._lblCompanyName.Size = new System.Drawing.Size(442, 20);
		this._lblCompanyName.TabIndex = 131;
		this._lblCompanyName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblVersion.BackColor = System.Drawing.Color.Transparent;
		this._lblVersion.Font = new System.Drawing.Font("Tahoma", 6.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblVersion.ForeColor = System.Drawing.Color.Black;
		this._lblVersion.Location = new System.Drawing.Point(388, 535);
		this._lblVersion.Name = "lblVersion";
		this._lblVersion.Size = new System.Drawing.Size(120, 16);
		this._lblVersion.TabIndex = 132;
		this._lblVersion.Text = "Version 19.1 10/01/2018";
		this._lblVersion.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this._lblSubTitle.BackColor = System.Drawing.Color.White;
		this._lblSubTitle.Font = new System.Drawing.Font("Courier New", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblSubTitle.ForeColor = System.Drawing.Color.Black;
		this._lblSubTitle.Location = new System.Drawing.Point(15, 139);
		this._lblSubTitle.Name = "lblSubTitle";
		this._lblSubTitle.Size = new System.Drawing.Size(85, 14);
		this._lblSubTitle.TabIndex = 392;
		this._lblSubTitle.Text = "REFERENCE";
		this._lblSubTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._btnMinimize.BackgroundImage = Payroll_App.My.Resources.Resources.Minimize;
		this._btnMinimize.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this._btnMinimize.FlatAppearance.BorderSize = 0;
		this._btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this._btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this._btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnMinimize.Location = new System.Drawing.Point(459, 10);
		this._btnMinimize.Name = "btnMinimize";
		this._btnMinimize.Size = new System.Drawing.Size(24, 24);
		this._btnMinimize.TabIndex = 77;
		this._btnMinimize.TabStop = false;
		this._btnMinimize.UseVisualStyleBackColor = true;
		this._btnClose.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnClose.BackgroundImage");
		this._btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this._btnClose.FlatAppearance.BorderSize = 0;
		this._btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this._btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this._btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnClose.Location = new System.Drawing.Point(489, 10);
		this._btnClose.Name = "btnClose";
		this._btnClose.Size = new System.Drawing.Size(24, 24);
		this._btnClose.TabIndex = 76;
		this._btnClose.TabStop = false;
		this._btnClose.UseVisualStyleBackColor = true;
		this._picDefault.BackColor = System.Drawing.Color.White;
		this._picDefault.BackgroundImage = Payroll_App.My.Resources.Resources.Leave;
		this._picDefault.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._picDefault.Cursor = System.Windows.Forms.Cursors.Hand;
		this._picDefault.Location = new System.Drawing.Point(12, 41);
		this._picDefault.Name = "picDefault";
		this._picDefault.Size = new System.Drawing.Size(48, 48);
		this._picDefault.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this._picDefault.TabIndex = 390;
		this._picDefault.TabStop = false;
		this._picProfile.BackColor = System.Drawing.Color.White;
		this._picProfile.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._picProfile.Cursor = System.Windows.Forms.Cursors.Hand;
		this._picProfile.Location = new System.Drawing.Point(12, 41);
		this._picProfile.Name = "picProfile";
		this._picProfile.Size = new System.Drawing.Size(48, 48);
		this._picProfile.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this._picProfile.TabIndex = 391;
		this._picProfile.TabStop = false;
		this._lblRemote.BackColor = System.Drawing.Color.White;
		this._lblRemote.Font = new System.Drawing.Font("Calibri", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblRemote.ForeColor = System.Drawing.Color.DeepSkyBlue;
		this._lblRemote.Location = new System.Drawing.Point(217, 76);
		this._lblRemote.Name = "lblRemote";
		this._lblRemote.Size = new System.Drawing.Size(94, 18);
		this._lblRemote.TabIndex = 403;
		this._lblRemote.Text = "REMOTE";
		this._lblRemote.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.White;
		base.ClientSize = new System.Drawing.Size(524, 560);
		base.Controls.Add(this._lblRemote);
		base.Controls.Add(this._lblSubTitle);
		base.Controls.Add(this._lblVersion);
		base.Controls.Add(this._lblCompanyName);
		base.Controls.Add(this._btnPnlTransaction);
		base.Controls.Add(this._btnPnlReport);
		base.Controls.Add(this._btnPnlUtility);
		base.Controls.Add(this._btnPnlReference);
		base.Controls.Add(this._btnMinimize);
		base.Controls.Add(this._btnClose);
		base.Controls.Add(this._btnTitle);
		base.Controls.Add(this._Button3);
		base.Controls.Add(this._picDefault);
		base.Controls.Add(this._picProfile);
		base.Controls.Add(this._pnlTransaction);
		base.Controls.Add(this._pnlUtility);
		base.Controls.Add(this._pnlReference);
		base.Controls.Add(this._pnlReport);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.KeyPreview = true;
		base.Name = "frmMain";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Payroll";
		this._pnlReference.ResumeLayout(false);
		this._pnlUtility.ResumeLayout(false);
		this._pnlTransaction.ResumeLayout(false);
		this._pnlTSPayslip.ResumeLayout(false);
		this._pnlTSLoan.ResumeLayout(false);
		this._pnlTSMemo.ResumeLayout(false);
		this._pnlTSPayroll.ResumeLayout(false);
		this._pnlTSPayment.ResumeLayout(false);
		this._pnlTSOther.ResumeLayout(false);
		this._pnlReport.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._picDefault).EndInit();
		((System.ComponentModel.ISupportInitialize)this._picProfile).EndInit();
		base.ResumeLayout(false);
	}
}
