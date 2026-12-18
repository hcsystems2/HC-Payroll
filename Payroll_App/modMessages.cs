using System;
using System.Data.SqlClient;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Payroll_App;

[StandardModule]
internal sealed class modMessages
{
	public static byte AddMessage()
	{
		frmMessageYesNo frmMessageYesNo2 = new frmMessageYesNo();
		frmMessageYesNo2.strMessage = "Are you sure you want to add the record?";
		frmMessageYesNo2.ShowDialog();
		byte result = checked((byte)modVariable.intShareMessageReply);
		modVariable.intShareMessageReply = 0;
		return result;
	}

	public static byte ApprovedMessage(string strField)
	{
		frmMessageYesNo frmMessageYesNo2 = new frmMessageYesNo();
		frmMessageYesNo2.strMessage = "Are you sure you want to approve the " + strField + "?";
		frmMessageYesNo2.ShowDialog();
		byte result = checked((byte)modVariable.intShareMessageReply);
		modVariable.intShareMessageReply = 0;
		return result;
	}

	public static byte BackupMessage()
	{
		frmMessageYesNo frmMessageYesNo2 = new frmMessageYesNo();
		frmMessageYesNo2.strMessage = "Are you sure you want to back-up the database?";
		frmMessageYesNo2.ShowDialog();
		byte result = checked((byte)modVariable.intShareMessageReply);
		modVariable.intShareMessageReply = 0;
		return result;
	}

	public static byte ClearLoanMessage()
	{
		frmMessageYesNo frmMessageYesNo2 = new frmMessageYesNo();
		frmMessageYesNo2.strMessage = "Are you sure you want to clear the loan the record?";
		frmMessageYesNo2.ShowDialog();
		byte result = checked((byte)modVariable.intShareMessageReply);
		modVariable.intShareMessageReply = 0;
		return result;
	}

	public static byte FreezeMessage()
	{
		frmMessageYesNo frmMessageYesNo2 = new frmMessageYesNo();
		frmMessageYesNo2.strMessage = "Are you sure you want to freeze the record?";
		frmMessageYesNo2.ShowDialog();
		byte result = checked((byte)modVariable.intShareMessageReply);
		modVariable.intShareMessageReply = 0;
		return result;
	}

	public static byte LeaveMaxMessage()
	{
		frmMessageYesNo frmMessageYesNo2 = new frmMessageYesNo();
		frmMessageYesNo2.strMessage = "Leave will exceed the Annual Leave Entitlement.\nAre you sure you want to continue?";
		frmMessageYesNo2.ShowDialog();
		byte result = checked((byte)modVariable.intShareMessageReply);
		modVariable.intShareMessageReply = 0;
		return result;
	}

	public static byte DeleteMessage()
	{
		frmMessageYesNo frmMessageYesNo2 = new frmMessageYesNo();
		frmMessageYesNo2.strMessage = "Are you sure you want to delete the record?";
		frmMessageYesNo2.ShowDialog();
		byte result = checked((byte)modVariable.intShareMessageReply);
		modVariable.intShareMessageReply = 0;
		return result;
	}

	public static byte LoadMessage(string strField)
	{
		frmMessageYesNo frmMessageYesNo2 = new frmMessageYesNo();
		frmMessageYesNo2.strMessage = "Are you sure you want to load this " + strField + "?";
		frmMessageYesNo2.ShowDialog();
		byte result = checked((byte)modVariable.intShareMessageReply);
		modVariable.intShareMessageReply = 0;
		return result;
	}

	public static byte PostMessage()
	{
		frmMessageYesNo frmMessageYesNo2 = new frmMessageYesNo();
		frmMessageYesNo2.strMessage = "Are you sure you want to post this date?";
		frmMessageYesNo2.ShowDialog();
		byte result = checked((byte)modVariable.intShareMessageReply);
		modVariable.intShareMessageReply = 0;
		return result;
	}

	public static byte RejectMessage(string strField)
	{
		frmMessageYesNo frmMessageYesNo2 = new frmMessageYesNo();
		frmMessageYesNo2.strMessage = "Are you sure you want to reject the " + strField + "?";
		frmMessageYesNo2.ShowDialog();
		byte result = checked((byte)modVariable.intShareMessageReply);
		modVariable.intShareMessageReply = 0;
		return result;
	}

