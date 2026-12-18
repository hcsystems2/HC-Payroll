using System;
using System.IO;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Payroll_App.My;

namespace Payroll_App;

[StandardModule]
internal sealed class modFileProperty
{
	public static double GetFileSize(string TheFile, ref string strSize)
	{
		double result;
		if (TheFile.Length == 0)
		{
			result = Conversions.ToDouble("");
		}
		else if (!File.Exists(TheFile))
		{
			result = Conversions.ToDouble("");
		}
		else
		{
			ulong num = checked((ulong)MyProject.Computer.FileSystem.GetFileInfo(TheFile).Length);
			try
			{
				ulong num2 = num;
				if (num2 >= 1099511627776L)
				{
					double num3 = (double)num / 1099511627776.0;
					strSize = "TB";
					result = Conversions.ToDouble(Strings.FormatNumber(num3, 2));
				}
				else if (num2 >= 1073741824 && num2 <= 1099511627775L)
				{
					double num4 = (double)num / 1073741824.0;
					strSize = "GB";
					result = Conversions.ToDouble(Strings.FormatNumber(num4, 2));
				}
				else if (num2 >= 1048576 && num2 <= 1073741823)
				{
					double num5 = (double)num / 1048576.0;
					strSize = "MB";
					result = Conversions.ToDouble(Strings.FormatNumber(num5, 2));
				}
				else if (num2 >= 1024 && num2 <= 1048575)
				{
					double num6 = (double)num / 1024.0;
					strSize = "KB";
					result = Conversions.ToDouble(Strings.FormatNumber(num6, 2));
				}
				else if (num2 >= 0 && num2 <= 1023)
				{
					double num7 = num;
					strSize = " BYTES";
					result = Conversions.ToDouble(Strings.FormatNumber(num7, 2));
				}
				else
				{
					strSize = "";
					result = Conversions.ToDouble("");
				}
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				result = Conversions.ToDouble("");
				ProjectData.ClearProjectError();
			}
		}
		return result;
	}

	public static bool IsExistFilename(string strFilename)
	{
		if (FileStatus(strFilename) == 0)
		{
			return false;
		}
		return true;
	}

	public static bool IsExistPath(object strPath)
	{
		object obj = Strings.Len(RuntimeHelpers.GetObjectValue(strPath));
		int num = 0;
		object LoopForResult = default;
		object CounterResult = default;
		if (ObjectFlowControl.ForLoopControl.ForLoopInitObj(CounterResult, 1, obj, 1, ref LoopForResult, ref CounterResult))
		{
			do
			{
				int num2 = Strings.InStr(Conversions.ToInteger(CounterResult), Conversions.ToString(strPath), "\\", CompareMethod.Text);
				if (num2 == 0)
				{
					CounterResult = RuntimeHelpers.GetObjectValue(obj);
					continue;
				}
				num = num2;
				CounterResult = num2;
			}
			while (ObjectFlowControl.ForLoopControl.ForNextCheckObj(CounterResult, LoopForResult, ref CounterResult));
		}
		if (num != 0)
		{
			CounterResult = FolderStatus(Strings.Left(Conversions.ToString(strPath), num));
			object left = CounterResult;
			if (Operators.ConditionalCompareObjectEqual(left, 1, TextCompare: false))
			{
				return true;
			}
			if (Operators.ConditionalCompareObjectEqual(left, 0, TextCompare: false))
			{
				return false;
			}
			return false;
		}
		return false;
	}

	public static byte FolderStatus(object fldr)
	{
		object objectValue = RuntimeHelpers.GetObjectValue(Interaction.CreateObject("Scripting.FileSystemObject"));
		object[] array = new object[1] { fldr };
		object[] array2 = array;
		bool[] array3 = new bool[1] { true };
		bool[] array4 = array3;
		object value = NewLateBinding.LateGet(objectValue, null, "FolderExists", array, null, null, array3);
		if (array4[0])
		{
			fldr = RuntimeHelpers.GetObjectValue(array2[0]);
		}
		if (Conversions.ToBoolean(value))
		{
			return 1;
		}
		return 0;
	}

	public static byte FileStatus(object FileSpec)
	{
		object objectValue = RuntimeHelpers.GetObjectValue(Interaction.CreateObject("Scripting.FileSystemObject"));
		object[] array = new object[1] { FileSpec };
		object[] array2 = array;
		bool[] array3 = new bool[1] { true };
		bool[] array4 = array3;
		object value = NewLateBinding.LateGet(objectValue, null, "FileExists", array, null, null, array3);
		if (array4[0])
		{
			FileSpec = RuntimeHelpers.GetObjectValue(array2[0]);
		}
		if (Conversions.ToBoolean(value))
		{
			return 1;
		}
		return 0;
	}
}
