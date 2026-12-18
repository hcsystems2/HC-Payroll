using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Payroll_App;

[StandardModule]
internal sealed class modValidation
{
	public static void Not123(string strFieldName, ref bool blnPass, TextBox o)
	{
		Regex regex = new Regex("^[1-9-,]");
		if (o.Text.Length == 0)
		{
			blnPass = false;
			modMessages.BlankError(strFieldName);
			o.Focus();
		}
		else if (!regex.IsMatch(o.Text))
		{
			modMessages.CharacterError(strFieldName);
			blnPass = false;
			o.Focus();
		}
	}

	public static void Not1230(string strFieldName, ref bool blnPass, TextBox o)
	{
		Regex regex = new Regex("^[0-9]*$");
		if (o.Text.Length == 0)
		{
			blnPass = false;
			modMessages.BlankError(strFieldName);
			o.Focus();
		}
		else if (!regex.IsMatch(o.Text))
		{
			modMessages.CharacterNumberError(strFieldName);
			blnPass = false;
			o.Focus();
		}
	}

	public static void NotAttendanceDayOK(string strFieldName, ref bool blnPass, ref TextBox o, bool blnRequired, bool blnFraction)
	{
		if (blnRequired && o.Text.Length == 0)
		{
			blnPass = false;
			modMessages.BlankError(strFieldName);
			o.Focus();
		}
		if (o.Text.Length > 0)
		{
			if (!Versioned.IsNumeric(o.Text))
			{
				modMessages.NumericError(strFieldName);
				blnPass = false;
				o.Focus();
			}
			else if (decimal.Compare(Conversions.ToDecimal(o.Text), 0m) < 0)
			{
				modMessages.NegativeError(strFieldName);
				blnPass = false;
				o.Focus();
			}
			else if (!blnFraction & (Conversions.ToDouble(o.Text) % 1.0 > 0.0))
			{
				modMessages.FractionalError(strFieldName);
				blnPass = false;
				o.Focus();
			}
			else if (decimal.Compare(Conversions.ToDecimal(o.Text), 31m) > 0)
			{
				modMessages.DayError(strFieldName);
				blnPass = false;
				o.Focus();
			}
		}
	}

	public static void NotBlank(string strFieldName, ref bool blnPass, ref TextBox o)
	{
		if (o.Text.Length == 0)
		{
			blnPass = false;
			modMessages.BlankError(strFieldName);
			o.Focus();
		}
	}

	public static void NotDateRange(string strFieldName, string strFieldName2, ref bool blnPass, ref DateTimePicker o, ref DateTimePicker p)
	{
		DateTime t = Conversions.ToDate(Strings.Format(o.Value, "MM/dd/yyyy"));
		DateTime t2 = Conversions.ToDate(Strings.Format(p.Value, "MM/dd/yyyy"));
		if (DateTime.Compare(t, t2) > 0)
		{
			modMessages.DateLaterError(strFieldName, strFieldName2);
			blnPass = false;
			o.Focus();
		}
	}

	public static void NotDateRange(string strFieldName, string strFieldName2, ref bool blnPass, ref DateTime o, ref DateTime p)
	{
		if (DateTime.Compare(o, p) > 0)
		{
			modMessages.DateLaterError(strFieldName, strFieldName2);
			blnPass = false;
		}
	}

	public static void NotDateLater(string strFieldName, ref bool blnPass, ref DateTimePicker o)
	{
		if (DateTime.Compare(o.Value, DateTime.Today.AddDays(1.0)) >= 0)
		{
			blnPass = false;
			modMessages.DateError(strFieldName);
			o.Focus();
		}
	}

	public static void NotDateLater2(string strFieldName, string strFieldName2, ref bool blnPass, ref DateTimePicker o, ref DateTimePicker j)
	{
		if (DateTime.Compare(Conversions.ToDate(Strings.Format(o.Value, "MM/dd/yyyy")), Conversions.ToDate(Strings.Format(j.Value, "MM/dd/yyyy"))) > 0)
		{
			blnPass = false;
			modMessages.DateLaterError(strFieldName2, strFieldName);
			o.Focus();
		}
	}

	public static void NotDayRange(string strFieldName, ref bool blnPass, TextBox o)
	{
		if (o.Text.Length == 0)
		{
			blnPass = false;
			modMessages.BlankError(strFieldName);
			o.Focus();
		}
		else if (o.Text.Length > 0)
		{
			if (!Versioned.IsNumeric(o.Text))
			{
				modMessages.NumericError(strFieldName);
				blnPass = false;
				o.Focus();
			}
			else if (decimal.Compare(Conversions.ToDecimal(o.Text), 0m) < 0)
			{
				modMessages.NegativeError(strFieldName);
				blnPass = false;
				o.Focus();
			}
			else if (Conversions.ToDouble(o.Text) % 1.0 > 0.0)
			{
				modMessages.FractionalError(strFieldName);
				blnPass = false;
				o.Focus();
			}
			else if ((Conversions.ToInteger(o.Text) < 1) | (Conversions.ToInteger(o.Text) > 31))
			{
				modMessages.DayError(strFieldName);
				blnPass = false;
				o.Focus();
			}
		}
	}