	public static byte RestoreMessage()
	{
		frmMessageYesNo frmMessageYesNo2 = new frmMessageYesNo();
		frmMessageYesNo2.strMessage = "Are you sure you want to restore the database?";
		frmMessageYesNo2.ShowDialog();
		byte result = checked((byte)modVariable.intShareMessageReply);
		modVariable.intShareMessageReply = 0;
		return result;
	}

	public static byte SetMessage()
	{
		frmMessageYesNo frmMessageYesNo2 = new frmMessageYesNo();
		frmMessageYesNo2.strMessage = "Are you sure you want to set the record?";
		frmMessageYesNo2.ShowDialog();
		byte result = checked((byte)modVariable.intShareMessageReply);
		modVariable.intShareMessageReply = 0;
		return result;
	}

	public static byte UpdateMessage()
	{
		frmMessageYesNo frmMessageYesNo2 = new frmMessageYesNo();
		frmMessageYesNo2.strMessage = "Are you sure you want to update the record?";
		frmMessageYesNo2.ShowDialog();
		byte result = checked((byte)modVariable.intShareMessageReply);
		modVariable.intShareMessageReply = 0;
		return result;
	}

	public static byte UnFreezeMessage()
	{
		frmMessageYesNo frmMessageYesNo2 = new frmMessageYesNo();
		frmMessageYesNo2.strMessage = "Are you sure you want to unfreeze the record?";
		frmMessageYesNo2.ShowDialog();
		byte result = checked((byte)modVariable.intShareMessageReply);
		modVariable.intShareMessageReply = 0;
		return result;
	}

	public static byte UnpostMessage()
	{
		frmMessageYesNo frmMessageYesNo2 = new frmMessageYesNo();
		frmMessageYesNo2.strMessage = "Are you sure you want to unpost this date?";
		frmMessageYesNo2.ShowDialog();
		byte result = checked((byte)modVariable.intShareMessageReply);
		modVariable.intShareMessageReply = 0;
		return result;
	}

	public static byte VoidMessage()
	{
		frmMessageYesNo frmMessageYesNo2 = new frmMessageYesNo();
		frmMessageYesNo2.strMessage = "Are you sure you want to vod the record?";
		frmMessageYesNo2.ShowDialog();
		byte result = checked((byte)modVariable.intShareMessageReply);
		modVariable.intShareMessageReply = 0;
		return result;
	}

