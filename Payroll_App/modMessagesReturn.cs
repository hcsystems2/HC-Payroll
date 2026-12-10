using System;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Payroll_App;

[StandardModule]
internal sealed class modMessagesReturn
{
	public static void CallMessageLongOK(string strMessage)
	{
		frmMessageLongOK frmMessageLongOK2 = new frmMessageLongOK();
		frmMessageLongOK2.strType = "Error";
		frmMessageLongOK2.strMessage = strMessage;
		frmMessageLongOK2.ShowDialog();
	}

	public static void CallMessageLongOKInfo(string strMessage)
	{
		frmMessageLongOK frmMessageLongOK2 = new frmMessageLongOK();
		frmMessageLongOK2.strType = "";
		frmMessageLongOK2.strMessage = strMessage;
		frmMessageLongOK2.ShowDialog();
	}

	public static string EmployedNotError(string strField, string strField2)
	{
		return strField + " is not employed on " + strField2 + ".\n";
	}

	public static string ExistError(string strField)
	{
		return strField + " already exists.\n";
	}

	public static string HourError(string strField)
	{
		return strField + " should be [0.01 - 24] hours only.\n";
	}

	public static string HourLeaveAttendanceError(DateTime datLeaveDate)
	{
		return "Leave hour on " + Strings.Format(datLeaveDate, "MM/dd/yyyy") + " is less than declared absent in attendance.\n";
	}

	public static string ItemInError(string strField)
	{
		return "Item [" + strField + "] already in.\n";
	}

	public static string NightDifferentialError(string strField)
	{
		return strField + " should be [0.01 - 8] hours only.\n";
	}

	public static string NotExistError(string strField)
	{
		return strField + " does not exists.\n";
	}

	public static string OvertimeError(string strField)
	{
		return strField + " should be [0.01 - 16] hours only.\n";
	}

	public static string PayslipExistError(string strField)
	{
		return "Date : " + strField + " is already issued a payslip for this employee.\n";
	}
}