	public static void NotEmployeeNumber(string strFieldName, ref bool blnPass, TextBox o)
	{
		if (!Versioned.IsNumeric(o.Text))
		{
			modMessages.AccessInfo();
			blnPass = false;
			o.Focus();
		}
	}

	public static void NotFractionalNumber(string strFieldName, ref bool blnPass, ref TextBox o, bool blnRequired, bool blnFraction)
	{
		if (blnRequired && o.Text.Length == 0)
		{
			blnPass = false;
			modMessages.BlankError(strFieldName);
			o.Focus();
		}
		if (o.Text.Length > 0)
		{
			if (!Versioned.IsNumeric(o.Text))
			{
				modMessages.NumericError(strFieldName);
				blnPass = false;
				o.Focus();
			}
			else if (decimal.Compare(Conversions.ToDecimal(o.Text), 0m) == 0)
			{
				modMessages.ZeroError(strFieldName);
				blnPass = false;
				o.Focus();
			}
			else if (decimal.Compare(Conversions.ToDecimal(o.Text), 0m) < 0)
			{
				modMessages.NegativeError(strFieldName);
				blnPass = false;
				o.Focus();
			}
			else if (!blnFraction & (Conversions.ToDouble(o.Text) % 1.0 > 0.0))
			{
				modMessages.FractionalQuantityError(strFieldName);
				blnPass = false;
				o.Focus();
			}
		}
	}

	public static void NotHourRange(string strFieldName, ref bool blnPass, TextBox o, bool blnRequired)
	{
		if (blnRequired && o.Text.Length == 0)
		{
			blnPass = false;
			modMessages.BlankError(strFieldName);
			o.Focus();
		}
		if (o.Text.Length > 0)
		{
			if (!Versioned.IsNumeric(o.Text))
			{
				modMessages.NumericError(strFieldName);
				blnPass = false;
				o.Focus();
			}
			else if (decimal.Compare(Conversions.ToDecimal(o.Text), 0m) < 0)
			{
				modMessages.NegativeError(strFieldName);
				blnPass = false;
				o.Focus();
			}
			else if ((Conversions.ToInteger(o.Text) < 0) | (Conversions.ToInteger(o.Text) > 24))
			{
				modMessages.HourError(strFieldName);
				blnPass = false;
				o.Focus();
			}
		}
	}

	public static void NotMinuteRange(string strFieldName, ref bool blnPass, TextBox o, bool blnRequired)
	{
		if (blnRequired && o.Text.Length == 0)
		{
			blnPass = false;
			modMessages.BlankError(strFieldName);
			o.Focus();
		}
		if (o.Text.Length > 0)
		{
			if (!Versioned.IsNumeric(o.Text))
			{
				modMessages.NumericError(strFieldName);
				blnPass = false;
				o.Focus();
			}
			else if (decimal.Compare(Conversions.ToDecimal(o.Text), 0m) < 0)
			{
				modMessages.NegativeError(strFieldName);
				blnPass = false;
				o.Focus();
			}
			else if ((Conversions.ToInteger(o.Text) < 0) | (Conversions.ToInteger(o.Text) > 1440))
			{
				modMessages.MinuteError(strFieldName);
				blnPass = false;
				o.Focus();
			}
		}
	}

	public static void NotNumber(string strFieldName, ref bool blnPass, ref TextBox o, bool blnRequired)
	{
		if (blnRequired && o.Text.Length == 0)
		{
			blnPass = false;
			modMessages.BlankError(strFieldName);
			o.Focus();
		}
		if (o.Text.Length > 0)
		{
			if (!Versioned.IsNumeric(o.Text))
			{
				modMessages.NumericError(strFieldName);
				blnPass = false;
				o.Focus();
			}
			else if (decimal.Compare(Conversions.ToDecimal(o.Text), 0m) == 0)
			{
				modMessages.ZeroError(strFieldName);
				blnPass = false;
				o.Focus();
			}
			else if (decimal.Compare(Conversions.ToDecimal(o.Text), 0m) < 0)
			{
				modMessages.NegativeError(strFieldName);
				blnPass = false;
				o.Focus();
			}
		}
	}

	public static void NotNumberNegativeOK(string strFieldName, ref bool blnPass, ref TextBox o, bool blnRequired)
	{
		if (blnRequired && o.Text.Length == 0)
		{
			blnPass = false;
			modMessages.BlankError(strFieldName);
			o.Focus();
		}
		if (o.Text.Length > 0)
		{
			if (!Versioned.IsNumeric(o.Text))
			{
				modMessages.NumericError(strFieldName);
				blnPass = false;
				o.Focus();
			}
			else if (decimal.Compare(Conversions.ToDecimal(o.Text), 0m) == 0)
			{
				modMessages.ZeroError(strFieldName);
				blnPass = false;
				o.Focus();
			}
		}
	}

