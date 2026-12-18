using System.Data.SqlClient;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Payroll_App;

[StandardModule]
internal sealed class modCipher
{
	private static string[] strBase = new string[72]
	{
		"a", "b", "c", "d", "e", "f", "g", "h", "i", "j",
		"k", "l", "m", "n", "o", "p", "q", "r", "s", "t",
		"u", "v", "w", "x", "y", "z", "A", "B", "C", "D",
		"E", "F", "G", "H", "I", "J", "K", "L", "M", "N",
		"O", "P", "Q", "R", "S", "T", "U", "V", "W", "X",
		"Y", "Z", "1", "2", "3", "4", "5", "6", "7", "8",
		"9", "0", "!", "@", "#", "$", "%", "^", "&", "*",
		"(", ")"
	};

	private static string[] strCode = new string[72]
	{
		"z", "a", "q", "w", "s", "x", "c", "d", "e", "r",
		"f", "v", "b", "g", "t", "y", "h", "n", "m", "j",
		"u", "i", "k", "l", "o", "p", "P", "O", "I", "U",
		"Y", "T", "R", "E", "W", "Q", "A", "S", "D", "F",
		"G", "H", "J", "K", "L", "M", "N", "B", "V", "C",
		"X", "Z", ")", "(", "*", "&", "^", "%", "$", "#",
		"@", "!", "0", "9", "8", "1", "2", "3", "4", "5",
		"6", "7"
	};

	public static string FindUncipher(string strText)
	{
		string text = "";
		int length = strText.Length;
		checked
		{
			for (int i = 1; i <= length; i++)
			{
				bool flag = false;
				int num = 0;
				do
				{
					if (Operators.CompareString(Strings.Mid(strText, i, 1), strCode[num], TextCompare: false) == 0)
					{
						text += strBase[num];
						flag = true;
						num = 71;
					}
					num++;
				}
				while (num <= 71);
				if (!flag)
				{
					text += Strings.Mid(strText, i, 1);
				}
			}
			return Strings.Trim(text);
		}
	}

	public static string FindCipher(string strText)
	{
		string text = "";
		int length = strText.Length;
		checked
		{
			for (int i = 1; i <= length; i++)
			{
				bool flag = false;
				int num = 0;
				do
				{
					if (Operators.CompareString(Strings.Mid(strText, i, 1), strBase[num], TextCompare: false) == 0)
					{
						text += strCode[num];
						flag = true;
						num = 71;
					}
					num++;
				}
				while (num <= 71);
				if (!flag)
				{
					text += Strings.Mid(strText, i, 1);
				}
			}
			return Strings.Trim(text);
		}
	}

	public static string FindAccess(string strPosition, string strForm, string strTypeAccess)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		switch (strTypeAccess)
		{
		case "ADD":
			sqlCommand.CommandText = "SELECT * FROM Module INNER JOIN Assign ON Module.code = Assign.module_code WHERE position_code =" + strPosition + " AND Module.name = '" + strForm + "' AND acc_a ='Y'";
			break;
		case "UPDATE":
			sqlCommand.CommandText = "SELECT * FROM Module INNER JOIN Assign ON Module.code = Assign.module_code WHERE position_code =" + strPosition + " AND Module.name = '" + strForm + "' AND acc_u ='Y'";
			break;
		case "DELETE":
			sqlCommand.CommandText = "SELECT * FROM Module INNER JOIN Assign ON Module.code = Assign.module_code WHERE position_code =" + strPosition + " AND Module.name = '" + strForm + "' AND acc_d ='Y'";
			break;
		}
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		string result = ((!sqlDataReader.Read()) ? "N" : "Y");
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}
}
