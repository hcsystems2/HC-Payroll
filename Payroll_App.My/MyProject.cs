using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Payroll_App.My;

[StandardModule]
[HideModuleName]
[GeneratedCode("MyTemplate", "11.0.0.0")]
internal sealed class MyProject
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	[MyGroupCollection("System.Windows.Forms.Form", "Create__Instance__", "Dispose__Instance__", "My.MyProject.Forms")]
	internal sealed class MyForms
	{
		[ThreadStatic]
		private static Hashtable m_FormBeingCreated;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmAUD m_frmAUD;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmAUV m_frmAUV;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmDetail m_frmDetail;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmDialog m_frmDialog;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmDialogOK m_frmDialogOK;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmMain m_frmMain;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmMessageLongOK m_frmMessageLongOK;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmMessageOK m_frmMessageOK;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmMessageYesNo m_frmMessageYesNo;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmOK m_frmOK;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmPassword m_frmPassword;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmPasswordAccess m_frmPasswordAccess;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmPasswordAUD m_frmPasswordAUD;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFAdjustment m_frmRFAdjustment;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFBenefit m_frmRFBenefit;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFBenefitUO m_frmRFBenefitUO;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFDayTypeRate m_frmRFDayTypeRate;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFDayTypeRateUO m_frmRFDayTypeRateUO;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFDefaultAttendance m_frmRFDefaultAttendance;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFDepartment m_frmRFDepartment;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFDestination m_frmRFDestination;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFEmployee m_frmRFEmployee;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFEmployeeAdjustment m_frmRFEmployeeAdjustment;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFEmployeeBenefit m_frmRFEmployeeBenefit;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFEmployeeBenefitUO m_frmRFEmployeeBenefitUO;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFEmployeeChildren m_frmRFEmployeeChildren;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFEmployeeDeMinimisBenefit m_frmRFEmployeeDeMinimisBenefit;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFEmployeeDocuments m_frmRFEmployeeDocuments;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFEmployeeEmployment m_frmRFEmployeeEmployment;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFEmployeeFile m_frmRFEmployeeFile;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFEmployeeFileInfo m_frmRFEmployeeFileInfo;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFEmployeeInsurance m_frmRFEmployeeInsurance;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFEmployeeIssuedItemInfo m_frmRFEmployeeIssuedItemInfo;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFEmployeeLeave m_frmRFEmployeeLeave;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFEmployeeLoanInfo m_frmRFEmployeeLoanInfo;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFEmployeeManualBase m_frmRFEmployeeManualBase;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFEmployeeOther m_frmRFEmployeeOther;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFEmployeeReference m_frmRFEmployeeReference;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFEmployeeSalaryRate m_frmRFEmployeeSalaryRate;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFEmployeeSalaryRateEdit m_frmRFEmployeeSalaryRateEdit;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFEmployeeTaxStatus m_frmRFEmployeeTaxStatus;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFGrouping m_frmRFGrouping;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFItem m_frmRFItem;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFOtherCompany m_frmRFOtherCompany;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFOtherFormCompensation m_frmRFOtherFormCompensation;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFServiceIncentiveLeave m_frmRFServiceIncentiveLeave;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFTableAnnualIncomeTax m_frmRFTableAnnualIncomeTax;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFTableBenefit m_frmRFTableBenefit;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFTablePagibig m_frmRFTablePagibig;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFTablePagibig2 m_frmRFTablePagibig2;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFTablePhilhealth m_frmRFTablePhilhealth;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFTableSSS m_frmRFTableSSS;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFTableWithholdingTax m_frmRFTableWithholdingTax;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFTableWithholdingTaxType m_frmRFTableWithholdingTaxType;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFTaxStatus m_frmRFTaxStatus;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRFTripRate m_frmRFTripRate;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRPAdjustment m_frmRPAdjustment;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRPAttendance m_frmRPAttendance;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRPBasicSalary m_frmRPBasicSalary;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRPBenefitOFC m_frmRPBenefitOFC;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRPBIR1601C m_frmRPBIR1601C;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRPBIRAlphalist1604CF m_frmRPBIRAlphalist1604CF;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRPCurrentPreviousEmployment m_frmRPCurrentPreviousEmployment;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRPEmployeeLoan m_frmRPEmployeeLoan;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRPEmployeeMissing m_frmRPEmployeeMissing;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRPExpenses m_frmRPExpenses;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRPIncompleteAttendance m_frmRPIncompleteAttendance;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRPIssuedItem m_frmRPIssuedItem;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRPLeave m_frmRPLeave;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRPListing m_frmRPListing;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRPManagementIncentive m_frmRPManagementIncentive;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRPOffPayroll m_frmRPOffPayroll;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRPOffPayrollIndividual m_frmRPOffPayrollIndividual;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRPPagibig m_frmRPPagibig;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRPPagibigLoan m_frmRPPagibigLoan;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRPPayment m_frmRPPayment;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRPPayroll m_frmRPPayroll;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRPPayrollIndividual m_frmRPPayrollIndividual;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRPPhilhealth m_frmRPPhilhealth;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRPSSS m_frmRPSSS;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRPSSSLoan m_frmRPSSSLoan;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRPTrip m_frmRPTrip;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRPViewerForm m_frmRPViewerForm;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRPViewerReport m_frmRPViewerReport;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmSearch m_frmSearch;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmSearchEmployee m_frmSearchEmployee;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmSearchEmployeePeriod m_frmSearchEmployeePeriod;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmSearchOffEmployeePeriod m_frmSearchOffEmployeePeriod;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmSearchReference m_frmSearchReference;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmSearchTransaction m_frmSearchTransaction;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSBatchAdjustment m_frmTSBatchAdjustment;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSBatchAdjustmentDate m_frmTSBatchAdjustmentDate;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSBatchAdjustmentSalaryRate m_frmTSBatchAdjustmentSalaryRate;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSBatchAdjustmentSalaryRateDate m_frmTSBatchAdjustmentSalaryRateDate;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSCompanyLoan m_frmTSCompanyLoan;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSCurrentEmployment m_frmTSCurrentEmployment;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSCurrentEmploymentYear m_frmTSCurrentEmploymentYear;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSDate m_frmTSDate;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSDayRecordInsertBenefit m_frmTSDayRecordInsertBenefit;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSDTRDownload m_frmTSDTRDownload;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSEmployee m_frmTSEmployee;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSEmployeeExplanation m_frmTSEmployeeExplanation;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSEmployeeStatus m_frmTSEmployeeStatus;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSEmployeeStatusList m_frmTSEmployeeStatusList;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSFindMemo m_frmTSFindMemo;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSIssueItem m_frmTSIssueItem;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSLoanApproval m_frmTSLoanApproval;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSMemo m_frmTSMemo;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSMemoWord m_frmTSMemoWord;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSOffEmployee m_frmTSOffEmployee;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSOffPayroll m_frmTSOffPayroll;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSOffPayrollDate m_frmTSOffPayrollDate;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSOffPayrollPayslip m_frmTSOffPayrollPayslip;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSOffPayrollPost m_frmTSOffPayrollPost;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSOffPayslip m_frmTSOffPayslip;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSOffPayslip13thMonth m_frmTSOffPayslip13thMonth;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSOffPayslip13thMonthDate m_frmTSOffPayslip13thMonthDate;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSOffPayslipDate m_frmTSOffPayslipDate;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSOffPayslipSIL m_frmTSOffPayslipSIL;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSOffPayslipSILMonthDate m_frmTSOffPayslipSILMonthDate;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSPagibigLoan m_frmTSPagibigLoan;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSPagibigPayment m_frmTSPagibigPayment;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSPaymentInfo m_frmTSPaymentInfo;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSPayroll m_frmTSPayroll;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSPayrollDate m_frmTSPayrollDate;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSPayrollIssuedPayslipInfo m_frmTSPayrollIssuedPayslipInfo;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSPayrollPayslip m_frmTSPayrollPayslip;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSPayrollPost m_frmTSPayrollPost;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSPayrollPostCalendarPeriod m_frmTSPayrollPostCalendarPeriod;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSPayrollPostEmployee m_frmTSPayrollPostEmployee;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSPayslip m_frmTSPayslip;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSPayslip13thMonth m_frmTSPayslip13thMonth;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSPayslip13thMonthDate m_frmTSPayslip13thMonthDate;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSPayslipDate m_frmTSPayslipDate;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSPayslipExcelConsolidation m_frmTSPayslipExcelConsolidation;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSPayslipSIL m_frmTSPayslipSIL;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSPayslipSILMonthDate m_frmTSPayslipSILMonthDate;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSPayslipTransactionEditor m_frmTSPayslipTransactionEditor;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSPhilhealthPayment m_frmTSPhilhealthPayment;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSPreviousEmployment m_frmTSPreviousEmployment;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSPreviousEmploymentYear m_frmTSPreviousEmploymentYear;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSSSSLoan m_frmTSSSSLoan;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSSSSPayment m_frmTSSSSPayment;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmTSWithholdingTaxPayment m_frmTSWithholdingTaxPayment;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmUTChangePassword m_frmUTChangePassword;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmUTCity m_frmUTCity;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmUTCompanyProfile m_frmUTCompanyProfile;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmUTDatabaseBackUp m_frmUTDatabaseBackUp;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmUTDatabaseRestore m_frmUTDatabaseRestore;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmUTDayType m_frmUTDayType;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmUTMemoWriter m_frmUTMemoWriter;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmUTModule m_frmUTModule;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmUTMonitor m_frmUTMonitor;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmUTPosition m_frmUTPosition;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmUTProvince m_frmUTProvince;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmUTTransactionPost m_frmUTTransactionPost;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmUTTransactionUnpost m_frmUTTransactionUnpost;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmUTUser m_frmUTUser;

		public frmAUD frmAUD
		{
			get
			{
				m_frmAUD = Create__Instance__(m_frmAUD);
				return m_frmAUD;
			}
			set
			{
				if (value != m_frmAUD)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAUD);
				}
			}
		}

		public frmAUV frmAUV
		{
			get
			{
				m_frmAUV = Create__Instance__(m_frmAUV);
				return m_frmAUV;
			}
			set
			{
				if (value != m_frmAUV)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAUV);
				}
			}
		}

		public frmDetail frmDetail
		{
			get
			{
				m_frmDetail = Create__Instance__(m_frmDetail);
				return m_frmDetail;
			}
			set
			{
				if (value != m_frmDetail)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDetail);
				}
			}
		}

		public frmDialog frmDialog
		{
			get
			{
				m_frmDialog = Create__Instance__(m_frmDialog);
				return m_frmDialog;
			}
			set
			{
				if (value != m_frmDialog)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDialog);
				}
			}
		}

		public frmDialogOK frmDialogOK
		{
			get
			{
				m_frmDialogOK = Create__Instance__(m_frmDialogOK);
				return m_frmDialogOK;
			}
			set
			{
				if (value != m_frmDialogOK)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDialogOK);
				}
			}
		}

		public frmMain frmMain
		{
			get
			{
				m_frmMain = Create__Instance__(m_frmMain);
				return m_frmMain;
			}
			set
			{
				if (value != m_frmMain)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMain);
				}
			}
		}

		public frmMessageLongOK frmMessageLongOK
		{
			get
			{
				m_frmMessageLongOK = Create__Instance__(m_frmMessageLongOK);
				return m_frmMessageLongOK;
			}
			set
			{
				if (value != m_frmMessageLongOK)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMessageLongOK);
				}
			}
		}

		public frmMessageOK frmMessageOK
		{
			get
			{
				m_frmMessageOK = Create__Instance__(m_frmMessageOK);
				return m_frmMessageOK;
			}
			set
			{
				if (value != m_frmMessageOK)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMessageOK);
				}
			}
		}

		public frmMessageYesNo frmMessageYesNo
		{
			get
			{
				m_frmMessageYesNo = Create__Instance__(m_frmMessageYesNo);
				return m_frmMessageYesNo;
			}
			set
			{
				if (value != m_frmMessageYesNo)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMessageYesNo);
				}
			}
		}

		public frmOK frmOK
		{
			get
			{
				m_frmOK = Create__Instance__(m_frmOK);
				return m_frmOK;
			}
			set
			{
				if (value != m_frmOK)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmOK);
				}
			}
		}

		public frmPassword frmPassword
		{
			get
			{
				m_frmPassword = Create__Instance__(m_frmPassword);
				return m_frmPassword;
			}
			set
			{
				if (value != m_frmPassword)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPassword);
				}
			}
		}

		public frmPasswordAccess frmPasswordAccess
		{
			get
			{
				m_frmPasswordAccess = Create__Instance__(m_frmPasswordAccess);
				return m_frmPasswordAccess;
			}
			set
			{
				if (value != m_frmPasswordAccess)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPasswordAccess);
				}
			}
		}

		public frmPasswordAUD frmPasswordAUD
		{
			get
			{
				m_frmPasswordAUD = Create__Instance__(m_frmPasswordAUD);
				return m_frmPasswordAUD;
			}
			set
			{
				if (value != m_frmPasswordAUD)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPasswordAUD);
				}
			}
		}

		public frmRFAdjustment frmRFAdjustment
		{
			get
			{
				m_frmRFAdjustment = Create__Instance__(m_frmRFAdjustment);
				return m_frmRFAdjustment;
			}
			set
			{
				if (value != m_frmRFAdjustment)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFAdjustment);
				}
			}
		}

		public frmRFBenefit frmRFBenefit
		{
			get
			{
				m_frmRFBenefit = Create__Instance__(m_frmRFBenefit);
				return m_frmRFBenefit;
			}
			set
			{
				if (value != m_frmRFBenefit)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFBenefit);
				}
			}
		}

		public frmRFBenefitUO frmRFBenefitUO
		{
			get
			{
				m_frmRFBenefitUO = Create__Instance__(m_frmRFBenefitUO);
				return m_frmRFBenefitUO;
			}
			set
			{
				if (value != m_frmRFBenefitUO)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFBenefitUO);
				}
			}
		}

		public frmRFDayTypeRate frmRFDayTypeRate
		{
			get
			{
				m_frmRFDayTypeRate = Create__Instance__(m_frmRFDayTypeRate);
				return m_frmRFDayTypeRate;
			}
			set
			{
				if (value != m_frmRFDayTypeRate)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFDayTypeRate);
				}
			}
		}

		public frmRFDayTypeRateUO frmRFDayTypeRateUO
		{
			get
			{
				m_frmRFDayTypeRateUO = Create__Instance__(m_frmRFDayTypeRateUO);
				return m_frmRFDayTypeRateUO;
			}
			set
			{
				if (value != m_frmRFDayTypeRateUO)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFDayTypeRateUO);
				}
			}
		}

		public frmRFDefaultAttendance frmRFDefaultAttendance
		{
			get
			{
				m_frmRFDefaultAttendance = Create__Instance__(m_frmRFDefaultAttendance);
				return m_frmRFDefaultAttendance;
			}
			set
			{
				if (value != m_frmRFDefaultAttendance)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFDefaultAttendance);
				}
			}
		}

		public frmRFDepartment frmRFDepartment
		{
			get
			{
				m_frmRFDepartment = Create__Instance__(m_frmRFDepartment);
				return m_frmRFDepartment;
			}
			set
			{
				if (value != m_frmRFDepartment)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFDepartment);
				}
			}
		}

		public frmRFDestination frmRFDestination
		{
			get
			{
				m_frmRFDestination = Create__Instance__(m_frmRFDestination);
				return m_frmRFDestination;
			}
			set
			{
				if (value != m_frmRFDestination)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFDestination);
				}
			}
		}

		public frmRFEmployee frmRFEmployee
		{
			get
			{
				m_frmRFEmployee = Create__Instance__(m_frmRFEmployee);
				return m_frmRFEmployee;
			}
			set
			{
				if (value != m_frmRFEmployee)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFEmployee);
				}
			}
		}

		public frmRFEmployeeAdjustment frmRFEmployeeAdjustment
		{
			get
			{
				m_frmRFEmployeeAdjustment = Create__Instance__(m_frmRFEmployeeAdjustment);
				return m_frmRFEmployeeAdjustment;
			}
			set
			{
				if (value != m_frmRFEmployeeAdjustment)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFEmployeeAdjustment);
				}
			}
		}

		public frmRFEmployeeBenefit frmRFEmployeeBenefit
		{
			get
			{
				m_frmRFEmployeeBenefit = Create__Instance__(m_frmRFEmployeeBenefit);
				return m_frmRFEmployeeBenefit;
			}
			set
			{
				if (value != m_frmRFEmployeeBenefit)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFEmployeeBenefit);
				}
			}
		}

		public frmRFEmployeeBenefitUO frmRFEmployeeBenefitUO
		{
			get
			{
				m_frmRFEmployeeBenefitUO = Create__Instance__(m_frmRFEmployeeBenefitUO);
				return m_frmRFEmployeeBenefitUO;
			}
			set
			{
				if (value != m_frmRFEmployeeBenefitUO)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFEmployeeBenefitUO);
				}
			}
		}

		public frmRFEmployeeChildren frmRFEmployeeChildren
		{
			get
			{
				m_frmRFEmployeeChildren = Create__Instance__(m_frmRFEmployeeChildren);
				return m_frmRFEmployeeChildren;
			}
			set
			{
				if (value != m_frmRFEmployeeChildren)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFEmployeeChildren);
				}
			}
		}

		public frmRFEmployeeDeMinimisBenefit frmRFEmployeeDeMinimisBenefit
		{
			get
			{
				m_frmRFEmployeeDeMinimisBenefit = Create__Instance__(m_frmRFEmployeeDeMinimisBenefit);
				return m_frmRFEmployeeDeMinimisBenefit;
			}
			set
			{
				if (value != m_frmRFEmployeeDeMinimisBenefit)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFEmployeeDeMinimisBenefit);
				}
			}
		}

		public frmRFEmployeeDocuments frmRFEmployeeDocuments
		{
			get
			{
				m_frmRFEmployeeDocuments = Create__Instance__(m_frmRFEmployeeDocuments);
				return m_frmRFEmployeeDocuments;
			}
			set
			{
				if (value != m_frmRFEmployeeDocuments)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFEmployeeDocuments);
				}
			}
		}

		public frmRFEmployeeEmployment frmRFEmployeeEmployment
		{
			get
			{
				m_frmRFEmployeeEmployment = Create__Instance__(m_frmRFEmployeeEmployment);
				return m_frmRFEmployeeEmployment;
			}
			set
			{
				if (value != m_frmRFEmployeeEmployment)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFEmployeeEmployment);
				}
			}
		}

		public frmRFEmployeeFile frmRFEmployeeFile
		{
			get
			{
				m_frmRFEmployeeFile = Create__Instance__(m_frmRFEmployeeFile);
				return m_frmRFEmployeeFile;
			}
			set
			{
				if (value != m_frmRFEmployeeFile)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFEmployeeFile);
				}
			}
		}

		public frmRFEmployeeFileInfo frmRFEmployeeFileInfo
		{
			get
			{
				m_frmRFEmployeeFileInfo = Create__Instance__(m_frmRFEmployeeFileInfo);
				return m_frmRFEmployeeFileInfo;
			}
			set
			{
				if (value != m_frmRFEmployeeFileInfo)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFEmployeeFileInfo);
				}
			}
		}

		public frmRFEmployeeInsurance frmRFEmployeeInsurance
		{
			get
			{
				m_frmRFEmployeeInsurance = Create__Instance__(m_frmRFEmployeeInsurance);
				return m_frmRFEmployeeInsurance;
			}
			set
			{
				if (value != m_frmRFEmployeeInsurance)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFEmployeeInsurance);
				}
			}
		}

		public frmRFEmployeeIssuedItemInfo frmRFEmployeeIssuedItemInfo
		{
			get
			{
				m_frmRFEmployeeIssuedItemInfo = Create__Instance__(m_frmRFEmployeeIssuedItemInfo);
				return m_frmRFEmployeeIssuedItemInfo;
			}
			set
			{
				if (value != m_frmRFEmployeeIssuedItemInfo)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFEmployeeIssuedItemInfo);
				}
			}
		}

		public frmRFEmployeeLeave frmRFEmployeeLeave
		{
			get
			{
				m_frmRFEmployeeLeave = Create__Instance__(m_frmRFEmployeeLeave);
				return m_frmRFEmployeeLeave;
			}
			set
			{
				if (value != m_frmRFEmployeeLeave)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFEmployeeLeave);
				}
			}
		}

		public frmRFEmployeeLoanInfo frmRFEmployeeLoanInfo
		{
			get
			{
				m_frmRFEmployeeLoanInfo = Create__Instance__(m_frmRFEmployeeLoanInfo);
				return m_frmRFEmployeeLoanInfo;
			}
			set
			{
				if (value != m_frmRFEmployeeLoanInfo)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFEmployeeLoanInfo);
				}
			}
		}

		public frmRFEmployeeManualBase frmRFEmployeeManualBase
		{
			get
			{
				m_frmRFEmployeeManualBase = Create__Instance__(m_frmRFEmployeeManualBase);
				return m_frmRFEmployeeManualBase;
			}
			set
			{
				if (value != m_frmRFEmployeeManualBase)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFEmployeeManualBase);
				}
			}
		}

		public frmRFEmployeeOther frmRFEmployeeOther
		{
			get
			{
				m_frmRFEmployeeOther = Create__Instance__(m_frmRFEmployeeOther);
				return m_frmRFEmployeeOther;
			}
			set
			{
				if (value != m_frmRFEmployeeOther)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFEmployeeOther);
				}
			}
		}

		public frmRFEmployeeReference frmRFEmployeeReference
		{
			get
			{
				m_frmRFEmployeeReference = Create__Instance__(m_frmRFEmployeeReference);
				return m_frmRFEmployeeReference;
			}
			set
			{
				if (value != m_frmRFEmployeeReference)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFEmployeeReference);
				}
			}
		}

		public frmRFEmployeeSalaryRate frmRFEmployeeSalaryRate
		{
			get
			{
				m_frmRFEmployeeSalaryRate = Create__Instance__(m_frmRFEmployeeSalaryRate);
				return m_frmRFEmployeeSalaryRate;
			}
			set
			{
				if (value != m_frmRFEmployeeSalaryRate)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFEmployeeSalaryRate);
				}
			}
		}

		public frmRFEmployeeSalaryRateEdit frmRFEmployeeSalaryRateEdit
		{
			get
			{
				m_frmRFEmployeeSalaryRateEdit = Create__Instance__(m_frmRFEmployeeSalaryRateEdit);
				return m_frmRFEmployeeSalaryRateEdit;
			}
			set
			{
				if (value != m_frmRFEmployeeSalaryRateEdit)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFEmployeeSalaryRateEdit);
				}
			}
		}

		public frmRFEmployeeTaxStatus frmRFEmployeeTaxStatus
		{
			get
			{
				m_frmRFEmployeeTaxStatus = Create__Instance__(m_frmRFEmployeeTaxStatus);
				return m_frmRFEmployeeTaxStatus;
			}
			set
			{
				if (value != m_frmRFEmployeeTaxStatus)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFEmployeeTaxStatus);
				}
			}
		}

		public frmRFGrouping frmRFGrouping
		{
			get
			{
				m_frmRFGrouping = Create__Instance__(m_frmRFGrouping);
				return m_frmRFGrouping;
			}
			set
			{
				if (value != m_frmRFGrouping)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFGrouping);
				}
			}
		}

		public frmRFItem frmRFItem
		{
			get
			{
				m_frmRFItem = Create__Instance__(m_frmRFItem);
				return m_frmRFItem;
			}
			set
			{
				if (value != m_frmRFItem)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFItem);
				}
			}
		}

		public frmRFOtherCompany frmRFOtherCompany
		{
			get
			{
				m_frmRFOtherCompany = Create__Instance__(m_frmRFOtherCompany);
				return m_frmRFOtherCompany;
			}
			set
			{
				if (value != m_frmRFOtherCompany)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFOtherCompany);
				}
			}
		}

		public frmRFOtherFormCompensation frmRFOtherFormCompensation
		{
			get
			{
				m_frmRFOtherFormCompensation = Create__Instance__(m_frmRFOtherFormCompensation);
				return m_frmRFOtherFormCompensation;
			}
			set
			{
				if (value != m_frmRFOtherFormCompensation)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFOtherFormCompensation);
				}
			}
		}

		public frmRFServiceIncentiveLeave frmRFServiceIncentiveLeave
		{
			get
			{
				m_frmRFServiceIncentiveLeave = Create__Instance__(m_frmRFServiceIncentiveLeave);
				return m_frmRFServiceIncentiveLeave;
			}
			set
			{
				if (value != m_frmRFServiceIncentiveLeave)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFServiceIncentiveLeave);
				}
			}
		}

		public frmRFTableAnnualIncomeTax frmRFTableAnnualIncomeTax
		{
			get
			{
				m_frmRFTableAnnualIncomeTax = Create__Instance__(m_frmRFTableAnnualIncomeTax);
				return m_frmRFTableAnnualIncomeTax;
			}
			set
			{
				if (value != m_frmRFTableAnnualIncomeTax)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFTableAnnualIncomeTax);
				}
			}
		}

		public frmRFTableBenefit frmRFTableBenefit
		{
			get
			{
				m_frmRFTableBenefit = Create__Instance__(m_frmRFTableBenefit);
				return m_frmRFTableBenefit;
			}
			set
			{
				if (value != m_frmRFTableBenefit)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFTableBenefit);
				}
			}
		}

		public frmRFTablePagibig frmRFTablePagibig
		{
			get
			{
				m_frmRFTablePagibig = Create__Instance__(m_frmRFTablePagibig);
				return m_frmRFTablePagibig;
			}
			set
			{
				if (value != m_frmRFTablePagibig)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFTablePagibig);
				}
			}
		}

		public frmRFTablePagibig2 frmRFTablePagibig2
		{
			get
			{
				m_frmRFTablePagibig2 = Create__Instance__(m_frmRFTablePagibig2);
				return m_frmRFTablePagibig2;
			}
			set
			{
				if (value != m_frmRFTablePagibig2)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFTablePagibig2);
				}
			}
		}

		public frmRFTablePhilhealth frmRFTablePhilhealth
		{
			get
			{
				m_frmRFTablePhilhealth = Create__Instance__(m_frmRFTablePhilhealth);
				return m_frmRFTablePhilhealth;
			}
			set
			{
				if (value != m_frmRFTablePhilhealth)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFTablePhilhealth);
				}
			}
		}

		public frmRFTableSSS frmRFTableSSS
		{
			get
			{
				m_frmRFTableSSS = Create__Instance__(m_frmRFTableSSS);
				return m_frmRFTableSSS;
			}
			set
			{
				if (value != m_frmRFTableSSS)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFTableSSS);
				}
			}
		}

		public frmRFTableWithholdingTax frmRFTableWithholdingTax
		{
			get
			{
				m_frmRFTableWithholdingTax = Create__Instance__(m_frmRFTableWithholdingTax);
				return m_frmRFTableWithholdingTax;
			}
			set
			{
				if (value != m_frmRFTableWithholdingTax)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFTableWithholdingTax);
				}
			}
		}

		public frmRFTableWithholdingTaxType frmRFTableWithholdingTaxType
		{
			get
			{
				m_frmRFTableWithholdingTaxType = Create__Instance__(m_frmRFTableWithholdingTaxType);
				return m_frmRFTableWithholdingTaxType;
			}
			set
			{
				if (value != m_frmRFTableWithholdingTaxType)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFTableWithholdingTaxType);
				}
			}
		}

		public frmRFTaxStatus frmRFTaxStatus
		{
			get
			{
				m_frmRFTaxStatus = Create__Instance__(m_frmRFTaxStatus);
				return m_frmRFTaxStatus;
			}
			set
			{
				if (value != m_frmRFTaxStatus)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFTaxStatus);
				}
			}
		}

		public frmRFTripRate frmRFTripRate
		{
			get
			{
				m_frmRFTripRate = Create__Instance__(m_frmRFTripRate);
				return m_frmRFTripRate;
			}
			set
			{
				if (value != m_frmRFTripRate)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRFTripRate);
				}
			}
		}

		public frmRPAdjustment frmRPAdjustment
		{
			get
			{
				m_frmRPAdjustment = Create__Instance__(m_frmRPAdjustment);
				return m_frmRPAdjustment;
			}
			set
			{
				if (value != m_frmRPAdjustment)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRPAdjustment);
				}
			}
		}

		public frmRPAttendance frmRPAttendance
		{
			get
			{
				m_frmRPAttendance = Create__Instance__(m_frmRPAttendance);
				return m_frmRPAttendance;
			}
			set
			{
				if (value != m_frmRPAttendance)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRPAttendance);
				}
			}
		}

		public frmRPBasicSalary frmRPBasicSalary
		{
			get
			{
				m_frmRPBasicSalary = Create__Instance__(m_frmRPBasicSalary);
				return m_frmRPBasicSalary;
			}
			set
			{
				if (value != m_frmRPBasicSalary)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRPBasicSalary);
				}
			}
		}

		public frmRPBenefitOFC frmRPBenefitOFC
		{
			get
			{
				m_frmRPBenefitOFC = Create__Instance__(m_frmRPBenefitOFC);
				return m_frmRPBenefitOFC;
			}
			set
			{
				if (value != m_frmRPBenefitOFC)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRPBenefitOFC);
				}
			}
		}

		public frmRPBIR1601C frmRPBIR1601C
		{
			get
			{
				m_frmRPBIR1601C = Create__Instance__(m_frmRPBIR1601C);
				return m_frmRPBIR1601C;
			}
			set
			{
				if (value != m_frmRPBIR1601C)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRPBIR1601C);
				}
			}
		}

		public frmRPBIRAlphalist1604CF frmRPBIRAlphalist1604CF
		{
			get
			{
				m_frmRPBIRAlphalist1604CF = Create__Instance__(m_frmRPBIRAlphalist1604CF);
				return m_frmRPBIRAlphalist1604CF;
			}
			set
			{
				if (value != m_frmRPBIRAlphalist1604CF)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRPBIRAlphalist1604CF);
				}
			}
		}

		public frmRPCurrentPreviousEmployment frmRPCurrentPreviousEmployment
		{
			get
			{
				m_frmRPCurrentPreviousEmployment = Create__Instance__(m_frmRPCurrentPreviousEmployment);
				return m_frmRPCurrentPreviousEmployment;
			}
			set
			{
				if (value != m_frmRPCurrentPreviousEmployment)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRPCurrentPreviousEmployment);
				}
			}
		}

		public frmRPEmployeeLoan frmRPEmployeeLoan
		{
			get
			{
				m_frmRPEmployeeLoan = Create__Instance__(m_frmRPEmployeeLoan);
				return m_frmRPEmployeeLoan;
			}
			set
			{
				if (value != m_frmRPEmployeeLoan)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRPEmployeeLoan);
				}
			}
		}

		public frmRPEmployeeMissing frmRPEmployeeMissing
		{
			get
			{
				m_frmRPEmployeeMissing = Create__Instance__(m_frmRPEmployeeMissing);
				return m_frmRPEmployeeMissing;
			}
			set
			{
				if (value != m_frmRPEmployeeMissing)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRPEmployeeMissing);
				}
			}
		}

		public frmRPExpenses frmRPExpenses
		{
			get
			{
				m_frmRPExpenses = Create__Instance__(m_frmRPExpenses);
				return m_frmRPExpenses;
			}
			set
			{
				if (value != m_frmRPExpenses)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRPExpenses);
				}
			}
		}

		public frmRPIncompleteAttendance frmRPIncompleteAttendance
		{
			get
			{
				m_frmRPIncompleteAttendance = Create__Instance__(m_frmRPIncompleteAttendance);
				return m_frmRPIncompleteAttendance;
			}
			set
			{
				if (value != m_frmRPIncompleteAttendance)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRPIncompleteAttendance);
				}
			}
		}

		public frmRPIssuedItem frmRPIssuedItem
		{
			get
			{
				m_frmRPIssuedItem = Create__Instance__(m_frmRPIssuedItem);
				return m_frmRPIssuedItem;
			}
			set
			{
				if (value != m_frmRPIssuedItem)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRPIssuedItem);
				}
			}
		}

		public frmRPLeave frmRPLeave
		{
			get
			{
				m_frmRPLeave = Create__Instance__(m_frmRPLeave);
				return m_frmRPLeave;
			}
			set
			{
				if (value != m_frmRPLeave)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRPLeave);
				}
			}
		}

		public frmRPListing frmRPListing
		{
			get
			{
				m_frmRPListing = Create__Instance__(m_frmRPListing);
				return m_frmRPListing;
			}
			set
			{
				if (value != m_frmRPListing)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRPListing);
				}
			}
		}

		public frmRPManagementIncentive frmRPManagementIncentive
		{
			get
			{
				m_frmRPManagementIncentive = Create__Instance__(m_frmRPManagementIncentive);
				return m_frmRPManagementIncentive;
			}
			set
			{
				if (value != m_frmRPManagementIncentive)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRPManagementIncentive);
				}
			}
		}

		public frmRPOffPayroll frmRPOffPayroll
		{
			get
			{
				m_frmRPOffPayroll = Create__Instance__(m_frmRPOffPayroll);
				return m_frmRPOffPayroll;
			}
			set
			{
				if (value != m_frmRPOffPayroll)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRPOffPayroll);
				}
			}
		}

		public frmRPOffPayrollIndividual frmRPOffPayrollIndividual
		{
			get
			{
				m_frmRPOffPayrollIndividual = Create__Instance__(m_frmRPOffPayrollIndividual);
				return m_frmRPOffPayrollIndividual;
			}
			set
			{
				if (value != m_frmRPOffPayrollIndividual)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRPOffPayrollIndividual);
				}
			}
		}

		public frmRPPagibig frmRPPagibig
		{
			get
			{
				m_frmRPPagibig = Create__Instance__(m_frmRPPagibig);
				return m_frmRPPagibig;
			}
			set
			{
				if (value != m_frmRPPagibig)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRPPagibig);
				}
			}
		}

		public frmRPPagibigLoan frmRPPagibigLoan
		{
			get
			{
				m_frmRPPagibigLoan = Create__Instance__(m_frmRPPagibigLoan);
				return m_frmRPPagibigLoan;
			}
			set
			{
				if (value != m_frmRPPagibigLoan)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRPPagibigLoan);
				}
			}
		}

		public frmRPPayment frmRPPayment
		{
			get
			{
				m_frmRPPayment = Create__Instance__(m_frmRPPayment);
				return m_frmRPPayment;
			}
			set
			{
				if (value != m_frmRPPayment)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRPPayment);
				}
			}
		}

		public frmRPPayroll frmRPPayroll
		{
			get
			{
				m_frmRPPayroll = Create__Instance__(m_frmRPPayroll);
				return m_frmRPPayroll;
			}
			set
			{
				if (value != m_frmRPPayroll)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRPPayroll);
				}
			}
		}

		public frmRPPayrollIndividual frmRPPayrollIndividual
		{
			get
			{
				m_frmRPPayrollIndividual = Create__Instance__(m_frmRPPayrollIndividual);
				return m_frmRPPayrollIndividual;
			}
			set
			{
				if (value != m_frmRPPayrollIndividual)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRPPayrollIndividual);
				}
			}
		}

		public frmRPPhilhealth frmRPPhilhealth
		{
			get
			{
				m_frmRPPhilhealth = Create__Instance__(m_frmRPPhilhealth);
				return m_frmRPPhilhealth;
			}
			set
			{
				if (value != m_frmRPPhilhealth)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRPPhilhealth);
				}
			}
		}

		public frmRPSSS frmRPSSS
		{
			get
			{
				m_frmRPSSS = Create__Instance__(m_frmRPSSS);
				return m_frmRPSSS;
			}
			set
			{
				if (value != m_frmRPSSS)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRPSSS);
				}
			}
		}

		public frmRPSSSLoan frmRPSSSLoan
		{
			get
			{
				m_frmRPSSSLoan = Create__Instance__(m_frmRPSSSLoan);
				return m_frmRPSSSLoan;
			}
			set
			{
				if (value != m_frmRPSSSLoan)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRPSSSLoan);
				}
			}
		}

		public frmRPTrip frmRPTrip
		{
			get
			{
				m_frmRPTrip = Create__Instance__(m_frmRPTrip);
				return m_frmRPTrip;
			}
			set
			{
				if (value != m_frmRPTrip)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRPTrip);
				}
			}
		}

		public frmRPViewerForm frmRPViewerForm
		{
			get
			{
				m_frmRPViewerForm = Create__Instance__(m_frmRPViewerForm);
				return m_frmRPViewerForm;
			}
			set
			{
				if (value != m_frmRPViewerForm)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRPViewerForm);
				}
			}
		}

		public frmRPViewerReport frmRPViewerReport
		{
			get
			{
				m_frmRPViewerReport = Create__Instance__(m_frmRPViewerReport);
				return m_frmRPViewerReport;
			}
			set
			{
				if (value != m_frmRPViewerReport)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRPViewerReport);
				}
			}
		}

		public frmSearch frmSearch
		{
			get
			{
				m_frmSearch = Create__Instance__(m_frmSearch);
				return m_frmSearch;
			}
			set
			{
				if (value != m_frmSearch)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSearch);
				}
			}
		}

		public frmSearchEmployee frmSearchEmployee
		{
			get
			{
				m_frmSearchEmployee = Create__Instance__(m_frmSearchEmployee);
				return m_frmSearchEmployee;
			}
			set
			{
				if (value != m_frmSearchEmployee)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSearchEmployee);
				}
			}
		}

		public frmSearchEmployeePeriod frmSearchEmployeePeriod
		{
			get
			{
				m_frmSearchEmployeePeriod = Create__Instance__(m_frmSearchEmployeePeriod);
				return m_frmSearchEmployeePeriod;
			}
			set
			{
				if (value != m_frmSearchEmployeePeriod)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSearchEmployeePeriod);
				}
			}
		}

		public frmSearchOffEmployeePeriod frmSearchOffEmployeePeriod
		{
			get
			{
				m_frmSearchOffEmployeePeriod = Create__Instance__(m_frmSearchOffEmployeePeriod);
				return m_frmSearchOffEmployeePeriod;
			}
			set
			{
				if (value != m_frmSearchOffEmployeePeriod)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSearchOffEmployeePeriod);
				}
			}
		}

		public frmSearchReference frmSearchReference
		{
			get
			{
				m_frmSearchReference = Create__Instance__(m_frmSearchReference);
				return m_frmSearchReference;
			}
			set
			{
				if (value != m_frmSearchReference)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSearchReference);
				}
			}
		}

		public frmSearchTransaction frmSearchTransaction
		{
			get
			{
				m_frmSearchTransaction = Create__Instance__(m_frmSearchTransaction);
				return m_frmSearchTransaction;
			}
			set
			{
				if (value != m_frmSearchTransaction)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSearchTransaction);
				}
			}
		}

		public frmTSBatchAdjustment frmTSBatchAdjustment
		{
			get
			{
				m_frmTSBatchAdjustment = Create__Instance__(m_frmTSBatchAdjustment);
				return m_frmTSBatchAdjustment;
			}
			set
			{
				if (value != m_frmTSBatchAdjustment)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSBatchAdjustment);
				}
			}
		}

		public frmTSBatchAdjustmentDate frmTSBatchAdjustmentDate
		{
			get
			{
				m_frmTSBatchAdjustmentDate = Create__Instance__(m_frmTSBatchAdjustmentDate);
				return m_frmTSBatchAdjustmentDate;
			}
			set
			{
				if (value != m_frmTSBatchAdjustmentDate)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSBatchAdjustmentDate);
				}
			}
		}

		public frmTSBatchAdjustmentSalaryRate frmTSBatchAdjustmentSalaryRate
		{
			get
			{
				m_frmTSBatchAdjustmentSalaryRate = Create__Instance__(m_frmTSBatchAdjustmentSalaryRate);
				return m_frmTSBatchAdjustmentSalaryRate;
			}
			set
			{
				if (value != m_frmTSBatchAdjustmentSalaryRate)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSBatchAdjustmentSalaryRate);
				}
			}
		}

		public frmTSBatchAdjustmentSalaryRateDate frmTSBatchAdjustmentSalaryRateDate
		{
			get
			{
				m_frmTSBatchAdjustmentSalaryRateDate = Create__Instance__(m_frmTSBatchAdjustmentSalaryRateDate);
				return m_frmTSBatchAdjustmentSalaryRateDate;
			}
			set
			{
				if (value != m_frmTSBatchAdjustmentSalaryRateDate)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSBatchAdjustmentSalaryRateDate);
				}
			}
		}

		public frmTSCompanyLoan frmTSCompanyLoan
		{
			get
			{
				m_frmTSCompanyLoan = Create__Instance__(m_frmTSCompanyLoan);
				return m_frmTSCompanyLoan;
			}
			set
			{
				if (value != m_frmTSCompanyLoan)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSCompanyLoan);
				}
			}
		}

		public frmTSCurrentEmployment frmTSCurrentEmployment
		{
			get
			{
				m_frmTSCurrentEmployment = Create__Instance__(m_frmTSCurrentEmployment);
				return m_frmTSCurrentEmployment;
			}
			set
			{
				if (value != m_frmTSCurrentEmployment)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSCurrentEmployment);
				}
			}
		}

		public frmTSCurrentEmploymentYear frmTSCurrentEmploymentYear
		{
			get
			{
				m_frmTSCurrentEmploymentYear = Create__Instance__(m_frmTSCurrentEmploymentYear);
				return m_frmTSCurrentEmploymentYear;
			}
			set
			{
				if (value != m_frmTSCurrentEmploymentYear)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSCurrentEmploymentYear);
				}
			}
		}

		public frmTSDate frmTSDate
		{
			get
			{
				m_frmTSDate = Create__Instance__(m_frmTSDate);
				return m_frmTSDate;
			}
			set
			{
				if (value != m_frmTSDate)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSDate);
				}
			}
		}

		public frmTSDayRecordInsertBenefit frmTSDayRecordInsertBenefit
		{
			get
			{
				m_frmTSDayRecordInsertBenefit = Create__Instance__(m_frmTSDayRecordInsertBenefit);
				return m_frmTSDayRecordInsertBenefit;
			}
			set
			{
				if (value != m_frmTSDayRecordInsertBenefit)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSDayRecordInsertBenefit);
				}
			}
		}

		public frmTSDTRDownload frmTSDTRDownload
		{
			get
			{
				m_frmTSDTRDownload = Create__Instance__(m_frmTSDTRDownload);
				return m_frmTSDTRDownload;
			}
			set
			{
				if (value != m_frmTSDTRDownload)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSDTRDownload);
				}
			}
		}

		public frmTSEmployee frmTSEmployee
		{
			get
			{
				m_frmTSEmployee = Create__Instance__(m_frmTSEmployee);
				return m_frmTSEmployee;
			}
			set
			{
				if (value != m_frmTSEmployee)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSEmployee);
				}
			}
		}

		public frmTSEmployeeExplanation frmTSEmployeeExplanation
		{
			get
			{
				m_frmTSEmployeeExplanation = Create__Instance__(m_frmTSEmployeeExplanation);
				return m_frmTSEmployeeExplanation;
			}
			set
			{
				if (value != m_frmTSEmployeeExplanation)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSEmployeeExplanation);
				}
			}
		}

		public frmTSEmployeeStatus frmTSEmployeeStatus
		{
			get
			{
				m_frmTSEmployeeStatus = Create__Instance__(m_frmTSEmployeeStatus);
				return m_frmTSEmployeeStatus;
			}
			set
			{
				if (value != m_frmTSEmployeeStatus)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSEmployeeStatus);
				}
			}
		}

		public frmTSEmployeeStatusList frmTSEmployeeStatusList
		{
			get
			{
				m_frmTSEmployeeStatusList = Create__Instance__(m_frmTSEmployeeStatusList);
				return m_frmTSEmployeeStatusList;
			}
			set
			{
				if (value != m_frmTSEmployeeStatusList)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSEmployeeStatusList);
				}
			}
		}

		public frmTSFindMemo frmTSFindMemo
		{
			get
			{
				m_frmTSFindMemo = Create__Instance__(m_frmTSFindMemo);
				return m_frmTSFindMemo;
			}
			set
			{
				if (value != m_frmTSFindMemo)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSFindMemo);
				}
			}
		}

		public frmTSIssueItem frmTSIssueItem
		{
			get
			{
				m_frmTSIssueItem = Create__Instance__(m_frmTSIssueItem);
				return m_frmTSIssueItem;
			}
			set
			{
				if (value != m_frmTSIssueItem)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSIssueItem);
				}
			}
		}

		public frmTSLoanApproval frmTSLoanApproval
		{
			get
			{
				m_frmTSLoanApproval = Create__Instance__(m_frmTSLoanApproval);
				return m_frmTSLoanApproval;
			}
			set
			{
				if (value != m_frmTSLoanApproval)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSLoanApproval);
				}
			}
		}

		public frmTSMemo frmTSMemo
		{
			get
			{
				m_frmTSMemo = Create__Instance__(m_frmTSMemo);
				return m_frmTSMemo;
			}
			set
			{
				if (value != m_frmTSMemo)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSMemo);
				}
			}
		}

		public frmTSMemoWord frmTSMemoWord
		{
			get
			{
				m_frmTSMemoWord = Create__Instance__(m_frmTSMemoWord);
				return m_frmTSMemoWord;
			}
			set
			{
				if (value != m_frmTSMemoWord)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSMemoWord);
				}
			}
		}

		public frmTSOffEmployee frmTSOffEmployee
		{
			get
			{
				m_frmTSOffEmployee = Create__Instance__(m_frmTSOffEmployee);
				return m_frmTSOffEmployee;
			}
			set
			{
				if (value != m_frmTSOffEmployee)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSOffEmployee);
				}
			}
		}

		public frmTSOffPayroll frmTSOffPayroll
		{
			get
			{
				m_frmTSOffPayroll = Create__Instance__(m_frmTSOffPayroll);
				return m_frmTSOffPayroll;
			}
			set
			{
				if (value != m_frmTSOffPayroll)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSOffPayroll);
				}
			}
		}

		public frmTSOffPayrollDate frmTSOffPayrollDate
		{
			get
			{
				m_frmTSOffPayrollDate = Create__Instance__(m_frmTSOffPayrollDate);
				return m_frmTSOffPayrollDate;
			}
			set
			{
				if (value != m_frmTSOffPayrollDate)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSOffPayrollDate);
				}
			}
		}

		public frmTSOffPayrollPayslip frmTSOffPayrollPayslip
		{
			get
			{
				m_frmTSOffPayrollPayslip = Create__Instance__(m_frmTSOffPayrollPayslip);
				return m_frmTSOffPayrollPayslip;
			}
			set
			{
				if (value != m_frmTSOffPayrollPayslip)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSOffPayrollPayslip);
				}
			}
		}

		public frmTSOffPayrollPost frmTSOffPayrollPost
		{
			get
			{
				m_frmTSOffPayrollPost = Create__Instance__(m_frmTSOffPayrollPost);
				return m_frmTSOffPayrollPost;
			}
			set
			{
				if (value != m_frmTSOffPayrollPost)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSOffPayrollPost);
				}
			}
		}

		public frmTSOffPayslip frmTSOffPayslip
		{
			get
			{
				m_frmTSOffPayslip = Create__Instance__(m_frmTSOffPayslip);
				return m_frmTSOffPayslip;
			}
			set
			{
				if (value != m_frmTSOffPayslip)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSOffPayslip);
				}
			}
		}

		public frmTSOffPayslip13thMonth frmTSOffPayslip13thMonth
		{
			get
			{
				m_frmTSOffPayslip13thMonth = Create__Instance__(m_frmTSOffPayslip13thMonth);
				return m_frmTSOffPayslip13thMonth;
			}
			set
			{
				if (value != m_frmTSOffPayslip13thMonth)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSOffPayslip13thMonth);
				}
			}
		}

		public frmTSOffPayslip13thMonthDate frmTSOffPayslip13thMonthDate
		{
			get
			{
				m_frmTSOffPayslip13thMonthDate = Create__Instance__(m_frmTSOffPayslip13thMonthDate);
				return m_frmTSOffPayslip13thMonthDate;
			}
			set
			{
				if (value != m_frmTSOffPayslip13thMonthDate)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSOffPayslip13thMonthDate);
				}
			}
		}

		public frmTSOffPayslipDate frmTSOffPayslipDate
		{
			get
			{
				m_frmTSOffPayslipDate = Create__Instance__(m_frmTSOffPayslipDate);
				return m_frmTSOffPayslipDate;
			}
			set
			{
				if (value != m_frmTSOffPayslipDate)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSOffPayslipDate);
				}
			}
		}

		public frmTSOffPayslipSIL frmTSOffPayslipSIL
		{
			get
			{
				m_frmTSOffPayslipSIL = Create__Instance__(m_frmTSOffPayslipSIL);
				return m_frmTSOffPayslipSIL;
			}
			set
			{
				if (value != m_frmTSOffPayslipSIL)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSOffPayslipSIL);
				}
			}
		}

		public frmTSOffPayslipSILMonthDate frmTSOffPayslipSILMonthDate
		{
			get
			{
				m_frmTSOffPayslipSILMonthDate = Create__Instance__(m_frmTSOffPayslipSILMonthDate);
				return m_frmTSOffPayslipSILMonthDate;
			}
			set
			{
				if (value != m_frmTSOffPayslipSILMonthDate)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSOffPayslipSILMonthDate);
				}
			}
		}

		public frmTSPagibigLoan frmTSPagibigLoan
		{
			get
			{
				m_frmTSPagibigLoan = Create__Instance__(m_frmTSPagibigLoan);
				return m_frmTSPagibigLoan;
			}
			set
			{
				if (value != m_frmTSPagibigLoan)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSPagibigLoan);
				}
			}
		}

		public frmTSPagibigPayment frmTSPagibigPayment
		{
			get
			{
				m_frmTSPagibigPayment = Create__Instance__(m_frmTSPagibigPayment);
				return m_frmTSPagibigPayment;
			}
			set
			{
				if (value != m_frmTSPagibigPayment)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSPagibigPayment);
				}
			}
		}

		public frmTSPaymentInfo frmTSPaymentInfo
		{
			get
			{
				m_frmTSPaymentInfo = Create__Instance__(m_frmTSPaymentInfo);
				return m_frmTSPaymentInfo;
			}
			set
			{
				if (value != m_frmTSPaymentInfo)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSPaymentInfo);
				}
			}
		}

		public frmTSPayroll frmTSPayroll
		{
			get
			{
				m_frmTSPayroll = Create__Instance__(m_frmTSPayroll);
				return m_frmTSPayroll;
			}
			set
			{
				if (value != m_frmTSPayroll)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSPayroll);
				}
			}
		}

		public frmTSPayrollDate frmTSPayrollDate
		{
			get
			{
				m_frmTSPayrollDate = Create__Instance__(m_frmTSPayrollDate);
				return m_frmTSPayrollDate;
			}
			set
			{
				if (value != m_frmTSPayrollDate)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSPayrollDate);
				}
			}
		}

		public frmTSPayrollIssuedPayslipInfo frmTSPayrollIssuedPayslipInfo
		{
			get
			{
				m_frmTSPayrollIssuedPayslipInfo = Create__Instance__(m_frmTSPayrollIssuedPayslipInfo);
				return m_frmTSPayrollIssuedPayslipInfo;
			}
			set
			{
				if (value != m_frmTSPayrollIssuedPayslipInfo)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSPayrollIssuedPayslipInfo);
				}
			}
		}

		public frmTSPayrollPayslip frmTSPayrollPayslip
		{
			get
			{
				m_frmTSPayrollPayslip = Create__Instance__(m_frmTSPayrollPayslip);
				return m_frmTSPayrollPayslip;
			}
			set
			{
				if (value != m_frmTSPayrollPayslip)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSPayrollPayslip);
				}
			}
		}

		public frmTSPayrollPost frmTSPayrollPost
		{
			get
			{
				m_frmTSPayrollPost = Create__Instance__(m_frmTSPayrollPost);
				return m_frmTSPayrollPost;
			}
			set
			{
				if (value != m_frmTSPayrollPost)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSPayrollPost);
				}
			}
		}

		public frmTSPayrollPostCalendarPeriod frmTSPayrollPostCalendarPeriod
		{
			get
			{
				m_frmTSPayrollPostCalendarPeriod = Create__Instance__(m_frmTSPayrollPostCalendarPeriod);
				return m_frmTSPayrollPostCalendarPeriod;
			}
			set
			{
				if (value != m_frmTSPayrollPostCalendarPeriod)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSPayrollPostCalendarPeriod);
				}
			}
		}

		public frmTSPayrollPostEmployee frmTSPayrollPostEmployee
		{
			get
			{
				m_frmTSPayrollPostEmployee = Create__Instance__(m_frmTSPayrollPostEmployee);
				return m_frmTSPayrollPostEmployee;
			}
			set
			{
				if (value != m_frmTSPayrollPostEmployee)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSPayrollPostEmployee);
				}
			}
		}

		public frmTSPayslip frmTSPayslip
		{
			get
			{
				m_frmTSPayslip = Create__Instance__(m_frmTSPayslip);
				return m_frmTSPayslip;
			}
			set
			{
				if (value != m_frmTSPayslip)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSPayslip);
				}
			}
		}

		public frmTSPayslip13thMonth frmTSPayslip13thMonth
		{
			get
			{
				m_frmTSPayslip13thMonth = Create__Instance__(m_frmTSPayslip13thMonth);
				return m_frmTSPayslip13thMonth;
			}
			set
			{
				if (value != m_frmTSPayslip13thMonth)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSPayslip13thMonth);
				}
			}
		}

		public frmTSPayslip13thMonthDate frmTSPayslip13thMonthDate
		{
			get
			{
				m_frmTSPayslip13thMonthDate = Create__Instance__(m_frmTSPayslip13thMonthDate);
				return m_frmTSPayslip13thMonthDate;
			}
			set
			{
				if (value != m_frmTSPayslip13thMonthDate)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSPayslip13thMonthDate);
				}
			}
		}

		public frmTSPayslipDate frmTSPayslipDate
		{
			get
			{
				m_frmTSPayslipDate = Create__Instance__(m_frmTSPayslipDate);
				return m_frmTSPayslipDate;
			}
			set
			{
				if (value != m_frmTSPayslipDate)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSPayslipDate);
				}
			}
		}

		public frmTSPayslipExcelConsolidation frmTSPayslipExcelConsolidation
		{
			get
			{
				m_frmTSPayslipExcelConsolidation = Create__Instance__(m_frmTSPayslipExcelConsolidation);
				return m_frmTSPayslipExcelConsolidation;
			}
			set
			{
				if (value != m_frmTSPayslipExcelConsolidation)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSPayslipExcelConsolidation);
				}
			}
		}

		public frmTSPayslipSIL frmTSPayslipSIL
		{
			get
			{
				m_frmTSPayslipSIL = Create__Instance__(m_frmTSPayslipSIL);
				return m_frmTSPayslipSIL;
			}
			set
			{
				if (value != m_frmTSPayslipSIL)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSPayslipSIL);
				}
			}
		}

		public frmTSPayslipSILMonthDate frmTSPayslipSILMonthDate
		{
			get
			{
				m_frmTSPayslipSILMonthDate = Create__Instance__(m_frmTSPayslipSILMonthDate);
				return m_frmTSPayslipSILMonthDate;
			}
			set
			{
				if (value != m_frmTSPayslipSILMonthDate)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSPayslipSILMonthDate);
				}
			}
		}

		public frmTSPayslipTransactionEditor frmTSPayslipTransactionEditor
		{
			get
			{
				m_frmTSPayslipTransactionEditor = Create__Instance__(m_frmTSPayslipTransactionEditor);
				return m_frmTSPayslipTransactionEditor;
			}
			set
			{
				if (value != m_frmTSPayslipTransactionEditor)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSPayslipTransactionEditor);
				}
			}
		}

		public frmTSPhilhealthPayment frmTSPhilhealthPayment
		{
			get
			{
				m_frmTSPhilhealthPayment = Create__Instance__(m_frmTSPhilhealthPayment);
				return m_frmTSPhilhealthPayment;
			}
			set
			{
				if (value != m_frmTSPhilhealthPayment)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSPhilhealthPayment);
				}
			}
		}

		public frmTSPreviousEmployment frmTSPreviousEmployment
		{
			get
			{
				m_frmTSPreviousEmployment = Create__Instance__(m_frmTSPreviousEmployment);
				return m_frmTSPreviousEmployment;
			}
			set
			{
				if (value != m_frmTSPreviousEmployment)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSPreviousEmployment);
				}
			}
		}

		public frmTSPreviousEmploymentYear frmTSPreviousEmploymentYear
		{
			get
			{
				m_frmTSPreviousEmploymentYear = Create__Instance__(m_frmTSPreviousEmploymentYear);
				return m_frmTSPreviousEmploymentYear;
			}
			set
			{
				if (value != m_frmTSPreviousEmploymentYear)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSPreviousEmploymentYear);
				}
			}
		}

		public frmTSSSSLoan frmTSSSSLoan
		{
			get
			{
				m_frmTSSSSLoan = Create__Instance__(m_frmTSSSSLoan);
				return m_frmTSSSSLoan;
			}
			set
			{
				if (value != m_frmTSSSSLoan)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSSSSLoan);
				}
			}
		}

		public frmTSSSSPayment frmTSSSSPayment
		{
			get
			{
				m_frmTSSSSPayment = Create__Instance__(m_frmTSSSSPayment);
				return m_frmTSSSSPayment;
			}
			set
			{
				if (value != m_frmTSSSSPayment)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSSSSPayment);
				}
			}
		}

		public frmTSWithholdingTaxPayment frmTSWithholdingTaxPayment
		{
			get
			{
				m_frmTSWithholdingTaxPayment = Create__Instance__(m_frmTSWithholdingTaxPayment);
				return m_frmTSWithholdingTaxPayment;
			}
			set
			{
				if (value != m_frmTSWithholdingTaxPayment)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmTSWithholdingTaxPayment);
				}
			}
		}

		public frmUTChangePassword frmUTChangePassword
		{
			get
			{
				m_frmUTChangePassword = Create__Instance__(m_frmUTChangePassword);
				return m_frmUTChangePassword;
			}
			set
			{
				if (value != m_frmUTChangePassword)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmUTChangePassword);
				}
			}
		}

		public frmUTCity frmUTCity
		{
			get
			{
				m_frmUTCity = Create__Instance__(m_frmUTCity);
				return m_frmUTCity;
			}
			set
			{
				if (value != m_frmUTCity)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmUTCity);
				}
			}
		}

		public frmUTCompanyProfile frmUTCompanyProfile
		{
			get
			{
				m_frmUTCompanyProfile = Create__Instance__(m_frmUTCompanyProfile);
				return m_frmUTCompanyProfile;
			}
			set
			{
				if (value != m_frmUTCompanyProfile)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmUTCompanyProfile);
				}
			}
		}

		public frmUTDatabaseBackUp frmUTDatabaseBackUp
		{
			get
			{
				m_frmUTDatabaseBackUp = Create__Instance__(m_frmUTDatabaseBackUp);
				return m_frmUTDatabaseBackUp;
			}
			set
			{
				if (value != m_frmUTDatabaseBackUp)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmUTDatabaseBackUp);
				}
			}
		}

		public frmUTDatabaseRestore frmUTDatabaseRestore
		{
			get
			{
				m_frmUTDatabaseRestore = Create__Instance__(m_frmUTDatabaseRestore);
				return m_frmUTDatabaseRestore;
			}
			set
			{
				if (value != m_frmUTDatabaseRestore)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmUTDatabaseRestore);
				}
			}
		}

		public frmUTDayType frmUTDayType
		{
			get
			{
				m_frmUTDayType = Create__Instance__(m_frmUTDayType);
				return m_frmUTDayType;
			}
			set
			{
				if (value != m_frmUTDayType)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmUTDayType);
				}
			}
		}

		public frmUTMemoWriter frmUTMemoWriter
		{
			get
			{
				m_frmUTMemoWriter = Create__Instance__(m_frmUTMemoWriter);
				return m_frmUTMemoWriter;
			}
			set
			{
				if (value != m_frmUTMemoWriter)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmUTMemoWriter);
				}
			}
		}

		public frmUTModule frmUTModule
		{
			get
			{
				m_frmUTModule = Create__Instance__(m_frmUTModule);
				return m_frmUTModule;
			}
			set
			{
				if (value != m_frmUTModule)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmUTModule);
				}
			}
		}

		public frmUTMonitor frmUTMonitor
		{
			get
			{
				m_frmUTMonitor = Create__Instance__(m_frmUTMonitor);
				return m_frmUTMonitor;
			}
			set
			{
				if (value != m_frmUTMonitor)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmUTMonitor);
				}
			}
		}

		public frmUTPosition frmUTPosition
		{
			get
			{
				m_frmUTPosition = Create__Instance__(m_frmUTPosition);
				return m_frmUTPosition;
			}
			set
			{
				if (value != m_frmUTPosition)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmUTPosition);
				}
			}
		}

		public frmUTProvince frmUTProvince
		{
			get
			{
				m_frmUTProvince = Create__Instance__(m_frmUTProvince);
				return m_frmUTProvince;
			}
			set
			{
				if (value != m_frmUTProvince)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmUTProvince);
				}
			}
		}

		public frmUTTransactionPost frmUTTransactionPost
		{
			get
			{
				m_frmUTTransactionPost = Create__Instance__(m_frmUTTransactionPost);
				return m_frmUTTransactionPost;
			}
			set
			{
				if (value != m_frmUTTransactionPost)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmUTTransactionPost);
				}
			}
		}

		public frmUTTransactionUnpost frmUTTransactionUnpost
		{
			get
			{
				m_frmUTTransactionUnpost = Create__Instance__(m_frmUTTransactionUnpost);
				return m_frmUTTransactionUnpost;
			}
			set
			{
				if (value != m_frmUTTransactionUnpost)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmUTTransactionUnpost);
				}
			}
		}

		public frmUTUser frmUTUser
		{
			get
			{
				m_frmUTUser = Create__Instance__(m_frmUTUser);
				return m_frmUTUser;
			}
			set
			{
				if (value != m_frmUTUser)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmUTUser);
				}
			}
		}

		[DebuggerHidden]
		private static T Create__Instance__<T>(T Instance) where T : Form, new()
		{
			if (Instance == null || Instance.IsDisposed)
			{
				if (m_FormBeingCreated != null)
				{
					if (m_FormBeingCreated.ContainsKey(typeof(T)))
					{
						throw new InvalidOperationException(Utils.GetResourceString("WinForms_RecursiveFormCreate"));
					}
				}
				else
				{
					m_FormBeingCreated = new Hashtable();
				}
				m_FormBeingCreated.Add(typeof(T), null);
				try
				{
					return new T();
				}
				catch (TargetInvocationException ex) when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					ProjectData.SetProjectError(ex);
					return ex.InnerException != null;
				}).Invoke())
				{
					throw new InvalidOperationException(Utils.GetResourceString("WinForms_SeeInnerException", ex.InnerException.Message), ex.InnerException);
				}
				finally
				{
					m_FormBeingCreated.Remove(typeof(T));
				}
			}
			return Instance;
		}

		[DebuggerHidden]
		private void Dispose__Instance__<T>(ref T instance) where T : Form
		{
			instance.Dispose();
			instance = null;
		}

		[DebuggerHidden]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public MyForms()
		{
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object o)
		{
			return base.Equals(RuntimeHelpers.GetObjectValue(o));
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		internal new Type GetType()
		{
			return typeof(MyForms);
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[MyGroupCollection("System.Web.Services.Protocols.SoapHttpClientProtocol", "Create__Instance__", "Dispose__Instance__", "")]
	internal sealed class MyWebServices
	{
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		public override bool Equals(object o)
		{
			return base.Equals(RuntimeHelpers.GetObjectValue(o));
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		internal new Type GetType()
		{
			return typeof(MyWebServices);
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		public override string ToString()
		{
			return base.ToString();
		}

		[DebuggerHidden]
		private static T Create__Instance__<T>(T instance) where T : new()
		{
			if (instance == null)
			{
				return new T();
			}
			return instance;
		}

		[DebuggerHidden]
		private void Dispose__Instance__<T>(ref T instance)
		{
			instance = default;
		}

		[DebuggerHidden]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public MyWebServices()
		{
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(false)]
	internal sealed class ThreadSafeObjectProvider<T> where T : new()
	{
		[CompilerGenerated]
		[ThreadStatic]
		private static T m_ThreadStaticValue;

		internal T GetInstance
		{
			[DebuggerHidden]
			get
			{
				if (m_ThreadStaticValue == null)
				{
					m_ThreadStaticValue = new T();
				}
				return m_ThreadStaticValue;
			}
		}

		[DebuggerHidden]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public ThreadSafeObjectProvider()
		{
		}
	}

	private static readonly ThreadSafeObjectProvider<MyComputer> m_ComputerObjectProvider = new ThreadSafeObjectProvider<MyComputer>();

	private static readonly ThreadSafeObjectProvider<MyApplication> m_AppObjectProvider = new ThreadSafeObjectProvider<MyApplication>();

	private static readonly ThreadSafeObjectProvider<User> m_UserObjectProvider = new ThreadSafeObjectProvider<User>();

	private static ThreadSafeObjectProvider<MyForms> m_MyFormsObjectProvider = new ThreadSafeObjectProvider<MyForms>();

	private static readonly ThreadSafeObjectProvider<MyWebServices> m_MyWebServicesObjectProvider = new ThreadSafeObjectProvider<MyWebServices>();

	[HelpKeyword("My.Computer")]
	internal static MyComputer Computer
	{
		[DebuggerHidden]
		get
		{
			return m_ComputerObjectProvider.GetInstance;
		}
	}

	[HelpKeyword("My.Application")]
	internal static MyApplication Application
	{
		[DebuggerHidden]
		get
		{
			return m_AppObjectProvider.GetInstance;
		}
	}

	[HelpKeyword("My.User")]
	internal static User User
	{
		[DebuggerHidden]
		get
		{
			return m_UserObjectProvider.GetInstance;
		}
	}

	[HelpKeyword("My.Forms")]
	internal static MyForms Forms
	{
		[DebuggerHidden]
		get
		{
			return m_MyFormsObjectProvider.GetInstance;
		}
	}

	[HelpKeyword("My.WebServices")]
	internal static MyWebServices WebServices
	{
		[DebuggerHidden]
		get
		{
			return m_MyWebServicesObjectProvider.GetInstance;
		}
	}
}