	public static void NotNumberZeroOK(string strFieldName, ref bool blnPass, ref TextBox o, bool blnRequired, bool blnFraction)
	{
		if (blnRequired && o.Text.Length == 0)
		{
			blnPass = false;
			modMessages.BlankError(strFieldName);
			o.Focus();
		}
		if (o.Text.Length > 0)
		{
			if (!Versioned.IsNumeric(o.Text))
			{
				modMessages.NumericError(strFieldName);
				blnPass = false;
				o.Focus();
			}
			else if (decimal.Compare(Conversions.ToDecimal(o.Text), 0m) < 0)
			{
				modMessages.NegativeError(strFieldName);
				blnPass = false;
				o.Focus();
			}
			else if (!blnFraction & (Conversions.ToDouble(o.Text) % 1.0 > 0.0))
			{
				modMessages.FractionalError(strFieldName);
				blnPass = false;
				o.Focus();
			}
		}
	}

	public static void NotNumberZeroNegativeOK(string strFieldName, ref bool blnPass, ref TextBox o, bool blnRequired, bool blnFraction)
	{
		if (blnRequired && o.Text.Length == 0)
		{
			blnPass = false;
			modMessages.BlankError(strFieldName);
			o.Focus();
		}
		if (o.Text.Length > 0)
		{
			if (!Versioned.IsNumeric(o.Text))
			{
				modMessages.NumericError(strFieldName);
				blnPass = false;
				o.Focus();
			}
			else if (!blnFraction & (Conversions.ToDouble(o.Text) % 1.0 > 0.0))
			{
				modMessages.FractionalError(strFieldName);
				blnPass = false;
				o.Focus();
			}
		}
	}

	public static void NotPercent(string strFieldName, ref bool blnPass, ref TextBox o, bool blnRequired, bool blnFraction)
	{
		if (blnRequired && o.Text.Length == 0)
		{
			blnPass = false;
			modMessages.BlankError(strFieldName);
			o.Focus();
		}
		if (o.Text.Length > 0)
		{
			if (!Versioned.IsNumeric(o.Text))
			{
				modMessages.NumericError(strFieldName);
				blnPass = false;
				o.Focus();
			}
			else if (decimal.Compare(Conversions.ToDecimal(o.Text), 0m) < 0)
			{
				modMessages.NegativeError(strFieldName);
				blnPass = false;
				o.Focus();
			}
			else if (!blnFraction & (Conversions.ToDouble(o.Text) % 1.0 > 0.0))
			{
				modMessages.FractionalError(strFieldName);
				blnPass = false;
				o.Focus();
			}
			else if (Conversions.ToInteger(o.Text) > 100)
			{
				modMessages.PercentError(strFieldName);
				blnPass = false;
				o.Focus();
			}
		}
	}

	public static void NotSelected(string strFieldName, ref bool blnPass, ref ComboBox o)
	{
		if (Operators.ConditionalCompareObjectEqual(o.SelectedValue, 0, TextCompare: false))
		{
			blnPass = false;
			modMessages.BlankError(strFieldName);
			o.Focus();
		}
	}

	public static void NotTripRange(string strFieldName, ref bool blnPass, TextBox o, bool blnRequired)
	{
		if (blnRequired && o.Text.Length == 0)
		{
			blnPass = false;
			modMessages.BlankError(strFieldName);
			o.Focus();
		}
		if (o.Text.Length > 0)
		{
			if (!Versioned.IsNumeric(o.Text))
			{
				modMessages.NumericError(strFieldName);
				blnPass = false;
				o.Focus();
			}
			else if (decimal.Compare(Conversions.ToDecimal(o.Text), 0m) < 0)
			{
				modMessages.NegativeError(strFieldName);
				blnPass = false;
				o.Focus();
			}
			else if ((Conversions.ToInteger(o.Text) < 0) | (Conversions.ToInteger(o.Text) > 10))
			{
				modMessages.TripError(strFieldName);
				blnPass = false;
				o.Focus();
			}
		}
	}

	public static void NotYear(string strFieldName, ref bool blnPass, ref TextBox o, bool blnRequired)
	{
		if (blnRequired && o.Text.Length == 0)
		{
			blnPass = false;
			modMessages.BlankError(strFieldName);
			o.Focus();
		}
		if (o.Text.Length > 0)
		{
			if (!Versioned.IsNumeric(o.Text))
			{
				modMessages.NumericError(strFieldName);
				blnPass = false;
				o.Focus();
			}
			else if (Conversions.ToDouble(o.Text) < 1990.0)
			{
				blnPass = false;
				modMessages.DateLaterError(strFieldName, "1990");
				o.Focus();
			}
		}
	}

	public static void NotYearNoLimit(string strFieldName, ref bool blnPass, ref TextBox o, bool blnRequired)
	{
		if (blnRequired && o.Text.Length == 0)
		{
			blnPass = false;
			modMessages.BlankError(strFieldName);
			o.Focus();
		}
		if (o.Text.Length > 0)
		{
			if (!Versioned.IsNumeric(o.Text))
			{
				modMessages.NumericError(strFieldName);
				blnPass = false;
				o.Focus();
			}
			else if (Conversions.ToDouble(o.Text) < 1900.0)
			{
				blnPass = false;
				modMessages.DateLaterError(strFieldName, "1990");
				o.Focus();
			}
		}
	}
}