	public static void BlankError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strField + " field required.";
		frmMessageOK2.ShowDialog();
	}

	public static void BlankItemError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strField + " DETAIL required.";
		frmMessageOK2.ShowDialog();
	}

	public static void CancelUpdateError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = " Record is not  " + strField + ".";
		frmMessageOK2.ShowDialog();
	}

	public static void CharacterError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strField + " field should only have 1-9 and - character.";
		frmMessageOK2.ShowDialog();
	}

	public static void CharacterNumberError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strField + " field should only have 0-9.";
		frmMessageOK2.ShowDialog();
	}

	public static void ChildrenAgeError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strField + " should only be 0-21 year.";
		frmMessageOK2.ShowDialog();
	}

	public static void DateError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strField + ": Date should not be later than Today (" + Strings.Format(DateAndTime.Now, "MM/dd/yyyy") + ").";
		frmMessageOK2.ShowDialog();
	}

	public static void DateEarlyError(string strField1, string strField2)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strField1 + " should be earlier than or same as " + strField2 + ".";
		frmMessageOK2.ShowDialog();
	}

	public static void DateLaterError(string strField1, string strField2)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strField1 + " should be later than or same as " + strField2 + ".";
		frmMessageOK2.ShowDialog();
	}

	public static void DateOverlapError(string strField, string strFrom, string strTo)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strField + " overlap Date Range [" + strFrom + "-" + strTo + "].";
		frmMessageOK2.ShowDialog();
	}

	public static void DayError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strField + " should be [1-31] only.";
		frmMessageOK2.ShowDialog();
	}

	public static void DayInMonthError(string strField, string strField2, string strField3)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strField + " only have " + strField2 + " days. Recheck " + strField3;
		frmMessageOK2.ShowDialog();
	}

	public static void DeMinimisMissingError()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = "De Minimis Benefit Detail is missing an entry for support to Employment History.";
		frmMessageOK2.ShowDialog();
	}

	public static void DeMinimisOutofRangeError()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = "De Minimis Benefit Detail has a date not within the range of Employment History.";
		frmMessageOK2.ShowDialog();
	}

	public static void DeMinimisUnusuedLeaveError(string strField, string strField2)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = "De Minimis Benefit Unused Leave should be only " + strField2 + " days in a calendar year. This will make it " + strField + " days.";
		frmMessageOK2.ShowDialog();
	}

	public static void AttendanceDayError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strField + " should only be [0-31].";
		frmMessageOK2.ShowDialog();
	}

	public static void EmployedNotError(string strField, string strField2)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strField + " is not employed on " + strField2 + ".";
		frmMessageOK2.ShowDialog();
	}

	public static void EmploymentStartMonthError(string strField, string strType, string strTo, string strDateType)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = "Start Date: [" + strField + "] cannot be within the same month as " + strType + " " + strDateType + " Date: [" + strTo + "].";
		frmMessageOK2.ShowDialog();
	}

	public static void ExistError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strField + " already exists.";
		frmMessageOK2.ShowDialog();
	}

	public static void ExtensionError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = "File must be a " + strField + " File (" + strField + ") format.";
		frmMessageOK2.ShowDialog();
	}

	public static void FormatError(string strField, string strFormat)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strField + strFormat;
		frmMessageOK2.ShowDialog();
	}

	public static void FractionalQuantityError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = "This field cannot have fractional quantity.\n" + strField + " should be a whole number.";
		frmMessageOK2.ShowDialog();
	}

	public static void FileExistError()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = "File already exists.";
		frmMessageOK2.ShowDialog();
	}

	public static void FileExistFolderError()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = "The folder path should not have a file name.";
		frmMessageOK2.ShowDialog();
	}

	public static void FileNotExistError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strField + " does not exist.";
		frmMessageOK2.ShowDialog();
	}

	public static void FileSizeError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strField + " file size should only be 1MB or less.";
		frmMessageOK2.ShowDialog();
	}

	public static void FileTypeError(string strName, string strFileType)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strName + " is not " + strFileType + " format.";
		frmMessageOK2.ShowDialog();
	}

	public static void FractionalError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strField + " should be a whole number.";
		frmMessageOK2.ShowDialog();
	}

	public static void GreaterError(string strField1, string strField2)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strField1 + " should be greater than " + strField2 + ".";
		frmMessageOK2.ShowDialog();
	}

	public static void HourAttendanceError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		decimal num = 0m;
		num = new decimal(modFunctions.GetCompanyHour());
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strField + " is greater than " + Conversions.ToString(num) + "\nMaximum hour of the Company in a day is " + Conversions.ToString(num) + ".";
		frmMessageOK2.ShowDialog();
	}

	public static void HourError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strField + " should be [0.01 - 24] hours only.";
		frmMessageOK2.ShowDialog();
	}

	public static void HourLeaveAttendanceError(DateTime datLeaveDate)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = "Leave hour on " + Strings.Format(datLeaveDate, "MM/dd/yyyy") + " is less than declared absent in attendance.";
		frmMessageOK2.ShowDialog();
	}

	public static void ItemInError()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = "Item already in.";
		frmMessageOK2.ShowDialog();
	}

	public static void ItemInError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = "Item [" + strField + "] already in.";
		frmMessageOK2.ShowDialog();
	}

	public static void IssuedError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strField + " is already in issued.";
		frmMessageOK2.ShowDialog();
	}

	public static void LeaveDayError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strField + " should be [1-365] days only.";
		frmMessageOK2.ShowDialog();
	}

	public static void LessEqualError(string strField1, string strField2)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strField1 + " should be less than or equal to " + strField2 + ".";
		frmMessageOK2.ShowDialog();
	}

	public static void LoanMissingError()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = "Company Loan has entry that is not supported by Employment History.";
		frmMessageOK2.ShowDialog();
	}

	public static void MinuteError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strField + " should be [0.01 - 1440] minutes only.";
		frmMessageOK2.ShowDialog();
	}

	public static void NegativeError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strField + " should be a positive value.";
		frmMessageOK2.ShowDialog();
	}

	public static void NightDifferentialError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strField + " should be [0.01 - 8] hours only.";
		frmMessageOK2.ShowDialog();
	}

	public static void NotExistError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strField + " does not exist.";
		frmMessageOK2.ShowDialog();
	}

	public static void NoSelectedError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strField + " should have 1 selected.";
		frmMessageOK2.ShowDialog();
	}

	public static void NumericError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strField + " should be numeric.";
		frmMessageOK2.ShowDialog();
	}

	public static void OvertimeError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strField + " should be [0.01 - 16] hours only.";
		frmMessageOK2.ShowDialog();
	}

	public static void PasswordError()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = "Password does not match.";
		frmMessageOK2.ShowDialog();
	}

	public static void PathNotExistError(string strPath)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strPath + " does not exist.";
		frmMessageOK2.ShowDialog();
	}

	public static void PayrollDoesExistError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = "Payroll: " + strField + " has not been created for this employee.";
		frmMessageOK2.ShowDialog();
	}

	public static void PayrollExistError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = "Payroll Date: " + strField + " has not been created for this employee.";
		frmMessageOK2.ShowDialog();
	}

	public static void PayrollExistSomeError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = "Some Payroll Date: " + strField + " has not been created for this employee.";
		frmMessageOK2.ShowDialog();
	}

	public static void PayrollPostingDecemberError()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = " This is the end of year period. January to November should be post first.";
		frmMessageOK2.ShowDialog();
	}

	public static void PayrollPostingDecemberExistError()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = "Calendar Year [December] is already posted. This period cannot be unpost.";
		frmMessageOK2.ShowDialog();
	}

	public static void PayrollOutofRangeError(string strStatus)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strStatus + " Payroll has a date not within the range of Employment History.";
		frmMessageOK2.ShowDialog();
	}

	public static void PayslipAccessError(string strField)
	{
		frmMessageLongOK frmMessageLongOK2 = new frmMessageLongOK();
		frmMessageLongOK2.strType = "Error";
		frmMessageLongOK2.strMessage = "Payslip has employee not in " + strField + " Department. This transaction cannot be edit or view.";
		frmMessageLongOK2.ShowDialog();
	}

	public static void PayslipError(string strField, string strField2)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = "Employee : " + strField + " in already in PaySlip No. " + strField2;
		frmMessageOK2.ShowDialog();
	}

	public static void PayslipExistError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = "Date : " + strField + " is already issued a payslip for this employee.";
		frmMessageOK2.ShowDialog();
	}

	public static void PayslipExistEmployeeError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = "Employee : " + strField + " already issued a payslip.";
		frmMessageOK2.ShowDialog();
	}

	public static void PayslipRangeError()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = "Payslip Date Range cannot be more than 31 days.";
		frmMessageOK2.ShowDialog();
	}

	public static void PayslipRangeOtherError()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = "Payslip Date Range cannot be more than 1 year.";
		frmMessageOK2.ShowDialog();
	}

	public static void PercentError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strField + " should be 1% to 100% only.";
		frmMessageOK2.ShowDialog();
	}

	public static void PostError(DateTime datDate)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = Strings.Format(datDate, "MMMM dd, yyyy") + " already been issued a transaction post.";
		frmMessageOK2.ShowDialog();
	}

	public static void PostStyle2Error(DateTime datDate)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = Strings.Format(datDate, "MMMM, yyyy") + " already been issued a transaction post.";
		frmMessageOK2.ShowDialog();
	}

	public static void PostPeriodError(DateTime datDate)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = Strings.Format(datDate, "MMMM, yyyy") + " already been issued a payroll post.";
		frmMessageOK2.ShowDialog();
	}

	public static void PositionMissingError()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = "Position Detail is missing an entry for support to Employment History.";
		frmMessageOK2.ShowDialog();
	}

	public static void RateTypeError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT period_schedule, period_other_day FROM Company_Policy WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		string left;
		int num;
		int num2 = default;
		if (sqlDataReader.Read())
		{
			left = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0)));
			num = Conversions.ToInteger(sqlDataReader.GetValue(1));
			num2 = checked((num <= 15) ? (num + 15) : (num - 15));
		}
		else
		{
			left = "R";
			num = 0;
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		if (Operators.CompareString(left, "R", TextCompare: false) == 0)
		{
			frmMessageOK2.strType = "Error";
			frmMessageOK2.strMessage = " Monthly Rate is not possible for [" + strField + "]. It should only be 1st day or 16th day of the period month if the previous rate type is [Daily].";
			frmMessageOK2.ShowDialog();
			return;
		}
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = " Monthly Rate is not possible for [" + strField + "]. It should only be " + Conversions.ToString(num) + " day or " + Conversions.ToString(num2) + " day of the period month if the previous rate type is [Daily].";
		frmMessageOK2.ShowDialog();
	}

	public static void RateTypeStyle2Error(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT period_schedule, period_other_day FROM Company_Policy WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		string left;
		int num;
		int num2 = default;
		if (sqlDataReader.Read())
		{
			left = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0)));
			num = Conversions.ToInteger(sqlDataReader.GetValue(1));
			num2 = checked((num <= 15) ? (num + 15) : (num - 15));
		}
		else
		{
			left = "R";
			num = 0;
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		if (Operators.CompareString(left, "R", TextCompare: false) == 0)
		{
			frmMessageOK2.strType = "Error";
			frmMessageOK2.strMessage = " Monthly Rate is not possible for [" + strField + "]. It should only be 1st day or 16th day of the period month if this is the first salary rate.";
			frmMessageOK2.ShowDialog();
			return;
		}
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = " Monthly Rate is not possible for [" + strField + "]. It should only be " + Conversions.ToString(num) + " day or " + Conversions.ToString(num2) + " day of the period month if this is the first salary rate.";
		frmMessageOK2.ShowDialog();
	}

	public static void RateUsedError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strField + " is already in used for this particular date.";
		frmMessageOK2.ShowDialog();
	}

	public static void SalaryError()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = "Blank salary detail.\nPlease contact your programmer.";
		frmMessageOK2.ShowDialog();
	}

	public static void SalaryRateMissingError()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = "Salary Detail is missing an entry for support to Employment History.";
		frmMessageOK2.ShowDialog();
	}

	public static void SalaryRateOutofRangeError()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = "Salary Detail has a date not within the range of Employment History.";
		frmMessageOK2.ShowDialog();
	}

	public static void SalaryRateExistError()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = "Salary Rate for that date already exist.";
		frmMessageOK2.ShowDialog();
	}

	public static void SameValueError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strField + " have the same value.";
		frmMessageOK2.ShowDialog();
	}

	public static void TaxPeriodNumberError()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = "Payslip cannot have 2 Withholding Tax Computing Day.";
		frmMessageOK2.ShowDialog();
	}

	public static void TaxStatusMissingError()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = "Tax Status Detail is missing an entry for support to Employment History.";
		frmMessageOK2.ShowDialog();
	}

	public static void TaxStatusOutofRangeError()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = "Tax Status Detail has a date not within the range of Employment History.";
		frmMessageOK2.ShowDialog();
	}

	public static void TripError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strField + " should be [0.01 - 10] trip only.";
		frmMessageOK2.ShowDialog();
	}

	public static void RangeReturnError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = "The RANGE values should be return first to the " + strField + " TABLE.";
		frmMessageOK2.ShowDialog();
	}

	public static void ReportError()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = "Report Error\nPlease contact your programmer.";
		frmMessageOK2.ShowDialog();
	}

	public static void VariableError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strField;
		frmMessageOK2.ShowDialog();
	}

	public static void ZeroError(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Error";
		frmMessageOK2.strMessage = strField + " should be greater than 0.";
		frmMessageOK2.ShowDialog();
	}

	public static void AnnualEntitlementInfo(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Info";
		frmMessageOK2.strMessage = strField + "Leave balance will be fully consumed.";
		frmMessageOK2.ShowDialog();
	}

	public static void AnnualEntitlementInfo2(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Info";
		frmMessageOK2.strMessage = strField + "Leave balance already consumed.";
		frmMessageOK2.ShowDialog();
	}

	public static void AccessInfo()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Info";
		frmMessageOK2.strMessage = "ACCESS DENIED!";
		frmMessageOK2.ShowDialog();
	}

	public static void BlankInfo(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Info";
		frmMessageOK2.strMessage = strField + " field is blank.";
		frmMessageOK2.ShowDialog();
	}

	public static void DoneAddInfo()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Info";
		frmMessageOK2.strMessage = "Record has been added.";
		frmMessageOK2.ShowDialog();
	}

	public static void DoneApprovedInfo()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Info";
		frmMessageOK2.strMessage = "Record has been approved.";
		frmMessageOK2.ShowDialog();
	}

	public static void DoneBackupInfo()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Info";
		frmMessageOK2.strMessage = "Database has been back-up successfully.";
		frmMessageOK2.ShowDialog();
	}

	public static void DoneDeleteInfo()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Info";
		frmMessageOK2.strMessage = "Record has been deleted.";
		frmMessageOK2.ShowDialog();
	}

	public static void DoneFileInfo()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Info";
		frmMessageOK2.strMessage = "File has been created.";
		frmMessageOK2.ShowDialog();
	}

	public static void DoneFreezeInfo()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Info";
		frmMessageOK2.strMessage = "Record has been freezed.";
		frmMessageOK2.ShowDialog();
	}

	public static void DoneLoadInfo(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Info";
		frmMessageOK2.strMessage = strField + " has been automatic entered.";
		frmMessageOK2.ShowDialog();
	}

	public static void DonePostInfo()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Info";
		frmMessageOK2.strMessage = "Record has been posted.";
		frmMessageOK2.ShowDialog();
	}

	public static void DoneRejectedInfo()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Info";
		frmMessageOK2.strMessage = "Transaction has been rejected.";
		frmMessageOK2.ShowDialog();
	}

	public static void DoneRemoveInfo(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Info";
		frmMessageOK2.strMessage = strField + " has been automatic removed.";
		frmMessageOK2.ShowDialog();
	}

	public static void DoneRestoreInfo()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Info";
		frmMessageOK2.strMessage = "Database has been restored successfully.\nApplication will close after this.";
		frmMessageOK2.ShowDialog();
	}

	public static void DoneSetInfo()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Info";
		frmMessageOK2.strMessage = "Record has been set.";
		frmMessageOK2.ShowDialog();
	}

	public static void DoneUnfreezeInfo()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Info";
		frmMessageOK2.strMessage = "Record has been unfreezed.";
		frmMessageOK2.ShowDialog();
	}

	public static void DoneUpdateInfo()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Info";
		frmMessageOK2.strMessage = "Record has been changed.";
		frmMessageOK2.ShowDialog();
	}

	public static void DoneUnpostInfo()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Info";
		frmMessageOK2.strMessage = "Record has been unposted.";
		frmMessageOK2.ShowDialog();
	}

	public static void DoneVoidInfo()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Info";
		frmMessageOK2.strMessage = "Record has been voided.";
		frmMessageOK2.ShowDialog();
	}

	public static void IssuedItemInfo()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Info";
		frmMessageOK2.strMessage = "Issue Item cannot have more than 18 item.";
		frmMessageOK2.ShowDialog();
	}

	public static void FreezeInfo()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Info";
		frmMessageOK2.strMessage = "Employee has been freezed. Get approval to unlock it.";
		frmMessageOK2.ShowDialog();
	}

	public static void LoanClearInfo()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Info";
		frmMessageOK2.strMessage = "Loan has been cleared.";
		frmMessageOK2.ShowDialog();
	}

	public static void LoanWarningInfo()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Info";
		frmMessageOK2.strMessage = "February has fewer days. Recheck your weekly loan. It must be 4 times.";
		frmMessageOK2.ShowDialog();
	}

	public static void LogOutInfo()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Info";
		frmMessageOK2.strMessage = "The change in access right will take effect after logging out.";
		frmMessageOK2.ShowDialog();
	}

	public static void PreviewPayslipInfo()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Info";
		frmMessageOK2.strMessage = "Data should be added/updated first.";
		frmMessageOK2.ShowDialog();
	}

	public static void NoRecordInfo()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Info";
		frmMessageOK2.strMessage = "Search record not found.";
		frmMessageOK2.ShowDialog();
	}

	public static void NoSelectedRecordInfo()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Info";
		frmMessageOK2.strMessage = "There is no selected record.";
		frmMessageOK2.ShowDialog();
	}

	public static void SetTableInfo(string strField)
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Info";
		frmMessageOK2.strMessage = strField + " must be set first.";
		frmMessageOK2.ShowDialog();
	}

	public static void BackupWarningInfo()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Info";
		frmMessageOK2.strMessage = "WARNING !\n\nBackuping database will start. Do not shut down the computer.";
		frmMessageOK2.ShowDialog();
	}

	public static void RestoreWarningInfo()
	{
		frmMessageOK frmMessageOK2 = new frmMessageOK();
		frmMessageOK2.strType = "Info";
		frmMessageOK2.strMessage = "WARNING !\n\nRestoring database will start. Do not shut down the computer.";
		frmMessageOK2.ShowDialog();
	}
}
