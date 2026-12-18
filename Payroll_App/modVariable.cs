using System;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Payroll_App;

[StandardModule]
internal sealed class modVariable
{
	public static string[] strShareColumnName = new string[32]
	{
		"oo", "ord", "osh", "orh", "oshrd", "orhrd", "odh", "odhrd", "oto", "otrd",
		"otsh", "otrh", "otshrd", "otrhrd", "otdh", "otdhrd", "ndo", "ndrd", "ndsh", "ndrh",
		"ndshrd", "ndrhrd", "nddh", "nddhrd", "ndoto", "ndotrd", "ndotsh", "ndotrh", "ndotshrd", "ndotrhrd",
		"ndotdh", "ndotdhrd"
	};

	public static string[] strShareRateName = new string[32]
	{
		"Ordinary", "Rest Day", "Special Holiday", "Regular Holiday", "Special Holiday Rest Day", "Regular Holiday Rest Day", "Double Holiday", "Double Holiday Rest Day", "OT", "OT Rest Day",
		"OT Special Holiday", "OT Regular Holiday", "OT Special Holiday Rest Day", "OT Regular Holiday Rest Day", "OT Double Holiday", "OT Double Holiday Rest Day", "ND", "ND Rest Day", "ND Special Holiday", "ND Regular Holiday",
		"ND Special Holiday Rest Day", "ND Regular Holiday Rest Day", "ND Double Holiday", "ND Double Holiday Rest Day", "ND OT", "ND OT Rest Day", "ND OT Special Holiday", "ND OT Regular Holiday", "ND OT Special Holiday Rest Day", "ND OT Regular Holiday Rest Day",
		"ND OT Double Holiday", "ND OT Double Holiday Rest Day"
	};

	public const int csUnitWorkHour = 8;

	public const int csRateTypeOrdinary = 1;

	public const int csRateTypeRestDay = 2;

	public const int csRateTypeSpecialHoliday = 3;

	public const int csRateTypeRegularHoliday = 4;

	public const int csRateTypeDoubleHoliday = 7;

	public const int csRateTypeRegularSpecialHoliday = 33;

	public const int csRateTypeNDRegularHoliday = 20;

	public const int csRateTypeNDDoubleHoliday = 23;

	public const int csRateTypeNDRegularSpecialHoliday = 37;

	public const int csRateTypeRegularHolidayRestDay = 6;

	public const int csRateTypeDoubleHolidayRestDay = 8;

	public const int csRateTypeRegularSpecialHolidayRestDay = 34;

	public const int csRateTypeOT = 9;

	public const int csRateTypeND = 17;

	public const int csRateTypeNDOT = 25;

	public const int csHourInADay = 24;

	public const int csOTHourInADay = 16;

	public const int csNDHourInADay = 8;

	public const int csCOLARate1 = 1;

	public const int csCOLARate2 = 2;

	public const int csPAGIBIGCODE = 1;

	public const int csPHILHEALTHCODE = 2;

	public const int csSSSCODE = 3;

	public const int csWITHHELDTAXCODE = 4;

	public const int csVacationLeaveCode = 1;

	public const int csSILConditionDays = 365;

	public const int csSalaryAdjustmentStart = 11;

	public const int csOtherFormCompensationStart = 6;

	public const int csBenefitStart = 11;

	public const int csOtherFormProfitSharing = 1;

	public const int csOtherFormCommission = 2;

	public const int csOtherFormDirectorFee = 3;

	public const int csSalaryAdjustmentAdvanceWeekly = 1;

	public const int csSalaryAdjustmentAdvanceSemi = 2;

	public const int csSalaryAdjustmentIncludeBasicSalary = 3;

	public const int csSalaryAdjustmentIncludeBasicSalaryMWE = 4;

	public const int csSalaryAdjustmentAdvance13thMonth = 5;

	public const int csSalaryAdjustmentIncludeOT = 6;

	public const int csSalaryAdjustmentIncludeOTMWE = 7;

	public const int csSalaryAdjustmentAdvanceContribution = 8;

	public const int csSalaryAdjustmentAdvanceContributionBalik = 9;

	public const int csAdjustmentMinus13thMonth = 1;

	public const int csAdjustmentMinusTax = 2;

	public const string csZeroExemption = "Zero Exemption";

	public static string strExcelFolderPath = Application.StartupPath + "\\Excel\\";

	public static string strShareSearchCodeNumber;

	public static string strShareSearchEmployeeCodeNumber;

	public static string strShareSearchEmployeeDepartmentCode;

	public static int intShareMessageReply;

	public static string strShareEmpRegion;

	public static int intShareEmpDepartmentCode;

	public static string strShareEmpDepartmentName;

	public static string strShareEmpCompanyPosition;

	public static int intShareEmpGroupCode;

	public static string strShareEmpGroupName;

	public static string strShareEmpStatus;

	public static bool blnShareEmpSalaryEdit;

	public static int intShareRowIndex;

	public static bool blnSharePayslipEditor;

	public static int intSharePayslipEditorRowIndex;

	public static string strSharePayslipReferenceNo;

	public static string strSharePayslipBank;

	public static DateTime datSharePayslipReferenceDate;

	public static DateTime datShareDayRecordBenefitInsertDateRangeStart;

	public static DateTime datShareDayRecordBenefitInsertDateRangeEnd;

	public static bool blnShareDayRecordBenefitInsertDateRangeClick;

	public static string strPrimaryDatabase;

	public static string strPrimary;

	public static bool blnShareFirstPasswordClose;

	public static string strSystemMachine = "Server-Admin-PC";

	public static string strMasterConnection;

	public static string strConnection;

	public static string strShareCurrentEmployee;

	public static string strShareUserAccessAllDepartment;

	public static string strShareUserAccessDepartmentCode;

	public static string strShareUserAccessDepartmentName;

	public static string strShareCurrentPosition;

	public static string strShareFindMemo;

	public static string strShareCompanyConnectionName;

	public static string strShareCompanyName;

	public static string strCurrentMachine;

	public static string strShareOverwriteAccess;

	public static string strShareFormAccess;

	public static string strMode;
}
