using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Payroll_App;

[StandardModule]
internal sealed class modFunctions
{
	public static void AddProcess(string strAccessForm, int intProcessType, decimal dblInvoice, ref SqlConnection myConnection, ref SqlTransaction mySQLTransaction)
	{
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = myConnection;
		sqlCommand.Transaction = mySQLTransaction;
		sqlCommand.CommandText = "SELECT code FROM Module WHERE name = '" + strAccessForm.Trim() + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			sqlCommand.Parameters.AddWithValue("@module_code", RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)));
		}
		else
		{
			sqlCommand.Parameters.AddWithValue("@module_code", 0);
		}
		sqlDataReader.Close();
		sqlCommand.CommandText = "INSERT INTO Monitor ([date], module_code, machine, employee_code, process_type, invoice_no) VALUES (@date, @module_code, @machine, @employee_code, @process_type, @invoice_no); SELECT SCOPE_IDENTITY()";
		sqlCommand.Parameters.AddWithValue("@date", DateAndTime.Now);
		sqlCommand.Parameters.AddWithValue("@machine", modVariable.strCurrentMachine);
		sqlCommand.Parameters.AddWithValue("@employee_code", modVariable.strShareCurrentEmployee);
		sqlCommand.Parameters.AddWithValue("@process_type", intProcessType);
		sqlCommand.Parameters.AddWithValue("@invoice_no", dblInvoice);
		sqlCommand.ExecuteScalar();
	}

	public static bool CheckAccessDepartment(int intDepartmentCode)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT * FROM User_Department WHERE User_Department.user_code = " + modVariable.strShareCurrentEmployee + " AND department_code = " + Conversions.ToString(intDepartmentCode);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		bool result = (sqlDataReader.Read() ? true : false);
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static decimal CheckTotalAmount(ref DataGridView o, int intRow)
	{
		decimal num = 0m;
		checked
		{
			if (o.RowCount > 0)
			{
				int num2 = o.RowCount - 1;
				for (int i = 0; i <= num2; i++)
				{
					num = ((!Operators.ConditionalCompareObjectEqual(o[intRow, i].Value, null, TextCompare: false)) ? decimal.Add(num, Conversions.ToDecimal(o[intRow, i].Value)) : decimal.Add(num, 0m));
				}
			}
			if (decimal.Compare(num, 0m) > 0)
			{
				return num;
			}
			return 0m;
		}
	}

	public static void DetermineDisplayAmount(ref TextBox txtQty, ref TextBox txtCost, ref Label lblAmountData)
	{
		if (Versioned.IsNumeric(txtQty.Text) & Versioned.IsNumeric(txtCost.Text))
		{
			lblAmountData.Text = Strings.Format(decimal.Multiply(Conversions.ToDecimal(txtQty.Text), Conversions.ToDecimal(txtCost.Text)), "#,##0.00");
		}
		else
		{
			lblAmountData.Text = "0.00";
		}
	}

	public static bool DeterminePayrollPost(int intPeriodYear, int intPeriodMonth)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT * FROM Payroll_Posting WHERE period_year = " + Conversions.ToString(intPeriodYear) + " AND period_month = " + Conversions.ToString(intPeriodMonth);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		bool result = (sqlDataReader.Read() ? true : false);
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static bool DetermineUnofficialPayrollPost(int intPeriodYear, int intPeriodMonth)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT * FROM Off_Payroll_Posting WHERE period_year = " + Conversions.ToString(intPeriodYear) + " AND period_month = " + Conversions.ToString(intPeriodMonth);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		bool result = (sqlDataReader.Read() ? true : false);
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static bool DeterminePost(DateTime datDate)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT * FROM Post_Transaction WHERE [date] = '" + Strings.Format(datDate, "MM/dd/yyyy") + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		bool result = (sqlDataReader.Read() ? true : false);
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static void FillDestinationCombo(int intTripCode, ref ComboBox o)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		new SqlDataAdapter();
		DataSet dataSet = new DataSet();
		new SqlDataAdapter("SELECT code, RTRIM(name) AS name FROM Trip_Type_Rate_Location INNER JOIN Destination ON Trip_Type_Rate_Location.destination_code = Destination.code WHERE ref_code = " + Conversions.ToString(intTripCode) + " ORDER BY Destination.name", selectConnection).Fill(dataSet, "Table");
		o.DataSource = dataSet.Tables["Table"];
	}

	public static void FillMemoEmployeeCombo(ref ComboBox o, string strFormNo)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		new SqlDataAdapter();
		DataSet dataSet = new DataSet();
		new SqlDataAdapter("SELECT code, RTRIM(RTRIM(last_name) + ', ' + RTRIM(first_name) + ' ' + RTRIM(middle_name) + ' ' + RTRIM(suffix)) AS name FROM Employee WHERE code IN (SELECT employee_code FROM Memo_Employee WHERE form_no = " + strFormNo + ") ORDER BY name", selectConnection).Fill(dataSet, "Table");
		o.DataSource = dataSet.Tables["Table"];
	}

	public static void FillEmployedCombo(string strType, ref ComboBox o, DateTime datStartDate, DateTime datEndDate, string strInactiveItem, string strEmploymentStatus)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
		DataSet dataSet = new DataSet();
		if (Operators.CompareString(strEmploymentStatus, "A", TextCompare: false) != 0)
		{
			if (DateTime.Compare(datStartDate, datEndDate) > 0)
			{
				sqlDataAdapter = new SqlDataAdapter("SELECT code, RTRIM(RTRIM(last_name) + ', ' + RTRIM(first_name) + ' ' + RTRIM(middle_name) + ' ' + RTRIM(suffix)) AS name FROM Employee WHERE code IN (SELECT DISTINCT employee_code FROM Employee_Employment WHERE status = '" + strEmploymentStatus + "' AND employee_code = 0 " + strInactiveItem + ") ORDER BY name", selectConnection);
			}
			else
			{
				sqlDataAdapter = ((Operators.CompareString(modVariable.strShareUserAccessAllDepartment, "Y", TextCompare: false) != 0) ? new SqlDataAdapter("SELECT code, RTRIM(name) AS name FROM (SELECT code, RTRIM(RTRIM(last_name) + ', ' + RTRIM(first_name) + ' ' + RTRIM(middle_name) + ' ' + RTRIM(suffix)) AS name FROM Employee WHERE code IN (SELECT DISTINCT employee_code FROM Employee_Employment WHERE status = '" + strEmploymentStatus + "' AND '" + Strings.Format(datStartDate, "MM/dd/yyyy") + "' <= end_date  AND '" + Strings.Format(datEndDate, "MM/dd/yyyy") + "' >= [start_date]) AND code IN (SELECT employee_code FROM (SELECT employee_code, ROW_NUMBER() OVER (PARTITION BY employee_code ORDER BY [date] DESC ) AS ranking, department_code FROM Employee_Salary_Rate WHERE [date] <= '" + Strings.Format(datEndDate, "MM/dd/yyyy") + "') AS Employee_Department WHERE ranking = 1 AND department_code IN " + modVariable.strShareUserAccessDepartmentCode + ") " + strInactiveItem + ") AS Employee ORDER BY name", selectConnection) : new SqlDataAdapter("SELECT code, RTRIM(RTRIM(last_name) + ', ' + RTRIM(first_name) + ' ' + RTRIM(middle_name) + ' ' + RTRIM(suffix)) AS name FROM Employee WHERE code IN (SELECT DISTINCT employee_code FROM Employee_Employment WHERE status = '" + strEmploymentStatus + "' AND '" + Strings.Format(datStartDate, "MM/dd/yyyy") + "' <= end_date  AND '" + Strings.Format(datEndDate, "MM/dd/yyyy") + "' >= [start_date])" + strInactiveItem + " ORDER BY name", selectConnection));
			}
		}
		else if (DateTime.Compare(datStartDate, datEndDate) > 0)
		{
			sqlDataAdapter = new SqlDataAdapter("SELECT code, RTRIM(RTRIM(last_name) + ', ' + RTRIM(first_name) + ' ' + RTRIM(middle_name) + ' ' + RTRIM(suffix)) AS name FROM Employee WHERE code IN (SELECT DISTINCT employee_code FROM Employee_Employment WHERE employee_code = 0 " + strInactiveItem + ") ORDER BY name", selectConnection);
		}
		else
		{
			sqlDataAdapter = ((Operators.CompareString(modVariable.strShareUserAccessAllDepartment, "Y", TextCompare: false) != 0) ? new SqlDataAdapter("SELECT code, RTRIM(name) AS name FROM (SELECT code, RTRIM(RTRIM(last_name) + ', ' + RTRIM(first_name) + ' ' + RTRIM(middle_name) + ' ' + RTRIM(suffix)) AS name FROM Employee WHERE code IN (SELECT DISTINCT employee_code FROM Employee_Employment WHERE '" + Strings.Format(datStartDate, "MM/dd/yyyy") + "' <= end_date  AND '" + Strings.Format(datEndDate, "MM/dd/yyyy") + "' >= [start_date]) AND code IN (SELECT employee_code FROM (SELECT employee_code, ROW_NUMBER() OVER (PARTITION BY employee_code ORDER BY [date] DESC ) AS ranking, department_code FROM Employee_Salary_Rate WHERE [date] <= '" + Strings.Format(datEndDate, "MM/dd/yyyy") + "') AS Employee_Department WHERE ranking = 1 AND department_code IN " + modVariable.strShareUserAccessDepartmentCode + ") " + strInactiveItem + ") AS Employee ORDER BY name", selectConnection) : new SqlDataAdapter("SELECT code, RTRIM(RTRIM(last_name) + ', ' + RTRIM(first_name) + ' ' + RTRIM(middle_name) + ' ' + RTRIM(suffix)) AS name FROM Employee WHERE code IN (SELECT DISTINCT employee_code FROM Employee_Employment WHERE '" + Strings.Format(datStartDate, "MM/dd/yyyy") + "' <= end_date  AND '" + Strings.Format(datEndDate, "MM/dd/yyyy") + "' >= [start_date])" + strInactiveItem + " ORDER BY name", selectConnection));
		}
		sqlDataAdapter.Fill(dataSet, "Table");
		o.DataSource = dataSet.Tables["Table"];
	}

	public static void FillEmployedDepartmentCombo(string strType, ref ComboBox o, DateTime datStartDate, DateTime datEndDate, int intDepartment, string strInactiveItem, string strEmploymentStatus)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
		DataSet dataSet = new DataSet();
		sqlDataAdapter = ((DateTime.Compare(datStartDate, datEndDate) <= 0) ? new SqlDataAdapter("SELECT code, RTRIM(name) AS name FROM (SELECT code, RTRIM(RTRIM(last_name) + ', ' + RTRIM(first_name) + ' ' + RTRIM(middle_name) + ' ' + RTRIM(suffix)) AS name FROM Employee WHERE code IN (SELECT DISTINCT employee_code FROM Employee_Employment WHERE status = '" + strEmploymentStatus + "' AND '" + Strings.Format(datStartDate, "MM/dd/yyyy") + "' <= end_date  AND '" + Strings.Format(datEndDate, "MM/dd/yyyy") + "' >= [start_date]) AND code IN (SELECT employee_code FROM (SELECT employee_code, ROW_NUMBER() OVER (PARTITION BY employee_code ORDER BY [date] DESC ) AS ranking, department_code FROM Employee_Salary_Rate WHERE [date] <= '" + Strings.Format(datEndDate, "MM/dd/yyyy") + "') AS Employee_Department WHERE ranking = 1 AND department_code = " + Conversions.ToString(intDepartment) + ") " + strInactiveItem + ") AS Employee ORDER BY name", selectConnection) : new SqlDataAdapter("SELECT code, RTRIM(RTRIM(last_name) + ', ' + RTRIM(first_name) + ' ' + RTRIM(middle_name) + ' ' + RTRIM(suffix)) AS name FROM Employee WHERE code IN (SELECT DISTINCT employee_code FROM Employee_Employment WHERE status = '" + strEmploymentStatus + "' AND employee_code = 0 " + strInactiveItem + ") ORDER BY name", selectConnection));
		sqlDataAdapter.Fill(dataSet, "Table");
		o.DataSource = dataSet.Tables["Table"];
	}

	public static void FillEmployedDepartmentGroupingCombo(string strType, ref ComboBox o, DateTime datStartDate, DateTime datEndDate, int intDepartment, int intGrouping, string strSalaryType, string strEmploymentStatus)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		new SqlDataAdapter();
		DataSet dataSet = new DataSet();
		string text = "";
		string text2 = "";
		if (DateTime.Compare(datStartDate, Conversions.ToDate("01/01/0001")) != 0)
		{
			if ((Operators.CompareString(strSalaryType, "M", TextCompare: false) == 0) | (Operators.CompareString(strSalaryType, "D", TextCompare: false) == 0))
			{
				text = "=";
				text2 = " [type] = '" + strSalaryType + "'";
			}
			else if (Operators.CompareString(strSalaryType, "B", TextCompare: false) == 0)
			{
				text = ">";
				text2 = "( [type] = 'M' OR [type] = 'D')";
			}
			else
			{
				text = ">=";
				text2 = "( [type] = 'M' OR [type] = 'D')";
			}
			new SqlDataAdapter("SELECT DISTINCT code, RTRIM(RTRIM(last_name) + ', ' + RTRIM(first_name) + ' ' + RTRIM(middle_name) + ' ' + RTRIM(suffix)) AS name FROM Employee INNER JOIN (SELECT employee_code FROM (SELECT *, RANK() over(Partition by employee_code order by [date] DESC) AS ranking from Employee_Salary_Rate WHERE [date] <= '" + Strings.Format(datEndDate, "MM/dd/yyyy") + "') AS Salary_Rate WHERE ranking = 1 AND department_code = " + Conversions.ToString(intDepartment) + " AND grouping_code = " + Conversions.ToString(intGrouping) + " AND " + text2 + ") AS Salary_Rate ON Employee.code = Salary_Rate.employee_code WHERE code IN (SELECT DISTINCT employee_code FROM Employee_Employment WHERE status = '" + strEmploymentStatus + "' AND '" + Strings.Format(datStartDate, "MM/dd/yyyy") + "' <= end_date  AND '" + Strings.Format(datEndDate, "MM/dd/yyyy") + "' >= [start_date]) AND  code IN (SELECT employee_code FROM (SELECT DISTINCT employee_code, [type] FROM (SELECT employee_code, [date] AS from_date, CASE WHEN LEAD ([date]) OVER (PARTITION BY employee_code ORDER BY [date]) IS NULL THEN '12/31/9999' ELSE DATEADD(DAY, -1, LEAD ([date]) OVER (PARTITION BY employee_code ORDER BY [date])) END  AS to_date, [type] FROM Employee_Salary_Rate) AS Employee_Salary_Rate WHERE '" + Strings.Format(datStartDate, "MM/dd/yyyy") + "' <= to_date AND '" + Strings.Format(datEndDate, "MM/dd/yyyy") + "' >= from_date) AS CheckEmployee GROUP BY employee_code HAVING COUNT(employee_code) " + text + " 1) ORDER BY name", selectConnection).Fill(dataSet, "Table");
			o.DataSource = dataSet.Tables["Table"];
		}
	}

	public static void FillEmployedDepartmentGroupingOnlyCombo(string strType, ref ComboBox o, DateTime datStartDate, DateTime datEndDate, int intDepartment, int intGrouping, string strEmploymentStatus)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		new SqlDataAdapter();
		DataSet dataSet = new DataSet();
		if (DateTime.Compare(datStartDate, Conversions.ToDate("01/01/0001")) != 0)
		{
			new SqlDataAdapter("SELECT DISTINCT code, RTRIM(RTRIM(last_name) + ', ' + RTRIM(first_name) + ' ' + RTRIM(middle_name) + ' ' + RTRIM(suffix)) AS name FROM Employee INNER JOIN (SELECT employee_code FROM (SELECT *, RANK() OVER (Partition by employee_code order by [date] DESC) AS ranking from Employee_Salary_Rate WHERE [date] <= '" + Strings.Format(datEndDate, "MM/dd/yyyy") + "') AS Salary_Rate WHERE ranking = 1 AND department_code = " + Conversions.ToString(intDepartment) + " AND grouping_code = " + Conversions.ToString(intGrouping) + ") AS Salary_Rate ON Employee.code = Salary_Rate.employee_code WHERE code IN (SELECT DISTINCT employee_code FROM Employee_Employment WHERE status = '" + strEmploymentStatus + "' AND '" + Strings.Format(datStartDate, "MM/dd/yyyy") + "' <= end_date  AND '" + Strings.Format(datEndDate, "MM/dd/yyyy") + "' >= [start_date])  ORDER BY name", selectConnection).Fill(dataSet, "Table");
			o.DataSource = dataSet.Tables["Table"];
		}
	}

	public static void FillGlobalCombo(string strType, ref ComboBox o, string strAddition, string strAdditionTable, string strInactiveItem)
	{
		SqlConnection selectConnection = new SqlConnection(modVariable.strConnection);
		SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
		DataSet dataSet = new DataSet();
		switch (strType)
		{
		case "Adjustment":
			sqlDataAdapter = new SqlDataAdapter("SELECT code, RTRIM(name) AS name FROM Adjustment WHERE (type ='O') OR (type = 'C') ORDER BY name", selectConnection);
			break;
		case "Benefit":
			sqlDataAdapter = new SqlDataAdapter("SELECT code, RTRIM(name) AS name FROM Benefit ORDER BY name", selectConnection);
			break;
		case "Benefit UO":
			sqlDataAdapter = new SqlDataAdapter("SELECT code, RTRIM(name) AS name FROM Benefit_UO ORDER BY name", selectConnection);
			break;
		case "City":
			sqlDataAdapter = new SqlDataAdapter("SELECT code, RTRIM(name) AS name FROM City WHERE province_code = " + strAddition + " ORDER BY name", selectConnection);
			break;
		case "Day Type":
			sqlDataAdapter = new SqlDataAdapter("SELECT Day_Type.code, RTRIM(Day_Type.name) AS name FROM Day_Type INNER JOIN Company_Day_Type_Status ON Day_Type.code = Company_Day_Type_Status.day_type_code WHERE Company_Day_Type_Status.code = 1 AND Company_Day_Type_Status.status = 'Y'  ORDER BY Day_Type.code", selectConnection);
			break;
		case "Day Type True":
			sqlDataAdapter = new SqlDataAdapter("SELECT Day_Type.code, RTRIM(Day_Type.name) AS name FROM Day_Type ORDER BY Day_Type.code", selectConnection);
			break;
		case "De Minimis Benefit":
			sqlDataAdapter = new SqlDataAdapter("SELECT code, name FROM Benefit WHERE type = 'D' ORDER BY name", selectConnection);
			break;
		case "Department":
			sqlDataAdapter = new SqlDataAdapter("SELECT code, name FROM Department " + strAddition + " ORDER BY name", selectConnection);
			break;
		case "Destination":
			sqlDataAdapter = new SqlDataAdapter("SELECT code, RTRIM(name) AS name FROM Destination ORDER BY name", selectConnection);
			break;
		case "Employee":
			sqlDataAdapter = new SqlDataAdapter("SELECT code, RTRIM(RTRIM(last_name) + ', ' + RTRIM(first_name) + ' ' + RTRIM(middle_name) + ' ' + RTRIM(suffix)) AS name FROM Employee ORDER BY last_name, first_name, middle_name, suffix", selectConnection);
			break;
		case "Grouping":
			sqlDataAdapter = new SqlDataAdapter("SELECT code, RTRIM(name) AS name FROM [Grouping] ORDER BY name", selectConnection);
			break;
		case "Insurance":
			sqlDataAdapter = new SqlDataAdapter("SELECT code, RTRIM(name) AS name FROM Benefit WHERE type = 'I' ORDER BY name", selectConnection);
			break;
		case "Item":
			sqlDataAdapter = new SqlDataAdapter("SELECT code, name FROM Item " + strAddition + " ORDER BY name", selectConnection);
			break;
		case "Leave":
			sqlDataAdapter = new SqlDataAdapter("SELECT code, RTRIM(name) AS name FROM Benefit WHERE type = 'L' ORDER BY name", selectConnection);
			break;
		case "Module":
			sqlDataAdapter = new SqlDataAdapter("SELECT code, RTRIM(name) AS name FROM Module ORDER BY name", selectConnection);
			break;
		case "Memo Writer":
			sqlDataAdapter = new SqlDataAdapter("SELECT code, RTRIM(alias) AS name FROM Memo_Writer " + strAddition + " ", selectConnection);
			break;
		case "Other Benefit":
			sqlDataAdapter = new SqlDataAdapter("SELECT code, RTRIM(name) AS name FROM Benefit WHERE type = 'O' ORDER BY name", selectConnection);
			break;
		case "Other Company":
			sqlDataAdapter = new SqlDataAdapter("SELECT code, name FROM Other_Company " + strAddition + " ORDER BY name", selectConnection);
			break;
		case "Other Form Compensation":
			sqlDataAdapter = new SqlDataAdapter("SELECT code, RTRIM(name) AS name FROM Other_Form_Compensation ORDER BY name", selectConnection);
			break;
		case "Position":
			sqlDataAdapter = new SqlDataAdapter("SELECT code, name FROM Position ORDER BY name", selectConnection);
			break;
		case "Province":
			sqlDataAdapter = new SqlDataAdapter("SELECT code, RTRIM(name) AS name FROM Province ORDER BY name", selectConnection);
			break;
		case "Region":
			sqlDataAdapter = new SqlDataAdapter("SELECT code, RTRIM(name) AS name FROM Region ORDER BY name", selectConnection);
			break;
		case "Salary Adjustment":
			sqlDataAdapter = new SqlDataAdapter("SELECT code, RTRIM(name) AS name FROM Adjustment WHERE type <> 'D' ORDER BY name", selectConnection);
			break;
		case "Salary Adjustment 13th":
			sqlDataAdapter = new SqlDataAdapter("SELECT code, RTRIM(name) AS name FROM Adjustment WHERE type <> 'D' AND code > 10 ORDER BY name", selectConnection);
			break;
		case "Salary Adjustment Other":
			sqlDataAdapter = new SqlDataAdapter("SELECT code, RTRIM(name) AS name FROM Adjustment WHERE type = 'O' ORDER BY name", selectConnection);
			break;
		case "Tax Status":
			sqlDataAdapter = new SqlDataAdapter("SELECT code, RTRIM(name) AS name FROM Tax_Status ORDER BY name", selectConnection);
			break;
		case "Trip Type":
			sqlDataAdapter = new SqlDataAdapter("SELECT Trip_Type.code, RTRIM(Trip_Type.name) AS name FROM Trip_Type ORDER BY Trip_Type.code", selectConnection);
			break;
		case "User":
			sqlDataAdapter = new SqlDataAdapter("SELECT code, RTRIM(alias) AS name FROM [User] ORDER BY name", selectConnection);
			break;
		}
		sqlDataAdapter.Fill(dataSet, "Table");
		o.DataSource = dataSet.Tables["Table"];
	}

	public static decimal GetBIRAnnualSalaryNonTaxable(DateTime datDate)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT max_annual_salary_nontaxable FROM Table_Annual_Tax WHERE [date] <= '" + Conversions.ToString(datDate) + "' ORDER BY [date] DESC";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		decimal result = ((!sqlDataReader.Read()) ? 0m : Conversions.ToDecimal(sqlDataReader.GetValue(0)));
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static int GetCompanyAllowAdvanceComputationTax()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT allow_advance_computation_tax FROM Company_Policy WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		int result = ((sqlDataReader.Read() && Operators.CompareString(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))), "Y", TextCompare: false) == 0) ? 1 : 0);
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static int GetCompanyAllowMultipleHoliday()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT allow_multiple_holiday FROM Company_Policy WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		int result = ((sqlDataReader.Read() && Operators.CompareString(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))), "Y", TextCompare: false) == 0) ? 1 : 0);
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static int GetCompanyEnableTardinessUndertime()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT tardiness_undertime FROM Company_Policy WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		int result = ((sqlDataReader.Read() && Operators.CompareString(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))), "Y", TextCompare: false) == 0) ? 1 : 0);
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static string GetCompanyFeatureTrip()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT trip_feature_on FROM Company_Policy WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		string result = ((!sqlDataReader.Read()) ? Conversions.ToString(0) : Conversions.ToString(sqlDataReader.GetValue(0)));
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static string GetCompanyBenefitUO()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT benefit_uo_on FROM Company_Policy WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		string result = ((!sqlDataReader.Read()) ? Conversions.ToString(0) : Conversions.ToString(sqlDataReader.GetValue(0)));
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static string GetCompanyHMO()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT hmo_on FROM Company_Policy WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		string result = ((!sqlDataReader.Read()) ? Conversions.ToString(0) : Conversions.ToString(sqlDataReader.GetValue(0)));
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static double GetCompanyHour()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT no_hour FROM Company_Policy WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		double result = ((!sqlDataReader.Read()) ? 0.0 : Conversions.ToDouble(sqlDataReader.GetValue(0)));
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static string GetCompanyLogoPath()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT picture_path FROM Company_Profile WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		string result = ((!sqlDataReader.Read()) ? "" : Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))));
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static int GetCompanyMonthlyRateMinimumDay()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT monthly_minimum_day FROM Company_Policy WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		int result = (sqlDataReader.Read() ? Conversions.ToInteger(sqlDataReader.GetValue(0)) : 0);
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static string GetCompanyName()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT business_name FROM Company_Profile WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		string result = ((!sqlDataReader.Read()) ? "" : Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))));
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static string GetCompanyPeriodSchedule()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT period_schedule FROM Company_Policy WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		string result = ((!sqlDataReader.Read()) ? "" : Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))));
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static int GetCompanyShowAttendancePerDay()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT show_attendance_per_day FROM Company_Policy WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		int result = ((sqlDataReader.Read() && Operators.CompareString(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))), "Y", TextCompare: false) == 0) ? 1 : 0);
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static int GetCompanyShowERContribution()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT show_er_contribution FROM Company_Policy WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		int result = ((sqlDataReader.Read() && Operators.CompareString(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))), "Y", TextCompare: false) == 0) ? 1 : 0);
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static int GetCompanyShowLeavePerDay()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT show_leave_per_day FROM Company_Policy WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		int result = ((sqlDataReader.Read() && Operators.CompareString(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))), "Y", TextCompare: false) == 0) ? 1 : 0);
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static string GetCompanyShowLoanBalance()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT show_loan_balance FROM Company_Policy WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		string result = ((!sqlDataReader.Read()) ? Conversions.ToString(0) : Conversions.ToString(sqlDataReader.GetValue(0)));
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static string GetCompanySourceRate()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT source_rate FROM Company_Policy WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		string result = ((!sqlDataReader.Read()) ? Conversions.ToString(0) : Conversions.ToString(sqlDataReader.GetValue(0)));
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static string GetCompanySSSID()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT sss FROM Company_Profile WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		string result = ((!sqlDataReader.Read()) ? "" : Strings.Replace(Conversions.ToString(sqlDataReader.GetValue(0)), "-", ""));
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static string GetCompanySSSBranchCode()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT sss_branch_code FROM Company_Pagibig WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		string result = ((!sqlDataReader.Read()) ? "" : Conversions.ToString(sqlDataReader.GetValue(0)));
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static double GetCompanyStartDay()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT period_schedule, period_other_month, period_other_day FROM Company_Policy WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		double result;
		if (sqlDataReader.Read())
		{
			result = ((!Operators.ConditionalCompareObjectEqual(sqlDataReader.GetValue(0), "R", TextCompare: false)) ? Conversions.ToDouble(sqlDataReader.GetValue(2)) : 1.0);
		}
		else
		{
			result = 0.0;
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static int GetCompanyStartDayWeek()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT start_day_week FROM Company_Policy WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		int result = (sqlDataReader.Read() ? Conversions.ToInteger(sqlDataReader.GetValue(0)) : 0);
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static double GetCompanyStartMonth()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT period_schedule, period_other_month, period_other_day FROM Company_Policy WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		double result;
		if (sqlDataReader.Read())
		{
			result = ((!Operators.ConditionalCompareObjectEqual(sqlDataReader.GetValue(0), "R", TextCompare: false)) ? Conversions.ToDouble(sqlDataReader.GetValue(1)) : 1.0);
		}
		else
		{
			result = 0.0;
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static string GetCompanyStylePayroll()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT style_payroll FROM Company_Policy WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		string result = ((!sqlDataReader.Read()) ? "" : Conversions.ToString(sqlDataReader.GetValue(0)));
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static string GetCompanyStylePayrollSummary()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT style_payroll_summary FROM Company_Policy WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		string result = ((!sqlDataReader.Read()) ? "" : Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))));
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static string GetCompanyStylePayslip()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT style_payslip FROM Company_Policy WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		string result = ((!sqlDataReader.Read()) ? "" : Conversions.ToString(sqlDataReader.GetValue(0)));
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static int GetCompanyUseDefaultAttendance()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT use_default_attendance FROM Company_Policy WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		int result = ((sqlDataReader.Read() && Operators.CompareString(Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))), "Y", TextCompare: false) == 0) ? 1 : 0);
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static decimal GetCurrentSIL(DateTime datDate, ref string strProRata, int intEmployeeCode)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT days, pro_rata FROM Service_Incentive_Leave WHERE [date] <= '" + Conversions.ToString(datDate) + "' ORDER BY [date] DESC";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		decimal result;
		if (sqlDataReader.Read())
		{
			result = Conversions.ToDecimal(sqlDataReader.GetValue(0));
			strProRata = Conversions.ToString(sqlDataReader.GetValue(1));
		}
		else
		{
			result = 0m;
			strProRata = "";
		}
		sqlDataReader.Close();
		if (Operators.CompareString(strProRata, "I", TextCompare: false) == 0)
		{
			sqlCommand.CommandText = "SELECT leave_day FROM Employee_Leave WHERE [date] <= '" + Conversions.ToString(datDate) + "' AND employee_code = " + Conversions.ToString(intEmployeeCode) + " ORDER BY [date] DESC";
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				result = Conversions.ToDecimal(sqlDataReader.GetValue(0));
				strProRata = "Y";
			}
			else
			{
				result = 0m;
				strProRata = "Y";
			}
			sqlDataReader.Close();
		}
		sqlConnection.Close();
		return result;
	}

	public static decimal GetCurrentSalaryRate(int intEmployeeCode, DateTime datDate)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT [type], eemr, salary FROM Employee_Salary_Rate WHERE employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [date] <= '" + Conversions.ToString(datDate) + "' ORDER BY [date] DESC";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		decimal result;
		if (sqlDataReader.Read())
		{
			result = ((!Operators.ConditionalCompareObjectEqual(sqlDataReader.GetValue(0), "D", TextCompare: false)) ? Conversions.ToDecimal(Strings.Format(Operators.DivideObject(Operators.MultiplyObject(sqlDataReader.GetValue(2), 12), sqlDataReader.GetValue(1)), "#,###.##")) : Conversions.ToDecimal(Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(2)), "#,###.##")));
		}
		else
		{
			result = 0m;
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static decimal GetCurrentUnusedVacationLeave(DateTime datDate)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT unused_vacation_leave FROM Table_Benefit WHERE [date] <= '" + Conversions.ToString(datDate) + "' ORDER BY [date] DESC";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		decimal result = ((!sqlDataReader.Read()) ? 0m : Conversions.ToDecimal(sqlDataReader.GetValue(0)));
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static void GetDefaultAttendance(int intMonth, int intYear, ref string strFirst, ref string strSecond)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT first_half, second_half FROM Default_Attendance WHERE period_month = " + Conversions.ToString(intMonth) + " AND period_year = " + Conversions.ToString(intYear);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			strFirst = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0)), "###.##");
			strSecond = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(1)), "###.##");
		}
		else
		{
			strFirst = "";
			strSecond = "";
		}
		sqlDataReader.Close();
		sqlConnection.Close();
	}

	public static string GetDepartment(int intCode)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT name FROM Department WHERE code = " + Conversions.ToString(intCode);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		string result = ((!sqlDataReader.Read()) ? "" : Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))));
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static string GetEmployeeStatusFreeze(int intEmployeeCode)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT * FROM Employee_Status WHERE employee_code = " + Conversions.ToString(intEmployeeCode);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		string result = ((!sqlDataReader.Read()) ? "" : "Y");
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static string GetEmployeeName(int intEmployeeCode)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT RTRIM(last_name) + ', ' + RTRIM(first_name) + ' ' + RTRIM(middle_name) + ' ' + RTRIM(suffix) FROM Employee WHERE code = " + Conversions.ToString(intEmployeeCode);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		string result = ((!sqlDataReader.Read()) ? "" : Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))));
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static string GetEmployeeAlias(int intEmployeeCode)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT alias FROM Employee WHERE code = " + Conversions.ToString(intEmployeeCode);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		string result = ((!sqlDataReader.Read()) ? "" : Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))));
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static string GetEmployeeCurrentPosition(int intEmployeeCode, DateTime datDate)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT TOP 1 company_position FROM Employee_Salary_Rate WHERE employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [date] <= '" + Conversions.ToString(datDate) + "' ORDER BY [date] DESC ";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		string result = ((!sqlDataReader.Read()) ? "" : Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))));
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static void GetEmployeeCurrentSalary(int intEmployeeCode, DateTime datDate, ref string strSalaryType, ref decimal decEEMR, ref decimal decSalary)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT TOP 1 type, eemr, salary FROM Employee_Salary_Rate WHERE employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [date] <= '" + Conversions.ToString(datDate) + "' ORDER BY [date] DESC ";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			strSalaryType = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0)));
			decEEMR = Conversions.ToDecimal(sqlDataReader.GetValue(1));
			decSalary = Conversions.ToDecimal(sqlDataReader.GetValue(2));
		}
		else
		{
			strSalaryType = "";
			decEEMR = 0m;
			decSalary = 0m;
		}
		sqlDataReader.Close();
		sqlConnection.Close();
	}

	public static string GetEmployeeDepartment(int intEmployeeCode, DateTime datDate)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT TOP 1 Department.code FROM Employee_Salary_Rate INNER JOIN Department ON Employee_Salary_Rate.department_code = Department.code WHERE employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [date] <= '" + Conversions.ToString(datDate) + "' ORDER BY [date] DESC ";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		string result = ((!sqlDataReader.Read()) ? "" : Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))));
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static bool GetEmployeePhilhealthLifetimeMember(int intEmployeeCode, DateTime datHereEnd)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT philhealth_lifetime, philhealth_startdate FROM Employee WHERE code = " + Conversions.ToString(intEmployeeCode);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		bool result = sqlDataReader.Read() && !Operators.ConditionalCompareObjectEqual(sqlDataReader.GetValue(0), "N", TextCompare: false) && (Operators.ConditionalCompareObjectLess(sqlDataReader.GetValue(1), datHereEnd, TextCompare: false) ? true : false);
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static void GetEmployeeManualBase(int intEmployeeCode, DateTime datDate, ref string strManualBase, ref decimal decManualBaseAmount)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT TOP 1 manual_base, amount FROM Employee_Manual_Base WHERE employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [date] <= '" + Conversions.ToString(datDate) + "' ORDER BY [date] DESC ";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			strManualBase = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0)));
			decManualBaseAmount = Conversions.ToDecimal(sqlDataReader.GetValue(1));
		}
		else
		{
			strManualBase = "N";
			decManualBaseAmount = 0m;
		}
		sqlDataReader.Close();
		sqlConnection.Close();
	}

	public static bool GetEmployeeSSSManual(int intEmployeeCode, DateTime datHereEnd)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT sss_manual, sss_startdate FROM Employee WHERE code = " + Conversions.ToString(intEmployeeCode);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		bool result = !sqlDataReader.Read() || Operators.ConditionalCompareObjectEqual(sqlDataReader.GetValue(0), "N", TextCompare: false) || (Operators.ConditionalCompareObjectLessEqual(sqlDataReader.GetValue(1), datHereEnd, TextCompare: false) ? true : false);
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static string GetEmployeeSalarySource(int intEmployeeCode, DateTime datHereEnd)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT salary_source FROM Employee_Salary_Rate WHERE [date] <= '" + Conversions.ToString(datHereEnd) + "' AND employee_code = " + Conversions.ToString(intEmployeeCode);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		string result = ((!sqlDataReader.Read()) ? "" : Conversions.ToString(sqlDataReader.GetValue(0)));
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static string GetEmployeeTaxStatus(int intEmployeeCode, DateTime datHereEnd)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT Tax_Status.personal_exemption FROM Employee_Tax_Status INNER JOIN Tax_Status ON Employee_Tax_Status.tax_status_code = Tax_Status.code WHERE Employee_Tax_Status.employee_code = " + Conversions.ToString(intEmployeeCode) + " AND [date] <= '" + Conversions.ToString(datHereEnd) + "' ORDER BY [date] DESC";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		string result = ((!sqlDataReader.Read()) ? "" : Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))));
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static int GetNumberTaxPeriod(DateTime datFrom, DateTime datEnd)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		string left = "";
		int num = 0;
		int day = 0;
		int num2 = 0;
		bool flag = false;
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = "SELECT period_schedule, period_other_month, period_other_day FROM Company_Policy WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			left = Conversions.ToString(sqlDataReader.GetValue(0));
			num = Conversions.ToInteger(sqlDataReader.GetValue(1));
			day = Conversions.ToInteger(sqlDataReader.GetValue(2));
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		checked
		{
			if (Operators.CompareString(left, "R", TextCompare: false) != 0)
			{
				if (Operators.CompareString(left, "I", TextCompare: false) == 0)
				{
					DateTime dateTime = datFrom;
					DateTime t = new DateTime(dateTime.AddYears(-1).Year, num, day);
					DateTime dateTime2 = t.AddMonths(1).AddDays(-1.0);
					int num3 = 1;
					int num4 = t.Year;
					if (num == 12)
					{
						num4++;
					}
					do
					{
						if (num3 == 13)
						{
							num4++;
							num3 = 1;
						}
						if ((DateTime.Compare(t, datEnd) <= 0) & (DateTime.Compare(dateTime2, datFrom) >= 0))
						{
							if ((DateTime.Compare(datFrom, dateTime2) <= 0) & (DateTime.Compare(dateTime2, datEnd) <= 0))
							{
								num2++;
							}
							flag = true;
						}
						num3++;
						t = t.AddMonths(1);
						dateTime2 = t.AddMonths(1).AddDays(-1.0);
					}
					while (!flag);
					if ((DateTime.Compare(datFrom, dateTime2) <= 0) & (DateTime.Compare(dateTime2, datEnd) <= 0))
					{
						num2++;
					}
				}
			}
			else
			{
				DateTime t = datFrom;
				t = new DateTime(t.Year, 1, 1);
				DateTime dateTime2 = t.AddMonths(1).AddDays(-1.0);
				do
				{
					if ((DateTime.Compare(t, datEnd) <= 0) & (DateTime.Compare(dateTime2, datFrom) >= 0))
					{
						if ((DateTime.Compare(datFrom, dateTime2) <= 0) & (DateTime.Compare(dateTime2, datEnd) <= 0))
						{
							num2++;
						}
						flag = true;
					}
					t = t.AddMonths(1);
					dateTime2 = t.AddMonths(1).AddDays(-1.0);
				}
				while (!flag);
				if ((DateTime.Compare(datFrom, dateTime2) <= 0) & (DateTime.Compare(dateTime2, datEnd) <= 0))
				{
					num2++;
				}
			}
			return num2;
		}
	}

	public static int GetCountTaxPeriod(DateTime datFrom, DateTime datEnd)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		string left = "";
		int num = 0;
		int day = 0;
		int num2 = 0;
		bool flag = false;
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = "SELECT period_schedule, period_other_month, period_other_day FROM Company_Policy WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			left = Conversions.ToString(sqlDataReader.GetValue(0));
			num = Conversions.ToInteger(sqlDataReader.GetValue(1));
			day = Conversions.ToInteger(sqlDataReader.GetValue(2));
		}
		sqlDataReader.Close();
		sqlConnection.Close();
		checked
		{
			if (Operators.CompareString(left, "R", TextCompare: false) != 0)
			{
				if (Operators.CompareString(left, "I", TextCompare: false) == 0)
				{
					DateTime dateTime = datFrom;
					DateTime dateTime2 = new DateTime(dateTime.AddYears(-1).Year, num, day);
					DateTime dateTime3 = dateTime2.AddMonths(1).AddDays(-1.0);
					int num3 = 1;
					int num4 = dateTime2.Year;
					if (num == 12)
					{
						num4++;
					}
					do
					{
						if (num3 == 13)
						{
							num4++;
							num3 = 1;
						}
						if ((DateTime.Compare(dateTime3, datEnd) < 0) & (DateTime.Compare(dateTime3, datFrom) >= 0))
						{
							num2++;
						}
						else if (DateTime.Compare(dateTime3, datEnd) == 0)
						{
							num2++;
							flag = true;
						}
						num3++;
						dateTime2 = dateTime2.AddMonths(1);
						dateTime3 = dateTime2.AddMonths(1).AddDays(-1.0);
					}
					while (!flag);
					if ((DateTime.Compare(datFrom, dateTime3) <= 0) & (DateTime.Compare(dateTime3, datEnd) <= 0))
					{
						num2++;
					}
				}
			}
			else
			{
				DateTime dateTime2 = datFrom;
				dateTime2 = new DateTime(dateTime2.Year, 1, 1);
				DateTime dateTime3 = dateTime2.AddMonths(1).AddDays(-1.0);
				do
				{
					if ((DateTime.Compare(dateTime3, datEnd) < 0) & (DateTime.Compare(dateTime3, datFrom) >= 0))
					{
						num2++;
					}
					else if (DateTime.Compare(dateTime3, datEnd) == 0)
					{
						num2++;
						flag = true;
					}
					dateTime2 = dateTime2.AddMonths(1);
					dateTime3 = dateTime2.AddMonths(1).AddDays(-1.0);
				}
				while (!flag);
			}
			return num2;
		}
	}

	public static DateTime GetPayslipClaimDate(double dblFormNo)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT claim_date FROM Payslip WHERE payslip_no = " + Conversions.ToString(dblFormNo);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		DateTime result = ((!sqlDataReader.Read()) ? new DateTime(2000, 1, 1) : Conversions.ToDate(sqlDataReader.GetValue(0)));
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static string GetPayslipFooter(double dblFormNo)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT remark FROM Payslip WHERE payslip_no = " + Conversions.ToString(dblFormNo);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		string result = ((!sqlDataReader.Read()) ? "" : Conversions.ToString(sqlDataReader.GetValue(0)));
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static DateTime GetPayslip13thClaimDate(double dblFormNo)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT claim_date FROM Payslip_13th WHERE payslip_no = " + Conversions.ToString(dblFormNo);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		DateTime result = ((!sqlDataReader.Read()) ? new DateTime(2000, 1, 1) : Conversions.ToDate(sqlDataReader.GetValue(0)));
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static string GetPayslip13thFooter(double dblFormNo)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT remark FROM Payslip_13th WHERE payslip_no = " + Conversions.ToString(dblFormNo);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		string result = ((!sqlDataReader.Read()) ? "" : Conversions.ToString(sqlDataReader.GetValue(0)));
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static DateTime GetPayslipSILClaimDate(double dblFormNo)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT claim_date FROM Payslip_SIL WHERE payslip_no = " + Conversions.ToString(dblFormNo);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		DateTime result = ((!sqlDataReader.Read()) ? new DateTime(2000, 1, 1) : Conversions.ToDate(sqlDataReader.GetValue(0)));
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static string GetPayslipSILFooter(double dblFormNo)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT remark FROM Payslip_SIL WHERE payslip_no = " + Conversions.ToString(dblFormNo);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		string result = ((!sqlDataReader.Read()) ? "" : Conversions.ToString(sqlDataReader.GetValue(0)));
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static DateTime GetOffPayslipClaimDate(double dblFormNo)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT claim_date FROM Off_Payslip WHERE payslip_no = " + Conversions.ToString(dblFormNo);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		DateTime result = ((!sqlDataReader.Read()) ? new DateTime(2000, 1, 1) : Conversions.ToDate(sqlDataReader.GetValue(0)));
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static string GetOffPayslipFooter(double dblFormNo)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT remark FROM Off_Payslip WHERE payslip_no = " + Conversions.ToString(dblFormNo);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		string result = ((!sqlDataReader.Read()) ? "" : Conversions.ToString(sqlDataReader.GetValue(0)));
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static DateTime GetOffPayslip13thClaimDate(double dblFormNo)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT claim_date FROM Off_Payslip_13th WHERE payslip_no = " + Conversions.ToString(dblFormNo);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		DateTime result = ((!sqlDataReader.Read()) ? new DateTime(2000, 1, 1) : Conversions.ToDate(sqlDataReader.GetValue(0)));
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static string GetOffPayslip13thFooter(double dblFormNo)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT remark FROM Off_Payslip_13th WHERE payslip_no = " + Conversions.ToString(dblFormNo);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		string result = ((!sqlDataReader.Read()) ? "" : Conversions.ToString(sqlDataReader.GetValue(0)));
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static DateTime GetOffPayslipSILClaimDate(double dblFormNo)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT claim_date FROM Off_Payslip_SIL WHERE payslip_no = " + Conversions.ToString(dblFormNo);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		DateTime result = ((!sqlDataReader.Read()) ? new DateTime(2000, 1, 1) : Conversions.ToDate(sqlDataReader.GetValue(0)));
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static string GetOffPayslipSILFooter(double dblFormNo)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT remark FROM Off_Payslip_SIL WHERE payslip_no = " + Conversions.ToString(dblFormNo);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		string result = ((!sqlDataReader.Read()) ? "" : Conversions.ToString(sqlDataReader.GetValue(0)));
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static string GetStatusTardiness()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT tardiness_undertime FROM Company_Policy WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		string result = ((!sqlDataReader.Read()) ? "N" : Conversions.ToString(sqlDataReader.GetValue(0)));
		sqlDataReader.Close();
		sqlConnection.Close();
		return result;
	}

	public static void GetUserAccessDepartment()
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		string text = "";
		string text2 = "";
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT all_department FROM [User] WHERE [User].code = " + modVariable.strShareCurrentEmployee;
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modVariable.strShareUserAccessAllDepartment = Conversions.ToString(sqlDataReader.GetValue(0));
		}
		else
		{
			modVariable.strShareUserAccessAllDepartment = "";
			modVariable.strShareUserAccessDepartmentName = "";
		}
		sqlDataReader.Close();
		if (Operators.CompareString(modVariable.strShareUserAccessAllDepartment, "N", TextCompare: false) == 0)
		{
			sqlCommand.CommandText = "SELECT department_code, Department.name FROM User_Department INNER JOIN Department ON User_Department.department_code = Department.code WHERE User_Department.user_code = " + modVariable.strShareCurrentEmployee;
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				do
				{
					if (Operators.CompareString(text, "", TextCompare: false) != 0)
					{
						text += ", ";
						text2 += ", ";
					}
					text = Conversions.ToString(Operators.ConcatenateObject(text, sqlDataReader.GetValue(0)));
					text2 += Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1)));
				}
				while (sqlDataReader.Read());
				modVariable.strShareUserAccessDepartmentCode = "( " + text + " )";
				modVariable.strShareUserAccessDepartmentName = "( " + text2 + " )";
			}
			else
			{
				modVariable.strShareUserAccessDepartmentCode = "";
				modVariable.strShareUserAccessDepartmentName = "";
			}
			sqlDataReader.Close();
		}
		sqlConnection.Close();
	}

	public static bool GetUserAccessDepartmentIndividual(int intDepartmentCode)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		string text = "";
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT all_department FROM [User] WHERE [User].code = " + modVariable.strShareCurrentEmployee;
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		text = ((!sqlDataReader.Read()) ? "" : Conversions.ToString(sqlDataReader.GetValue(0)));
		sqlDataReader.Close();
		bool result;
		if (Operators.CompareString(text, "N", TextCompare: false) == 0)
		{
			sqlCommand.CommandText = "SELECT department_code FROM User_Department WHERE User_Department.user_code = " + modVariable.strShareCurrentEmployee + " AND department_code = " + Conversions.ToString(intDepartmentCode);
			sqlDataReader = sqlCommand.ExecuteReader();
			result = (sqlDataReader.Read() ? true : false);
			sqlDataReader.Close();
		}
		else
		{
			result = true;
		}
		sqlConnection.Close();
		return result;
	}

	public static void DetermineDisplayItem(ref ComboBox cmbItem, ref Label lblUnitData, ref TextBox txtCost)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = sqlConnection;
		sqlConnection.Open();
		if (cmbItem.Items.Count == 0)
		{
			sqlCommand.CommandText = "SELECT unit_measure, cost FROM Item WHERE code = 0";
		}
		else
		{
			sqlCommand.CommandText = "SELECT unit_measure, cost FROM Item WHERE code = " + Strings.Trim(Conversions.ToString(cmbItem.SelectedValue));
		}
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			lblUnitData.Text = sqlDataReader.GetString(0).Trim();
			txtCost.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(1)), "#,##0.00");
		}
		else
		{
			lblUnitData.Text = "";
			txtCost.Text = "0";
		}
		sqlDataReader.Close();
		sqlConnection.Close();
	}

	public static void SetEmployeePicture(int intEmployeeCode, ref PictureBox picProfile, ref PictureBox picDefault)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand
		{
			Connection = sqlConnection
		};
		sqlConnection.Open();
		sqlCommand.CommandText = "SELECT picture_path FROM Employee WHERE code = " + Conversions.ToString(intEmployeeCode);
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		string text = ((!sqlDataReader.Read()) ? "" : Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0))));
		sqlDataReader.Close();
		sqlConnection.Close();
		if (modFileProperty.IsExistFilename(text))
		{
			FileStream fileStream = new FileStream(text, FileMode.Open, FileAccess.Read);
			picProfile.Image = Image.FromStream(fileStream);
			fileStream.Close();
			picProfile.Visible = true;
			picDefault.Visible = false;
		}
		else
		{
			picDefault.Visible = true;
			picProfile.Visible = false;
		}
	}
}
