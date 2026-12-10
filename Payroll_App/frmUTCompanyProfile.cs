using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Payroll_App.My.Resources;

namespace Payroll_App;

[DesignerGenerated]
public class frmUTCompanyProfile : frmOK
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlCompany")]
	private Panel _pnlCompany;

	[CompilerGenerated]
	[AccessedThroughProperty("txtPath")]
	private TextBox _txtPath;

	[CompilerGenerated]
	[AccessedThroughProperty("grpContact")]
	private GroupBox _grpContact;

	[CompilerGenerated]
	[AccessedThroughProperty("lblStreet")]
	private Label _lblStreet;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCity")]
	private Label _lblCity;

	[CompilerGenerated]
	[AccessedThroughProperty("lblProvince")]
	private Label _lblProvince;

	[CompilerGenerated]
	[AccessedThroughProperty("txtStreet")]
	private TextBox _txtStreet;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbCity")]
	private ComboBox _cmbCity;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbProvince")]
	private ComboBox _cmbProvince;

	[CompilerGenerated]
	[AccessedThroughProperty("lblEmail")]
	private Label _lblEmail;

	[CompilerGenerated]
	[AccessedThroughProperty("txtEmail")]
	private ccTextBox _txtEmail;

	[CompilerGenerated]
	[AccessedThroughProperty("lblPhone")]
	private Label _lblPhone;

	[CompilerGenerated]
	[AccessedThroughProperty("txtPhone")]
	private ccTextBox _txtPhone;

	[CompilerGenerated]
	[AccessedThroughProperty("grpName")]
	private GroupBox _grpName;

	[CompilerGenerated]
	[AccessedThroughProperty("lblSuffix")]
	private Label _lblSuffix;

	[CompilerGenerated]
	[AccessedThroughProperty("txtSuffix")]
	private ccTextBox _txtSuffix;

	[CompilerGenerated]
	[AccessedThroughProperty("lblLastName")]
	private Label _lblLastName;

	[CompilerGenerated]
	[AccessedThroughProperty("txtLastName")]
	private ccTextBox _txtLastName;

	[CompilerGenerated]
	[AccessedThroughProperty("lblMiddleName")]
	private Label _lblMiddleName;

	[CompilerGenerated]
	[AccessedThroughProperty("txtMiddleName")]
	private ccTextBox _txtMiddleName;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFirstName")]
	private Label _lblFirstName;

	[CompilerGenerated]
	[AccessedThroughProperty("txtFirstName")]
	private ccTextBox _txtFirstName;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCode")]
	private Label _lblCode;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCodeNumber")]
	private Label _lblCodeNumber;

	[CompilerGenerated]
	[AccessedThroughProperty("grpBusinessDetail")]
	private GroupBox _grpBusinessDetail;

	[CompilerGenerated]
	[AccessedThroughProperty("txtRODCode")]
	private ccTextBox _txtRODCode;

	[CompilerGenerated]
	[AccessedThroughProperty("lblRODCode")]
	private Label _lblRODCode;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNatureBusiness")]
	private Label _lblNatureBusiness;

	[CompilerGenerated]
	[AccessedThroughProperty("txtNatureBusiness")]
	private ccTextBox _txtNatureBusiness;

	[CompilerGenerated]
	[AccessedThroughProperty("lblBusinessName")]
	private Label _lblBusinessName;

	[CompilerGenerated]
	[AccessedThroughProperty("txtBusinessName")]
	private ccTextBox _txtBusinessName;

	[CompilerGenerated]
	[AccessedThroughProperty("txtZipCode")]
	private ccTextBox _txtZipCode;

	[CompilerGenerated]
	[AccessedThroughProperty("lblZipCode")]
	private Label _lblZipCode;

	[CompilerGenerated]
	[AccessedThroughProperty("picDefault")]
	private PictureBox _picDefault;

	[CompilerGenerated]
	[AccessedThroughProperty("picProfile")]
	private PictureBox _picProfile;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlPayroll")]
	private Panel _pnlPayroll;

	[CompilerGenerated]
	[AccessedThroughProperty("grpDayTypeStatus")]
	private GroupBox _grpDayTypeStatus;

	[CompilerGenerated]
	[AccessedThroughProperty("chkNDOTSHRD")]
	private CheckBox _chkNDOTSHRD;

	[CompilerGenerated]
	[AccessedThroughProperty("chkNDOTSH")]
	private CheckBox _chkNDOTSH;

	[CompilerGenerated]
	[AccessedThroughProperty("chkNDOTDHRD")]
	private CheckBox _chkNDOTDHRD;

	[CompilerGenerated]
	[AccessedThroughProperty("chkNDOTRH")]
	private CheckBox _chkNDOTRH;

	[CompilerGenerated]
	[AccessedThroughProperty("chkNDOTDH")]
	private CheckBox _chkNDOTDH;

	[CompilerGenerated]
	[AccessedThroughProperty("chkNDOTRHRD")]
	private CheckBox _chkNDOTRHRD;

	[CompilerGenerated]
	[AccessedThroughProperty("chkNDSHRD")]
	private CheckBox _chkNDSHRD;

	[CompilerGenerated]
	[AccessedThroughProperty("chkNDSH")]
	private CheckBox _chkNDSH;

	[CompilerGenerated]
	[AccessedThroughProperty("chkNDDHRD")]
	private CheckBox _chkNDDHRD;

	[CompilerGenerated]
	[AccessedThroughProperty("chkNDRH")]
	private CheckBox _chkNDRH;

	[CompilerGenerated]
	[AccessedThroughProperty("chkNDDH")]
	private CheckBox _chkNDDH;

	[CompilerGenerated]
	[AccessedThroughProperty("chkNDRHRD")]
	private CheckBox _chkNDRHRD;

	[CompilerGenerated]
	[AccessedThroughProperty("chkOTSHRD")]
	private CheckBox _chkOTSHRD;

	[CompilerGenerated]
	[AccessedThroughProperty("chkOTSH")]
	private CheckBox _chkOTSH;

	[CompilerGenerated]
	[AccessedThroughProperty("chkOTDHRD")]
	private CheckBox _chkOTDHRD;

	[CompilerGenerated]
	[AccessedThroughProperty("chkOTRH")]
	private CheckBox _chkOTRH;

	[CompilerGenerated]
	[AccessedThroughProperty("chkOTDH")]
	private CheckBox _chkOTDH;

	[CompilerGenerated]
	[AccessedThroughProperty("chkOTRHRD")]
	private CheckBox _chkOTRHRD;

	[CompilerGenerated]
	[AccessedThroughProperty("chkNDOTRD")]
	private CheckBox _chkNDOTRD;

	[CompilerGenerated]
	[AccessedThroughProperty("chkOSHRD")]
	private CheckBox _chkOSHRD;

	[CompilerGenerated]
	[AccessedThroughProperty("chkORD")]
	private CheckBox _chkORD;

	[CompilerGenerated]
	[AccessedThroughProperty("chkOSH")]
	private CheckBox _chkOSH;

	[CompilerGenerated]
	[AccessedThroughProperty("chkOTO")]
	private CheckBox _chkOTO;

	[CompilerGenerated]
	[AccessedThroughProperty("chkOTRD")]
	private CheckBox _chkOTRD;

	[CompilerGenerated]
	[AccessedThroughProperty("chkODHRD")]
	private CheckBox _chkODHRD;

	[CompilerGenerated]
	[AccessedThroughProperty("chkORH")]
	private CheckBox _chkORH;

	[CompilerGenerated]
	[AccessedThroughProperty("chkODH")]
	private CheckBox _chkODH;

	[CompilerGenerated]
	[AccessedThroughProperty("chkORHRD")]
	private CheckBox _chkORHRD;

	[CompilerGenerated]
	[AccessedThroughProperty("chkNDO")]
	private CheckBox _chkNDO;

	[CompilerGenerated]
	[AccessedThroughProperty("chkNDOTO")]
	private CheckBox _chkNDOTO;

	[CompilerGenerated]
	[AccessedThroughProperty("chkNDRD")]
	private CheckBox _chkNDRD;

	[CompilerGenerated]
	[AccessedThroughProperty("lblOrdinary")]
	private Label _lblOrdinary;

	[CompilerGenerated]
	[AccessedThroughProperty("lblO")]
	private Label _lblO;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNightDifferentialOvertime")]
	private Label _lblNightDifferentialOvertime;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNightDifferential")]
	private Label _lblNightDifferential;

	[CompilerGenerated]
	[AccessedThroughProperty("lblOvertime")]
	private Label _lblOvertime;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDoubleHolidayRestDay")]
	private Label _lblDoubleHolidayRestDay;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDoubleHoliday")]
	private Label _lblDoubleHoliday;

	[CompilerGenerated]
	[AccessedThroughProperty("lblRegularHolidayRestDay")]
	private Label _lblRegularHolidayRestDay;

	[CompilerGenerated]
	[AccessedThroughProperty("lblSpecialHolidayRestDay")]
	private Label _lblSpecialHolidayRestDay;

	[CompilerGenerated]
	[AccessedThroughProperty("lblRestDay")]
	private Label _lblRestDay;

	[CompilerGenerated]
	[AccessedThroughProperty("lblSpecialHoliday")]
	private Label _lblSpecialHoliday;

	[CompilerGenerated]
	[AccessedThroughProperty("lblRegularHoliday")]
	private Label _lblRegularHoliday;

	[CompilerGenerated]
	[AccessedThroughProperty("chkOO")]
	private CheckBox _chkOO;

	[CompilerGenerated]
	[AccessedThroughProperty("btnCompany")]
	private Button _btnCompany;

	[CompilerGenerated]
	[AccessedThroughProperty("grpPayrollComputation")]
	private GroupBox _grpPayrollComputation;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlSchedule")]
	private Panel _pnlSchedule;

	[CompilerGenerated]
	[AccessedThroughProperty("nudOtherDay")]
	private NumericUpDown _nudOtherDay;

	[CompilerGenerated]
	[AccessedThroughProperty("optIrregular")]
	private RadioButton _optIrregular;

	[CompilerGenerated]
	[AccessedThroughProperty("optRegular")]
	private RadioButton _optRegular;

	[CompilerGenerated]
	[AccessedThroughProperty("grpSignatory")]
	private GroupBox _grpSignatory;

	[CompilerGenerated]
	[AccessedThroughProperty("txtPayrollPaymasterSignatory")]
	private ccTextBox _txtPayrollPaymasterSignatory;

	[CompilerGenerated]
	[AccessedThroughProperty("lblPayrollPaymasterTitle")]
	private Label _lblPayrollPaymasterTitle;

	[CompilerGenerated]
	[AccessedThroughProperty("txtPayrollPaymasterTitle")]
	private ccTextBox _txtPayrollPaymasterTitle;

	[CompilerGenerated]
	[AccessedThroughProperty("lblPaymasterSignatory")]
	private Label _lblPaymasterSignatory;

	[CompilerGenerated]
	[AccessedThroughProperty("txtAdminSignatory")]
	private ccTextBox _txtAdminSignatory;

	[CompilerGenerated]
	[AccessedThroughProperty("lblAdminTitle")]
	private Label _lblAdminTitle;

	[CompilerGenerated]
	[AccessedThroughProperty("txtAdminTitle")]
	private ccTextBox _txtAdminTitle;

	[CompilerGenerated]
	[AccessedThroughProperty("lblAdminSignatory")]
	private Label _lblAdminSignatory;

	[CompilerGenerated]
	[AccessedThroughProperty("btnPayroll")]
	private Button _btnPayroll;

	[CompilerGenerated]
	[AccessedThroughProperty("grpGovernmentIDDetail")]
	private GroupBox _grpGovernmentIDDetail;

	[CompilerGenerated]
	[AccessedThroughProperty("lblPagibig")]
	private Label _lblPagibig;

	[CompilerGenerated]
	[AccessedThroughProperty("txtPagibig")]
	private ccTextBox _txtPagibig;

	[CompilerGenerated]
	[AccessedThroughProperty("lblPhilhealth")]
	private Label _lblPhilhealth;

	[CompilerGenerated]
	[AccessedThroughProperty("txtPhilhealth")]
	private ccTextBox _txtPhilhealth;

	[CompilerGenerated]
	[AccessedThroughProperty("lblSSS")]
	private Label _lblSSS;

	[CompilerGenerated]
	[AccessedThroughProperty("txtSSS")]
	private ccTextBox _txtSSS;

	[CompilerGenerated]
	[AccessedThroughProperty("lblTIN")]
	private Label _lblTIN;

	[CompilerGenerated]
	[AccessedThroughProperty("txtTIN")]
	private ccTextBox _txtTIN;

	[CompilerGenerated]
	[AccessedThroughProperty("nudOtherMonth")]
	private NumericUpDown _nudOtherMonth;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDay")]
	private Label _lblDay;

	[CompilerGenerated]
	[AccessedThroughProperty("lblMonth")]
	private Label _lblMonth;

	[CompilerGenerated]
	[AccessedThroughProperty("txtBIRFormSignatory")]
	private ccTextBox _txtBIRFormSignatory;

	[CompilerGenerated]
	[AccessedThroughProperty("lblBIRFormTitle")]
	private Label _lblBIRFormTitle;

	[CompilerGenerated]
	[AccessedThroughProperty("txtBIRFormTitle")]
	private ccTextBox _txtBIRFormTitle;

	[CompilerGenerated]
	[AccessedThroughProperty("lblBIRFormSignatory")]
	private Label _lblBIRFormSignatory;

	[CompilerGenerated]
	[AccessedThroughProperty("OFDialog")]
	private OpenFileDialog _OFDialog;

	[CompilerGenerated]
	[AccessedThroughProperty("sdlgFolder")]
	private FolderBrowserDialog _sdlgFolder;

	[CompilerGenerated]
	[AccessedThroughProperty("chkNDOTRHSHRD")]
	private CheckBox _chkNDOTRHSHRD;

	[CompilerGenerated]
	[AccessedThroughProperty("chkNDOTRHSH")]
	private CheckBox _chkNDOTRHSH;

	[CompilerGenerated]
	[AccessedThroughProperty("chkNDRHSHRD")]
	private CheckBox _chkNDRHSHRD;

	[CompilerGenerated]
	[AccessedThroughProperty("chkNDRHSH")]
	private CheckBox _chkNDRHSH;

	[CompilerGenerated]
	[AccessedThroughProperty("chkOTRHSHRD")]
	private CheckBox _chkOTRHSHRD;

	[CompilerGenerated]
	[AccessedThroughProperty("chkOTRHSH")]
	private CheckBox _chkOTRHSH;

	[CompilerGenerated]
	[AccessedThroughProperty("chkORHSHRD")]
	private CheckBox _chkORHSHRD;

	[CompilerGenerated]
	[AccessedThroughProperty("chkORHSH")]
	private CheckBox _chkORHSH;

	[CompilerGenerated]
	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[CompilerGenerated]
	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[CompilerGenerated]
	[AccessedThroughProperty("btnPagibig")]
	private Button _btnPagibig;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlPagibig")]
	private Panel _pnlPagibig;

	[CompilerGenerated]
	[AccessedThroughProperty("grpSecurity")]
	private GroupBox _grpSecurity;

	[CompilerGenerated]
	[AccessedThroughProperty("txtSBHeaderCode")]
	private ccTextBox _txtSBHeaderCode;

	[CompilerGenerated]
	[AccessedThroughProperty("lblSBHeader")]
	private Label _lblSBHeader;

	[CompilerGenerated]
	[AccessedThroughProperty("txtSBDetailCode")]
	private ccTextBox _txtSBDetailCode;

	[CompilerGenerated]
	[AccessedThroughProperty("lblSBDetail")]
	private Label _lblSBDetail;

	[CompilerGenerated]
	[AccessedThroughProperty("lblSBBranchCode")]
	private Label _lblSBBranchCode;

	[CompilerGenerated]
	[AccessedThroughProperty("txtSBBranchCode")]
	private ccTextBox _txtSBBranchCode;

	[CompilerGenerated]
	[AccessedThroughProperty("lblSBEmployerID")]
	private Label _lblSBEmployerID;

	[CompilerGenerated]
	[AccessedThroughProperty("txtSBEmployerID")]
	private ccTextBox _txtSBEmployerID;

	[CompilerGenerated]
	[AccessedThroughProperty("grpCustomSetup")]
	private GroupBox _grpCustomSetup;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCustomReportPayroll")]
	private Label _lblCustomReportPayroll;

	[CompilerGenerated]
	[AccessedThroughProperty("btnCustomReportPayroll")]
	private Button _btnCustomReportPayroll;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCustomTransactionPayslipModule")]
	private Label _lblCustomTransactionPayslipModule;

	[CompilerGenerated]
	[AccessedThroughProperty("btnCustomTransactionPayslipModule")]
	private Button _btnCustomTransactionPayslipModule;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCustomTransactionPayrollModule")]
	private Label _lblCustomTransactionPayrollModule;

	[CompilerGenerated]
	[AccessedThroughProperty("btnCustomTransactionPayrollModule")]
	private Button _btnCustomTransactionPayrollModule;

	[CompilerGenerated]
	[AccessedThroughProperty("chkShowAttendancePerDay")]
	private CheckBox _chkShowAttendancePerDay;

	[CompilerGenerated]
	[AccessedThroughProperty("lblShowAttendanceUnitasPerDay")]
	private Label _lblShowAttendanceUnitasPerDay;

	[CompilerGenerated]
	[AccessedThroughProperty("lblNoHour")]
	private Label _lblNoHour;

	[CompilerGenerated]
	[AccessedThroughProperty("chkUseDefaultAttendance")]
	private CheckBox _chkUseDefaultAttendance;

	[CompilerGenerated]
	[AccessedThroughProperty("lblTardinessUndertime")]
	private Label _lblTardinessUndertime;

	[CompilerGenerated]
	[AccessedThroughProperty("lblUseDefaultAttendance")]
	private Label _lblUseDefaultAttendance;

	[CompilerGenerated]
	[AccessedThroughProperty("chkAllowMultipleHoliday")]
	private CheckBox _chkAllowMultipleHoliday;

	[CompilerGenerated]
	[AccessedThroughProperty("lblAllowComputationTax")]
	private Label _lblAllowComputationTax;

	[CompilerGenerated]
	[AccessedThroughProperty("txtNoHour")]
	private ccTextBox _txtNoHour;

	[CompilerGenerated]
	[AccessedThroughProperty("lblShowERContribution")]
	private Label _lblShowERContribution;

	[CompilerGenerated]
	[AccessedThroughProperty("lblAllowMultipleHoliday")]
	private Label _lblAllowMultipleHoliday;

	[CompilerGenerated]
	[AccessedThroughProperty("chkTardinessUndertime")]
	private CheckBox _chkTardinessUndertime;

	[CompilerGenerated]
	[AccessedThroughProperty("chkAllowComputationTax")]
	private CheckBox _chkAllowComputationTax;

	[CompilerGenerated]
	[AccessedThroughProperty("chkShowERContribution")]
	private CheckBox _chkShowERContribution;

	[CompilerGenerated]
	[AccessedThroughProperty("grpStylePayslip")]
	private GroupBox _grpStylePayslip;

	[CompilerGenerated]
	[AccessedThroughProperty("optPayslipVertical3C")]
	private RadioButton _optPayslipVertical3C;

	[CompilerGenerated]
	[AccessedThroughProperty("optPayslipVertical2C")]
	private RadioButton _optPayslipVertical2C;

	[CompilerGenerated]
	[AccessedThroughProperty("optPayslipExcel")]
	private RadioButton _optPayslipExcel;

	[CompilerGenerated]
	[AccessedThroughProperty("optPayslipHorizontal")]
	private RadioButton _optPayslipHorizontal;

	[CompilerGenerated]
	[AccessedThroughProperty("btnCustomHour")]
	private Button _btnCustomHour;

	[CompilerGenerated]
	[AccessedThroughProperty("optPayrollVertical")]
	private RadioButton _optPayrollVertical;

	[CompilerGenerated]
	[AccessedThroughProperty("optPayrollExcel")]
	private RadioButton _optPayrollExcel;

	[CompilerGenerated]
	[AccessedThroughProperty("optPayrollHorizontal")]
	private RadioButton _optPayrollHorizontal;

	[CompilerGenerated]
	[AccessedThroughProperty("grpSSSDetail")]
	private GroupBox _grpSSSDetail;

	[CompilerGenerated]
	[AccessedThroughProperty("lblSSSBranchCode")]
	private Label _lblSSSBranchCode;

	[CompilerGenerated]
	[AccessedThroughProperty("txtSSSBranchCode")]
	private ccTextBox _txtSSSBranchCode;

	[CompilerGenerated]
	[AccessedThroughProperty("grpTaxpayerType")]
	private GroupBox _grpTaxpayerType;

	[CompilerGenerated]
	[AccessedThroughProperty("optCorporation")]
	private RadioButton _optCorporation;

	[CompilerGenerated]
	[AccessedThroughProperty("optIndividual")]
	private RadioButton _optIndividual;

	[CompilerGenerated]
	[AccessedThroughProperty("lblStartDay")]
	private Label _lblStartDay;

	[CompilerGenerated]
	[AccessedThroughProperty("optWeekly")]
	private RadioButton _optWeekly;

	[CompilerGenerated]
	[AccessedThroughProperty("optMonthly")]
	private RadioButton _optMonthly;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbStartDayWeek")]
	private ComboBox _cmbStartDayWeek;

	[CompilerGenerated]
	[AccessedThroughProperty("lblShowTakeHomePay")]
	private Label _lblShowTakeHomePay;

	[CompilerGenerated]
	[AccessedThroughProperty("chkShowTakeHomePay")]
	private CheckBox _chkShowTakeHomePay;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbAdjustment")]
	private ComboBox _cmbAdjustment;

	[CompilerGenerated]
	[AccessedThroughProperty("lblIncludeAdjustment")]
	private Label _lblIncludeAdjustment;

	[CompilerGenerated]
	[AccessedThroughProperty("txtMonthlyMinimumDay")]
	private ccTextBox _txtMonthlyMinimumDay;

	[CompilerGenerated]
	[AccessedThroughProperty("lblMonthlyMinimumDay")]
	private Label _lblMonthlyMinimumDay;

	[CompilerGenerated]
	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCustomReportLeave")]
	private Label _lblCustomReportLeave;

	[CompilerGenerated]
	[AccessedThroughProperty("btnCustomReportLeave")]
	private Button _btnCustomReportLeave;

	[CompilerGenerated]
	[AccessedThroughProperty("chkShowLeavePerDay")]
	private CheckBox _chkShowLeavePerDay;

	[CompilerGenerated]
	[AccessedThroughProperty("lblShowLeaveUnitasPerDay")]
	private Label _lblShowLeaveUnitasPerDay;

	[CompilerGenerated]
	[AccessedThroughProperty("optAdvanceContribution")]
	private GroupBox _optAdvanceContribution;

	[CompilerGenerated]
	[AccessedThroughProperty("optNo")]
	private RadioButton _optNo;

	[CompilerGenerated]
	[AccessedThroughProperty("optYesSemi")]
	private RadioButton _optYesSemi;

	[CompilerGenerated]
	[AccessedThroughProperty("lblAdvanceAmount")]
	private Label _lblAdvanceAmount;

	[CompilerGenerated]
	[AccessedThroughProperty("lblTypeofSchedule")]
	private Label _lblTypeofSchedule;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFirstDay")]
	private Label _lblFirstDay;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDayofWeek")]
	private Label _lblDayofWeek;

	[CompilerGenerated]
	[AccessedThroughProperty("txtAdvanceContribution")]
	private ccTextBox _txtAdvanceContribution;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlType")]
	private Panel _pnlType;

	[CompilerGenerated]
	[AccessedThroughProperty("lblFirstDayData")]
	private Label _lblFirstDayData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDayWeekData")]
	private Label _lblDayWeekData;

	[CompilerGenerated]
	[AccessedThroughProperty("lblTypeScheduleData")]
	private Label _lblTypeScheduleData;

	[CompilerGenerated]
	[AccessedThroughProperty("btnReportCustomDisplay")]
	private Button _btnReportCustomDisplay;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlReportCustomDisplay")]
	private Panel _pnlReportCustomDisplay;

	[CompilerGenerated]
	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDoleSenderPosition")]
	private Label _lblDoleSenderPosition;

	[CompilerGenerated]
	[AccessedThroughProperty("txtDoleSenderPosition")]
	private ccTextBox _txtDoleSenderPosition;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDoleSenderAddress")]
	private Label _lblDoleSenderAddress;

	[CompilerGenerated]
	[AccessedThroughProperty("txtDoleSenderAddress")]
	private ccTextBox _txtDoleSenderAddress;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDoleSenderName")]
	private Label _lblDoleSenderName;

	[CompilerGenerated]
	[AccessedThroughProperty("txtDoleSenderName")]
	private ccTextBox _txtDoleSenderName;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDoleSenderNumber")]
	private Label _lblDoleSenderNumber;

	[CompilerGenerated]
	[AccessedThroughProperty("txtDoleSenderNumber")]
	private ccTextBox _txtDoleSenderNumber;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDoleHeader")]
	private Label _lblDoleHeader;

	[CompilerGenerated]
	[AccessedThroughProperty("txtDoleHeader")]
	private ccTextBox _txtDoleHeader;

	[CompilerGenerated]
	[AccessedThroughProperty("nudAdvanceContributionDay")]
	private NumericUpDown _nudAdvanceContributionDay;

	[CompilerGenerated]
	[AccessedThroughProperty("lblMonthly")]
	private Label _lblMonthly;

	[CompilerGenerated]
	[AccessedThroughProperty("chkMonthNDOTRD")]
	private CheckBox _chkMonthNDOTRD;

	[CompilerGenerated]
	[AccessedThroughProperty("chkMonthORD")]
	private CheckBox _chkMonthORD;

	[CompilerGenerated]
	[AccessedThroughProperty("chkMonthOTRD")]
	private CheckBox _chkMonthOTRD;

	[CompilerGenerated]
	[AccessedThroughProperty("chkMonthNDRD")]
	private CheckBox _chkMonthNDRD;

	[CompilerGenerated]
	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[CompilerGenerated]
	[AccessedThroughProperty("grp2316")]
	private GroupBox _grp2316;

	[CompilerGenerated]
	[AccessedThroughProperty("txtFileName")]
	private ccTextBox _txtFileName;

	[CompilerGenerated]
	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[CompilerGenerated]
	[AccessedThroughProperty("grpOtherComputation")]
	private GroupBox _grpOtherComputation;

	[CompilerGenerated]
	[AccessedThroughProperty("chkTripFeature")]
	private CheckBox _chkTripFeature;

	[CompilerGenerated]
	[AccessedThroughProperty("lblTripFeatureON")]
	private Label _lblTripFeatureON;

	[CompilerGenerated]
	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[CompilerGenerated]
	[AccessedThroughProperty("lblHMOON")]
	private Label _lblHMOON;

	[CompilerGenerated]
	[AccessedThroughProperty("lblBenefitUOON")]
	private Label _lblBenefitUOON;

	[CompilerGenerated]
	[AccessedThroughProperty("chkHMO")]
	private CheckBox _chkHMO;

	[CompilerGenerated]
	[AccessedThroughProperty("chkBenefitUO")]
	private CheckBox _chkBenefitUO;

	[CompilerGenerated]
	[AccessedThroughProperty("chkLoanBalanceDisplay")]
	private CheckBox _chkLoanBalanceDisplay;

	[CompilerGenerated]
	[AccessedThroughProperty("lblLoanBalanceDisplay")]
	private Label _lblLoanBalanceDisplay;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlWeekDetail")]
	private Panel _pnlWeekDetail;

	[CompilerGenerated]
	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[CompilerGenerated]
	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[CompilerGenerated]
	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[CompilerGenerated]
	[AccessedThroughProperty("txtRemark2")]
	private ccTextBox _txtRemark2;

	[CompilerGenerated]
	[AccessedThroughProperty("txtRemark1")]
	private ccTextBox _txtRemark1;

	[CompilerGenerated]
	[AccessedThroughProperty("txtAdvance1")]
	private ccTextBox _txtAdvance1;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbBase1")]
	private ComboBox _cmbBase1;

	[CompilerGenerated]
	[AccessedThroughProperty("txtAdvance3")]
	private ccTextBox _txtAdvance3;

	[CompilerGenerated]
	[AccessedThroughProperty("txtAdvance2")]
	private ccTextBox _txtAdvance2;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbBase3")]
	private ComboBox _cmbBase3;

	[CompilerGenerated]
	[AccessedThroughProperty("cmbBase2")]
	private ComboBox _cmbBase2;

	[CompilerGenerated]
	[AccessedThroughProperty("txtRemark3")]
	private ccTextBox _txtRemark3;

	[CompilerGenerated]
	[AccessedThroughProperty("lblAAdvanceAmount")]
	private Label _lblAAdvanceAmount;

	[CompilerGenerated]
	[AccessedThroughProperty("lblAdvanceBase")]
	private Label _lblAdvanceBase;

	[CompilerGenerated]
	[AccessedThroughProperty("lblAdvanceRemark")]
	private Label _lblAdvanceRemark;

	[CompilerGenerated]
	[AccessedThroughProperty("optYesWeeklySpecific")]
	private RadioButton _optYesWeeklySpecific;

	[CompilerGenerated]
	[AccessedThroughProperty("optYesWeekly")]
	private RadioButton _optYesWeekly;

	[CompilerGenerated]
	[AccessedThroughProperty("grpInclude")]
	private GroupBox _grpInclude;

	[CompilerGenerated]
	[AccessedThroughProperty("chkMonthly")]
	private CheckBox _chkMonthly;

	[CompilerGenerated]
	[AccessedThroughProperty("chkDaily")]
	private CheckBox _chkDaily;

	[CompilerGenerated]
	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[CompilerGenerated]
	[AccessedThroughProperty("optPayslipThreeWay")]
	private RadioButton _optPayslipThreeWay;

	[CompilerGenerated]
	[AccessedThroughProperty("optPayslipTwoWay")]
	private RadioButton _optPayslipTwoWay;

	[CompilerGenerated]
	[AccessedThroughProperty("optPayslipNoSeparation")]
	private RadioButton _optPayslipNoSeparation;

	[CompilerGenerated]
	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[CompilerGenerated]
	[AccessedThroughProperty("grpSourceRate")]
	private GroupBox _grpSourceRate;

	[CompilerGenerated]
	[AccessedThroughProperty("opt2SourceRate")]
	private RadioButton _opt2SourceRate;

	[CompilerGenerated]
	[AccessedThroughProperty("opt1SourceRate")]
	private RadioButton _opt1SourceRate;

	private Collection arrRate;

	private bool blnPass;

	internal virtual Panel pnlCompany
	{
		[CompilerGenerated]
		get
		{
			return _pnlCompany;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlCompany = value;
		}
	}

	internal virtual TextBox txtPath
	{
		[CompilerGenerated]
		get
		{
			return _txtPath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtPath = value;
		}
	}

	internal virtual GroupBox grpContact
	{
		[CompilerGenerated]
		get
		{
			return _grpContact;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpContact = value;
		}
	}

	internal virtual Label lblStreet
	{
		[CompilerGenerated]
		get
		{
			return _lblStreet;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblStreet = value;
		}
	}

	internal virtual Label lblCity
	{
		[CompilerGenerated]
		get
		{
			return _lblCity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblCity = value;
		}
	}

	internal virtual Label lblProvince
	{
		[CompilerGenerated]
		get
		{
			return _lblProvince;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblProvince = value;
		}
	}

	internal virtual TextBox txtStreet
	{
		[CompilerGenerated]
		get
		{
			return _txtStreet;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtStreet = value;
		}
	}

	internal virtual ComboBox cmbCity
	{
		[CompilerGenerated]
		get
		{
			return _cmbCity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmbCity = value;
		}
	}

	internal virtual ComboBox cmbProvince
	{
		[CompilerGenerated]
		get
		{
			return _cmbProvince;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = cmbProvince_SelectedIndexChanged;
			ComboBox comboBox = _cmbProvince;
			if (comboBox != null)
			{
				comboBox.SelectedValueChanged -= value2;
			}
			_cmbProvince = value;
			comboBox = _cmbProvince;
			if (comboBox != null)
			{
				comboBox.SelectedValueChanged += value2;
			}
		}
	}

	internal virtual Label lblEmail
	{
		[CompilerGenerated]
		get
		{
			return _lblEmail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblEmail = value;
		}
	}

	internal virtual ccTextBox txtEmail
	{
		[CompilerGenerated]
		get
		{
			return _txtEmail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtEmail = value;
		}
	}

	internal virtual Label lblPhone
	{
		[CompilerGenerated]
		get
		{
			return _lblPhone;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblPhone = value;
		}
	}

	internal virtual ccTextBox txtPhone
	{
		[CompilerGenerated]
		get
		{
			return _txtPhone;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtPhone = value;
		}
	}

	internal virtual GroupBox grpName
	{
		[CompilerGenerated]
		get
		{
			return _grpName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpName = value;
		}
	}

	internal virtual Label lblSuffix
	{
		[CompilerGenerated]
		get
		{
			return _lblSuffix;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblSuffix = value;
		}
	}

	internal virtual ccTextBox txtSuffix
	{
		[CompilerGenerated]
		get
		{
			return _txtSuffix;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtSuffix = value;
		}
	}

	internal virtual Label lblLastName
	{
		[CompilerGenerated]
		get
		{
			return _lblLastName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblLastName = value;
		}
	}

	internal virtual ccTextBox txtLastName
	{
		[CompilerGenerated]
		get
		{
			return _txtLastName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtLastName = value;
		}
	}

	internal virtual Label lblMiddleName
	{
		[CompilerGenerated]
		get
		{
			return _lblMiddleName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblMiddleName = value;
		}
	}

	internal virtual ccTextBox txtMiddleName
	{
		[CompilerGenerated]
		get
		{
			return _txtMiddleName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtMiddleName = value;
		}
	}

	internal virtual Label lblFirstName
	{
		[CompilerGenerated]
		get
		{
			return _lblFirstName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblFirstName = value;
		}
	}

	internal virtual ccTextBox txtFirstName
	{
		[CompilerGenerated]
		get
		{
			return _txtFirstName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtFirstName = value;
		}
	}

	internal virtual Label lblCode
	{
		[CompilerGenerated]
		get
		{
			return _lblCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblCode = value;
		}
	}

	internal virtual Label lblCodeNumber
	{
		[CompilerGenerated]
		get
		{
			return _lblCodeNumber;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblCodeNumber = value;
		}
	}

	internal virtual GroupBox grpBusinessDetail
	{
		[CompilerGenerated]
		get
		{
			return _grpBusinessDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpBusinessDetail = value;
		}
	}

	internal virtual ccTextBox txtRODCode
	{
		[CompilerGenerated]
		get
		{
			return _txtRODCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtRODCode = value;
		}
	}

	internal virtual Label lblRODCode
	{
		[CompilerGenerated]
		get
		{
			return _lblRODCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblRODCode = value;
		}
	}

	internal virtual Label lblNatureBusiness
	{
		[CompilerGenerated]
		get
		{
			return _lblNatureBusiness;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblNatureBusiness = value;
		}
	}

	internal virtual ccTextBox txtNatureBusiness
	{
		[CompilerGenerated]
		get
		{
			return _txtNatureBusiness;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNatureBusiness = value;
		}
	}

	internal virtual Label lblBusinessName
	{
		[CompilerGenerated]
		get
		{
			return _lblBusinessName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblBusinessName = value;
		}
	}

	internal virtual ccTextBox txtBusinessName
	{
		[CompilerGenerated]
		get
		{
			return _txtBusinessName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtBusinessName = value;
		}
	}

	internal virtual ccTextBox txtZipCode
	{
		[CompilerGenerated]
		get
		{
			return _txtZipCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtZipCode = value;
		}
	}

	internal virtual Label lblZipCode
	{
		[CompilerGenerated]
		get
		{
			return _lblZipCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblZipCode = value;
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
			EventHandler value2 = picDefault_DoubleClick;
			PictureBox pictureBox = _picDefault;
			if (pictureBox != null)
			{
				pictureBox.Click -= value2;
			}
			_picDefault = value;
			pictureBox = _picDefault;
			if (pictureBox != null)
			{
				pictureBox.Click += value2;
			}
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
			EventHandler value2 = picProfile_DoubleClick;
			PictureBox pictureBox = _picProfile;
			if (pictureBox != null)
			{
				pictureBox.Click -= value2;
			}
			_picProfile = value;
			pictureBox = _picProfile;
			if (pictureBox != null)
			{
				pictureBox.Click += value2;
			}
		}
	}

	internal virtual Panel pnlPayroll
	{
		[CompilerGenerated]
		get
		{
			return _pnlPayroll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlPayroll = value;
		}
	}

	internal virtual GroupBox grpDayTypeStatus
	{
		[CompilerGenerated]
		get
		{
			return _grpDayTypeStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpDayTypeStatus = value;
		}
	}

	internal virtual CheckBox chkNDOTSHRD
	{
		[CompilerGenerated]
		get
		{
			return _chkNDOTSHRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkNDOTSHRD = value;
		}
	}

	internal virtual CheckBox chkNDOTSH
	{
		[CompilerGenerated]
		get
		{
			return _chkNDOTSH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkNDOTSH = value;
		}
	}

	internal virtual CheckBox chkNDOTDHRD
	{
		[CompilerGenerated]
		get
		{
			return _chkNDOTDHRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkNDOTDHRD = value;
		}
	}

	internal virtual CheckBox chkNDOTRH
	{
		[CompilerGenerated]
		get
		{
			return _chkNDOTRH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkNDOTRH = value;
		}
	}

	internal virtual CheckBox chkNDOTDH
	{
		[CompilerGenerated]
		get
		{
			return _chkNDOTDH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkNDOTDH = value;
		}
	}

	internal virtual CheckBox chkNDOTRHRD
	{
		[CompilerGenerated]
		get
		{
			return _chkNDOTRHRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkNDOTRHRD = value;
		}
	}

	internal virtual CheckBox chkNDSHRD
	{
		[CompilerGenerated]
		get
		{
			return _chkNDSHRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkNDSHRD = value;
		}
	}

	internal virtual CheckBox chkNDSH
	{
		[CompilerGenerated]
		get
		{
			return _chkNDSH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkNDSH = value;
		}
	}

	internal virtual CheckBox chkNDDHRD
	{
		[CompilerGenerated]
		get
		{
			return _chkNDDHRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkNDDHRD = value;
		}
	}

	internal virtual CheckBox chkNDRH
	{
		[CompilerGenerated]
		get
		{
			return _chkNDRH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkNDRH = value;
		}
	}

	internal virtual CheckBox chkNDDH
	{
		[CompilerGenerated]
		get
		{
			return _chkNDDH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkNDDH = value;
		}
	}

	internal virtual CheckBox chkNDRHRD
	{
		[CompilerGenerated]
		get
		{
			return _chkNDRHRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkNDRHRD = value;
		}
	}

	internal virtual CheckBox chkOTSHRD
	{
		[CompilerGenerated]
		get
		{
			return _chkOTSHRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkOTSHRD = value;
		}
	}

	internal virtual CheckBox chkOTSH
	{
		[CompilerGenerated]
		get
		{
			return _chkOTSH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkOTSH = value;
		}
	}

	internal virtual CheckBox chkOTDHRD
	{
		[CompilerGenerated]
		get
		{
			return _chkOTDHRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkOTDHRD = value;
		}
	}

	internal virtual CheckBox chkOTRH
	{
		[CompilerGenerated]
		get
		{
			return _chkOTRH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkOTRH = value;
		}
	}

	internal virtual CheckBox chkOTDH
	{
		[CompilerGenerated]
		get
		{
			return _chkOTDH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkOTDH = value;
		}
	}

	internal virtual CheckBox chkOTRHRD
	{
		[CompilerGenerated]
		get
		{
			return _chkOTRHRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkOTRHRD = value;
		}
	}

	internal virtual CheckBox chkNDOTRD
	{
		[CompilerGenerated]
		get
		{
			return _chkNDOTRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkNDOTRD = value;
		}
	}

	internal virtual CheckBox chkOSHRD
	{
		[CompilerGenerated]
		get
		{
			return _chkOSHRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkOSHRD = value;
		}
	}

	internal virtual CheckBox chkORD
	{
		[CompilerGenerated]
		get
		{
			return _chkORD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkORD = value;
		}
	}

	internal virtual CheckBox chkOSH
	{
		[CompilerGenerated]
		get
		{
			return _chkOSH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkOSH = value;
		}
	}

	internal virtual CheckBox chkOTO
	{
		[CompilerGenerated]
		get
		{
			return _chkOTO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkOTO = value;
		}
	}

	internal virtual CheckBox chkOTRD
	{
		[CompilerGenerated]
		get
		{
			return _chkOTRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkOTRD = value;
		}
	}

	internal virtual CheckBox chkODHRD
	{
		[CompilerGenerated]
		get
		{
			return _chkODHRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkODHRD = value;
		}
	}

	internal virtual CheckBox chkORH
	{
		[CompilerGenerated]
		get
		{
			return _chkORH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkORH = value;
		}
	}

	internal virtual CheckBox chkODH
	{
		[CompilerGenerated]
		get
		{
			return _chkODH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkODH = value;
		}
	}

	internal virtual CheckBox chkORHRD
	{
		[CompilerGenerated]
		get
		{
			return _chkORHRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkORHRD = value;
		}
	}

	internal virtual CheckBox chkNDO
	{
		[CompilerGenerated]
		get
		{
			return _chkNDO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkNDO = value;
		}
	}

	internal virtual CheckBox chkNDOTO
	{
		[CompilerGenerated]
		get
		{
			return _chkNDOTO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkNDOTO = value;
		}
	}

	internal virtual CheckBox chkNDRD
	{
		[CompilerGenerated]
		get
		{
			return _chkNDRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkNDRD = value;
		}
	}

	internal virtual Label lblOrdinary
	{
		[CompilerGenerated]
		get
		{
			return _lblOrdinary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblOrdinary = value;
		}
	}

	internal virtual Label lblO
	{
		[CompilerGenerated]
		get
		{
			return _lblO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblO = value;
		}
	}

	internal virtual Label lblNightDifferentialOvertime
	{
		[CompilerGenerated]
		get
		{
			return _lblNightDifferentialOvertime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblNightDifferentialOvertime = value;
		}
	}

	internal virtual Label lblNightDifferential
	{
		[CompilerGenerated]
		get
		{
			return _lblNightDifferential;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblNightDifferential = value;
		}
	}

	internal virtual Label lblOvertime
	{
		[CompilerGenerated]
		get
		{
			return _lblOvertime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblOvertime = value;
		}
	}

	internal virtual Label lblDoubleHolidayRestDay
	{
		[CompilerGenerated]
		get
		{
			return _lblDoubleHolidayRestDay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDoubleHolidayRestDay = value;
		}
	}

	internal virtual Label lblDoubleHoliday
	{
		[CompilerGenerated]
		get
		{
			return _lblDoubleHoliday;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDoubleHoliday = value;
		}
	}

	internal virtual Label lblRegularHolidayRestDay
	{
		[CompilerGenerated]
		get
		{
			return _lblRegularHolidayRestDay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblRegularHolidayRestDay = value;
		}
	}

	internal virtual Label lblSpecialHolidayRestDay
	{
		[CompilerGenerated]
		get
		{
			return _lblSpecialHolidayRestDay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblSpecialHolidayRestDay = value;
		}
	}

	internal virtual Label lblRestDay
	{
		[CompilerGenerated]
		get
		{
			return _lblRestDay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblRestDay = value;
		}
	}

	internal virtual Label lblSpecialHoliday
	{
		[CompilerGenerated]
		get
		{
			return _lblSpecialHoliday;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblSpecialHoliday = value;
		}
	}

	internal virtual Label lblRegularHoliday
	{
		[CompilerGenerated]
		get
		{
			return _lblRegularHoliday;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblRegularHoliday = value;
		}
	}

	internal virtual CheckBox chkOO
	{
		[CompilerGenerated]
		get
		{
			return _chkOO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkOO = value;
		}
	}

	internal virtual Button btnCompany
	{
		[CompilerGenerated]
		get
		{
			return _btnCompany;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnCompany_Click;
			Button button = _btnCompany;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnCompany = value;
			button = _btnCompany;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual GroupBox grpPayrollComputation
	{
		[CompilerGenerated]
		get
		{
			return _grpPayrollComputation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpPayrollComputation = value;
		}
	}

	internal virtual Panel pnlSchedule
	{
		[CompilerGenerated]
		get
		{
			return _pnlSchedule;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlSchedule = value;
		}
	}

	internal virtual NumericUpDown nudOtherDay
	{
		[CompilerGenerated]
		get
		{
			return _nudOtherDay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_nudOtherDay = value;
		}
	}

	internal virtual RadioButton optIrregular
	{
		[CompilerGenerated]
		get
		{
			return _optIrregular;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optOther_CheckedChanged;
			RadioButton radioButton = _optIrregular;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optIrregular = value;
			radioButton = _optIrregular;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optRegular
	{
		[CompilerGenerated]
		get
		{
			return _optRegular;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optRegular_CheckedChanged;
			RadioButton radioButton = _optRegular;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optRegular = value;
			radioButton = _optRegular;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpSignatory
	{
		[CompilerGenerated]
		get
		{
			return _grpSignatory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpSignatory = value;
		}
	}

	internal virtual ccTextBox txtPayrollPaymasterSignatory
	{
		[CompilerGenerated]
		get
		{
			return _txtPayrollPaymasterSignatory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtPayrollPaymasterSignatory = value;
		}
	}

	internal virtual Label lblPayrollPaymasterTitle
	{
		[CompilerGenerated]
		get
		{
			return _lblPayrollPaymasterTitle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblPayrollPaymasterTitle = value;
		}
	}

	internal virtual ccTextBox txtPayrollPaymasterTitle
	{
		[CompilerGenerated]
		get
		{
			return _txtPayrollPaymasterTitle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtPayrollPaymasterTitle = value;
		}
	}

	internal virtual Label lblPaymasterSignatory
	{
		[CompilerGenerated]
		get
		{
			return _lblPaymasterSignatory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblPaymasterSignatory = value;
		}
	}

	internal virtual ccTextBox txtAdminSignatory
	{
		[CompilerGenerated]
		get
		{
			return _txtAdminSignatory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtAdminSignatory = value;
		}
	}

	internal virtual Label lblAdminTitle
	{
		[CompilerGenerated]
		get
		{
			return _lblAdminTitle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblAdminTitle = value;
		}
	}

	internal virtual ccTextBox txtAdminTitle
	{
		[CompilerGenerated]
		get
		{
			return _txtAdminTitle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtAdminTitle = value;
		}
	}

	internal virtual Label lblAdminSignatory
	{
		[CompilerGenerated]
		get
		{
			return _lblAdminSignatory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblAdminSignatory = value;
		}
	}

	internal virtual Button btnPayroll
	{
		[CompilerGenerated]
		get
		{
			return _btnPayroll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnPayroll_Click;
			Button button = _btnPayroll;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnPayroll = value;
			button = _btnPayroll;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual GroupBox grpGovernmentIDDetail
	{
		[CompilerGenerated]
		get
		{
			return _grpGovernmentIDDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpGovernmentIDDetail = value;
		}
	}

	internal virtual Label lblPagibig
	{
		[CompilerGenerated]
		get
		{
			return _lblPagibig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblPagibig = value;
		}
	}

	internal virtual ccTextBox txtPagibig
	{
		[CompilerGenerated]
		get
		{
			return _txtPagibig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtPagibig = value;
		}
	}

	internal virtual Label lblPhilhealth
	{
		[CompilerGenerated]
		get
		{
			return _lblPhilhealth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblPhilhealth = value;
		}
	}

	internal virtual ccTextBox txtPhilhealth
	{
		[CompilerGenerated]
		get
		{
			return _txtPhilhealth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtPhilhealth = value;
		}
	}

	internal virtual Label lblSSS
	{
		[CompilerGenerated]
		get
		{
			return _lblSSS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblSSS = value;
		}
	}

	internal virtual ccTextBox txtSSS
	{
		[CompilerGenerated]
		get
		{
			return _txtSSS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtSSS = value;
		}
	}

	internal virtual Label lblTIN
	{
		[CompilerGenerated]
		get
		{
			return _lblTIN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblTIN = value;
		}
	}

	internal virtual ccTextBox txtTIN
	{
		[CompilerGenerated]
		get
		{
			return _txtTIN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtTIN = value;
		}
	}

	internal virtual NumericUpDown nudOtherMonth
	{
		[CompilerGenerated]
		get
		{
			return _nudOtherMonth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_nudOtherMonth = value;
		}
	}

	internal virtual Label lblDay
	{
		[CompilerGenerated]
		get
		{
			return _lblDay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDay = value;
		}
	}

	internal virtual Label lblMonth
	{
		[CompilerGenerated]
		get
		{
			return _lblMonth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblMonth = value;
		}
	}

	internal virtual ccTextBox txtBIRFormSignatory
	{
		[CompilerGenerated]
		get
		{
			return _txtBIRFormSignatory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtBIRFormSignatory = value;
		}
	}

	internal virtual Label lblBIRFormTitle
	{
		[CompilerGenerated]
		get
		{
			return _lblBIRFormTitle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblBIRFormTitle = value;
		}
	}

	internal virtual ccTextBox txtBIRFormTitle
	{
		[CompilerGenerated]
		get
		{
			return _txtBIRFormTitle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtBIRFormTitle = value;
		}
	}

	internal virtual Label lblBIRFormSignatory
	{
		[CompilerGenerated]
		get
		{
			return _lblBIRFormSignatory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblBIRFormSignatory = value;
		}
	}

	internal virtual OpenFileDialog OFDialog
	{
		[CompilerGenerated]
		get
		{
			return _OFDialog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_OFDialog = value;
		}
	}

	internal virtual FolderBrowserDialog sdlgFolder
	{
		[CompilerGenerated]
		get
		{
			return _sdlgFolder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_sdlgFolder = value;
		}
	}

	internal virtual CheckBox chkNDOTRHSHRD
	{
		[CompilerGenerated]
		get
		{
			return _chkNDOTRHSHRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkNDOTRHSHRD = value;
		}
	}

	internal virtual CheckBox chkNDOTRHSH
	{
		[CompilerGenerated]
		get
		{
			return _chkNDOTRHSH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkNDOTRHSH = value;
		}
	}

	internal virtual CheckBox chkNDRHSHRD
	{
		[CompilerGenerated]
		get
		{
			return _chkNDRHSHRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkNDRHSHRD = value;
		}
	}

	internal virtual CheckBox chkNDRHSH
	{
		[CompilerGenerated]
		get
		{
			return _chkNDRHSH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkNDRHSH = value;
		}
	}

	internal virtual CheckBox chkOTRHSHRD
	{
		[CompilerGenerated]
		get
		{
			return _chkOTRHSHRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkOTRHSHRD = value;
		}
	}

	internal virtual CheckBox chkOTRHSH
	{
		[CompilerGenerated]
		get
		{
			return _chkOTRHSH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkOTRHSH = value;
		}
	}

	internal virtual CheckBox chkORHSHRD
	{
		[CompilerGenerated]
		get
		{
			return _chkORHSHRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkORHSHRD = value;
		}
	}

	internal virtual CheckBox chkORHSH
	{
		[CompilerGenerated]
		get
		{
			return _chkORHSH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkORHSH = value;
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

	internal virtual Button btnPagibig
	{
		[CompilerGenerated]
		get
		{
			return _btnPagibig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnPagibig_Click;
			Button button = _btnPagibig;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnPagibig = value;
			button = _btnPagibig;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Panel pnlPagibig
	{
		[CompilerGenerated]
		get
		{
			return _pnlPagibig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlPagibig = value;
		}
	}

	internal virtual GroupBox grpSecurity
	{
		[CompilerGenerated]
		get
		{
			return _grpSecurity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpSecurity = value;
		}
	}

	internal virtual ccTextBox txtSBHeaderCode
	{
		[CompilerGenerated]
		get
		{
			return _txtSBHeaderCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtSBHeaderCode = value;
		}
	}

	internal virtual Label lblSBHeader
	{
		[CompilerGenerated]
		get
		{
			return _lblSBHeader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblSBHeader = value;
		}
	}

	internal virtual ccTextBox txtSBDetailCode
	{
		[CompilerGenerated]
		get
		{
			return _txtSBDetailCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtSBDetailCode = value;
		}
	}

	internal virtual Label lblSBDetail
	{
		[CompilerGenerated]
		get
		{
			return _lblSBDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblSBDetail = value;
		}
	}

	internal virtual Label lblSBBranchCode
	{
		[CompilerGenerated]
		get
		{
			return _lblSBBranchCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblSBBranchCode = value;
		}
	}

	internal virtual ccTextBox txtSBBranchCode
	{
		[CompilerGenerated]
		get
		{
			return _txtSBBranchCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtSBBranchCode = value;
		}
	}

	internal virtual Label lblSBEmployerID
	{
		[CompilerGenerated]
		get
		{
			return _lblSBEmployerID;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblSBEmployerID = value;
		}
	}

	internal virtual ccTextBox txtSBEmployerID
	{
		[CompilerGenerated]
		get
		{
			return _txtSBEmployerID;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtSBEmployerID = value;
		}
	}

	internal virtual GroupBox grpCustomSetup
	{
		[CompilerGenerated]
		get
		{
			return _grpCustomSetup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpCustomSetup = value;
		}
	}

	internal virtual Label lblCustomReportPayroll
	{
		[CompilerGenerated]
		get
		{
			return _lblCustomReportPayroll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblCustomReportPayroll = value;
		}
	}

	internal virtual Button btnCustomReportPayroll
	{
		[CompilerGenerated]
		get
		{
			return _btnCustomReportPayroll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_btnCustomReportPayroll = value;
		}
	}

	internal virtual Label lblCustomTransactionPayslipModule
	{
		[CompilerGenerated]
		get
		{
			return _lblCustomTransactionPayslipModule;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblCustomTransactionPayslipModule = value;
		}
	}

	internal virtual Button btnCustomTransactionPayslipModule
	{
		[CompilerGenerated]
		get
		{
			return _btnCustomTransactionPayslipModule;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_btnCustomTransactionPayslipModule = value;
		}
	}

	internal virtual Label lblCustomTransactionPayrollModule
	{
		[CompilerGenerated]
		get
		{
			return _lblCustomTransactionPayrollModule;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblCustomTransactionPayrollModule = value;
		}
	}

	internal virtual Button btnCustomTransactionPayrollModule
	{
		[CompilerGenerated]
		get
		{
			return _btnCustomTransactionPayrollModule;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_btnCustomTransactionPayrollModule = value;
		}
	}

	internal virtual CheckBox chkShowAttendancePerDay
	{
		[CompilerGenerated]
		get
		{
			return _chkShowAttendancePerDay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkShowAttendancePerDay = value;
		}
	}

	internal virtual Label lblShowAttendanceUnitasPerDay
	{
		[CompilerGenerated]
		get
		{
			return _lblShowAttendanceUnitasPerDay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblShowAttendanceUnitasPerDay = value;
		}
	}

	internal virtual Label lblNoHour
	{
		[CompilerGenerated]
		get
		{
			return _lblNoHour;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblNoHour = value;
		}
	}

	internal virtual CheckBox chkUseDefaultAttendance
	{
		[CompilerGenerated]
		get
		{
			return _chkUseDefaultAttendance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkUseDefaultAttendance = value;
		}
	}

	internal virtual Label lblTardinessUndertime
	{
		[CompilerGenerated]
		get
		{
			return _lblTardinessUndertime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblTardinessUndertime = value;
		}
	}

	internal virtual Label lblUseDefaultAttendance
	{
		[CompilerGenerated]
		get
		{
			return _lblUseDefaultAttendance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblUseDefaultAttendance = value;
		}
	}

	internal virtual CheckBox chkAllowMultipleHoliday
	{
		[CompilerGenerated]
		get
		{
			return _chkAllowMultipleHoliday;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkAllowMultipleHoliday = value;
		}
	}

	internal virtual Label lblAllowComputationTax
	{
		[CompilerGenerated]
		get
		{
			return _lblAllowComputationTax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblAllowComputationTax = value;
		}
	}

	internal virtual ccTextBox txtNoHour
	{
		[CompilerGenerated]
		get
		{
			return _txtNoHour;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNoHour = value;
		}
	}

	internal virtual Label lblShowERContribution
	{
		[CompilerGenerated]
		get
		{
			return _lblShowERContribution;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblShowERContribution = value;
		}
	}

	internal virtual Label lblAllowMultipleHoliday
	{
		[CompilerGenerated]
		get
		{
			return _lblAllowMultipleHoliday;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblAllowMultipleHoliday = value;
		}
	}

	internal virtual CheckBox chkTardinessUndertime
	{
		[CompilerGenerated]
		get
		{
			return _chkTardinessUndertime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkTardinessUndertime = value;
		}
	}

	internal virtual CheckBox chkAllowComputationTax
	{
		[CompilerGenerated]
		get
		{
			return _chkAllowComputationTax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkAllowComputationTax = value;
		}
	}

	internal virtual CheckBox chkShowERContribution
	{
		[CompilerGenerated]
		get
		{
			return _chkShowERContribution;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkShowERContribution = value;
		}
	}

	internal virtual GroupBox grpStylePayslip
	{
		[CompilerGenerated]
		get
		{
			return _grpStylePayslip;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpStylePayslip = value;
		}
	}

	internal virtual RadioButton optPayslipVertical3C
	{
		[CompilerGenerated]
		get
		{
			return _optPayslipVertical3C;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optPayslipVertical3C = value;
		}
	}

	internal virtual RadioButton optPayslipVertical2C
	{
		[CompilerGenerated]
		get
		{
			return _optPayslipVertical2C;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optPayslipVertical2C = value;
		}
	}

	internal virtual RadioButton optPayslipExcel
	{
		[CompilerGenerated]
		get
		{
			return _optPayslipExcel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optPayslipExcel = value;
		}
	}

	internal virtual RadioButton optPayslipHorizontal
	{
		[CompilerGenerated]
		get
		{
			return _optPayslipHorizontal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optPayslipHorizontal = value;
		}
	}

	internal virtual Button btnCustomHour
	{
		[CompilerGenerated]
		get
		{
			return _btnCustomHour;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_btnCustomHour = value;
		}
	}

	internal virtual RadioButton optPayrollVertical
	{
		[CompilerGenerated]
		get
		{
			return _optPayrollVertical;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optPayrollVertical = value;
		}
	}

	internal virtual RadioButton optPayrollExcel
	{
		[CompilerGenerated]
		get
		{
			return _optPayrollExcel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optPayrollExcel = value;
		}
	}

	internal virtual RadioButton optPayrollHorizontal
	{
		[CompilerGenerated]
		get
		{
			return _optPayrollHorizontal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optPayrollHorizontal = value;
		}
	}

	internal virtual GroupBox grpSSSDetail
	{
		[CompilerGenerated]
		get
		{
			return _grpSSSDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpSSSDetail = value;
		}
	}

	internal virtual Label lblSSSBranchCode
	{
		[CompilerGenerated]
		get
		{
			return _lblSSSBranchCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblSSSBranchCode = value;
		}
	}

	internal virtual ccTextBox txtSSSBranchCode
	{
		[CompilerGenerated]
		get
		{
			return _txtSSSBranchCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtSSSBranchCode = value;
		}
	}

	internal virtual GroupBox grpTaxpayerType
	{
		[CompilerGenerated]
		get
		{
			return _grpTaxpayerType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpTaxpayerType = value;
		}
	}

	internal virtual RadioButton optCorporation
	{
		[CompilerGenerated]
		get
		{
			return _optCorporation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optCorporation = value;
		}
	}

	internal virtual RadioButton optIndividual
	{
		[CompilerGenerated]
		get
		{
			return _optIndividual;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optIndividual = value;
		}
	}

	internal virtual Label lblStartDay
	{
		[CompilerGenerated]
		get
		{
			return _lblStartDay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblStartDay = value;
		}
	}

	internal virtual RadioButton optWeekly
	{
		[CompilerGenerated]
		get
		{
			return _optWeekly;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optWeekly = value;
		}
	}

	internal virtual RadioButton optMonthly
	{
		[CompilerGenerated]
		get
		{
			return _optMonthly;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optMonthly = value;
		}
	}

	internal virtual ComboBox cmbStartDayWeek
	{
		[CompilerGenerated]
		get
		{
			return _cmbStartDayWeek;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = cmbStartDayWeek_SelectedValueChanged;
			ComboBox comboBox = _cmbStartDayWeek;
			if (comboBox != null)
			{
				comboBox.SelectedValueChanged -= value2;
			}
			_cmbStartDayWeek = value;
			comboBox = _cmbStartDayWeek;
			if (comboBox != null)
			{
				comboBox.SelectedValueChanged += value2;
			}
		}
	}

	internal virtual Label lblShowTakeHomePay
	{
		[CompilerGenerated]
		get
		{
			return _lblShowTakeHomePay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblShowTakeHomePay = value;
		}
	}

	internal virtual CheckBox chkShowTakeHomePay
	{
		[CompilerGenerated]
		get
		{
			return _chkShowTakeHomePay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = chkShowTakeHomePay_CheckedChanged;
			CheckBox checkBox = _chkShowTakeHomePay;
			if (checkBox != null)
			{
				checkBox.CheckedChanged -= value2;
			}
			_chkShowTakeHomePay = value;
			checkBox = _chkShowTakeHomePay;
			if (checkBox != null)
			{
				checkBox.CheckedChanged += value2;
			}
		}
	}

	internal virtual ComboBox cmbAdjustment
	{
		[CompilerGenerated]
		get
		{
			return _cmbAdjustment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = cmbAdjustment_EnabledChanged;
			ComboBox comboBox = _cmbAdjustment;
			if (comboBox != null)
			{
				comboBox.EnabledChanged -= value2;
			}
			_cmbAdjustment = value;
			comboBox = _cmbAdjustment;
			if (comboBox != null)
			{
				comboBox.EnabledChanged += value2;
			}
		}
	}

	internal virtual Label lblIncludeAdjustment
	{
		[CompilerGenerated]
		get
		{
			return _lblIncludeAdjustment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblIncludeAdjustment = value;
		}
	}

	internal virtual ccTextBox txtMonthlyMinimumDay
	{
		[CompilerGenerated]
		get
		{
			return _txtMonthlyMinimumDay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtMonthlyMinimumDay = value;
		}
	}

	internal virtual Label lblMonthlyMinimumDay
	{
		[CompilerGenerated]
		get
		{
			return _lblMonthlyMinimumDay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblMonthlyMinimumDay = value;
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

	internal virtual Label lblCustomReportLeave
	{
		[CompilerGenerated]
		get
		{
			return _lblCustomReportLeave;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblCustomReportLeave = value;
		}
	}

	internal virtual Button btnCustomReportLeave
	{
		[CompilerGenerated]
		get
		{
			return _btnCustomReportLeave;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_btnCustomReportLeave = value;
		}
	}

	internal virtual CheckBox chkShowLeavePerDay
	{
		[CompilerGenerated]
		get
		{
			return _chkShowLeavePerDay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkShowLeavePerDay = value;
		}
	}

	internal virtual Label lblShowLeaveUnitasPerDay
	{
		[CompilerGenerated]
		get
		{
			return _lblShowLeaveUnitasPerDay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblShowLeaveUnitasPerDay = value;
		}
	}

	internal virtual GroupBox optAdvanceContribution
	{
		[CompilerGenerated]
		get
		{
			return _optAdvanceContribution;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optAdvanceContribution = value;
		}
	}

	internal virtual RadioButton optNo
	{
		[CompilerGenerated]
		get
		{
			return _optNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optNo_CheckedChanged;
			RadioButton radioButton = _optNo;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optNo = value;
			radioButton = _optNo;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optYesSemi
	{
		[CompilerGenerated]
		get
		{
			return _optYesSemi;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optYes_CheckedChanged;
			RadioButton radioButton = _optYesSemi;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optYesSemi = value;
			radioButton = _optYesSemi;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label lblAdvanceAmount
	{
		[CompilerGenerated]
		get
		{
			return _lblAdvanceAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblAdvanceAmount = value;
		}
	}

	internal virtual Label lblTypeofSchedule
	{
		[CompilerGenerated]
		get
		{
			return _lblTypeofSchedule;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblTypeofSchedule = value;
		}
	}

	internal virtual Label lblFirstDay
	{
		[CompilerGenerated]
		get
		{
			return _lblFirstDay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblFirstDay = value;
		}
	}

	internal virtual Label lblDayofWeek
	{
		[CompilerGenerated]
		get
		{
			return _lblDayofWeek;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDayofWeek = value;
		}
	}

	internal virtual ccTextBox txtAdvanceContribution
	{
		[CompilerGenerated]
		get
		{
			return _txtAdvanceContribution;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtAdvanceContribution = value;
		}
	}

	internal virtual Panel pnlType
	{
		[CompilerGenerated]
		get
		{
			return _pnlType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlType = value;
		}
	}

	internal virtual Label lblFirstDayData
	{
		[CompilerGenerated]
		get
		{
			return _lblFirstDayData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblFirstDayData = value;
		}
	}

	internal virtual Label lblDayWeekData
	{
		[CompilerGenerated]
		get
		{
			return _lblDayWeekData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDayWeekData = value;
		}
	}

	internal virtual Label lblTypeScheduleData
	{
		[CompilerGenerated]
		get
		{
			return _lblTypeScheduleData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = lblTypeScheduleData_TextChanged;
			Label label = _lblTypeScheduleData;
			if (label != null)
			{
				label.TextChanged -= value2;
			}
			_lblTypeScheduleData = value;
			label = _lblTypeScheduleData;
			if (label != null)
			{
				label.TextChanged += value2;
			}
		}
	}

	internal virtual Button btnReportCustomDisplay
	{
		[CompilerGenerated]
		get
		{
			return _btnReportCustomDisplay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnReportCustomDisplay_Click;
			Button button = _btnReportCustomDisplay;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnReportCustomDisplay = value;
			button = _btnReportCustomDisplay;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Panel pnlReportCustomDisplay
	{
		[CompilerGenerated]
		get
		{
			return _pnlReportCustomDisplay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlReportCustomDisplay = value;
		}
	}

	internal virtual GroupBox GroupBox4
	{
		[CompilerGenerated]
		get
		{
			return _GroupBox4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_GroupBox4 = value;
		}
	}

	internal virtual Label lblDoleSenderPosition
	{
		[CompilerGenerated]
		get
		{
			return _lblDoleSenderPosition;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDoleSenderPosition = value;
		}
	}

	internal virtual ccTextBox txtDoleSenderPosition
	{
		[CompilerGenerated]
		get
		{
			return _txtDoleSenderPosition;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtDoleSenderPosition = value;
		}
	}

	internal virtual Label lblDoleSenderAddress
	{
		[CompilerGenerated]
		get
		{
			return _lblDoleSenderAddress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDoleSenderAddress = value;
		}
	}

	internal virtual ccTextBox txtDoleSenderAddress
	{
		[CompilerGenerated]
		get
		{
			return _txtDoleSenderAddress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtDoleSenderAddress = value;
		}
	}

	internal virtual Label lblDoleSenderName
	{
		[CompilerGenerated]
		get
		{
			return _lblDoleSenderName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDoleSenderName = value;
		}
	}

	internal virtual ccTextBox txtDoleSenderName
	{
		[CompilerGenerated]
		get
		{
			return _txtDoleSenderName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtDoleSenderName = value;
		}
	}

	internal virtual Label lblDoleSenderNumber
	{
		[CompilerGenerated]
		get
		{
			return _lblDoleSenderNumber;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDoleSenderNumber = value;
		}
	}

	internal virtual ccTextBox txtDoleSenderNumber
	{
		[CompilerGenerated]
		get
		{
			return _txtDoleSenderNumber;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtDoleSenderNumber = value;
		}
	}

	internal virtual Label lblDoleHeader
	{
		[CompilerGenerated]
		get
		{
			return _lblDoleHeader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDoleHeader = value;
		}
	}

	internal virtual ccTextBox txtDoleHeader
	{
		[CompilerGenerated]
		get
		{
			return _txtDoleHeader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtDoleHeader = value;
		}
	}

	internal virtual NumericUpDown nudAdvanceContributionDay
	{
		[CompilerGenerated]
		get
		{
			return _nudAdvanceContributionDay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_nudAdvanceContributionDay = value;
		}
	}

	internal virtual Label lblMonthly
	{
		[CompilerGenerated]
		get
		{
			return _lblMonthly;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblMonthly = value;
		}
	}

	internal virtual CheckBox chkMonthNDOTRD
	{
		[CompilerGenerated]
		get
		{
			return _chkMonthNDOTRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkMonthNDOTRD = value;
		}
	}

	internal virtual CheckBox chkMonthORD
	{
		[CompilerGenerated]
		get
		{
			return _chkMonthORD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkMonthORD = value;
		}
	}

	internal virtual CheckBox chkMonthOTRD
	{
		[CompilerGenerated]
		get
		{
			return _chkMonthOTRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkMonthOTRD = value;
		}
	}

	internal virtual CheckBox chkMonthNDRD
	{
		[CompilerGenerated]
		get
		{
			return _chkMonthNDRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkMonthNDRD = value;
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

	internal virtual GroupBox grp2316
	{
		[CompilerGenerated]
		get
		{
			return _grp2316;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grp2316 = value;
		}
	}

	internal virtual ccTextBox txtFileName
	{
		[CompilerGenerated]
		get
		{
			return _txtFileName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtFileName = value;
		}
	}

	internal virtual Label Label9
	{
		[CompilerGenerated]
		get
		{
			return _Label9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label9 = value;
		}
	}

	internal virtual GroupBox grpOtherComputation
	{
		[CompilerGenerated]
		get
		{
			return _grpOtherComputation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpOtherComputation = value;
		}
	}

	internal virtual CheckBox chkTripFeature
	{
		[CompilerGenerated]
		get
		{
			return _chkTripFeature;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkTripFeature = value;
		}
	}

	internal virtual Label lblTripFeatureON
	{
		[CompilerGenerated]
		get
		{
			return _lblTripFeatureON;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblTripFeatureON = value;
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

	internal virtual Label lblHMOON
	{
		[CompilerGenerated]
		get
		{
			return _lblHMOON;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblHMOON = value;
		}
	}

	internal virtual Label lblBenefitUOON
	{
		[CompilerGenerated]
		get
		{
			return _lblBenefitUOON;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblBenefitUOON = value;
		}
	}

	internal virtual CheckBox chkHMO
	{
		[CompilerGenerated]
		get
		{
			return _chkHMO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkHMO = value;
		}
	}

	internal virtual CheckBox chkBenefitUO
	{
		[CompilerGenerated]
		get
		{
			return _chkBenefitUO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkBenefitUO = value;
		}
	}

	internal virtual CheckBox chkLoanBalanceDisplay
	{
		[CompilerGenerated]
		get
		{
			return _chkLoanBalanceDisplay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkLoanBalanceDisplay = value;
		}
	}

	internal virtual Label lblLoanBalanceDisplay
	{
		[CompilerGenerated]
		get
		{
			return _lblLoanBalanceDisplay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblLoanBalanceDisplay = value;
		}
	}

	internal virtual Panel pnlWeekDetail
	{
		[CompilerGenerated]
		get
		{
			return _pnlWeekDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlWeekDetail = value;
		}
	}

	internal virtual Label Label8
	{
		[CompilerGenerated]
		get
		{
			return _Label8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label8 = value;
		}
	}

	internal virtual Label Label7
	{
		[CompilerGenerated]
		get
		{
			return _Label7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label7 = value;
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

	internal virtual ccTextBox txtRemark2
	{
		[CompilerGenerated]
		get
		{
			return _txtRemark2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtRemark2 = value;
		}
	}

	internal virtual ccTextBox txtRemark1
	{
		[CompilerGenerated]
		get
		{
			return _txtRemark1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtRemark1 = value;
		}
	}

	internal virtual ccTextBox txtAdvance1
	{
		[CompilerGenerated]
		get
		{
			return _txtAdvance1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtAdvance1 = value;
		}
	}

	internal virtual ComboBox cmbBase1
	{
		[CompilerGenerated]
		get
		{
			return _cmbBase1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = cmbBase1_SelectedIndexChanged;
			ComboBox comboBox = _cmbBase1;
			if (comboBox != null)
			{
				comboBox.SelectedIndexChanged -= value2;
			}
			_cmbBase1 = value;
			comboBox = _cmbBase1;
			if (comboBox != null)
			{
				comboBox.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual ccTextBox txtAdvance3
	{
		[CompilerGenerated]
		get
		{
			return _txtAdvance3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtAdvance3 = value;
		}
	}

	internal virtual ccTextBox txtAdvance2
	{
		[CompilerGenerated]
		get
		{
			return _txtAdvance2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtAdvance2 = value;
		}
	}

	internal virtual ComboBox cmbBase3
	{
		[CompilerGenerated]
		get
		{
			return _cmbBase3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = cmbBase3_SelectedIndexChanged;
			ComboBox comboBox = _cmbBase3;
			if (comboBox != null)
			{
				comboBox.SelectedIndexChanged -= value2;
			}
			_cmbBase3 = value;
			comboBox = _cmbBase3;
			if (comboBox != null)
			{
				comboBox.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual ComboBox cmbBase2
	{
		[CompilerGenerated]
		get
		{
			return _cmbBase2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = cmbBase2_SelectedIndexChanged;
			ComboBox comboBox = _cmbBase2;
			if (comboBox != null)
			{
				comboBox.SelectedIndexChanged -= value2;
			}
			_cmbBase2 = value;
			comboBox = _cmbBase2;
			if (comboBox != null)
			{
				comboBox.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual ccTextBox txtRemark3
	{
		[CompilerGenerated]
		get
		{
			return _txtRemark3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtRemark3 = value;
		}
	}

	internal virtual Label lblAAdvanceAmount
	{
		[CompilerGenerated]
		get
		{
			return _lblAAdvanceAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblAAdvanceAmount = value;
		}
	}

	internal virtual Label lblAdvanceBase
	{
		[CompilerGenerated]
		get
		{
			return _lblAdvanceBase;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblAdvanceBase = value;
		}
	}

	internal virtual Label lblAdvanceRemark
	{
		[CompilerGenerated]
		get
		{
			return _lblAdvanceRemark;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblAdvanceRemark = value;
		}
	}

	internal virtual RadioButton optYesWeeklySpecific
	{
		[CompilerGenerated]
		get
		{
			return _optYesWeeklySpecific;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optYes_CheckedChanged;
			RadioButton radioButton = _optYesWeeklySpecific;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optYesWeeklySpecific = value;
			radioButton = _optYesWeeklySpecific;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optYesWeekly
	{
		[CompilerGenerated]
		get
		{
			return _optYesWeekly;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = optYes_CheckedChanged;
			RadioButton radioButton = _optYesWeekly;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_optYesWeekly = value;
			radioButton = _optYesWeekly;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpInclude
	{
		[CompilerGenerated]
		get
		{
			return _grpInclude;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpInclude = value;
		}
	}

	internal virtual CheckBox chkMonthly
	{
		[CompilerGenerated]
		get
		{
			return _chkMonthly;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkMonthly = value;
		}
	}

	internal virtual CheckBox chkDaily
	{
		[CompilerGenerated]
		get
		{
			return _chkDaily;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkDaily = value;
		}
	}

	internal virtual GroupBox GroupBox2
	{
		[CompilerGenerated]
		get
		{
			return _GroupBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_GroupBox2 = value;
		}
	}

	internal virtual RadioButton optPayslipThreeWay
	{
		[CompilerGenerated]
		get
		{
			return _optPayslipThreeWay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optPayslipThreeWay = value;
		}
	}

	internal virtual RadioButton optPayslipTwoWay
	{
		[CompilerGenerated]
		get
		{
			return _optPayslipTwoWay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optPayslipTwoWay = value;
		}
	}

	internal virtual RadioButton optPayslipNoSeparation
	{
		[CompilerGenerated]
		get
		{
			return _optPayslipNoSeparation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_optPayslipNoSeparation = value;
		}
	}

	internal virtual Label Label10
	{
		[CompilerGenerated]
		get
		{
			return _Label10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label10 = value;
		}
	}

	internal virtual GroupBox grpSourceRate
	{
		[CompilerGenerated]
		get
		{
			return _grpSourceRate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpSourceRate = value;
		}
	}

	internal virtual RadioButton opt2SourceRate
	{
		[CompilerGenerated]
		get
		{
			return _opt2SourceRate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_opt2SourceRate = value;
		}
	}

	internal virtual RadioButton opt1SourceRate
	{
		[CompilerGenerated]
		get
		{
			return _opt1SourceRate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_opt1SourceRate = value;
		}
	}

	public frmUTCompanyProfile()
	{
		Load += frmUTCompanyProfile_Load;
		arrRate = new Collection();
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
		this._optPayrollVertical = new System.Windows.Forms.RadioButton();
		this._optPayrollExcel = new System.Windows.Forms.RadioButton();
		this._optPayrollHorizontal = new System.Windows.Forms.RadioButton();
		this._optWeekly = new System.Windows.Forms.RadioButton();
		this._optMonthly = new System.Windows.Forms.RadioButton();
		this._txtMonthlyMinimumDay = new Payroll_App.ccTextBox();
		this._lblMonthlyMinimumDay = new System.Windows.Forms.Label();
		this._Label4 = new System.Windows.Forms.Label();
		this._pnlCompany = new System.Windows.Forms.Panel();
		this._grpTaxpayerType = new System.Windows.Forms.GroupBox();
		this._optCorporation = new System.Windows.Forms.RadioButton();
		this._optIndividual = new System.Windows.Forms.RadioButton();
		this._grpBusinessDetail = new System.Windows.Forms.GroupBox();
		this._txtRODCode = new Payroll_App.ccTextBox();
		this._lblRODCode = new System.Windows.Forms.Label();
		this._lblNatureBusiness = new System.Windows.Forms.Label();
		this._txtNatureBusiness = new Payroll_App.ccTextBox();
		this._lblBusinessName = new System.Windows.Forms.Label();
		this._txtBusinessName = new Payroll_App.ccTextBox();
		this._txtPath = new System.Windows.Forms.TextBox();
		this._lblCode = new System.Windows.Forms.Label();
		this._lblCodeNumber = new System.Windows.Forms.Label();
		this._grpName = new System.Windows.Forms.GroupBox();
		this._lblSuffix = new System.Windows.Forms.Label();
		this._txtSuffix = new Payroll_App.ccTextBox();
		this._lblLastName = new System.Windows.Forms.Label();
		this._txtLastName = new Payroll_App.ccTextBox();
		this._lblMiddleName = new System.Windows.Forms.Label();
		this._txtMiddleName = new Payroll_App.ccTextBox();
		this._lblFirstName = new System.Windows.Forms.Label();
		this._txtFirstName = new Payroll_App.ccTextBox();
		this._grpContact = new System.Windows.Forms.GroupBox();
		this._txtZipCode = new Payroll_App.ccTextBox();
		this._lblZipCode = new System.Windows.Forms.Label();
		this._lblStreet = new System.Windows.Forms.Label();
		this._lblCity = new System.Windows.Forms.Label();
		this._lblProvince = new System.Windows.Forms.Label();
		this._txtStreet = new System.Windows.Forms.TextBox();
		this._cmbCity = new System.Windows.Forms.ComboBox();
		this._cmbProvince = new System.Windows.Forms.ComboBox();
		this._lblEmail = new System.Windows.Forms.Label();
		this._txtEmail = new Payroll_App.ccTextBox();
		this._lblPhone = new System.Windows.Forms.Label();
		this._txtPhone = new Payroll_App.ccTextBox();
		this._picDefault = new System.Windows.Forms.PictureBox();
		this._picProfile = new System.Windows.Forms.PictureBox();
		this._grpGovernmentIDDetail = new System.Windows.Forms.GroupBox();
		this._lblPagibig = new System.Windows.Forms.Label();
		this._txtPagibig = new Payroll_App.ccTextBox();
		this._lblPhilhealth = new System.Windows.Forms.Label();
		this._txtPhilhealth = new Payroll_App.ccTextBox();
		this._lblSSS = new System.Windows.Forms.Label();
		this._txtSSS = new Payroll_App.ccTextBox();
		this._lblTIN = new System.Windows.Forms.Label();
		this._txtTIN = new Payroll_App.ccTextBox();
		this._pnlPayroll = new System.Windows.Forms.Panel();
		this._optAdvanceContribution = new System.Windows.Forms.GroupBox();
		this._optYesWeekly = new System.Windows.Forms.RadioButton();
		this._optYesWeeklySpecific = new System.Windows.Forms.RadioButton();
		this._pnlWeekDetail = new System.Windows.Forms.Panel();
		this._txtAdvance3 = new Payroll_App.ccTextBox();
		this._txtAdvance2 = new Payroll_App.ccTextBox();
		this._cmbBase3 = new System.Windows.Forms.ComboBox();
		this._cmbBase2 = new System.Windows.Forms.ComboBox();
		this._txtRemark3 = new Payroll_App.ccTextBox();
		this._lblAAdvanceAmount = new System.Windows.Forms.Label();
		this._lblAdvanceBase = new System.Windows.Forms.Label();
		this._lblAdvanceRemark = new System.Windows.Forms.Label();
		this._txtAdvance1 = new Payroll_App.ccTextBox();
		this._cmbBase1 = new System.Windows.Forms.ComboBox();
		this._txtRemark2 = new Payroll_App.ccTextBox();
		this._txtRemark1 = new Payroll_App.ccTextBox();
		this._Label8 = new System.Windows.Forms.Label();
		this._Label7 = new System.Windows.Forms.Label();
		this._Label6 = new System.Windows.Forms.Label();
		this._pnlType = new System.Windows.Forms.Panel();
		this._nudAdvanceContributionDay = new System.Windows.Forms.NumericUpDown();
		this._lblDayWeekData = new System.Windows.Forms.Label();
		this._txtAdvanceContribution = new Payroll_App.ccTextBox();
		this._lblAdvanceAmount = new System.Windows.Forms.Label();
		this._lblTypeofSchedule = new System.Windows.Forms.Label();
		this._lblFirstDay = new System.Windows.Forms.Label();
		this._lblDayofWeek = new System.Windows.Forms.Label();
		this._lblFirstDayData = new System.Windows.Forms.Label();
		this._lblTypeScheduleData = new System.Windows.Forms.Label();
		this._grpInclude = new System.Windows.Forms.GroupBox();
		this._chkMonthly = new System.Windows.Forms.CheckBox();
		this._chkDaily = new System.Windows.Forms.CheckBox();
		this._optNo = new System.Windows.Forms.RadioButton();
		this._optYesSemi = new System.Windows.Forms.RadioButton();
		this._grpSignatory = new System.Windows.Forms.GroupBox();
		this._txtBIRFormSignatory = new Payroll_App.ccTextBox();
		this._lblBIRFormTitle = new System.Windows.Forms.Label();
		this._txtBIRFormTitle = new Payroll_App.ccTextBox();
		this._lblBIRFormSignatory = new System.Windows.Forms.Label();
		this._txtPayrollPaymasterSignatory = new Payroll_App.ccTextBox();
		this._lblPayrollPaymasterTitle = new System.Windows.Forms.Label();
		this._txtPayrollPaymasterTitle = new Payroll_App.ccTextBox();
		this._lblPaymasterSignatory = new System.Windows.Forms.Label();
		this._txtAdminSignatory = new Payroll_App.ccTextBox();
		this._lblAdminTitle = new System.Windows.Forms.Label();
		this._txtAdminTitle = new Payroll_App.ccTextBox();
		this._lblAdminSignatory = new System.Windows.Forms.Label();
		this._grpPayrollComputation = new System.Windows.Forms.GroupBox();
		this._pnlSchedule = new System.Windows.Forms.Panel();
		this._lblDay = new System.Windows.Forms.Label();
		this._lblMonth = new System.Windows.Forms.Label();
		this._nudOtherMonth = new System.Windows.Forms.NumericUpDown();
		this._nudOtherDay = new System.Windows.Forms.NumericUpDown();
		this._optIrregular = new System.Windows.Forms.RadioButton();
		this._optRegular = new System.Windows.Forms.RadioButton();
		this._grpDayTypeStatus = new System.Windows.Forms.GroupBox();
		this._grpSourceRate = new System.Windows.Forms.GroupBox();
		this._opt2SourceRate = new System.Windows.Forms.RadioButton();
		this._opt1SourceRate = new System.Windows.Forms.RadioButton();
		this._lblMonthly = new System.Windows.Forms.Label();
		this._chkMonthNDOTRD = new System.Windows.Forms.CheckBox();
		this._chkMonthORD = new System.Windows.Forms.CheckBox();
		this._chkMonthOTRD = new System.Windows.Forms.CheckBox();
		this._chkMonthNDRD = new System.Windows.Forms.CheckBox();
		this._Label3 = new System.Windows.Forms.Label();
		this._chkNDOTRHSHRD = new System.Windows.Forms.CheckBox();
		this._chkNDOTRHSH = new System.Windows.Forms.CheckBox();
		this._chkNDRHSHRD = new System.Windows.Forms.CheckBox();
		this._chkNDRHSH = new System.Windows.Forms.CheckBox();
		this._chkOTRHSHRD = new System.Windows.Forms.CheckBox();
		this._chkOTRHSH = new System.Windows.Forms.CheckBox();
		this._chkORHSHRD = new System.Windows.Forms.CheckBox();
		this._chkORHSH = new System.Windows.Forms.CheckBox();
		this._Label1 = new System.Windows.Forms.Label();
		this._Label2 = new System.Windows.Forms.Label();
		this._chkNDOTSHRD = new System.Windows.Forms.CheckBox();
		this._chkNDOTSH = new System.Windows.Forms.CheckBox();
		this._chkNDOTDHRD = new System.Windows.Forms.CheckBox();
		this._chkNDOTRH = new System.Windows.Forms.CheckBox();
		this._chkNDOTDH = new System.Windows.Forms.CheckBox();
		this._chkNDOTRHRD = new System.Windows.Forms.CheckBox();
		this._chkNDSHRD = new System.Windows.Forms.CheckBox();
		this._chkNDSH = new System.Windows.Forms.CheckBox();
		this._chkNDDHRD = new System.Windows.Forms.CheckBox();
		this._chkNDRH = new System.Windows.Forms.CheckBox();
		this._chkNDDH = new System.Windows.Forms.CheckBox();
		this._chkNDRHRD = new System.Windows.Forms.CheckBox();
		this._chkOTSHRD = new System.Windows.Forms.CheckBox();
		this._chkOTSH = new System.Windows.Forms.CheckBox();
		this._chkOTDHRD = new System.Windows.Forms.CheckBox();
		this._chkOTRH = new System.Windows.Forms.CheckBox();
		this._chkOTDH = new System.Windows.Forms.CheckBox();
		this._chkOTRHRD = new System.Windows.Forms.CheckBox();
		this._chkNDOTRD = new System.Windows.Forms.CheckBox();
		this._chkOSHRD = new System.Windows.Forms.CheckBox();
		this._chkORD = new System.Windows.Forms.CheckBox();
		this._chkOSH = new System.Windows.Forms.CheckBox();
		this._chkOTO = new System.Windows.Forms.CheckBox();
		this._chkOTRD = new System.Windows.Forms.CheckBox();
		this._chkODHRD = new System.Windows.Forms.CheckBox();
		this._chkORH = new System.Windows.Forms.CheckBox();
		this._chkODH = new System.Windows.Forms.CheckBox();
		this._chkORHRD = new System.Windows.Forms.CheckBox();
		this._chkNDO = new System.Windows.Forms.CheckBox();
		this._chkNDOTO = new System.Windows.Forms.CheckBox();
		this._chkNDRD = new System.Windows.Forms.CheckBox();
		this._lblOrdinary = new System.Windows.Forms.Label();
		this._lblO = new System.Windows.Forms.Label();
		this._lblNightDifferentialOvertime = new System.Windows.Forms.Label();
		this._lblNightDifferential = new System.Windows.Forms.Label();
		this._lblOvertime = new System.Windows.Forms.Label();
		this._lblDoubleHolidayRestDay = new System.Windows.Forms.Label();
		this._lblDoubleHoliday = new System.Windows.Forms.Label();
		this._lblRegularHolidayRestDay = new System.Windows.Forms.Label();
		this._lblSpecialHolidayRestDay = new System.Windows.Forms.Label();
		this._lblRestDay = new System.Windows.Forms.Label();
		this._lblSpecialHoliday = new System.Windows.Forms.Label();
		this._lblRegularHoliday = new System.Windows.Forms.Label();
		this._chkOO = new System.Windows.Forms.CheckBox();
		this._btnCompany = new System.Windows.Forms.Button();
		this._btnPayroll = new System.Windows.Forms.Button();
		this._OFDialog = new System.Windows.Forms.OpenFileDialog();
		this._sdlgFolder = new System.Windows.Forms.FolderBrowserDialog();
		this._btnPagibig = new System.Windows.Forms.Button();
		this._pnlPagibig = new System.Windows.Forms.Panel();
		this._GroupBox2 = new System.Windows.Forms.GroupBox();
		this._optPayslipThreeWay = new System.Windows.Forms.RadioButton();
		this._optPayslipTwoWay = new System.Windows.Forms.RadioButton();
		this._optPayslipNoSeparation = new System.Windows.Forms.RadioButton();
		this._grpOtherComputation = new System.Windows.Forms.GroupBox();
		this._chkHMO = new System.Windows.Forms.CheckBox();
		this._chkBenefitUO = new System.Windows.Forms.CheckBox();
		this._lblHMOON = new System.Windows.Forms.Label();
		this._lblBenefitUOON = new System.Windows.Forms.Label();
		this._chkTripFeature = new System.Windows.Forms.CheckBox();
		this._lblTripFeatureON = new System.Windows.Forms.Label();
		this._grpSSSDetail = new System.Windows.Forms.GroupBox();
		this._lblSSSBranchCode = new System.Windows.Forms.Label();
		this._txtSSSBranchCode = new Payroll_App.ccTextBox();
		this._grpSecurity = new System.Windows.Forms.GroupBox();
		this._Label5 = new System.Windows.Forms.Label();
		this._txtSBHeaderCode = new Payroll_App.ccTextBox();
		this._lblSBHeader = new System.Windows.Forms.Label();
		this._txtSBDetailCode = new Payroll_App.ccTextBox();
		this._lblSBDetail = new System.Windows.Forms.Label();
		this._lblSBBranchCode = new System.Windows.Forms.Label();
		this._txtSBBranchCode = new Payroll_App.ccTextBox();
		this._lblSBEmployerID = new System.Windows.Forms.Label();
		this._txtSBEmployerID = new Payroll_App.ccTextBox();
		this._grpCustomSetup = new System.Windows.Forms.GroupBox();
		this._chkLoanBalanceDisplay = new System.Windows.Forms.CheckBox();
		this._lblCustomReportLeave = new System.Windows.Forms.Label();
		this._btnCustomReportLeave = new System.Windows.Forms.Button();
		this._lblLoanBalanceDisplay = new System.Windows.Forms.Label();
		this._chkShowLeavePerDay = new System.Windows.Forms.CheckBox();
		this._lblShowLeaveUnitasPerDay = new System.Windows.Forms.Label();
		this._lblIncludeAdjustment = new System.Windows.Forms.Label();
		this._cmbAdjustment = new System.Windows.Forms.ComboBox();
		this._lblShowTakeHomePay = new System.Windows.Forms.Label();
		this._chkShowTakeHomePay = new System.Windows.Forms.CheckBox();
		this._cmbStartDayWeek = new System.Windows.Forms.ComboBox();
		this._lblStartDay = new System.Windows.Forms.Label();
		this._btnCustomHour = new System.Windows.Forms.Button();
		this._grpStylePayslip = new System.Windows.Forms.GroupBox();
		this._optPayslipVertical3C = new System.Windows.Forms.RadioButton();
		this._optPayslipVertical2C = new System.Windows.Forms.RadioButton();
		this._optPayslipExcel = new System.Windows.Forms.RadioButton();
		this._optPayslipHorizontal = new System.Windows.Forms.RadioButton();
		this._lblCustomReportPayroll = new System.Windows.Forms.Label();
		this._btnCustomReportPayroll = new System.Windows.Forms.Button();
		this._lblCustomTransactionPayslipModule = new System.Windows.Forms.Label();
		this._btnCustomTransactionPayslipModule = new System.Windows.Forms.Button();
		this._lblCustomTransactionPayrollModule = new System.Windows.Forms.Label();
		this._btnCustomTransactionPayrollModule = new System.Windows.Forms.Button();
		this._chkShowAttendancePerDay = new System.Windows.Forms.CheckBox();
		this._lblShowAttendanceUnitasPerDay = new System.Windows.Forms.Label();
		this._lblNoHour = new System.Windows.Forms.Label();
		this._chkUseDefaultAttendance = new System.Windows.Forms.CheckBox();
		this._lblTardinessUndertime = new System.Windows.Forms.Label();
		this._lblUseDefaultAttendance = new System.Windows.Forms.Label();
		this._chkAllowMultipleHoliday = new System.Windows.Forms.CheckBox();
		this._lblAllowComputationTax = new System.Windows.Forms.Label();
		this._txtNoHour = new Payroll_App.ccTextBox();
		this._lblShowERContribution = new System.Windows.Forms.Label();
		this._lblAllowMultipleHoliday = new System.Windows.Forms.Label();
		this._chkTardinessUndertime = new System.Windows.Forms.CheckBox();
		this._chkAllowComputationTax = new System.Windows.Forms.CheckBox();
		this._chkShowERContribution = new System.Windows.Forms.CheckBox();
		this._btnReportCustomDisplay = new System.Windows.Forms.Button();
		this._pnlReportCustomDisplay = new System.Windows.Forms.Panel();
		this._grp2316 = new System.Windows.Forms.GroupBox();
		this._txtFileName = new Payroll_App.ccTextBox();
		this._Label9 = new System.Windows.Forms.Label();
		this._GroupBox4 = new System.Windows.Forms.GroupBox();
		this._lblDoleSenderPosition = new System.Windows.Forms.Label();
		this._txtDoleSenderPosition = new Payroll_App.ccTextBox();
		this._lblDoleSenderAddress = new System.Windows.Forms.Label();
		this._txtDoleSenderAddress = new Payroll_App.ccTextBox();
		this._lblDoleSenderName = new System.Windows.Forms.Label();
		this._txtDoleSenderName = new Payroll_App.ccTextBox();
		this._lblDoleSenderNumber = new System.Windows.Forms.Label();
		this._txtDoleSenderNumber = new Payroll_App.ccTextBox();
		this._lblDoleHeader = new System.Windows.Forms.Label();
		this._txtDoleHeader = new Payroll_App.ccTextBox();
		this._Label10 = new System.Windows.Forms.Label();
		System.Windows.Forms.GroupBox groupBox = new System.Windows.Forms.GroupBox();
		System.Windows.Forms.GroupBox groupBox2 = new System.Windows.Forms.GroupBox();
		System.Windows.Forms.GroupBox groupBox3 = new System.Windows.Forms.GroupBox();
		groupBox.SuspendLayout();
		groupBox2.SuspendLayout();
		groupBox3.SuspendLayout();
		this._pnlCompany.SuspendLayout();
		this._grpTaxpayerType.SuspendLayout();
		this._grpBusinessDetail.SuspendLayout();
		this._grpName.SuspendLayout();
		this._grpContact.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._picDefault).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._picProfile).BeginInit();
		this._grpGovernmentIDDetail.SuspendLayout();
		this._pnlPayroll.SuspendLayout();
		this._optAdvanceContribution.SuspendLayout();
		this._pnlWeekDetail.SuspendLayout();
		this._pnlType.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._nudAdvanceContributionDay).BeginInit();
		this._grpInclude.SuspendLayout();
		this._grpSignatory.SuspendLayout();
		this._grpPayrollComputation.SuspendLayout();
		this._pnlSchedule.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._nudOtherMonth).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._nudOtherDay).BeginInit();
		this._grpDayTypeStatus.SuspendLayout();
		this._grpSourceRate.SuspendLayout();
		this._pnlPagibig.SuspendLayout();
		this._GroupBox2.SuspendLayout();
		this._grpOtherComputation.SuspendLayout();
		this._grpSSSDetail.SuspendLayout();
		this._grpSecurity.SuspendLayout();
		this._grpCustomSetup.SuspendLayout();
		this._grpStylePayslip.SuspendLayout();
		this._pnlReportCustomDisplay.SuspendLayout();
		this._grp2316.SuspendLayout();
		this._GroupBox4.SuspendLayout();
		base.SuspendLayout();
		this.btnOK.FlatAppearance.BorderSize = 0;
		this.btnOK.Location = new System.Drawing.Point(687, 648);
		this.btnOK.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.btnOK.Text = "&SET";
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(748, 11);
		this.btnClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(718, 11);
		this.btnMinimize.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.btnTitle.Size = new System.Drawing.Size(700, 24);
		this.btnTitle.Text = "UTILITY - COMPANY PROFILE";
		groupBox.Controls.Add(this._optPayrollVertical);
		groupBox.Controls.Add(this._optPayrollExcel);
		groupBox.Controls.Add(this._optPayrollHorizontal);
		groupBox.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		groupBox.ForeColor = System.Drawing.Color.ForestGreen;
		groupBox.Location = new System.Drawing.Point(373, 238);
		groupBox.Name = "grpPayroll";
		groupBox.Size = new System.Drawing.Size(302, 46);
		groupBox.TabIndex = 14;
		groupBox.TabStop = false;
		groupBox.Text = "Style Payroll";
		this._optPayrollVertical.AutoSize = true;
		this._optPayrollVertical.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optPayrollVertical.ForeColor = System.Drawing.Color.Black;
		this._optPayrollVertical.Location = new System.Drawing.Point(213, 18);
		this._optPayrollVertical.Name = "optPayrollVertical";
		this._optPayrollVertical.Size = new System.Drawing.Size(66, 19);
		this._optPayrollVertical.TabIndex = 190;
		this._optPayrollVertical.Text = "Vertical";
		this._optPayrollVertical.UseVisualStyleBackColor = true;
		this._optPayrollExcel.AutoSize = true;
		this._optPayrollExcel.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optPayrollExcel.ForeColor = System.Drawing.Color.Black;
		this._optPayrollExcel.Location = new System.Drawing.Point(111, 18);
		this._optPayrollExcel.Name = "optPayrollExcel";
		this._optPayrollExcel.Size = new System.Drawing.Size(95, 19);
		this._optPayrollExcel.TabIndex = 189;
		this._optPayrollExcel.Text = "Excel Format";
		this._optPayrollExcel.UseVisualStyleBackColor = true;
		this._optPayrollHorizontal.AutoSize = true;
		this._optPayrollHorizontal.Checked = true;
		this._optPayrollHorizontal.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optPayrollHorizontal.ForeColor = System.Drawing.Color.Black;
		this._optPayrollHorizontal.Location = new System.Drawing.Point(24, 18);
		this._optPayrollHorizontal.Name = "optPayrollHorizontal";
		this._optPayrollHorizontal.Size = new System.Drawing.Size(81, 19);
		this._optPayrollHorizontal.TabIndex = 188;
		this._optPayrollHorizontal.TabStop = true;
		this._optPayrollHorizontal.Text = "Horizontal";
		this._optPayrollHorizontal.UseVisualStyleBackColor = true;
		groupBox2.Controls.Add(this._optWeekly);
		groupBox2.Controls.Add(this._optMonthly);
		groupBox2.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		groupBox2.ForeColor = System.Drawing.Color.ForestGreen;
		groupBox2.Location = new System.Drawing.Point(22, 110);
		groupBox2.Name = "grpStylePayrollSummary";
		groupBox2.Size = new System.Drawing.Size(302, 46);
		groupBox2.TabIndex = 3;
		groupBox2.TabStop = false;
		groupBox2.Text = "Style Payroll";
		this._optWeekly.AutoSize = true;
		this._optWeekly.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optWeekly.ForeColor = System.Drawing.Color.Black;
		this._optWeekly.Location = new System.Drawing.Point(162, 18);
		this._optWeekly.Name = "optWeekly";
		this._optWeekly.Size = new System.Drawing.Size(66, 19);
		this._optWeekly.TabIndex = 189;
		this._optWeekly.Text = "Weekly";
		this._optWeekly.UseVisualStyleBackColor = true;
		this._optMonthly.AutoSize = true;
		this._optMonthly.Checked = true;
		this._optMonthly.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optMonthly.ForeColor = System.Drawing.Color.Black;
		this._optMonthly.Location = new System.Drawing.Point(75, 18);
		this._optMonthly.Name = "optMonthly";
		this._optMonthly.Size = new System.Drawing.Size(71, 19);
		this._optMonthly.TabIndex = 188;
		this._optMonthly.TabStop = true;
		this._optMonthly.Text = "Monthly";
		this._optMonthly.UseVisualStyleBackColor = true;
		groupBox3.Controls.Add(this._txtMonthlyMinimumDay);
		groupBox3.Controls.Add(this._lblMonthlyMinimumDay);
		groupBox3.Controls.Add(this._Label4);
		groupBox3.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		groupBox3.ForeColor = System.Drawing.Color.ForestGreen;
		groupBox3.Location = new System.Drawing.Point(22, 191);
		groupBox3.Name = "GroupBox1";
		groupBox3.Size = new System.Drawing.Size(302, 53);
		groupBox3.TabIndex = 5;
		groupBox3.TabStop = false;
		groupBox3.Text = "Monthly Rate";
		this._txtMonthlyMinimumDay.BackColor = System.Drawing.Color.White;
		this._txtMonthlyMinimumDay.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtMonthlyMinimumDay.ForeColor = System.Drawing.Color.Black;
		this._txtMonthlyMinimumDay.Location = new System.Drawing.Point(235, 18);
		this._txtMonthlyMinimumDay.MaxLength = 10;
		this._txtMonthlyMinimumDay.Name = "txtMonthlyMinimumDay";
		this._txtMonthlyMinimumDay.Size = new System.Drawing.Size(53, 23);
		this._txtMonthlyMinimumDay.TabIndex = 196;
		this._txtMonthlyMinimumDay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblMonthlyMinimumDay.AutoSize = true;
		this._lblMonthlyMinimumDay.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblMonthlyMinimumDay.ForeColor = System.Drawing.Color.Black;
		this._lblMonthlyMinimumDay.Location = new System.Drawing.Point(13, 21);
		this._lblMonthlyMinimumDay.Name = "lblMonthlyMinimumDay";
		this._lblMonthlyMinimumDay.Size = new System.Drawing.Size(169, 15);
		this._lblMonthlyMinimumDay.TabIndex = 197;
		this._lblMonthlyMinimumDay.Text = "Minimum Day in Half a Month";
		this._Label4.AutoSize = true;
		this._Label4.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._Label4.ForeColor = System.Drawing.Color.Black;
		this._Label4.Location = new System.Drawing.Point(11, 34);
		this._Label4.Name = "Label4";
		this._Label4.Size = new System.Drawing.Size(213, 13);
		this._Label4.TabIndex = 196;
		this._Label4.Text = "If less than this, it will compute as daily rate";
		this._pnlCompany.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlCompany.Controls.Add(this._grpTaxpayerType);
		this._pnlCompany.Controls.Add(this._grpBusinessDetail);
		this._pnlCompany.Controls.Add(this._txtPath);
		this._pnlCompany.Controls.Add(this._lblCode);
		this._pnlCompany.Controls.Add(this._lblCodeNumber);
		this._pnlCompany.Controls.Add(this._grpName);
		this._pnlCompany.Controls.Add(this._grpContact);
		this._pnlCompany.Controls.Add(this._picDefault);
		this._pnlCompany.Controls.Add(this._picProfile);
		this._pnlCompany.Controls.Add(this._grpGovernmentIDDetail);
		this._pnlCompany.Location = new System.Drawing.Point(12, 85);
		this._pnlCompany.Name = "pnlCompany";
		this._pnlCompany.Size = new System.Drawing.Size(755, 478);
		this._pnlCompany.TabIndex = 2;
		this._grpTaxpayerType.Controls.Add(this._optCorporation);
		this._grpTaxpayerType.Controls.Add(this._optIndividual);
		this._grpTaxpayerType.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpTaxpayerType.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpTaxpayerType.Location = new System.Drawing.Point(375, 299);
		this._grpTaxpayerType.Name = "grpTaxpayerType";
		this._grpTaxpayerType.Size = new System.Drawing.Size(353, 59);
		this._grpTaxpayerType.TabIndex = 3;
		this._grpTaxpayerType.TabStop = false;
		this._grpTaxpayerType.Text = "Tax Payer Type";
		this._optCorporation.AutoSize = true;
		this._optCorporation.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optCorporation.ForeColor = System.Drawing.Color.Black;
		this._optCorporation.Location = new System.Drawing.Point(169, 24);
		this._optCorporation.Name = "optCorporation";
		this._optCorporation.Size = new System.Drawing.Size(104, 19);
		this._optCorporation.TabIndex = 1;
		this._optCorporation.Text = "Non-Individual";
		this._optCorporation.UseVisualStyleBackColor = true;
		this._optIndividual.AutoSize = true;
		this._optIndividual.Checked = true;
		this._optIndividual.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optIndividual.ForeColor = System.Drawing.Color.Black;
		this._optIndividual.Location = new System.Drawing.Point(79, 24);
		this._optIndividual.Name = "optIndividual";
		this._optIndividual.Size = new System.Drawing.Size(77, 19);
		this._optIndividual.TabIndex = 0;
		this._optIndividual.TabStop = true;
		this._optIndividual.Text = "Individual";
		this._optIndividual.UseVisualStyleBackColor = true;
		this._grpBusinessDetail.Controls.Add(this._txtRODCode);
		this._grpBusinessDetail.Controls.Add(this._lblRODCode);
		this._grpBusinessDetail.Controls.Add(this._lblNatureBusiness);
		this._grpBusinessDetail.Controls.Add(this._txtNatureBusiness);
		this._grpBusinessDetail.Controls.Add(this._lblBusinessName);
		this._grpBusinessDetail.Controls.Add(this._txtBusinessName);
		this._grpBusinessDetail.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpBusinessDetail.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpBusinessDetail.Location = new System.Drawing.Point(14, 42);
		this._grpBusinessDetail.Name = "grpBusinessDetail";
		this._grpBusinessDetail.Size = new System.Drawing.Size(605, 93);
		this._grpBusinessDetail.TabIndex = 0;
		this._grpBusinessDetail.TabStop = false;
		this._grpBusinessDetail.Text = "Company Detail";
		this._txtRODCode.BackColor = System.Drawing.Color.White;
		this._txtRODCode.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtRODCode.ForeColor = System.Drawing.Color.Black;
		this._txtRODCode.Location = new System.Drawing.Point(533, 56);
		this._txtRODCode.MaxLength = 3;
		this._txtRODCode.Name = "txtRODCode";
		this._txtRODCode.Size = new System.Drawing.Size(56, 23);
		this._txtRODCode.TabIndex = 2;
		this._lblRODCode.AutoSize = true;
		this._lblRODCode.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblRODCode.ForeColor = System.Drawing.Color.Black;
		this._lblRODCode.Location = new System.Drawing.Point(465, 59);
		this._lblRODCode.Name = "lblRODCode";
		this._lblRODCode.Size = new System.Drawing.Size(62, 15);
		this._lblRODCode.TabIndex = 90;
		this._lblRODCode.Text = "RDO Code";
		this._lblNatureBusiness.AutoSize = true;
		this._lblNatureBusiness.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNatureBusiness.ForeColor = System.Drawing.Color.Black;
		this._lblNatureBusiness.Location = new System.Drawing.Point(6, 59);
		this._lblNatureBusiness.Name = "lblNatureBusiness";
		this._lblNatureBusiness.Size = new System.Drawing.Size(95, 15);
		this._lblNatureBusiness.TabIndex = 87;
		this._lblNatureBusiness.Text = "Nature Business";
		this._txtNatureBusiness.BackColor = System.Drawing.Color.White;
		this._txtNatureBusiness.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtNatureBusiness.ForeColor = System.Drawing.Color.Black;
		this._txtNatureBusiness.Location = new System.Drawing.Point(106, 56);
		this._txtNatureBusiness.MaxLength = 100;
		this._txtNatureBusiness.Name = "txtNatureBusiness";
		this._txtNatureBusiness.Size = new System.Drawing.Size(342, 23);
		this._txtNatureBusiness.TabIndex = 1;
		this._lblBusinessName.AutoSize = true;
		this._lblBusinessName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblBusinessName.ForeColor = System.Drawing.Color.Black;
		this._lblBusinessName.Location = new System.Drawing.Point(6, 24);
		this._lblBusinessName.Name = "lblBusinessName";
		this._lblBusinessName.Size = new System.Drawing.Size(89, 15);
		this._lblBusinessName.TabIndex = 85;
		this._lblBusinessName.Text = "Business Name";
		this._txtBusinessName.BackColor = System.Drawing.Color.White;
		this._txtBusinessName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtBusinessName.ForeColor = System.Drawing.Color.Black;
		this._txtBusinessName.Location = new System.Drawing.Point(106, 24);
		this._txtBusinessName.MaxLength = 100;
		this._txtBusinessName.Name = "txtBusinessName";
		this._txtBusinessName.Size = new System.Drawing.Size(482, 23);
		this._txtBusinessName.TabIndex = 0;
		this._txtPath.BackColor = System.Drawing.Color.White;
		this._txtPath.Enabled = false;
		this._txtPath.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtPath.ForeColor = System.Drawing.Color.Black;
		this._txtPath.Location = new System.Drawing.Point(224, 11);
		this._txtPath.MaxLength = 400;
		this._txtPath.Name = "txtPath";
		this._txtPath.Size = new System.Drawing.Size(150, 21);
		this._txtPath.TabIndex = 386;
		this._txtPath.Visible = false;
		this._lblCode.AutoSize = true;
		this._lblCode.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCode.Location = new System.Drawing.Point(27, 15);
		this._lblCode.Name = "lblCode";
		this._lblCode.Size = new System.Drawing.Size(35, 15);
		this._lblCode.TabIndex = 85;
		this._lblCode.Text = "Code";
		this._lblCodeNumber.BackColor = System.Drawing.Color.White;
		this._lblCodeNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblCodeNumber.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCodeNumber.Location = new System.Drawing.Point(112, 11);
		this._lblCodeNumber.Name = "lblCodeNumber";
		this._lblCodeNumber.Size = new System.Drawing.Size(106, 23);
		this._lblCodeNumber.TabIndex = 86;
		this._lblCodeNumber.Text = "NEW";
		this._lblCodeNumber.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._grpName.Controls.Add(this._lblSuffix);
		this._grpName.Controls.Add(this._txtSuffix);
		this._grpName.Controls.Add(this._lblLastName);
		this._grpName.Controls.Add(this._txtLastName);
		this._grpName.Controls.Add(this._lblMiddleName);
		this._grpName.Controls.Add(this._txtMiddleName);
		this._grpName.Controls.Add(this._lblFirstName);
		this._grpName.Controls.Add(this._txtFirstName);
		this._grpName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpName.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpName.Location = new System.Drawing.Point(374, 141);
		this._grpName.Name = "grpName";
		this._grpName.Size = new System.Drawing.Size(355, 156);
		this._grpName.TabIndex = 2;
		this._grpName.TabStop = false;
		this._grpName.Text = "Owner Detail";
		this._lblSuffix.AutoSize = true;
		this._lblSuffix.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblSuffix.ForeColor = System.Drawing.Color.Black;
		this._lblSuffix.Location = new System.Drawing.Point(8, 123);
		this._lblSuffix.Name = "lblSuffix";
		this._lblSuffix.Size = new System.Drawing.Size(37, 15);
		this._lblSuffix.TabIndex = 91;
		this._lblSuffix.Text = "Suffix";
		this._txtSuffix.BackColor = System.Drawing.Color.White;
		this._txtSuffix.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtSuffix.ForeColor = System.Drawing.Color.Black;
		this._txtSuffix.Location = new System.Drawing.Point(93, 120);
		this._txtSuffix.MaxLength = 10;
		this._txtSuffix.Name = "txtSuffix";
		this._txtSuffix.Size = new System.Drawing.Size(250, 23);
		this._txtSuffix.TabIndex = 3;
		this._lblLastName.AutoSize = true;
		this._lblLastName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblLastName.ForeColor = System.Drawing.Color.Black;
		this._lblLastName.Location = new System.Drawing.Point(6, 91);
		this._lblLastName.Name = "lblLastName";
		this._lblLastName.Size = new System.Drawing.Size(65, 15);
		this._lblLastName.TabIndex = 89;
		this._lblLastName.Text = "Last Name";
		this._txtLastName.BackColor = System.Drawing.Color.White;
		this._txtLastName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtLastName.ForeColor = System.Drawing.Color.Black;
		this._txtLastName.Location = new System.Drawing.Point(93, 88);
		this._txtLastName.MaxLength = 40;
		this._txtLastName.Name = "txtLastName";
		this._txtLastName.Size = new System.Drawing.Size(250, 23);
		this._txtLastName.TabIndex = 2;
		this._lblMiddleName.AutoSize = true;
		this._lblMiddleName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblMiddleName.ForeColor = System.Drawing.Color.Black;
		this._lblMiddleName.Location = new System.Drawing.Point(6, 59);
		this._lblMiddleName.Name = "lblMiddleName";
		this._lblMiddleName.Size = new System.Drawing.Size(81, 15);
		this._lblMiddleName.TabIndex = 87;
		this._lblMiddleName.Text = "Middle Name";
		this._txtMiddleName.BackColor = System.Drawing.Color.White;
		this._txtMiddleName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtMiddleName.ForeColor = System.Drawing.Color.Black;
		this._txtMiddleName.Location = new System.Drawing.Point(93, 56);
		this._txtMiddleName.MaxLength = 40;
		this._txtMiddleName.Name = "txtMiddleName";
		this._txtMiddleName.Size = new System.Drawing.Size(250, 23);
		this._txtMiddleName.TabIndex = 1;
		this._lblFirstName.AutoSize = true;
		this._lblFirstName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFirstName.ForeColor = System.Drawing.Color.Black;
		this._lblFirstName.Location = new System.Drawing.Point(6, 24);
		this._lblFirstName.Name = "lblFirstName";
		this._lblFirstName.Size = new System.Drawing.Size(67, 15);
		this._lblFirstName.TabIndex = 85;
		this._lblFirstName.Text = "First Name";
		this._txtFirstName.BackColor = System.Drawing.Color.White;
		this._txtFirstName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtFirstName.ForeColor = System.Drawing.Color.Black;
		this._txtFirstName.Location = new System.Drawing.Point(93, 24);
		this._txtFirstName.MaxLength = 40;
		this._txtFirstName.Name = "txtFirstName";
		this._txtFirstName.Size = new System.Drawing.Size(250, 23);
		this._txtFirstName.TabIndex = 0;
		this._grpContact.Controls.Add(this._txtZipCode);
		this._grpContact.Controls.Add(this._lblZipCode);
		this._grpContact.Controls.Add(this._lblStreet);
		this._grpContact.Controls.Add(this._lblCity);
		this._grpContact.Controls.Add(this._lblProvince);
		this._grpContact.Controls.Add(this._txtStreet);
		this._grpContact.Controls.Add(this._cmbCity);
		this._grpContact.Controls.Add(this._cmbProvince);
		this._grpContact.Controls.Add(this._lblEmail);
		this._grpContact.Controls.Add(this._txtEmail);
		this._grpContact.Controls.Add(this._lblPhone);
		this._grpContact.Controls.Add(this._txtPhone);
		this._grpContact.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpContact.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpContact.Location = new System.Drawing.Point(14, 140);
		this._grpContact.Name = "grpContact";
		this._grpContact.Size = new System.Drawing.Size(355, 219);
		this._grpContact.TabIndex = 1;
		this._grpContact.TabStop = false;
		this._grpContact.Text = "Contact Detail";
		this._txtZipCode.BackColor = System.Drawing.Color.White;
		this._txtZipCode.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtZipCode.ForeColor = System.Drawing.Color.Black;
		this._txtZipCode.Location = new System.Drawing.Point(93, 184);
		this._txtZipCode.MaxLength = 4;
		this._txtZipCode.Name = "txtZipCode";
		this._txtZipCode.Size = new System.Drawing.Size(82, 23);
		this._txtZipCode.TabIndex = 5;
		this._lblZipCode.AutoSize = true;
		this._lblZipCode.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblZipCode.ForeColor = System.Drawing.Color.Black;
		this._lblZipCode.Location = new System.Drawing.Point(6, 187);
		this._lblZipCode.Name = "lblZipCode";
		this._lblZipCode.Size = new System.Drawing.Size(54, 15);
		this._lblZipCode.TabIndex = 91;
		this._lblZipCode.Text = "Zip Code";
		this._lblStreet.AutoSize = true;
		this._lblStreet.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblStreet.ForeColor = System.Drawing.Color.Black;
		this._lblStreet.Location = new System.Drawing.Point(8, 154);
		this._lblStreet.Name = "lblStreet";
		this._lblStreet.Size = new System.Drawing.Size(42, 15);
		this._lblStreet.TabIndex = 93;
		this._lblStreet.Text = "Street";
		this._lblCity.AutoSize = true;
		this._lblCity.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCity.ForeColor = System.Drawing.Color.Black;
		this._lblCity.Location = new System.Drawing.Point(8, 122);
		this._lblCity.Name = "lblCity";
		this._lblCity.Size = new System.Drawing.Size(63, 15);
		this._lblCity.TabIndex = 92;
		this._lblCity.Text = "City/Town";
		this._lblProvince.AutoSize = true;
		this._lblProvince.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblProvince.ForeColor = System.Drawing.Color.Black;
		this._lblProvince.Location = new System.Drawing.Point(8, 89);
		this._lblProvince.Name = "lblProvince";
		this._lblProvince.Size = new System.Drawing.Size(54, 15);
		this._lblProvince.TabIndex = 91;
		this._lblProvince.Text = "Province";
		this._txtStreet.BackColor = System.Drawing.Color.White;
		this._txtStreet.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtStreet.ForeColor = System.Drawing.Color.Black;
		this._txtStreet.Location = new System.Drawing.Point(93, 152);
		this._txtStreet.MaxLength = 100;
		this._txtStreet.Name = "txtStreet";
		this._txtStreet.Size = new System.Drawing.Size(250, 21);
		this._txtStreet.TabIndex = 4;
		this._cmbCity.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbCity.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbCity.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbCity.DisplayMember = "name";
		this._cmbCity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbCity.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbCity.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbCity.ForeColor = System.Drawing.Color.Black;
		this._cmbCity.Location = new System.Drawing.Point(93, 120);
		this._cmbCity.Name = "cmbCity";
		this._cmbCity.Size = new System.Drawing.Size(250, 23);
		this._cmbCity.TabIndex = 3;
		this._cmbCity.ValueMember = "code";
		this._cmbProvince.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbProvince.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbProvince.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbProvince.DisplayMember = "name";
		this._cmbProvince.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbProvince.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbProvince.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbProvince.ForeColor = System.Drawing.Color.Black;
		this._cmbProvince.Location = new System.Drawing.Point(93, 88);
		this._cmbProvince.Name = "cmbProvince";
		this._cmbProvince.Size = new System.Drawing.Size(250, 23);
		this._cmbProvince.TabIndex = 2;
		this._cmbProvince.ValueMember = "code";
		this._lblEmail.AutoSize = true;
		this._lblEmail.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblEmail.ForeColor = System.Drawing.Color.Black;
		this._lblEmail.Location = new System.Drawing.Point(6, 59);
		this._lblEmail.Name = "lblEmail";
		this._lblEmail.Size = new System.Drawing.Size(40, 15);
		this._lblEmail.TabIndex = 87;
		this._lblEmail.Text = "E-mail";
		this._txtEmail.BackColor = System.Drawing.Color.White;
		this._txtEmail.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtEmail.ForeColor = System.Drawing.Color.Black;
		this._txtEmail.Location = new System.Drawing.Point(93, 56);
		this._txtEmail.MaxLength = 40;
		this._txtEmail.Name = "txtEmail";
		this._txtEmail.Size = new System.Drawing.Size(250, 23);
		this._txtEmail.TabIndex = 1;
		this._lblPhone.AutoSize = true;
		this._lblPhone.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPhone.ForeColor = System.Drawing.Color.Black;
		this._lblPhone.Location = new System.Drawing.Point(6, 24);
		this._lblPhone.Name = "lblPhone";
		this._lblPhone.Size = new System.Drawing.Size(42, 15);
		this._lblPhone.TabIndex = 85;
		this._lblPhone.Text = "Phone";
		this._txtPhone.BackColor = System.Drawing.Color.White;
		this._txtPhone.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtPhone.ForeColor = System.Drawing.Color.Black;
		this._txtPhone.Location = new System.Drawing.Point(93, 24);
		this._txtPhone.MaxLength = 15;
		this._txtPhone.Name = "txtPhone";
		this._txtPhone.Size = new System.Drawing.Size(250, 23);
		this._txtPhone.TabIndex = 0;
		this._picDefault.BackColor = System.Drawing.Color.White;
		this._picDefault.BackgroundImage = Payroll_App.My.Resources.Resources.Leave;
		this._picDefault.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._picDefault.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._picDefault.Cursor = System.Windows.Forms.Cursors.Hand;
		this._picDefault.Location = new System.Drawing.Point(641, 47);
		this._picDefault.Name = "picDefault";
		this._picDefault.Size = new System.Drawing.Size(88, 88);
		this._picDefault.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this._picDefault.TabIndex = 388;
		this._picDefault.TabStop = false;
		this._picProfile.BackColor = System.Drawing.Color.White;
		this._picProfile.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._picProfile.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._picProfile.Cursor = System.Windows.Forms.Cursors.Hand;
		this._picProfile.Location = new System.Drawing.Point(641, 47);
		this._picProfile.Name = "picProfile";
		this._picProfile.Size = new System.Drawing.Size(88, 88);
		this._picProfile.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this._picProfile.TabIndex = 389;
		this._picProfile.TabStop = false;
		this._grpGovernmentIDDetail.Controls.Add(this._lblPagibig);
		this._grpGovernmentIDDetail.Controls.Add(this._txtPagibig);
		this._grpGovernmentIDDetail.Controls.Add(this._lblPhilhealth);
		this._grpGovernmentIDDetail.Controls.Add(this._txtPhilhealth);
		this._grpGovernmentIDDetail.Controls.Add(this._lblSSS);
		this._grpGovernmentIDDetail.Controls.Add(this._txtSSS);
		this._grpGovernmentIDDetail.Controls.Add(this._lblTIN);
		this._grpGovernmentIDDetail.Controls.Add(this._txtTIN);
		this._grpGovernmentIDDetail.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpGovernmentIDDetail.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpGovernmentIDDetail.Location = new System.Drawing.Point(12, 366);
		this._grpGovernmentIDDetail.Name = "grpGovernmentIDDetail";
		this._grpGovernmentIDDetail.Size = new System.Drawing.Size(716, 99);
		this._grpGovernmentIDDetail.TabIndex = 4;
		this._grpGovernmentIDDetail.TabStop = false;
		this._grpGovernmentIDDetail.Text = "Government ID Detail";
		this._lblPagibig.AutoSize = true;
		this._lblPagibig.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPagibig.ForeColor = System.Drawing.Color.Black;
		this._lblPagibig.Location = new System.Drawing.Point(369, 59);
		this._lblPagibig.Name = "lblPagibig";
		this._lblPagibig.Size = new System.Drawing.Size(45, 15);
		this._lblPagibig.TabIndex = 91;
		this._lblPagibig.Text = "Pagibig";
		this._txtPagibig.BackColor = System.Drawing.Color.White;
		this._txtPagibig.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtPagibig.ForeColor = System.Drawing.Color.Black;
		this._txtPagibig.Location = new System.Drawing.Point(454, 56);
		this._txtPagibig.MaxLength = 20;
		this._txtPagibig.Name = "txtPagibig";
		this._txtPagibig.Size = new System.Drawing.Size(250, 23);
		this._txtPagibig.TabIndex = 0;
		this._lblPhilhealth.AutoSize = true;
		this._lblPhilhealth.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPhilhealth.ForeColor = System.Drawing.Color.Black;
		this._lblPhilhealth.Location = new System.Drawing.Point(367, 28);
		this._lblPhilhealth.Name = "lblPhilhealth";
		this._lblPhilhealth.Size = new System.Drawing.Size(62, 15);
		this._lblPhilhealth.TabIndex = 89;
		this._lblPhilhealth.Text = "Philhealth";
		this._txtPhilhealth.BackColor = System.Drawing.Color.White;
		this._txtPhilhealth.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtPhilhealth.ForeColor = System.Drawing.Color.Black;
		this._txtPhilhealth.Location = new System.Drawing.Point(454, 24);
		this._txtPhilhealth.MaxLength = 20;
		this._txtPhilhealth.Name = "txtPhilhealth";
		this._txtPhilhealth.Size = new System.Drawing.Size(250, 23);
		this._txtPhilhealth.TabIndex = 2;
		this._lblSSS.AutoSize = true;
		this._lblSSS.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblSSS.ForeColor = System.Drawing.Color.Black;
		this._lblSSS.Location = new System.Drawing.Point(6, 59);
		this._lblSSS.Name = "lblSSS";
		this._lblSSS.Size = new System.Drawing.Size(25, 15);
		this._lblSSS.TabIndex = 87;
		this._lblSSS.Text = "SSS";
		this._txtSSS.BackColor = System.Drawing.Color.White;
		this._txtSSS.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtSSS.ForeColor = System.Drawing.Color.Black;
		this._txtSSS.Location = new System.Drawing.Point(93, 56);
		this._txtSSS.MaxLength = 20;
		this._txtSSS.Name = "txtSSS";
		this._txtSSS.Size = new System.Drawing.Size(250, 23);
		this._txtSSS.TabIndex = 1;
		this._lblTIN.AutoSize = true;
		this._lblTIN.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblTIN.ForeColor = System.Drawing.Color.Black;
		this._lblTIN.Location = new System.Drawing.Point(6, 24);
		this._lblTIN.Name = "lblTIN";
		this._lblTIN.Size = new System.Drawing.Size(25, 15);
		this._lblTIN.TabIndex = 85;
		this._lblTIN.Text = "TIN";
		this._txtTIN.BackColor = System.Drawing.Color.White;
		this._txtTIN.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtTIN.ForeColor = System.Drawing.Color.Black;
		this._txtTIN.Location = new System.Drawing.Point(93, 24);
		this._txtTIN.MaxLength = 20;
		this._txtTIN.Name = "txtTIN";
		this._txtTIN.Size = new System.Drawing.Size(250, 23);
		this._txtTIN.TabIndex = 0;
		this._pnlPayroll.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlPayroll.Controls.Add(this._optAdvanceContribution);
		this._pnlPayroll.Controls.Add(this._grpSignatory);
		this._pnlPayroll.Controls.Add(this._grpPayrollComputation);
		this._pnlPayroll.Controls.Add(this._grpDayTypeStatus);
		this._pnlPayroll.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._pnlPayroll.ForeColor = System.Drawing.Color.Black;
		this._pnlPayroll.Location = new System.Drawing.Point(12, 85);
		this._pnlPayroll.Name = "pnlPayroll";
		this._pnlPayroll.Size = new System.Drawing.Size(755, 558);
		this._pnlPayroll.TabIndex = 4;
		this._pnlPayroll.Visible = false;
		this._optAdvanceContribution.Controls.Add(this._optYesWeekly);
		this._optAdvanceContribution.Controls.Add(this._optYesWeeklySpecific);
		this._optAdvanceContribution.Controls.Add(this._pnlWeekDetail);
		this._optAdvanceContribution.Controls.Add(this._pnlType);
		this._optAdvanceContribution.Controls.Add(this._optNo);
		this._optAdvanceContribution.Controls.Add(this._optYesSemi);
		this._optAdvanceContribution.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._optAdvanceContribution.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._optAdvanceContribution.Location = new System.Drawing.Point(401, 242);
		this._optAdvanceContribution.Name = "optAdvanceContribution";
		this._optAdvanceContribution.Size = new System.Drawing.Size(343, 273);
		this._optAdvanceContribution.TabIndex = 4;
		this._optAdvanceContribution.TabStop = false;
		this._optAdvanceContribution.Text = "Advance Contribution Automatic Setup";
		this._optYesWeekly.AutoSize = true;
		this._optYesWeekly.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optYesWeekly.ForeColor = System.Drawing.Color.Black;
		this._optYesWeekly.Location = new System.Drawing.Point(17, 71);
		this._optYesWeekly.Name = "optYesWeekly";
		this._optYesWeekly.Size = new System.Drawing.Size(90, 19);
		this._optYesWeekly.TabIndex = 2;
		this._optYesWeekly.Text = "Yes, Weekly";
		this._optYesWeekly.UseVisualStyleBackColor = true;
		this._optYesWeeklySpecific.AutoSize = true;
		this._optYesWeeklySpecific.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optYesWeeklySpecific.ForeColor = System.Drawing.Color.Black;
		this._optYesWeeklySpecific.Location = new System.Drawing.Point(16, 96);
		this._optYesWeeklySpecific.Name = "optYesWeeklySpecific";
		this._optYesWeeklySpecific.Size = new System.Drawing.Size(133, 19);
		this._optYesWeeklySpecific.TabIndex = 3;
		this._optYesWeeklySpecific.Text = "Yes, Weekly Specific";
		this._optYesWeeklySpecific.UseVisualStyleBackColor = true;
		this._pnlWeekDetail.Controls.Add(this._txtAdvance3);
		this._pnlWeekDetail.Controls.Add(this._txtAdvance2);
		this._pnlWeekDetail.Controls.Add(this._cmbBase3);
		this._pnlWeekDetail.Controls.Add(this._cmbBase2);
		this._pnlWeekDetail.Controls.Add(this._txtRemark3);
		this._pnlWeekDetail.Controls.Add(this._lblAAdvanceAmount);
		this._pnlWeekDetail.Controls.Add(this._lblAdvanceBase);
		this._pnlWeekDetail.Controls.Add(this._lblAdvanceRemark);
		this._pnlWeekDetail.Controls.Add(this._txtAdvance1);
		this._pnlWeekDetail.Controls.Add(this._cmbBase1);
		this._pnlWeekDetail.Controls.Add(this._txtRemark2);
		this._pnlWeekDetail.Controls.Add(this._txtRemark1);
		this._pnlWeekDetail.Controls.Add(this._Label8);
		this._pnlWeekDetail.Controls.Add(this._Label7);
		this._pnlWeekDetail.Controls.Add(this._Label6);
		this._pnlWeekDetail.Enabled = false;
		this._pnlWeekDetail.Location = new System.Drawing.Point(13, 142);
		this._pnlWeekDetail.Name = "pnlWeekDetail";
		this._pnlWeekDetail.Size = new System.Drawing.Size(324, 116);
		this._pnlWeekDetail.TabIndex = 5;
		this._txtAdvance3.BackColor = System.Drawing.Color.White;
		this._txtAdvance3.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtAdvance3.ForeColor = System.Drawing.Color.Black;
		this._txtAdvance3.Location = new System.Drawing.Point(242, 84);
		this._txtAdvance3.MaxLength = 19;
		this._txtAdvance3.Name = "txtAdvance3";
		this._txtAdvance3.Size = new System.Drawing.Size(76, 23);
		this._txtAdvance3.TabIndex = 8;
		this._txtAdvance3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtAdvance2.BackColor = System.Drawing.Color.White;
		this._txtAdvance2.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtAdvance2.ForeColor = System.Drawing.Color.Black;
		this._txtAdvance2.Location = new System.Drawing.Point(242, 56);
		this._txtAdvance2.MaxLength = 19;
		this._txtAdvance2.Name = "txtAdvance2";
		this._txtAdvance2.Size = new System.Drawing.Size(76, 23);
		this._txtAdvance2.TabIndex = 5;
		this._txtAdvance2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._cmbBase3.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbBase3.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbBase3.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbBase3.DisplayMember = "name";
		this._cmbBase3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbBase3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbBase3.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbBase3.ForeColor = System.Drawing.Color.Black;
		this._cmbBase3.Items.AddRange(new object[5] { "Specific", "Est. Salary SSS", "Est. Salary HDMF", "Est. Salary Pagibig", "None" });
		this._cmbBase3.Location = new System.Drawing.Point(106, 84);
		this._cmbBase3.Name = "cmbBase3";
		this._cmbBase3.Size = new System.Drawing.Size(132, 23);
		this._cmbBase3.TabIndex = 7;
		this._cmbBase3.ValueMember = "code";
		this._cmbBase2.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbBase2.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbBase2.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbBase2.DisplayMember = "name";
		this._cmbBase2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbBase2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbBase2.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbBase2.ForeColor = System.Drawing.Color.Black;
		this._cmbBase2.Items.AddRange(new object[5] { "Specific", "Est. Salary SSS", "Est. Salary HDMF", "Est. Salary Pagibig", "None" });
		this._cmbBase2.Location = new System.Drawing.Point(106, 56);
		this._cmbBase2.Name = "cmbBase2";
		this._cmbBase2.Size = new System.Drawing.Size(132, 23);
		this._cmbBase2.TabIndex = 4;
		this._cmbBase2.ValueMember = "code";
		this._txtRemark3.BackColor = System.Drawing.Color.White;
		this._txtRemark3.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtRemark3.ForeColor = System.Drawing.Color.Black;
		this._txtRemark3.Location = new System.Drawing.Point(19, 84);
		this._txtRemark3.MaxLength = 50;
		this._txtRemark3.Name = "txtRemark3";
		this._txtRemark3.Size = new System.Drawing.Size(80, 23);
		this._txtRemark3.TabIndex = 6;
		this._lblAAdvanceAmount.AutoSize = true;
		this._lblAAdvanceAmount.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAAdvanceAmount.ForeColor = System.Drawing.Color.Black;
		this._lblAAdvanceAmount.Location = new System.Drawing.Point(252, 8);
		this._lblAAdvanceAmount.Name = "lblAAdvanceAmount";
		this._lblAAdvanceAmount.Size = new System.Drawing.Size(52, 15);
		this._lblAAdvanceAmount.TabIndex = 135;
		this._lblAAdvanceAmount.Text = "Amount";
		this._lblAdvanceBase.AutoSize = true;
		this._lblAdvanceBase.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAdvanceBase.ForeColor = System.Drawing.Color.Black;
		this._lblAdvanceBase.Location = new System.Drawing.Point(153, 8);
		this._lblAdvanceBase.Name = "lblAdvanceBase";
		this._lblAdvanceBase.Size = new System.Drawing.Size(32, 15);
		this._lblAdvanceBase.TabIndex = 134;
		this._lblAdvanceBase.Text = "Base";
		this._lblAdvanceRemark.AutoSize = true;
		this._lblAdvanceRemark.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAdvanceRemark.ForeColor = System.Drawing.Color.Black;
		this._lblAdvanceRemark.Location = new System.Drawing.Point(35, 8);
		this._lblAdvanceRemark.Name = "lblAdvanceRemark";
		this._lblAdvanceRemark.Size = new System.Drawing.Size(49, 15);
		this._lblAdvanceRemark.TabIndex = 133;
		this._lblAdvanceRemark.Text = "Remark";
		this._txtAdvance1.BackColor = System.Drawing.Color.White;
		this._txtAdvance1.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
		this._txtAdvance1.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtAdvance1.ForeColor = System.Drawing.Color.Black;
		this._txtAdvance1.Location = new System.Drawing.Point(242, 30);
		this._txtAdvance1.MaxLength = 19;
		this._txtAdvance1.Name = "txtAdvance1";
		this._txtAdvance1.Size = new System.Drawing.Size(76, 23);
		this._txtAdvance1.TabIndex = 2;
		this._txtAdvance1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._cmbBase1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbBase1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbBase1.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbBase1.DisplayMember = "name";
		this._cmbBase1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbBase1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbBase1.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbBase1.ForeColor = System.Drawing.Color.Black;
		this._cmbBase1.Items.AddRange(new object[5] { "Specific", "Est. Salary SSS", "Est. Salary HDMF", "Est. Salary Pagibig", "None" });
		this._cmbBase1.Location = new System.Drawing.Point(106, 30);
		this._cmbBase1.Name = "cmbBase1";
		this._cmbBase1.Size = new System.Drawing.Size(132, 23);
		this._cmbBase1.TabIndex = 1;
		this._cmbBase1.ValueMember = "code";
		this._txtRemark2.BackColor = System.Drawing.Color.White;
		this._txtRemark2.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtRemark2.ForeColor = System.Drawing.Color.Black;
		this._txtRemark2.Location = new System.Drawing.Point(19, 56);
		this._txtRemark2.MaxLength = 50;
		this._txtRemark2.Name = "txtRemark2";
		this._txtRemark2.Size = new System.Drawing.Size(80, 23);
		this._txtRemark2.TabIndex = 3;
		this._txtRemark1.BackColor = System.Drawing.Color.White;
		this._txtRemark1.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtRemark1.ForeColor = System.Drawing.Color.Black;
		this._txtRemark1.Location = new System.Drawing.Point(19, 30);
		this._txtRemark1.MaxLength = 50;
		this._txtRemark1.Name = "txtRemark1";
		this._txtRemark1.Size = new System.Drawing.Size(80, 23);
		this._txtRemark1.TabIndex = 0;
		this._Label8.AutoSize = true;
		this._Label8.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._Label8.ForeColor = System.Drawing.Color.Black;
		this._Label8.Location = new System.Drawing.Point(1, 60);
		this._Label8.Name = "Label8";
		this._Label8.Size = new System.Drawing.Size(14, 15);
		this._Label8.TabIndex = 94;
		this._Label8.Text = "2";
		this._Label7.AutoSize = true;
		this._Label7.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._Label7.ForeColor = System.Drawing.Color.Black;
		this._Label7.Location = new System.Drawing.Point(0, 86);
		this._Label7.Name = "Label7";
		this._Label7.Size = new System.Drawing.Size(14, 15);
		this._Label7.TabIndex = 93;
		this._Label7.Text = "3";
		this._Label6.AutoSize = true;
		this._Label6.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._Label6.ForeColor = System.Drawing.Color.Black;
		this._Label6.Location = new System.Drawing.Point(1, 34);
		this._Label6.Name = "Label6";
		this._Label6.Size = new System.Drawing.Size(14, 15);
		this._Label6.TabIndex = 92;
		this._Label6.Text = "1";
		this._pnlType.Controls.Add(this._nudAdvanceContributionDay);
		this._pnlType.Controls.Add(this._lblDayWeekData);
		this._pnlType.Controls.Add(this._txtAdvanceContribution);
		this._pnlType.Controls.Add(this._lblAdvanceAmount);
		this._pnlType.Controls.Add(this._lblTypeofSchedule);
		this._pnlType.Controls.Add(this._lblFirstDay);
		this._pnlType.Controls.Add(this._lblDayofWeek);
		this._pnlType.Controls.Add(this._lblFirstDayData);
		this._pnlType.Controls.Add(this._lblTypeScheduleData);
		this._pnlType.Controls.Add(this._grpInclude);
		this._pnlType.Location = new System.Drawing.Point(149, 18);
		this._pnlType.Name = "pnlType";
		this._pnlType.Size = new System.Drawing.Size(188, 129);
		this._pnlType.TabIndex = 4;
		this._nudAdvanceContributionDay.BackColor = System.Drawing.Color.White;
		this._nudAdvanceContributionDay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._nudAdvanceContributionDay.Enabled = false;
		this._nudAdvanceContributionDay.ForeColor = System.Drawing.Color.Black;
		this._nudAdvanceContributionDay.Location = new System.Drawing.Point(86, 30);
		this._nudAdvanceContributionDay.Maximum = new decimal(new int[4] { 28, 0, 0, 0 });
		this._nudAdvanceContributionDay.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		this._nudAdvanceContributionDay.Name = "nudAdvanceContributionDay";
		this._nudAdvanceContributionDay.Size = new System.Drawing.Size(36, 23);
		this._nudAdvanceContributionDay.TabIndex = 0;
		this._nudAdvanceContributionDay.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		this._lblDayWeekData.BackColor = System.Drawing.Color.White;
		this._lblDayWeekData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblDayWeekData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDayWeekData.ForeColor = System.Drawing.Color.Black;
		this._lblDayWeekData.Location = new System.Drawing.Point(86, 30);
		this._lblDayWeekData.Name = "lblDayWeekData";
		this._lblDayWeekData.Size = new System.Drawing.Size(36, 23);
		this._lblDayWeekData.TabIndex = 133;
		this._lblDayWeekData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._txtAdvanceContribution.BackColor = System.Drawing.Color.White;
		this._txtAdvanceContribution.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtAdvanceContribution.ForeColor = System.Drawing.Color.Black;
		this._txtAdvanceContribution.Location = new System.Drawing.Point(86, 56);
		this._txtAdvanceContribution.MaxLength = 19;
		this._txtAdvanceContribution.Name = "txtAdvanceContribution";
		this._txtAdvanceContribution.Size = new System.Drawing.Size(95, 23);
		this._txtAdvanceContribution.TabIndex = 2;
		this._txtAdvanceContribution.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblAdvanceAmount.AutoSize = true;
		this._lblAdvanceAmount.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAdvanceAmount.ForeColor = System.Drawing.Color.Black;
		this._lblAdvanceAmount.Location = new System.Drawing.Point(1, 60);
		this._lblAdvanceAmount.Name = "lblAdvanceAmount";
		this._lblAdvanceAmount.Size = new System.Drawing.Size(52, 15);
		this._lblAdvanceAmount.TabIndex = 130;
		this._lblAdvanceAmount.Text = "Amount";
		this._lblTypeofSchedule.AutoSize = true;
		this._lblTypeofSchedule.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblTypeofSchedule.ForeColor = System.Drawing.Color.Black;
		this._lblTypeofSchedule.Location = new System.Drawing.Point(1, 4);
		this._lblTypeofSchedule.Name = "lblTypeofSchedule";
		this._lblTypeofSchedule.Size = new System.Drawing.Size(33, 15);
		this._lblTypeofSchedule.TabIndex = 122;
		this._lblTypeofSchedule.Text = "Type";
		this._lblFirstDay.AutoSize = true;
		this._lblFirstDay.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFirstDay.ForeColor = System.Drawing.Color.Black;
		this._lblFirstDay.Location = new System.Drawing.Point(1, 33);
		this._lblFirstDay.Name = "lblFirstDay";
		this._lblFirstDay.Size = new System.Drawing.Size(54, 15);
		this._lblFirstDay.TabIndex = 124;
		this._lblFirstDay.Text = "First Day";
		this._lblDayofWeek.AutoSize = true;
		this._lblDayofWeek.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDayofWeek.ForeColor = System.Drawing.Color.Black;
		this._lblDayofWeek.Location = new System.Drawing.Point(1, 33);
		this._lblDayofWeek.Name = "lblDayofWeek";
		this._lblDayofWeek.Size = new System.Drawing.Size(76, 15);
		this._lblDayofWeek.TabIndex = 129;
		this._lblDayofWeek.Text = "Day of Week";
		this._lblDayofWeek.Visible = false;
		this._lblFirstDayData.BackColor = System.Drawing.Color.White;
		this._lblFirstDayData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblFirstDayData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblFirstDayData.ForeColor = System.Drawing.Color.Black;
		this._lblFirstDayData.Location = new System.Drawing.Point(86, 30);
		this._lblFirstDayData.Name = "lblFirstDayData";
		this._lblFirstDayData.Size = new System.Drawing.Size(36, 23);
		this._lblFirstDayData.TabIndex = 132;
		this._lblFirstDayData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblTypeScheduleData.BackColor = System.Drawing.Color.White;
		this._lblTypeScheduleData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblTypeScheduleData.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblTypeScheduleData.ForeColor = System.Drawing.Color.Black;
		this._lblTypeScheduleData.Location = new System.Drawing.Point(86, 1);
		this._lblTypeScheduleData.Name = "lblTypeScheduleData";
		this._lblTypeScheduleData.Size = new System.Drawing.Size(96, 23);
		this._lblTypeScheduleData.TabIndex = 0;
		this._lblTypeScheduleData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._grpInclude.Controls.Add(this._chkMonthly);
		this._grpInclude.Controls.Add(this._chkDaily);
		this._grpInclude.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpInclude.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpInclude.Location = new System.Drawing.Point(0, 79);
		this._grpInclude.Name = "grpInclude";
		this._grpInclude.Size = new System.Drawing.Size(182, 38);
		this._grpInclude.TabIndex = 3;
		this._grpInclude.TabStop = false;
		this._grpInclude.Text = "Include Employee";
		this._chkMonthly.AutoSize = true;
		this._chkMonthly.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkMonthly.ForeColor = System.Drawing.Color.Black;
		this._chkMonthly.Location = new System.Drawing.Point(18, 16);
		this._chkMonthly.Name = "chkMonthly";
		this._chkMonthly.Size = new System.Drawing.Size(72, 19);
		this._chkMonthly.TabIndex = 0;
		this._chkMonthly.Text = "Monthly";
		this._chkMonthly.UseVisualStyleBackColor = true;
		this._chkDaily.AutoSize = true;
		this._chkDaily.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkDaily.ForeColor = System.Drawing.Color.Black;
		this._chkDaily.Location = new System.Drawing.Point(100, 17);
		this._chkDaily.Name = "chkDaily";
		this._chkDaily.Size = new System.Drawing.Size(52, 19);
		this._chkDaily.TabIndex = 1;
		this._chkDaily.Text = "Daily";
		this._chkDaily.UseVisualStyleBackColor = true;
		this._optNo.AutoSize = true;
		this._optNo.Checked = true;
		this._optNo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optNo.ForeColor = System.Drawing.Color.Black;
		this._optNo.Location = new System.Drawing.Point(16, 23);
		this._optNo.Name = "optNo";
		this._optNo.Size = new System.Drawing.Size(41, 19);
		this._optNo.TabIndex = 0;
		this._optNo.TabStop = true;
		this._optNo.Text = "No";
		this._optNo.UseVisualStyleBackColor = true;
		this._optYesSemi.AutoSize = true;
		this._optYesSemi.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optYesSemi.ForeColor = System.Drawing.Color.Black;
		this._optYesSemi.Location = new System.Drawing.Point(16, 46);
		this._optYesSemi.Name = "optYesSemi";
		this._optYesSemi.Size = new System.Drawing.Size(126, 19);
		this._optYesSemi.TabIndex = 1;
		this._optYesSemi.Text = "Yes, Semi-Monthly";
		this._optYesSemi.UseVisualStyleBackColor = true;
		this._grpSignatory.Controls.Add(this._txtBIRFormSignatory);
		this._grpSignatory.Controls.Add(this._lblBIRFormTitle);
		this._grpSignatory.Controls.Add(this._txtBIRFormTitle);
		this._grpSignatory.Controls.Add(this._lblBIRFormSignatory);
		this._grpSignatory.Controls.Add(this._txtPayrollPaymasterSignatory);
		this._grpSignatory.Controls.Add(this._lblPayrollPaymasterTitle);
		this._grpSignatory.Controls.Add(this._txtPayrollPaymasterTitle);
		this._grpSignatory.Controls.Add(this._lblPaymasterSignatory);
		this._grpSignatory.Controls.Add(this._txtAdminSignatory);
		this._grpSignatory.Controls.Add(this._lblAdminTitle);
		this._grpSignatory.Controls.Add(this._txtAdminTitle);
		this._grpSignatory.Controls.Add(this._lblAdminSignatory);
		this._grpSignatory.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpSignatory.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpSignatory.Location = new System.Drawing.Point(401, 11);
		this._grpSignatory.Name = "grpSignatory";
		this._grpSignatory.Size = new System.Drawing.Size(343, 225);
		this._grpSignatory.TabIndex = 2;
		this._grpSignatory.TabStop = false;
		this._grpSignatory.Text = "Signatory Detail";
		this._txtBIRFormSignatory.BackColor = System.Drawing.Color.White;
		this._txtBIRFormSignatory.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtBIRFormSignatory.ForeColor = System.Drawing.Color.Black;
		this._txtBIRFormSignatory.Location = new System.Drawing.Point(172, 152);
		this._txtBIRFormSignatory.MaxLength = 50;
		this._txtBIRFormSignatory.Name = "txtBIRFormSignatory";
		this._txtBIRFormSignatory.Size = new System.Drawing.Size(158, 23);
		this._txtBIRFormSignatory.TabIndex = 4;
		this._lblBIRFormTitle.AutoSize = true;
		this._lblBIRFormTitle.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblBIRFormTitle.ForeColor = System.Drawing.Color.Black;
		this._lblBIRFormTitle.Location = new System.Drawing.Point(6, 187);
		this._lblBIRFormTitle.Name = "lblBIRFormTitle";
		this._lblBIRFormTitle.Size = new System.Drawing.Size(87, 15);
		this._lblBIRFormTitle.TabIndex = 96;
		this._lblBIRFormTitle.Text = "BIR FORM Title";
		this._txtBIRFormTitle.BackColor = System.Drawing.Color.White;
		this._txtBIRFormTitle.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtBIRFormTitle.ForeColor = System.Drawing.Color.Black;
		this._txtBIRFormTitle.Location = new System.Drawing.Point(172, 184);
		this._txtBIRFormTitle.MaxLength = 40;
		this._txtBIRFormTitle.Name = "txtBIRFormTitle";
		this._txtBIRFormTitle.Size = new System.Drawing.Size(158, 23);
		this._txtBIRFormTitle.TabIndex = 5;
		this._lblBIRFormSignatory.AutoSize = true;
		this._lblBIRFormSignatory.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblBIRFormSignatory.ForeColor = System.Drawing.Color.Black;
		this._lblBIRFormSignatory.Location = new System.Drawing.Point(6, 154);
		this._lblBIRFormSignatory.Name = "lblBIRFormSignatory";
		this._lblBIRFormSignatory.Size = new System.Drawing.Size(114, 15);
		this._lblBIRFormSignatory.TabIndex = 95;
		this._lblBIRFormSignatory.Text = "BIR FORM Signatory";
		this._txtPayrollPaymasterSignatory.BackColor = System.Drawing.Color.White;
		this._txtPayrollPaymasterSignatory.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtPayrollPaymasterSignatory.ForeColor = System.Drawing.Color.Black;
		this._txtPayrollPaymasterSignatory.Location = new System.Drawing.Point(172, 88);
		this._txtPayrollPaymasterSignatory.MaxLength = 50;
		this._txtPayrollPaymasterSignatory.Name = "txtPayrollPaymasterSignatory";
		this._txtPayrollPaymasterSignatory.Size = new System.Drawing.Size(158, 23);
		this._txtPayrollPaymasterSignatory.TabIndex = 2;
		this._lblPayrollPaymasterTitle.AutoSize = true;
		this._lblPayrollPaymasterTitle.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPayrollPaymasterTitle.ForeColor = System.Drawing.Color.Black;
		this._lblPayrollPaymasterTitle.Location = new System.Drawing.Point(6, 123);
		this._lblPayrollPaymasterTitle.Name = "lblPayrollPaymasterTitle";
		this._lblPayrollPaymasterTitle.Size = new System.Drawing.Size(132, 15);
		this._lblPayrollPaymasterTitle.TabIndex = 92;
		this._lblPayrollPaymasterTitle.Text = "Payroll Paymaster Title";
		this._txtPayrollPaymasterTitle.BackColor = System.Drawing.Color.White;
		this._txtPayrollPaymasterTitle.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtPayrollPaymasterTitle.ForeColor = System.Drawing.Color.Black;
		this._txtPayrollPaymasterTitle.Location = new System.Drawing.Point(172, 120);
		this._txtPayrollPaymasterTitle.MaxLength = 40;
		this._txtPayrollPaymasterTitle.Name = "txtPayrollPaymasterTitle";
		this._txtPayrollPaymasterTitle.Size = new System.Drawing.Size(158, 23);
		this._txtPayrollPaymasterTitle.TabIndex = 3;
		this._lblPaymasterSignatory.AutoSize = true;
		this._lblPaymasterSignatory.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblPaymasterSignatory.ForeColor = System.Drawing.Color.Black;
		this._lblPaymasterSignatory.Location = new System.Drawing.Point(6, 91);
		this._lblPaymasterSignatory.Name = "lblPaymasterSignatory";
		this._lblPaymasterSignatory.Size = new System.Drawing.Size(159, 15);
		this._lblPaymasterSignatory.TabIndex = 91;
		this._lblPaymasterSignatory.Text = "Payroll Paymaster Signatory";
		this._txtAdminSignatory.BackColor = System.Drawing.Color.White;
		this._txtAdminSignatory.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtAdminSignatory.ForeColor = System.Drawing.Color.Black;
		this._txtAdminSignatory.Location = new System.Drawing.Point(172, 24);
		this._txtAdminSignatory.MaxLength = 50;
		this._txtAdminSignatory.Name = "txtAdminSignatory";
		this._txtAdminSignatory.Size = new System.Drawing.Size(158, 23);
		this._txtAdminSignatory.TabIndex = 0;
		this._lblAdminTitle.AutoSize = true;
		this._lblAdminTitle.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAdminTitle.ForeColor = System.Drawing.Color.Black;
		this._lblAdminTitle.Location = new System.Drawing.Point(6, 59);
		this._lblAdminTitle.Name = "lblAdminTitle";
		this._lblAdminTitle.Size = new System.Drawing.Size(70, 15);
		this._lblAdminTitle.TabIndex = 87;
		this._lblAdminTitle.Text = "Admin Title";
		this._txtAdminTitle.BackColor = System.Drawing.Color.White;
		this._txtAdminTitle.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtAdminTitle.ForeColor = System.Drawing.Color.Black;
		this._txtAdminTitle.Location = new System.Drawing.Point(172, 56);
		this._txtAdminTitle.MaxLength = 40;
		this._txtAdminTitle.Name = "txtAdminTitle";
		this._txtAdminTitle.Size = new System.Drawing.Size(158, 23);
		this._txtAdminTitle.TabIndex = 1;
		this._lblAdminSignatory.AutoSize = true;
		this._lblAdminSignatory.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAdminSignatory.ForeColor = System.Drawing.Color.Black;
		this._lblAdminSignatory.Location = new System.Drawing.Point(6, 28);
		this._lblAdminSignatory.Name = "lblAdminSignatory";
		this._lblAdminSignatory.Size = new System.Drawing.Size(97, 15);
		this._lblAdminSignatory.TabIndex = 85;
		this._lblAdminSignatory.Text = "Admin Signatory";
		this._grpPayrollComputation.Controls.Add(this._pnlSchedule);
		this._grpPayrollComputation.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpPayrollComputation.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpPayrollComputation.Location = new System.Drawing.Point(25, 455);
		this._grpPayrollComputation.Name = "grpPayrollComputation";
		this._grpPayrollComputation.Size = new System.Drawing.Size(343, 90);
		this._grpPayrollComputation.TabIndex = 1;
		this._grpPayrollComputation.TabStop = false;
		this._grpPayrollComputation.Text = "Calendar Schedule Setup";
		this._pnlSchedule.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlSchedule.Controls.Add(this._lblDay);
		this._pnlSchedule.Controls.Add(this._lblMonth);
		this._pnlSchedule.Controls.Add(this._nudOtherMonth);
		this._pnlSchedule.Controls.Add(this._nudOtherDay);
		this._pnlSchedule.Controls.Add(this._optIrregular);
		this._pnlSchedule.Controls.Add(this._optRegular);
		this._pnlSchedule.Location = new System.Drawing.Point(46, 18);
		this._pnlSchedule.Name = "pnlSchedule";
		this._pnlSchedule.Size = new System.Drawing.Size(250, 63);
		this._pnlSchedule.TabIndex = 0;
		this._lblDay.AutoSize = true;
		this._lblDay.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDay.ForeColor = System.Drawing.Color.Black;
		this._lblDay.Location = new System.Drawing.Point(176, 30);
		this._lblDay.Name = "lblDay";
		this._lblDay.Size = new System.Drawing.Size(27, 15);
		this._lblDay.TabIndex = 87;
		this._lblDay.Text = "Day";
		this._lblMonth.AutoSize = true;
		this._lblMonth.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblMonth.ForeColor = System.Drawing.Color.Black;
		this._lblMonth.Location = new System.Drawing.Point(88, 30);
		this._lblMonth.Name = "lblMonth";
		this._lblMonth.Size = new System.Drawing.Size(44, 15);
		this._lblMonth.TabIndex = 86;
		this._lblMonth.Text = "Month";
		this._nudOtherMonth.BackColor = System.Drawing.Color.White;
		this._nudOtherMonth.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._nudOtherMonth.Enabled = false;
		this._nudOtherMonth.ForeColor = System.Drawing.Color.Black;
		this._nudOtherMonth.Location = new System.Drawing.Point(136, 28);
		this._nudOtherMonth.Maximum = new decimal(new int[4] { 12, 0, 0, 0 });
		this._nudOtherMonth.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		this._nudOtherMonth.Name = "nudOtherMonth";
		this._nudOtherMonth.Size = new System.Drawing.Size(36, 23);
		this._nudOtherMonth.TabIndex = 2;
		this._nudOtherMonth.Value = new decimal(new int[4] { 12, 0, 0, 0 });
		this._nudOtherDay.BackColor = System.Drawing.Color.White;
		this._nudOtherDay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._nudOtherDay.Enabled = false;
		this._nudOtherDay.ForeColor = System.Drawing.Color.Black;
		this._nudOtherDay.Location = new System.Drawing.Point(206, 28);
		this._nudOtherDay.Maximum = new decimal(new int[4] { 28, 0, 0, 0 });
		this._nudOtherDay.Minimum = new decimal(new int[4] { 2, 0, 0, 0 });
		this._nudOtherDay.Name = "nudOtherDay";
		this._nudOtherDay.Size = new System.Drawing.Size(36, 23);
		this._nudOtherDay.TabIndex = 3;
		this._nudOtherDay.Value = new decimal(new int[4] { 2, 0, 0, 0 });
		this._optIrregular.AutoSize = true;
		this._optIrregular.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optIrregular.ForeColor = System.Drawing.Color.Black;
		this._optIrregular.Location = new System.Drawing.Point(10, 28);
		this._optIrregular.Name = "optIrregular";
		this._optIrregular.Size = new System.Drawing.Size(72, 19);
		this._optIrregular.TabIndex = 1;
		this._optIrregular.Text = "Irregular";
		this._optIrregular.UseVisualStyleBackColor = true;
		this._optRegular.AutoSize = true;
		this._optRegular.Checked = true;
		this._optRegular.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optRegular.ForeColor = System.Drawing.Color.Black;
		this._optRegular.Location = new System.Drawing.Point(10, 5);
		this._optRegular.Name = "optRegular";
		this._optRegular.Size = new System.Drawing.Size(157, 19);
		this._optRegular.TabIndex = 0;
		this._optRegular.TabStop = true;
		this._optRegular.Text = "Regular (Jan, 1 - Dec. 31)";
		this._optRegular.UseVisualStyleBackColor = true;
		this._grpDayTypeStatus.Controls.Add(this._grpSourceRate);
		this._grpDayTypeStatus.Controls.Add(this._lblMonthly);
		this._grpDayTypeStatus.Controls.Add(this._chkMonthNDOTRD);
		this._grpDayTypeStatus.Controls.Add(this._chkMonthORD);
		this._grpDayTypeStatus.Controls.Add(this._chkMonthOTRD);
		this._grpDayTypeStatus.Controls.Add(this._chkMonthNDRD);
		this._grpDayTypeStatus.Controls.Add(this._Label3);
		this._grpDayTypeStatus.Controls.Add(this._chkNDOTRHSHRD);
		this._grpDayTypeStatus.Controls.Add(this._chkNDOTRHSH);
		this._grpDayTypeStatus.Controls.Add(this._chkNDRHSHRD);
		this._grpDayTypeStatus.Controls.Add(this._chkNDRHSH);
		this._grpDayTypeStatus.Controls.Add(this._chkOTRHSHRD);
		this._grpDayTypeStatus.Controls.Add(this._chkOTRHSH);
		this._grpDayTypeStatus.Controls.Add(this._chkORHSHRD);
		this._grpDayTypeStatus.Controls.Add(this._chkORHSH);
		this._grpDayTypeStatus.Controls.Add(this._Label1);
		this._grpDayTypeStatus.Controls.Add(this._Label2);
		this._grpDayTypeStatus.Controls.Add(this._chkNDOTSHRD);
		this._grpDayTypeStatus.Controls.Add(this._chkNDOTSH);
		this._grpDayTypeStatus.Controls.Add(this._chkNDOTDHRD);
		this._grpDayTypeStatus.Controls.Add(this._chkNDOTRH);
		this._grpDayTypeStatus.Controls.Add(this._chkNDOTDH);
		this._grpDayTypeStatus.Controls.Add(this._chkNDOTRHRD);
		this._grpDayTypeStatus.Controls.Add(this._chkNDSHRD);
		this._grpDayTypeStatus.Controls.Add(this._chkNDSH);
		this._grpDayTypeStatus.Controls.Add(this._chkNDDHRD);
		this._grpDayTypeStatus.Controls.Add(this._chkNDRH);
		this._grpDayTypeStatus.Controls.Add(this._chkNDDH);
		this._grpDayTypeStatus.Controls.Add(this._chkNDRHRD);
		this._grpDayTypeStatus.Controls.Add(this._chkOTSHRD);
		this._grpDayTypeStatus.Controls.Add(this._chkOTSH);
		this._grpDayTypeStatus.Controls.Add(this._chkOTDHRD);
		this._grpDayTypeStatus.Controls.Add(this._chkOTRH);
		this._grpDayTypeStatus.Controls.Add(this._chkOTDH);
		this._grpDayTypeStatus.Controls.Add(this._chkOTRHRD);
		this._grpDayTypeStatus.Controls.Add(this._chkNDOTRD);
		this._grpDayTypeStatus.Controls.Add(this._chkOSHRD);
		this._grpDayTypeStatus.Controls.Add(this._chkORD);
		this._grpDayTypeStatus.Controls.Add(this._chkOSH);
		this._grpDayTypeStatus.Controls.Add(this._chkOTO);
		this._grpDayTypeStatus.Controls.Add(this._chkOTRD);
		this._grpDayTypeStatus.Controls.Add(this._chkODHRD);
		this._grpDayTypeStatus.Controls.Add(this._chkORH);
		this._grpDayTypeStatus.Controls.Add(this._chkODH);
		this._grpDayTypeStatus.Controls.Add(this._chkORHRD);
		this._grpDayTypeStatus.Controls.Add(this._chkNDO);
		this._grpDayTypeStatus.Controls.Add(this._chkNDOTO);
		this._grpDayTypeStatus.Controls.Add(this._chkNDRD);
		this._grpDayTypeStatus.Controls.Add(this._lblOrdinary);
		this._grpDayTypeStatus.Controls.Add(this._lblO);
		this._grpDayTypeStatus.Controls.Add(this._lblNightDifferentialOvertime);
		this._grpDayTypeStatus.Controls.Add(this._lblNightDifferential);
		this._grpDayTypeStatus.Controls.Add(this._lblOvertime);
		this._grpDayTypeStatus.Controls.Add(this._lblDoubleHolidayRestDay);
		this._grpDayTypeStatus.Controls.Add(this._lblDoubleHoliday);
		this._grpDayTypeStatus.Controls.Add(this._lblRegularHolidayRestDay);
		this._grpDayTypeStatus.Controls.Add(this._lblSpecialHolidayRestDay);
		this._grpDayTypeStatus.Controls.Add(this._lblRestDay);
		this._grpDayTypeStatus.Controls.Add(this._lblSpecialHoliday);
		this._grpDayTypeStatus.Controls.Add(this._lblRegularHoliday);
		this._grpDayTypeStatus.Controls.Add(this._chkOO);
		this._grpDayTypeStatus.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpDayTypeStatus.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpDayTypeStatus.Location = new System.Drawing.Point(14, 8);
		this._grpDayTypeStatus.Name = "grpDayTypeStatus";
		this._grpDayTypeStatus.Size = new System.Drawing.Size(378, 446);
		this._grpDayTypeStatus.TabIndex = 0;
		this._grpDayTypeStatus.TabStop = false;
		this._grpDayTypeStatus.Text = "Day Type Status Detail";
		this._grpSourceRate.Controls.Add(this._opt2SourceRate);
		this._grpSourceRate.Controls.Add(this._opt1SourceRate);
		this._grpSourceRate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpSourceRate.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpSourceRate.Location = new System.Drawing.Point(9, 386);
		this._grpSourceRate.Name = "grpSourceRate";
		this._grpSourceRate.Size = new System.Drawing.Size(350, 51);
		this._grpSourceRate.TabIndex = 186;
		this._grpSourceRate.TabStop = false;
		this._grpSourceRate.Text = "Source Rate for (Unofficial)";
		this._opt2SourceRate.AutoSize = true;
		this._opt2SourceRate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._opt2SourceRate.ForeColor = System.Drawing.Color.Black;
		this._opt2SourceRate.Location = new System.Drawing.Point(183, 20);
		this._opt2SourceRate.Name = "opt2SourceRate";
		this._opt2SourceRate.Size = new System.Drawing.Size(123, 19);
		this._opt2SourceRate.TabIndex = 3;
		this._opt2SourceRate.Text = "2 Source Day Rate";
		this._opt2SourceRate.UseVisualStyleBackColor = true;
		this._opt1SourceRate.AutoSize = true;
		this._opt1SourceRate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._opt1SourceRate.ForeColor = System.Drawing.Color.Black;
		this._opt1SourceRate.Location = new System.Drawing.Point(47, 20);
		this._opt1SourceRate.Name = "opt1SourceRate";
		this._opt1SourceRate.Size = new System.Drawing.Size(123, 19);
		this._opt1SourceRate.TabIndex = 2;
		this._opt1SourceRate.Text = "1 Source Day Rate";
		this._opt1SourceRate.UseVisualStyleBackColor = true;
		this._lblMonthly.BackColor = System.Drawing.Color.Transparent;
		this._lblMonthly.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblMonthly.ForeColor = System.Drawing.Color.Black;
		this._lblMonthly.Location = new System.Drawing.Point(177, 346);
		this._lblMonthly.Name = "lblMonthly";
		this._lblMonthly.Size = new System.Drawing.Size(178, 16);
		this._lblMonthly.TabIndex = 185;
		this._lblMonthly.Text = "MONTHLY RATE";
		this._lblMonthly.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._chkMonthNDOTRD.AutoSize = true;
		this._chkMonthNDOTRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkMonthNDOTRD.ForeColor = System.Drawing.Color.Black;
		this._chkMonthNDOTRD.Location = new System.Drawing.Point(319, 366);
		this._chkMonthNDOTRD.Name = "chkMonthNDOTRD";
		this._chkMonthNDOTRD.Size = new System.Drawing.Size(44, 19);
		this._chkMonthNDOTRD.TabIndex = 183;
		this._chkMonthNDOTRD.Text = "Yes";
		this._chkMonthNDOTRD.UseVisualStyleBackColor = true;
		this._chkMonthORD.AutoSize = true;
		this._chkMonthORD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkMonthORD.ForeColor = System.Drawing.Color.Black;
		this._chkMonthORD.Location = new System.Drawing.Point(177, 366);
		this._chkMonthORD.Name = "chkMonthORD";
		this._chkMonthORD.Size = new System.Drawing.Size(44, 19);
		this._chkMonthORD.TabIndex = 180;
		this._chkMonthORD.Text = "Yes";
		this._chkMonthORD.UseVisualStyleBackColor = true;
		this._chkMonthOTRD.AutoSize = true;
		this._chkMonthOTRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkMonthOTRD.ForeColor = System.Drawing.Color.Black;
		this._chkMonthOTRD.Location = new System.Drawing.Point(223, 366);
		this._chkMonthOTRD.Name = "chkMonthOTRD";
		this._chkMonthOTRD.Size = new System.Drawing.Size(44, 19);
		this._chkMonthOTRD.TabIndex = 181;
		this._chkMonthOTRD.Text = "Yes";
		this._chkMonthOTRD.UseVisualStyleBackColor = true;
		this._chkMonthNDRD.AutoSize = true;
		this._chkMonthNDRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkMonthNDRD.ForeColor = System.Drawing.Color.Black;
		this._chkMonthNDRD.Location = new System.Drawing.Point(271, 366);
		this._chkMonthNDRD.Name = "chkMonthNDRD";
		this._chkMonthNDRD.Size = new System.Drawing.Size(44, 19);
		this._chkMonthNDRD.TabIndex = 182;
		this._chkMonthNDRD.Text = "Yes";
		this._chkMonthNDRD.UseVisualStyleBackColor = true;
		this._Label3.AutoSize = true;
		this._Label3.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._Label3.ForeColor = System.Drawing.Color.Black;
		this._Label3.Location = new System.Drawing.Point(8, 366);
		this._Label3.Name = "Label3";
		this._Label3.Size = new System.Drawing.Size(54, 15);
		this._Label3.TabIndex = 184;
		this._Label3.Text = "Rest Day";
		this._chkNDOTRHSHRD.AutoSize = true;
		this._chkNDOTRHSHRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkNDOTRHSHRD.ForeColor = System.Drawing.Color.Black;
		this._chkNDOTRHSHRD.Location = new System.Drawing.Point(319, 324);
		this._chkNDOTRHSHRD.Name = "chkNDOTRHSHRD";
		this._chkNDOTRHSHRD.Size = new System.Drawing.Size(44, 19);
		this._chkNDOTRHSHRD.TabIndex = 39;
		this._chkNDOTRHSHRD.Text = "Yes";
		this._chkNDOTRHSHRD.UseVisualStyleBackColor = true;
		this._chkNDOTRHSH.AutoSize = true;
		this._chkNDOTRHSH.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkNDOTRHSH.ForeColor = System.Drawing.Color.Black;
		this._chkNDOTRHSH.Location = new System.Drawing.Point(319, 292);
		this._chkNDOTRHSH.Name = "chkNDOTRHSH";
		this._chkNDOTRHSH.Size = new System.Drawing.Size(44, 19);
		this._chkNDOTRHSH.TabIndex = 38;
		this._chkNDOTRHSH.Text = "Yes";
		this._chkNDOTRHSH.UseVisualStyleBackColor = true;
		this._chkNDRHSHRD.AutoSize = true;
		this._chkNDRHSHRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkNDRHSHRD.ForeColor = System.Drawing.Color.Black;
		this._chkNDRHSHRD.Location = new System.Drawing.Point(271, 324);
		this._chkNDRHSHRD.Name = "chkNDRHSHRD";
		this._chkNDRHSHRD.Size = new System.Drawing.Size(44, 19);
		this._chkNDRHSHRD.TabIndex = 29;
		this._chkNDRHSHRD.Text = "Yes";
		this._chkNDRHSHRD.UseVisualStyleBackColor = true;
		this._chkNDRHSH.AutoSize = true;
		this._chkNDRHSH.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkNDRHSH.ForeColor = System.Drawing.Color.Black;
		this._chkNDRHSH.Location = new System.Drawing.Point(271, 292);
		this._chkNDRHSH.Name = "chkNDRHSH";
		this._chkNDRHSH.Size = new System.Drawing.Size(44, 19);
		this._chkNDRHSH.TabIndex = 28;
		this._chkNDRHSH.Text = "Yes";
		this._chkNDRHSH.UseVisualStyleBackColor = true;
		this._chkOTRHSHRD.AutoSize = true;
		this._chkOTRHSHRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkOTRHSHRD.ForeColor = System.Drawing.Color.Black;
		this._chkOTRHSHRD.Location = new System.Drawing.Point(223, 324);
		this._chkOTRHSHRD.Name = "chkOTRHSHRD";
		this._chkOTRHSHRD.Size = new System.Drawing.Size(44, 19);
		this._chkOTRHSHRD.TabIndex = 19;
		this._chkOTRHSHRD.Text = "Yes";
		this._chkOTRHSHRD.UseVisualStyleBackColor = true;
		this._chkOTRHSH.AutoSize = true;
		this._chkOTRHSH.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkOTRHSH.ForeColor = System.Drawing.Color.Black;
		this._chkOTRHSH.Location = new System.Drawing.Point(223, 292);
		this._chkOTRHSH.Name = "chkOTRHSH";
		this._chkOTRHSH.Size = new System.Drawing.Size(44, 19);
		this._chkOTRHSH.TabIndex = 18;
		this._chkOTRHSH.Text = "Yes";
		this._chkOTRHSH.UseVisualStyleBackColor = true;
		this._chkORHSHRD.AutoSize = true;
		this._chkORHSHRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkORHSHRD.ForeColor = System.Drawing.Color.Black;
		this._chkORHSHRD.Location = new System.Drawing.Point(177, 324);
		this._chkORHSHRD.Name = "chkORHSHRD";
		this._chkORHSHRD.Size = new System.Drawing.Size(44, 19);
		this._chkORHSHRD.TabIndex = 9;
		this._chkORHSHRD.Text = "Yes";
		this._chkORHSHRD.UseVisualStyleBackColor = true;
		this._chkORHSH.AutoSize = true;
		this._chkORHSH.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkORHSH.ForeColor = System.Drawing.Color.Black;
		this._chkORHSH.Location = new System.Drawing.Point(177, 292);
		this._chkORHSH.Name = "chkORHSH";
		this._chkORHSH.Size = new System.Drawing.Size(44, 19);
		this._chkORHSH.TabIndex = 8;
		this._chkORHSH.Text = "Yes";
		this._chkORHSH.UseVisualStyleBackColor = true;
		this._Label1.AutoSize = true;
		this._Label1.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._Label1.ForeColor = System.Drawing.Color.Black;
		this._Label1.Location = new System.Drawing.Point(8, 325);
		this._Label1.Name = "Label1";
		this._Label1.Size = new System.Drawing.Size(166, 15);
		this._Label1.TabIndex = 179;
		this._Label1.Text = "Reg. && Spec. Holiday Rest Day";
		this._Label2.AutoSize = true;
		this._Label2.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._Label2.ForeColor = System.Drawing.Color.Black;
		this._Label2.Location = new System.Drawing.Point(8, 293);
		this._Label2.Name = "Label2";
		this._Label2.Size = new System.Drawing.Size(143, 15);
		this._Label2.TabIndex = 178;
		this._Label2.Text = "Regular && Special Holiday";
		this._chkNDOTSHRD.AutoSize = true;
		this._chkNDOTSHRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkNDOTSHRD.ForeColor = System.Drawing.Color.Black;
		this._chkNDOTSHRD.Location = new System.Drawing.Point(319, 166);
		this._chkNDOTSHRD.Name = "chkNDOTSHRD";
		this._chkNDOTSHRD.Size = new System.Drawing.Size(44, 19);
		this._chkNDOTSHRD.TabIndex = 34;
		this._chkNDOTSHRD.Text = "Yes";
		this._chkNDOTSHRD.UseVisualStyleBackColor = true;
		this._chkNDOTSH.AutoSize = true;
		this._chkNDOTSH.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkNDOTSH.ForeColor = System.Drawing.Color.Black;
		this._chkNDOTSH.Location = new System.Drawing.Point(319, 102);
		this._chkNDOTSH.Name = "chkNDOTSH";
		this._chkNDOTSH.Size = new System.Drawing.Size(44, 19);
		this._chkNDOTSH.TabIndex = 32;
		this._chkNDOTSH.Text = "Yes";
		this._chkNDOTSH.UseVisualStyleBackColor = true;
		this._chkNDOTDHRD.AutoSize = true;
		this._chkNDOTDHRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkNDOTDHRD.ForeColor = System.Drawing.Color.Black;
		this._chkNDOTDHRD.Location = new System.Drawing.Point(319, 262);
		this._chkNDOTDHRD.Name = "chkNDOTDHRD";
		this._chkNDOTDHRD.Size = new System.Drawing.Size(44, 19);
		this._chkNDOTDHRD.TabIndex = 37;
		this._chkNDOTDHRD.Text = "Yes";
		this._chkNDOTDHRD.UseVisualStyleBackColor = true;
		this._chkNDOTRH.AutoSize = true;
		this._chkNDOTRH.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkNDOTRH.ForeColor = System.Drawing.Color.Black;
		this._chkNDOTRH.Location = new System.Drawing.Point(319, 135);
		this._chkNDOTRH.Name = "chkNDOTRH";
		this._chkNDOTRH.Size = new System.Drawing.Size(44, 19);
		this._chkNDOTRH.TabIndex = 33;
		this._chkNDOTRH.Text = "Yes";
		this._chkNDOTRH.UseVisualStyleBackColor = true;
		this._chkNDOTDH.AutoSize = true;
		this._chkNDOTDH.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkNDOTDH.ForeColor = System.Drawing.Color.Black;
		this._chkNDOTDH.Location = new System.Drawing.Point(319, 230);
		this._chkNDOTDH.Name = "chkNDOTDH";
		this._chkNDOTDH.Size = new System.Drawing.Size(44, 19);
		this._chkNDOTDH.TabIndex = 36;
		this._chkNDOTDH.Text = "Yes";
		this._chkNDOTDH.UseVisualStyleBackColor = true;
		this._chkNDOTRHRD.AutoSize = true;
		this._chkNDOTRHRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkNDOTRHRD.ForeColor = System.Drawing.Color.Black;
		this._chkNDOTRHRD.Location = new System.Drawing.Point(319, 198);
		this._chkNDOTRHRD.Name = "chkNDOTRHRD";
		this._chkNDOTRHRD.Size = new System.Drawing.Size(44, 19);
		this._chkNDOTRHRD.TabIndex = 35;
		this._chkNDOTRHRD.Text = "Yes";
		this._chkNDOTRHRD.UseVisualStyleBackColor = true;
		this._chkNDSHRD.AutoSize = true;
		this._chkNDSHRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkNDSHRD.ForeColor = System.Drawing.Color.Black;
		this._chkNDSHRD.Location = new System.Drawing.Point(271, 166);
		this._chkNDSHRD.Name = "chkNDSHRD";
		this._chkNDSHRD.Size = new System.Drawing.Size(44, 19);
		this._chkNDSHRD.TabIndex = 24;
		this._chkNDSHRD.Text = "Yes";
		this._chkNDSHRD.UseVisualStyleBackColor = true;
		this._chkNDSH.AutoSize = true;
		this._chkNDSH.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkNDSH.ForeColor = System.Drawing.Color.Black;
		this._chkNDSH.Location = new System.Drawing.Point(271, 102);
		this._chkNDSH.Name = "chkNDSH";
		this._chkNDSH.Size = new System.Drawing.Size(44, 19);
		this._chkNDSH.TabIndex = 22;
		this._chkNDSH.Text = "Yes";
		this._chkNDSH.UseVisualStyleBackColor = true;
		this._chkNDDHRD.AutoSize = true;
		this._chkNDDHRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkNDDHRD.ForeColor = System.Drawing.Color.Black;
		this._chkNDDHRD.Location = new System.Drawing.Point(271, 262);
		this._chkNDDHRD.Name = "chkNDDHRD";
		this._chkNDDHRD.Size = new System.Drawing.Size(44, 19);
		this._chkNDDHRD.TabIndex = 27;
		this._chkNDDHRD.Text = "Yes";
		this._chkNDDHRD.UseVisualStyleBackColor = true;
		this._chkNDRH.AutoSize = true;
		this._chkNDRH.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkNDRH.ForeColor = System.Drawing.Color.Black;
		this._chkNDRH.Location = new System.Drawing.Point(271, 135);
		this._chkNDRH.Name = "chkNDRH";
		this._chkNDRH.Size = new System.Drawing.Size(44, 19);
		this._chkNDRH.TabIndex = 23;
		this._chkNDRH.Text = "Yes";
		this._chkNDRH.UseVisualStyleBackColor = true;
		this._chkNDDH.AutoSize = true;
		this._chkNDDH.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkNDDH.ForeColor = System.Drawing.Color.Black;
		this._chkNDDH.Location = new System.Drawing.Point(271, 230);
		this._chkNDDH.Name = "chkNDDH";
		this._chkNDDH.Size = new System.Drawing.Size(44, 19);
		this._chkNDDH.TabIndex = 26;
		this._chkNDDH.Text = "Yes";
		this._chkNDDH.UseVisualStyleBackColor = true;
		this._chkNDRHRD.AutoSize = true;
		this._chkNDRHRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkNDRHRD.ForeColor = System.Drawing.Color.Black;
		this._chkNDRHRD.Location = new System.Drawing.Point(271, 198);
		this._chkNDRHRD.Name = "chkNDRHRD";
		this._chkNDRHRD.Size = new System.Drawing.Size(44, 19);
		this._chkNDRHRD.TabIndex = 25;
		this._chkNDRHRD.Text = "Yes";
		this._chkNDRHRD.UseVisualStyleBackColor = true;
		this._chkOTSHRD.AutoSize = true;
		this._chkOTSHRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkOTSHRD.ForeColor = System.Drawing.Color.Black;
		this._chkOTSHRD.Location = new System.Drawing.Point(223, 166);
		this._chkOTSHRD.Name = "chkOTSHRD";
		this._chkOTSHRD.Size = new System.Drawing.Size(44, 19);
		this._chkOTSHRD.TabIndex = 14;
		this._chkOTSHRD.Text = "Yes";
		this._chkOTSHRD.UseVisualStyleBackColor = true;
		this._chkOTSH.AutoSize = true;
		this._chkOTSH.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkOTSH.ForeColor = System.Drawing.Color.Black;
		this._chkOTSH.Location = new System.Drawing.Point(223, 102);
		this._chkOTSH.Name = "chkOTSH";
		this._chkOTSH.Size = new System.Drawing.Size(44, 19);
		this._chkOTSH.TabIndex = 12;
		this._chkOTSH.Text = "Yes";
		this._chkOTSH.UseVisualStyleBackColor = true;
		this._chkOTDHRD.AutoSize = true;
		this._chkOTDHRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkOTDHRD.ForeColor = System.Drawing.Color.Black;
		this._chkOTDHRD.Location = new System.Drawing.Point(223, 262);
		this._chkOTDHRD.Name = "chkOTDHRD";
		this._chkOTDHRD.Size = new System.Drawing.Size(44, 19);
		this._chkOTDHRD.TabIndex = 17;
		this._chkOTDHRD.Text = "Yes";
		this._chkOTDHRD.UseVisualStyleBackColor = true;
		this._chkOTRH.AutoSize = true;
		this._chkOTRH.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkOTRH.ForeColor = System.Drawing.Color.Black;
		this._chkOTRH.Location = new System.Drawing.Point(223, 135);
		this._chkOTRH.Name = "chkOTRH";
		this._chkOTRH.Size = new System.Drawing.Size(44, 19);
		this._chkOTRH.TabIndex = 13;
		this._chkOTRH.Text = "Yes";
		this._chkOTRH.UseVisualStyleBackColor = true;
		this._chkOTDH.AutoSize = true;
		this._chkOTDH.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkOTDH.ForeColor = System.Drawing.Color.Black;
		this._chkOTDH.Location = new System.Drawing.Point(223, 230);
		this._chkOTDH.Name = "chkOTDH";
		this._chkOTDH.Size = new System.Drawing.Size(44, 19);
		this._chkOTDH.TabIndex = 16;
		this._chkOTDH.Text = "Yes";
		this._chkOTDH.UseVisualStyleBackColor = true;
		this._chkOTRHRD.AutoSize = true;
		this._chkOTRHRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkOTRHRD.ForeColor = System.Drawing.Color.Black;
		this._chkOTRHRD.Location = new System.Drawing.Point(223, 198);
		this._chkOTRHRD.Name = "chkOTRHRD";
		this._chkOTRHRD.Size = new System.Drawing.Size(44, 19);
		this._chkOTRHRD.TabIndex = 15;
		this._chkOTRHRD.Text = "Yes";
		this._chkOTRHRD.UseVisualStyleBackColor = true;
		this._chkNDOTRD.AutoSize = true;
		this._chkNDOTRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkNDOTRD.ForeColor = System.Drawing.Color.Black;
		this._chkNDOTRD.Location = new System.Drawing.Point(319, 71);
		this._chkNDOTRD.Name = "chkNDOTRD";
		this._chkNDOTRD.Size = new System.Drawing.Size(44, 19);
		this._chkNDOTRD.TabIndex = 31;
		this._chkNDOTRD.Text = "Yes";
		this._chkNDOTRD.UseVisualStyleBackColor = true;
		this._chkOSHRD.AutoSize = true;
		this._chkOSHRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkOSHRD.ForeColor = System.Drawing.Color.Black;
		this._chkOSHRD.Location = new System.Drawing.Point(177, 166);
		this._chkOSHRD.Name = "chkOSHRD";
		this._chkOSHRD.Size = new System.Drawing.Size(44, 19);
		this._chkOSHRD.TabIndex = 4;
		this._chkOSHRD.Text = "Yes";
		this._chkOSHRD.UseVisualStyleBackColor = true;
		this._chkORD.AutoSize = true;
		this._chkORD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkORD.ForeColor = System.Drawing.Color.Black;
		this._chkORD.Location = new System.Drawing.Point(177, 71);
		this._chkORD.Name = "chkORD";
		this._chkORD.Size = new System.Drawing.Size(44, 19);
		this._chkORD.TabIndex = 1;
		this._chkORD.Text = "Yes";
		this._chkORD.UseVisualStyleBackColor = true;
		this._chkOSH.AutoSize = true;
		this._chkOSH.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkOSH.ForeColor = System.Drawing.Color.Black;
		this._chkOSH.Location = new System.Drawing.Point(177, 102);
		this._chkOSH.Name = "chkOSH";
		this._chkOSH.Size = new System.Drawing.Size(44, 19);
		this._chkOSH.TabIndex = 2;
		this._chkOSH.Text = "Yes";
		this._chkOSH.UseVisualStyleBackColor = true;
		this._chkOTO.AutoSize = true;
		this._chkOTO.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkOTO.ForeColor = System.Drawing.Color.Black;
		this._chkOTO.Location = new System.Drawing.Point(223, 39);
		this._chkOTO.Name = "chkOTO";
		this._chkOTO.Size = new System.Drawing.Size(44, 19);
		this._chkOTO.TabIndex = 10;
		this._chkOTO.Text = "Yes";
		this._chkOTO.UseVisualStyleBackColor = true;
		this._chkOTRD.AutoSize = true;
		this._chkOTRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkOTRD.ForeColor = System.Drawing.Color.Black;
		this._chkOTRD.Location = new System.Drawing.Point(223, 71);
		this._chkOTRD.Name = "chkOTRD";
		this._chkOTRD.Size = new System.Drawing.Size(44, 19);
		this._chkOTRD.TabIndex = 11;
		this._chkOTRD.Text = "Yes";
		this._chkOTRD.UseVisualStyleBackColor = true;
		this._chkODHRD.AutoSize = true;
		this._chkODHRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkODHRD.ForeColor = System.Drawing.Color.Black;
		this._chkODHRD.Location = new System.Drawing.Point(177, 262);
		this._chkODHRD.Name = "chkODHRD";
		this._chkODHRD.Size = new System.Drawing.Size(44, 19);
		this._chkODHRD.TabIndex = 7;
		this._chkODHRD.Text = "Yes";
		this._chkODHRD.UseVisualStyleBackColor = true;
		this._chkORH.AutoSize = true;
		this._chkORH.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkORH.ForeColor = System.Drawing.Color.Black;
		this._chkORH.Location = new System.Drawing.Point(177, 135);
		this._chkORH.Name = "chkORH";
		this._chkORH.Size = new System.Drawing.Size(44, 19);
		this._chkORH.TabIndex = 3;
		this._chkORH.Text = "Yes";
		this._chkORH.UseVisualStyleBackColor = true;
		this._chkODH.AutoSize = true;
		this._chkODH.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkODH.ForeColor = System.Drawing.Color.Black;
		this._chkODH.Location = new System.Drawing.Point(177, 230);
		this._chkODH.Name = "chkODH";
		this._chkODH.Size = new System.Drawing.Size(44, 19);
		this._chkODH.TabIndex = 6;
		this._chkODH.Text = "Yes";
		this._chkODH.UseVisualStyleBackColor = true;
		this._chkORHRD.AutoSize = true;
		this._chkORHRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkORHRD.ForeColor = System.Drawing.Color.Black;
		this._chkORHRD.Location = new System.Drawing.Point(177, 198);
		this._chkORHRD.Name = "chkORHRD";
		this._chkORHRD.Size = new System.Drawing.Size(44, 19);
		this._chkORHRD.TabIndex = 5;
		this._chkORHRD.Text = "Yes";
		this._chkORHRD.UseVisualStyleBackColor = true;
		this._chkNDO.AutoSize = true;
		this._chkNDO.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkNDO.ForeColor = System.Drawing.Color.Black;
		this._chkNDO.Location = new System.Drawing.Point(273, 39);
		this._chkNDO.Name = "chkNDO";
		this._chkNDO.Size = new System.Drawing.Size(44, 19);
		this._chkNDO.TabIndex = 20;
		this._chkNDO.Text = "Yes";
		this._chkNDO.UseVisualStyleBackColor = true;
		this._chkNDOTO.AutoSize = true;
		this._chkNDOTO.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkNDOTO.ForeColor = System.Drawing.Color.Black;
		this._chkNDOTO.Location = new System.Drawing.Point(319, 39);
		this._chkNDOTO.Name = "chkNDOTO";
		this._chkNDOTO.Size = new System.Drawing.Size(44, 19);
		this._chkNDOTO.TabIndex = 30;
		this._chkNDOTO.Text = "Yes";
		this._chkNDOTO.UseVisualStyleBackColor = true;
		this._chkNDRD.AutoSize = true;
		this._chkNDRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkNDRD.ForeColor = System.Drawing.Color.Black;
		this._chkNDRD.Location = new System.Drawing.Point(271, 71);
		this._chkNDRD.Name = "chkNDRD";
		this._chkNDRD.Size = new System.Drawing.Size(44, 19);
		this._chkNDRD.TabIndex = 21;
		this._chkNDRD.Text = "Yes";
		this._chkNDRD.UseVisualStyleBackColor = true;
		this._lblOrdinary.AutoSize = true;
		this._lblOrdinary.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblOrdinary.ForeColor = System.Drawing.Color.Black;
		this._lblOrdinary.Location = new System.Drawing.Point(8, 39);
		this._lblOrdinary.Name = "lblOrdinary";
		this._lblOrdinary.Size = new System.Drawing.Size(78, 15);
		this._lblOrdinary.TabIndex = 169;
		this._lblOrdinary.Text = "Ordinary Day";
		this._lblO.BackColor = System.Drawing.Color.Transparent;
		this._lblO.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblO.ForeColor = System.Drawing.Color.Black;
		this._lblO.Location = new System.Drawing.Point(177, 19);
		this._lblO.Name = "lblO";
		this._lblO.Size = new System.Drawing.Size(40, 16);
		this._lblO.TabIndex = 164;
		this._lblO.Text = "O";
		this._lblO.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblNightDifferentialOvertime.BackColor = System.Drawing.Color.Transparent;
		this._lblNightDifferentialOvertime.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNightDifferentialOvertime.ForeColor = System.Drawing.Color.Black;
		this._lblNightDifferentialOvertime.Location = new System.Drawing.Point(315, 19);
		this._lblNightDifferentialOvertime.Name = "lblNightDifferentialOvertime";
		this._lblNightDifferentialOvertime.Size = new System.Drawing.Size(40, 16);
		this._lblNightDifferentialOvertime.TabIndex = 163;
		this._lblNightDifferentialOvertime.Text = "NDOT";
		this._lblNightDifferentialOvertime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblNightDifferential.BackColor = System.Drawing.Color.Transparent;
		this._lblNightDifferential.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNightDifferential.ForeColor = System.Drawing.Color.Black;
		this._lblNightDifferential.Location = new System.Drawing.Point(269, 19);
		this._lblNightDifferential.Name = "lblNightDifferential";
		this._lblNightDifferential.Size = new System.Drawing.Size(40, 16);
		this._lblNightDifferential.TabIndex = 162;
		this._lblNightDifferential.Text = "ND";
		this._lblNightDifferential.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblOvertime.BackColor = System.Drawing.Color.Transparent;
		this._lblOvertime.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblOvertime.ForeColor = System.Drawing.Color.Black;
		this._lblOvertime.Location = new System.Drawing.Point(223, 19);
		this._lblOvertime.Name = "lblOvertime";
		this._lblOvertime.Size = new System.Drawing.Size(40, 16);
		this._lblOvertime.TabIndex = 161;
		this._lblOvertime.Text = "OT";
		this._lblOvertime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblDoubleHolidayRestDay.AutoSize = true;
		this._lblDoubleHolidayRestDay.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDoubleHolidayRestDay.ForeColor = System.Drawing.Color.Black;
		this._lblDoubleHolidayRestDay.Location = new System.Drawing.Point(8, 263);
		this._lblDoubleHolidayRestDay.Name = "lblDoubleHolidayRestDay";
		this._lblDoubleHolidayRestDay.Size = new System.Drawing.Size(139, 15);
		this._lblDoubleHolidayRestDay.TabIndex = 138;
		this._lblDoubleHolidayRestDay.Text = "Double Holiday Rest Day";
		this._lblDoubleHoliday.AutoSize = true;
		this._lblDoubleHoliday.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDoubleHoliday.ForeColor = System.Drawing.Color.Black;
		this._lblDoubleHoliday.Location = new System.Drawing.Point(8, 231);
		this._lblDoubleHoliday.Name = "lblDoubleHoliday";
		this._lblDoubleHoliday.Size = new System.Drawing.Size(89, 15);
		this._lblDoubleHoliday.TabIndex = 137;
		this._lblDoubleHoliday.Text = "Double Holiday";
		this._lblRegularHolidayRestDay.AutoSize = true;
		this._lblRegularHolidayRestDay.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblRegularHolidayRestDay.ForeColor = System.Drawing.Color.Black;
		this._lblRegularHolidayRestDay.Location = new System.Drawing.Point(8, 199);
		this._lblRegularHolidayRestDay.Name = "lblRegularHolidayRestDay";
		this._lblRegularHolidayRestDay.Size = new System.Drawing.Size(141, 15);
		this._lblRegularHolidayRestDay.TabIndex = 136;
		this._lblRegularHolidayRestDay.Text = "Regular Holiday Rest Day";
		this._lblSpecialHolidayRestDay.AutoSize = true;
		this._lblSpecialHolidayRestDay.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblSpecialHolidayRestDay.ForeColor = System.Drawing.Color.Black;
		this._lblSpecialHolidayRestDay.Location = new System.Drawing.Point(8, 167);
		this._lblSpecialHolidayRestDay.Name = "lblSpecialHolidayRestDay";
		this._lblSpecialHolidayRestDay.Size = new System.Drawing.Size(137, 15);
		this._lblSpecialHolidayRestDay.TabIndex = 134;
		this._lblSpecialHolidayRestDay.Text = "Special Holiday Rest Day";
		this._lblRestDay.AutoSize = true;
		this._lblRestDay.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblRestDay.ForeColor = System.Drawing.Color.Black;
		this._lblRestDay.Location = new System.Drawing.Point(8, 71);
		this._lblRestDay.Name = "lblRestDay";
		this._lblRestDay.Size = new System.Drawing.Size(54, 15);
		this._lblRestDay.TabIndex = 133;
		this._lblRestDay.Text = "Rest Day";
		this._lblSpecialHoliday.AutoSize = true;
		this._lblSpecialHoliday.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblSpecialHoliday.ForeColor = System.Drawing.Color.Black;
		this._lblSpecialHoliday.Location = new System.Drawing.Point(8, 102);
		this._lblSpecialHoliday.Name = "lblSpecialHoliday";
		this._lblSpecialHoliday.Size = new System.Drawing.Size(87, 15);
		this._lblSpecialHoliday.TabIndex = 132;
		this._lblSpecialHoliday.Text = "Special Holiday";
		this._lblRegularHoliday.AutoSize = true;
		this._lblRegularHoliday.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblRegularHoliday.ForeColor = System.Drawing.Color.Black;
		this._lblRegularHoliday.Location = new System.Drawing.Point(8, 135);
		this._lblRegularHoliday.Name = "lblRegularHoliday";
		this._lblRegularHoliday.Size = new System.Drawing.Size(91, 15);
		this._lblRegularHoliday.TabIndex = 131;
		this._lblRegularHoliday.Text = "Regular Holiday";
		this._chkOO.AutoSize = true;
		this._chkOO.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkOO.ForeColor = System.Drawing.Color.Black;
		this._chkOO.Location = new System.Drawing.Point(177, 39);
		this._chkOO.Name = "chkOO";
		this._chkOO.Size = new System.Drawing.Size(44, 19);
		this._chkOO.TabIndex = 0;
		this._chkOO.Text = "Yes";
		this._chkOO.UseVisualStyleBackColor = true;
		this._btnCompany.BackColor = System.Drawing.Color.FromArgb(192, 255, 192);
		this._btnCompany.FlatAppearance.BorderSize = 0;
		this._btnCompany.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnCompany.Font = new System.Drawing.Font("Calibri", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnCompany.ForeColor = System.Drawing.Color.Black;
		this._btnCompany.Location = new System.Drawing.Point(12, 44);
		this._btnCompany.Name = "btnCompany";
		this._btnCompany.Size = new System.Drawing.Size(150, 37);
		this._btnCompany.TabIndex = 0;
		this._btnCompany.Text = "COMPANY";
		this._btnCompany.UseVisualStyleBackColor = false;
		this._btnPayroll.BackColor = System.Drawing.Color.FromArgb(192, 255, 192);
		this._btnPayroll.FlatAppearance.BorderSize = 0;
		this._btnPayroll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnPayroll.Font = new System.Drawing.Font("Calibri", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnPayroll.ForeColor = System.Drawing.Color.Black;
		this._btnPayroll.Location = new System.Drawing.Point(168, 44);
		this._btnPayroll.Name = "btnPayroll";
		this._btnPayroll.Size = new System.Drawing.Size(150, 37);
		this._btnPayroll.TabIndex = 1;
		this._btnPayroll.Text = "PAYROLL";
		this._btnPayroll.UseVisualStyleBackColor = false;
		this._OFDialog.Filter = "JPG Files (*.jpg)|*.jpg";
		this._btnPagibig.BackColor = System.Drawing.Color.FromArgb(192, 255, 192);
		this._btnPagibig.FlatAppearance.BorderSize = 0;
		this._btnPagibig.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnPagibig.Font = new System.Drawing.Font("Calibri", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnPagibig.ForeColor = System.Drawing.Color.Black;
		this._btnPagibig.Location = new System.Drawing.Point(324, 44);
		this._btnPagibig.Name = "btnPagibig";
		this._btnPagibig.Size = new System.Drawing.Size(150, 37);
		this._btnPagibig.TabIndex = 2;
		this._btnPagibig.Text = "CUSTOM DISPLAY";
		this._btnPagibig.UseVisualStyleBackColor = false;
		this._pnlPagibig.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlPagibig.Controls.Add(this._GroupBox2);
		this._pnlPagibig.Controls.Add(this._grpOtherComputation);
		this._pnlPagibig.Controls.Add(this._grpSSSDetail);
		this._pnlPagibig.Controls.Add(this._grpSecurity);
		this._pnlPagibig.Controls.Add(this._grpCustomSetup);
		this._pnlPagibig.Location = new System.Drawing.Point(12, 85);
		this._pnlPagibig.Name = "pnlPagibig";
		this._pnlPagibig.Size = new System.Drawing.Size(755, 550);
		this._pnlPagibig.TabIndex = 4;
		this._pnlPagibig.Visible = false;
		this._GroupBox2.Controls.Add(this._optPayslipThreeWay);
		this._GroupBox2.Controls.Add(this._optPayslipTwoWay);
		this._GroupBox2.Controls.Add(this._optPayslipNoSeparation);
		this._GroupBox2.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._GroupBox2.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._GroupBox2.Location = new System.Drawing.Point(332, 494);
		this._GroupBox2.Name = "GroupBox2";
		this._GroupBox2.Size = new System.Drawing.Size(400, 48);
		this._GroupBox2.TabIndex = 4;
		this._GroupBox2.TabStop = false;
		this._GroupBox2.Text = "Payslip Type Detail";
		this._optPayslipThreeWay.AutoSize = true;
		this._optPayslipThreeWay.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optPayslipThreeWay.ForeColor = System.Drawing.Color.Black;
		this._optPayslipThreeWay.Location = new System.Drawing.Point(268, 20);
		this._optPayslipThreeWay.Name = "optPayslipThreeWay";
		this._optPayslipThreeWay.Size = new System.Drawing.Size(116, 19);
		this._optPayslipThreeWay.TabIndex = 191;
		this._optPayslipThreeWay.Text = "Basic | 13th | SIL";
		this._optPayslipThreeWay.UseVisualStyleBackColor = true;
		this._optPayslipTwoWay.AutoSize = true;
		this._optPayslipTwoWay.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optPayslipTwoWay.ForeColor = System.Drawing.Color.Black;
		this._optPayslipTwoWay.Location = new System.Drawing.Point(145, 20);
		this._optPayslipTwoWay.Name = "optPayslipTwoWay";
		this._optPayslipTwoWay.Size = new System.Drawing.Size(119, 19);
		this._optPayslipTwoWay.TabIndex = 190;
		this._optPayslipTwoWay.Text = "Basic | 13th && SIL";
		this._optPayslipTwoWay.UseVisualStyleBackColor = true;
		this._optPayslipNoSeparation.AutoSize = true;
		this._optPayslipNoSeparation.Checked = true;
		this._optPayslipNoSeparation.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optPayslipNoSeparation.ForeColor = System.Drawing.Color.Black;
		this._optPayslipNoSeparation.Location = new System.Drawing.Point(17, 20);
		this._optPayslipNoSeparation.Name = "optPayslipNoSeparation";
		this._optPayslipNoSeparation.Size = new System.Drawing.Size(122, 19);
		this._optPayslipNoSeparation.TabIndex = 189;
		this._optPayslipNoSeparation.TabStop = true;
		this._optPayslipNoSeparation.Text = "Basic && 13th && SIL";
		this._optPayslipNoSeparation.UseVisualStyleBackColor = true;
		this._grpOtherComputation.Controls.Add(this._chkHMO);
		this._grpOtherComputation.Controls.Add(this._chkBenefitUO);
		this._grpOtherComputation.Controls.Add(this._lblHMOON);
		this._grpOtherComputation.Controls.Add(this._lblBenefitUOON);
		this._grpOtherComputation.Controls.Add(this._chkTripFeature);
		this._grpOtherComputation.Controls.Add(this._lblTripFeatureON);
		this._grpOtherComputation.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpOtherComputation.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpOtherComputation.Location = new System.Drawing.Point(495, 379);
		this._grpOtherComputation.Name = "grpOtherComputation";
		this._grpOtherComputation.Size = new System.Drawing.Size(233, 97);
		this._grpOtherComputation.TabIndex = 3;
		this._grpOtherComputation.TabStop = false;
		this._grpOtherComputation.Text = "Feature";
		this._chkHMO.AutoSize = true;
		this._chkHMO.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkHMO.ForeColor = System.Drawing.Color.Black;
		this._chkHMO.Location = new System.Drawing.Point(172, 70);
		this._chkHMO.Name = "chkHMO";
		this._chkHMO.Size = new System.Drawing.Size(44, 19);
		this._chkHMO.TabIndex = 3;
		this._chkHMO.Text = "Yes";
		this._chkHMO.UseVisualStyleBackColor = true;
		this._chkBenefitUO.AutoSize = true;
		this._chkBenefitUO.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkBenefitUO.ForeColor = System.Drawing.Color.Black;
		this._chkBenefitUO.Location = new System.Drawing.Point(172, 48);
		this._chkBenefitUO.Name = "chkBenefitUO";
		this._chkBenefitUO.Size = new System.Drawing.Size(44, 19);
		this._chkBenefitUO.TabIndex = 2;
		this._chkBenefitUO.Text = "Yes";
		this._chkBenefitUO.UseVisualStyleBackColor = true;
		this._lblHMOON.AutoSize = true;
		this._lblHMOON.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblHMOON.ForeColor = System.Drawing.Color.Black;
		this._lblHMOON.Location = new System.Drawing.Point(18, 70);
		this._lblHMOON.Name = "lblHMOON";
		this._lblHMOON.Size = new System.Drawing.Size(102, 15);
		this._lblHMOON.TabIndex = 157;
		this._lblHMOON.Text = "HMO Feature ON";
		this._lblBenefitUOON.AutoSize = true;
		this._lblBenefitUOON.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblBenefitUOON.ForeColor = System.Drawing.Color.Black;
		this._lblBenefitUOON.Location = new System.Drawing.Point(18, 48);
		this._lblBenefitUOON.Name = "lblBenefitUOON";
		this._lblBenefitUOON.Size = new System.Drawing.Size(134, 15);
		this._lblBenefitUOON.TabIndex = 156;
		this._lblBenefitUOON.Text = "Benefit UO Feature ON";
		this._chkTripFeature.AutoSize = true;
		this._chkTripFeature.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkTripFeature.ForeColor = System.Drawing.Color.Black;
		this._chkTripFeature.Location = new System.Drawing.Point(172, 25);
		this._chkTripFeature.Name = "chkTripFeature";
		this._chkTripFeature.Size = new System.Drawing.Size(44, 19);
		this._chkTripFeature.TabIndex = 1;
		this._chkTripFeature.Text = "Yes";
		this._chkTripFeature.UseVisualStyleBackColor = true;
		this._lblTripFeatureON.AutoSize = true;
		this._lblTripFeatureON.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblTripFeatureON.ForeColor = System.Drawing.Color.Black;
		this._lblTripFeatureON.Location = new System.Drawing.Point(18, 26);
		this._lblTripFeatureON.Name = "lblTripFeatureON";
		this._lblTripFeatureON.Size = new System.Drawing.Size(94, 15);
		this._lblTripFeatureON.TabIndex = 155;
		this._lblTripFeatureON.Text = "Trip Feature ON";
		this._grpSSSDetail.Controls.Add(this._lblSSSBranchCode);
		this._grpSSSDetail.Controls.Add(this._txtSSSBranchCode);
		this._grpSSSDetail.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpSSSDetail.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpSSSDetail.Location = new System.Drawing.Point(15, 494);
		this._grpSSSDetail.Name = "grpSSSDetail";
		this._grpSSSDetail.Size = new System.Drawing.Size(192, 48);
		this._grpSSSDetail.TabIndex = 2;
		this._grpSSSDetail.TabStop = false;
		this._grpSSSDetail.Text = "SSS AMS CCL Detail";
		this._lblSSSBranchCode.AutoSize = true;
		this._lblSSSBranchCode.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblSSSBranchCode.ForeColor = System.Drawing.Color.Black;
		this._lblSSSBranchCode.Location = new System.Drawing.Point(22, 19);
		this._lblSSSBranchCode.Name = "lblSSSBranchCode";
		this._lblSSSBranchCode.Size = new System.Drawing.Size(75, 15);
		this._lblSSSBranchCode.TabIndex = 85;
		this._lblSSSBranchCode.Text = "Branch Code";
		this._txtSSSBranchCode.BackColor = System.Drawing.Color.White;
		this._txtSSSBranchCode.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtSSSBranchCode.ForeColor = System.Drawing.Color.Black;
		this._txtSSSBranchCode.Location = new System.Drawing.Point(120, 16);
		this._txtSSSBranchCode.MaxLength = 3;
		this._txtSSSBranchCode.Name = "txtSSSBranchCode";
		this._txtSSSBranchCode.Size = new System.Drawing.Size(51, 23);
		this._txtSSSBranchCode.TabIndex = 0;
		this._grpSecurity.Controls.Add(this._Label5);
		this._grpSecurity.Controls.Add(this._txtSBHeaderCode);
		this._grpSecurity.Controls.Add(this._lblSBHeader);
		this._grpSecurity.Controls.Add(this._txtSBDetailCode);
		this._grpSecurity.Controls.Add(this._lblSBDetail);
		this._grpSecurity.Controls.Add(this._lblSBBranchCode);
		this._grpSecurity.Controls.Add(this._txtSBBranchCode);
		this._grpSecurity.Controls.Add(this._lblSBEmployerID);
		this._grpSecurity.Controls.Add(this._txtSBEmployerID);
		this._grpSecurity.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpSecurity.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpSecurity.Location = new System.Drawing.Point(15, 375);
		this._grpSecurity.Name = "grpSecurity";
		this._grpSecurity.Size = new System.Drawing.Size(459, 113);
		this._grpSecurity.TabIndex = 1;
		this._grpSecurity.TabStop = false;
		this._grpSecurity.Text = "Pagibig Metrobank / Security Bank Detail";
		this._Label5.AutoSize = true;
		this._Label5.Font = new System.Drawing.Font("Calibri Light", 9.75f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this._Label5.ForeColor = System.Drawing.Color.Black;
		this._Label5.Location = new System.Drawing.Point(146, 50);
		this._Label5.Name = "Label5";
		this._Label5.Size = new System.Drawing.Size(101, 15);
		this._Label5.TabIndex = 93;
		this._Label5.Text = "(Pagibig Number)";
		this._txtSBHeaderCode.BackColor = System.Drawing.Color.White;
		this._txtSBHeaderCode.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtSBHeaderCode.ForeColor = System.Drawing.Color.Black;
		this._txtSBHeaderCode.Location = new System.Drawing.Point(382, 24);
		this._txtSBHeaderCode.MaxLength = 2;
		this._txtSBHeaderCode.Name = "txtSBHeaderCode";
		this._txtSBHeaderCode.Size = new System.Drawing.Size(56, 23);
		this._txtSBHeaderCode.TabIndex = 92;
		this._lblSBHeader.AutoSize = true;
		this._lblSBHeader.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblSBHeader.ForeColor = System.Drawing.Color.Black;
		this._lblSBHeader.Location = new System.Drawing.Point(298, 29);
		this._lblSBHeader.Name = "lblSBHeader";
		this._lblSBHeader.Size = new System.Drawing.Size(78, 15);
		this._lblSBHeader.TabIndex = 91;
		this._lblSBHeader.Text = "Header Code";
		this._txtSBDetailCode.BackColor = System.Drawing.Color.White;
		this._txtSBDetailCode.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtSBDetailCode.ForeColor = System.Drawing.Color.Black;
		this._txtSBDetailCode.Location = new System.Drawing.Point(382, 79);
		this._txtSBDetailCode.MaxLength = 2;
		this._txtSBDetailCode.Name = "txtSBDetailCode";
		this._txtSBDetailCode.Size = new System.Drawing.Size(56, 23);
		this._txtSBDetailCode.TabIndex = 2;
		this._lblSBDetail.AutoSize = true;
		this._lblSBDetail.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblSBDetail.ForeColor = System.Drawing.Color.Black;
		this._lblSBDetail.Location = new System.Drawing.Point(298, 82);
		this._lblSBDetail.Name = "lblSBDetail";
		this._lblSBDetail.Size = new System.Drawing.Size(70, 15);
		this._lblSBDetail.TabIndex = 90;
		this._lblSBDetail.Text = "Detail Code";
		this._lblSBBranchCode.AutoSize = true;
		this._lblSBBranchCode.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblSBBranchCode.ForeColor = System.Drawing.Color.Black;
		this._lblSBBranchCode.Location = new System.Drawing.Point(6, 82);
		this._lblSBBranchCode.Name = "lblSBBranchCode";
		this._lblSBBranchCode.Size = new System.Drawing.Size(75, 15);
		this._lblSBBranchCode.TabIndex = 87;
		this._lblSBBranchCode.Text = "Branch Code";
		this._txtSBBranchCode.BackColor = System.Drawing.Color.White;
		this._txtSBBranchCode.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtSBBranchCode.ForeColor = System.Drawing.Color.Black;
		this._txtSBBranchCode.Location = new System.Drawing.Point(106, 79);
		this._txtSBBranchCode.MaxLength = 2;
		this._txtSBBranchCode.Name = "txtSBBranchCode";
		this._txtSBBranchCode.Size = new System.Drawing.Size(178, 23);
		this._txtSBBranchCode.TabIndex = 1;
		this._lblSBEmployerID.AutoSize = true;
		this._lblSBEmployerID.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblSBEmployerID.ForeColor = System.Drawing.Color.Black;
		this._lblSBEmployerID.Location = new System.Drawing.Point(8, 27);
		this._lblSBEmployerID.Name = "lblSBEmployerID";
		this._lblSBEmployerID.Size = new System.Drawing.Size(73, 15);
		this._lblSBEmployerID.TabIndex = 85;
		this._lblSBEmployerID.Text = "Employer ID";
		this._txtSBEmployerID.BackColor = System.Drawing.Color.White;
		this._txtSBEmployerID.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtSBEmployerID.ForeColor = System.Drawing.Color.Black;
		this._txtSBEmployerID.Location = new System.Drawing.Point(106, 24);
		this._txtSBEmployerID.MaxLength = 15;
		this._txtSBEmployerID.Name = "txtSBEmployerID";
		this._txtSBEmployerID.Size = new System.Drawing.Size(178, 23);
		this._txtSBEmployerID.TabIndex = 0;
		this._grpCustomSetup.Controls.Add(this._chkLoanBalanceDisplay);
		this._grpCustomSetup.Controls.Add(this._lblCustomReportLeave);
		this._grpCustomSetup.Controls.Add(this._btnCustomReportLeave);
		this._grpCustomSetup.Controls.Add(this._lblLoanBalanceDisplay);
		this._grpCustomSetup.Controls.Add(groupBox2);
		this._grpCustomSetup.Controls.Add(this._chkShowLeavePerDay);
		this._grpCustomSetup.Controls.Add(this._lblShowLeaveUnitasPerDay);
		this._grpCustomSetup.Controls.Add(groupBox3);
		this._grpCustomSetup.Controls.Add(this._lblIncludeAdjustment);
		this._grpCustomSetup.Controls.Add(this._cmbAdjustment);
		this._grpCustomSetup.Controls.Add(this._lblShowTakeHomePay);
		this._grpCustomSetup.Controls.Add(this._chkShowTakeHomePay);
		this._grpCustomSetup.Controls.Add(this._cmbStartDayWeek);
		this._grpCustomSetup.Controls.Add(this._lblStartDay);
		this._grpCustomSetup.Controls.Add(this._btnCustomHour);
		this._grpCustomSetup.Controls.Add(groupBox);
		this._grpCustomSetup.Controls.Add(this._grpStylePayslip);
		this._grpCustomSetup.Controls.Add(this._lblCustomReportPayroll);
		this._grpCustomSetup.Controls.Add(this._btnCustomReportPayroll);
		this._grpCustomSetup.Controls.Add(this._lblCustomTransactionPayslipModule);
		this._grpCustomSetup.Controls.Add(this._btnCustomTransactionPayslipModule);
		this._grpCustomSetup.Controls.Add(this._lblCustomTransactionPayrollModule);
		this._grpCustomSetup.Controls.Add(this._btnCustomTransactionPayrollModule);
		this._grpCustomSetup.Controls.Add(this._chkShowAttendancePerDay);
		this._grpCustomSetup.Controls.Add(this._lblShowAttendanceUnitasPerDay);
		this._grpCustomSetup.Controls.Add(this._lblNoHour);
		this._grpCustomSetup.Controls.Add(this._chkUseDefaultAttendance);
		this._grpCustomSetup.Controls.Add(this._lblTardinessUndertime);
		this._grpCustomSetup.Controls.Add(this._lblUseDefaultAttendance);
		this._grpCustomSetup.Controls.Add(this._chkAllowMultipleHoliday);
		this._grpCustomSetup.Controls.Add(this._lblAllowComputationTax);
		this._grpCustomSetup.Controls.Add(this._txtNoHour);
		this._grpCustomSetup.Controls.Add(this._lblShowERContribution);
		this._grpCustomSetup.Controls.Add(this._lblAllowMultipleHoliday);
		this._grpCustomSetup.Controls.Add(this._chkTardinessUndertime);
		this._grpCustomSetup.Controls.Add(this._chkAllowComputationTax);
		this._grpCustomSetup.Controls.Add(this._chkShowERContribution);
		this._grpCustomSetup.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grpCustomSetup.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grpCustomSetup.Location = new System.Drawing.Point(14, 16);
		this._grpCustomSetup.Name = "grpCustomSetup";
		this._grpCustomSetup.Size = new System.Drawing.Size(727, 357);
		this._grpCustomSetup.TabIndex = 0;
		this._grpCustomSetup.TabStop = false;
		this._grpCustomSetup.Text = "Custom Setup";
		this._chkLoanBalanceDisplay.AutoSize = true;
		this._chkLoanBalanceDisplay.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkLoanBalanceDisplay.ForeColor = System.Drawing.Color.Black;
		this._chkLoanBalanceDisplay.Location = new System.Drawing.Point(286, 335);
		this._chkLoanBalanceDisplay.Name = "chkLoanBalanceDisplay";
		this._chkLoanBalanceDisplay.Size = new System.Drawing.Size(44, 19);
		this._chkLoanBalanceDisplay.TabIndex = 9;
		this._chkLoanBalanceDisplay.Text = "Yes";
		this._chkLoanBalanceDisplay.UseVisualStyleBackColor = true;
		this._lblCustomReportLeave.AutoSize = true;
		this._lblCustomReportLeave.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCustomReportLeave.ForeColor = System.Drawing.Color.Green;
		this._lblCustomReportLeave.Location = new System.Drawing.Point(367, 144);
		this._lblCustomReportLeave.Name = "lblCustomReportLeave";
		this._lblCustomReportLeave.Size = new System.Drawing.Size(87, 15);
		this._lblCustomReportLeave.TabIndex = 199;
		this._lblCustomReportLeave.Text = "Report - Leave";
		this._btnCustomReportLeave.BackColor = System.Drawing.Color.White;
		this._btnCustomReportLeave.Enabled = false;
		this._btnCustomReportLeave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._btnCustomReportLeave.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this._btnCustomReportLeave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this._btnCustomReportLeave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnCustomReportLeave.Font = new System.Drawing.Font("Century Gothic", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnCustomReportLeave.ForeColor = System.Drawing.Color.Black;
		this._btnCustomReportLeave.Location = new System.Drawing.Point(353, 162);
		this._btnCustomReportLeave.Name = "btnCustomReportLeave";
		this._btnCustomReportLeave.Size = new System.Drawing.Size(332, 2);
		this._btnCustomReportLeave.TabIndex = 198;
		this._btnCustomReportLeave.TabStop = false;
		this._btnCustomReportLeave.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._btnCustomReportLeave.UseVisualStyleBackColor = false;
		this._lblLoanBalanceDisplay.AutoSize = true;
		this._lblLoanBalanceDisplay.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblLoanBalanceDisplay.ForeColor = System.Drawing.Color.Black;
		this._lblLoanBalanceDisplay.Location = new System.Drawing.Point(22, 336);
		this._lblLoanBalanceDisplay.Name = "lblLoanBalanceDisplay";
		this._lblLoanBalanceDisplay.Size = new System.Drawing.Size(123, 15);
		this._lblLoanBalanceDisplay.TabIndex = 158;
		this._lblLoanBalanceDisplay.Text = "Loan Balances Display";
		this._chkShowLeavePerDay.AutoSize = true;
		this._chkShowLeavePerDay.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkShowLeavePerDay.ForeColor = System.Drawing.Color.Black;
		this._chkShowLeavePerDay.Location = new System.Drawing.Point(634, 167);
		this._chkShowLeavePerDay.Name = "chkShowLeavePerDay";
		this._chkShowLeavePerDay.Size = new System.Drawing.Size(44, 19);
		this._chkShowLeavePerDay.TabIndex = 12;
		this._chkShowLeavePerDay.Text = "Yes";
		this._chkShowLeavePerDay.UseVisualStyleBackColor = true;
		this._lblShowLeaveUnitasPerDay.AutoSize = true;
		this._lblShowLeaveUnitasPerDay.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblShowLeaveUnitasPerDay.ForeColor = System.Drawing.Color.Black;
		this._lblShowLeaveUnitasPerDay.Location = new System.Drawing.Point(370, 167);
		this._lblShowLeaveUnitasPerDay.Name = "lblShowLeaveUnitasPerDay";
		this._lblShowLeaveUnitasPerDay.Size = new System.Drawing.Size(157, 15);
		this._lblShowLeaveUnitasPerDay.TabIndex = 197;
		this._lblShowLeaveUnitasPerDay.Text = "Show Leave Unit as Per Day";
		this._lblIncludeAdjustment.AutoSize = true;
		this._lblIncludeAdjustment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblIncludeAdjustment.ForeColor = System.Drawing.Color.Black;
		this._lblIncludeAdjustment.Location = new System.Drawing.Point(384, 35);
		this._lblIncludeAdjustment.Name = "lblIncludeAdjustment";
		this._lblIncludeAdjustment.Size = new System.Drawing.Size(93, 15);
		this._lblIncludeAdjustment.TabIndex = 195;
		this._lblIncludeAdjustment.Text = "Inc. Adjustment";
		this._cmbAdjustment.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbAdjustment.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbAdjustment.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbAdjustment.DisplayMember = "name";
		this._cmbAdjustment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbAdjustment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbAdjustment.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbAdjustment.ForeColor = System.Drawing.Color.Black;
		this._cmbAdjustment.Location = new System.Drawing.Point(483, 31);
		this._cmbAdjustment.Name = "cmbAdjustment";
		this._cmbAdjustment.Size = new System.Drawing.Size(192, 23);
		this._cmbAdjustment.TabIndex = 10;
		this._cmbAdjustment.ValueMember = "code";
		this._lblShowTakeHomePay.AutoSize = true;
		this._lblShowTakeHomePay.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblShowTakeHomePay.ForeColor = System.Drawing.Color.Black;
		this._lblShowTakeHomePay.Location = new System.Drawing.Point(22, 316);
		this._lblShowTakeHomePay.Name = "lblShowTakeHomePay";
		this._lblShowTakeHomePay.Size = new System.Drawing.Size(237, 15);
		this._lblShowTakeHomePay.TabIndex = 193;
		this._lblShowTakeHomePay.Text = "Show Take Home Pay in Horizontal Format";
		this._chkShowTakeHomePay.AutoSize = true;
		this._chkShowTakeHomePay.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkShowTakeHomePay.ForeColor = System.Drawing.Color.Black;
		this._chkShowTakeHomePay.Location = new System.Drawing.Point(286, 316);
		this._chkShowTakeHomePay.Name = "chkShowTakeHomePay";
		this._chkShowTakeHomePay.Size = new System.Drawing.Size(44, 19);
		this._chkShowTakeHomePay.TabIndex = 8;
		this._chkShowTakeHomePay.Text = "Yes";
		this._chkShowTakeHomePay.UseVisualStyleBackColor = true;
		this._cmbStartDayWeek.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this._cmbStartDayWeek.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this._cmbStartDayWeek.BackColor = System.Drawing.Color.WhiteSmoke;
		this._cmbStartDayWeek.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbStartDayWeek.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._cmbStartDayWeek.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._cmbStartDayWeek.ForeColor = System.Drawing.Color.Black;
		this._cmbStartDayWeek.Items.AddRange(new object[7] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" });
		this._cmbStartDayWeek.Location = new System.Drawing.Point(180, 162);
		this._cmbStartDayWeek.Name = "cmbStartDayWeek";
		this._cmbStartDayWeek.Size = new System.Drawing.Size(142, 23);
		this._cmbStartDayWeek.TabIndex = 4;
		this._lblStartDay.AutoSize = true;
		this._lblStartDay.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblStartDay.ForeColor = System.Drawing.Color.Black;
		this._lblStartDay.Location = new System.Drawing.Point(22, 165);
		this._lblStartDay.Name = "lblStartDay";
		this._lblStartDay.Size = new System.Drawing.Size(119, 15);
		this._lblStartDay.TabIndex = 191;
		this._lblStartDay.Text = "Start of Day in Week";
		this._btnCustomHour.BackColor = System.Drawing.Color.White;
		this._btnCustomHour.Enabled = false;
		this._btnCustomHour.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._btnCustomHour.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this._btnCustomHour.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this._btnCustomHour.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnCustomHour.Font = new System.Drawing.Font("Century Gothic", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnCustomHour.ForeColor = System.Drawing.Color.Black;
		this._btnCustomHour.Location = new System.Drawing.Point(353, 296);
		this._btnCustomHour.Name = "btnCustomHour";
		this._btnCustomHour.Size = new System.Drawing.Size(332, 2);
		this._btnCustomHour.TabIndex = 189;
		this._btnCustomHour.TabStop = false;
		this._btnCustomHour.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._btnCustomHour.UseVisualStyleBackColor = false;
		this._grpStylePayslip.Controls.Add(this._optPayslipVertical3C);
		this._grpStylePayslip.Controls.Add(this._optPayslipVertical2C);
		this._grpStylePayslip.Controls.Add(this._optPayslipExcel);
		this._grpStylePayslip.Controls.Add(this._optPayslipHorizontal);
		this._grpStylePayslip.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this._grpStylePayslip.ForeColor = System.Drawing.Color.ForestGreen;
		this._grpStylePayslip.Location = new System.Drawing.Point(373, 61);
		this._grpStylePayslip.Name = "grpStylePayslip";
		this._grpStylePayslip.Size = new System.Drawing.Size(302, 67);
		this._grpStylePayslip.TabIndex = 11;
		this._grpStylePayslip.TabStop = false;
		this._grpStylePayslip.Text = "Style Payslip";
		this._optPayslipVertical3C.AutoSize = true;
		this._optPayslipVertical3C.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optPayslipVertical3C.ForeColor = System.Drawing.Color.Black;
		this._optPayslipVertical3C.Location = new System.Drawing.Point(130, 41);
		this._optPayslipVertical3C.Name = "optPayslipVertical3C";
		this._optPayslipVertical3C.Size = new System.Drawing.Size(146, 19);
		this._optPayslipVertical3C.TabIndex = 191;
		this._optPayslipVertical3C.Text = "Vertical 3C (3 Column)";
		this._optPayslipVertical3C.UseVisualStyleBackColor = true;
		this._optPayslipVertical2C.AutoSize = true;
		this._optPayslipVertical2C.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optPayslipVertical2C.ForeColor = System.Drawing.Color.Black;
		this._optPayslipVertical2C.Location = new System.Drawing.Point(130, 18);
		this._optPayslipVertical2C.Name = "optPayslipVertical2C";
		this._optPayslipVertical2C.Size = new System.Drawing.Size(146, 19);
		this._optPayslipVertical2C.TabIndex = 190;
		this._optPayslipVertical2C.Text = "Vertical 2C (2 Column)";
		this._optPayslipVertical2C.UseVisualStyleBackColor = true;
		this._optPayslipExcel.AutoSize = true;
		this._optPayslipExcel.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optPayslipExcel.ForeColor = System.Drawing.Color.Black;
		this._optPayslipExcel.Location = new System.Drawing.Point(27, 40);
		this._optPayslipExcel.Name = "optPayslipExcel";
		this._optPayslipExcel.Size = new System.Drawing.Size(95, 19);
		this._optPayslipExcel.TabIndex = 189;
		this._optPayslipExcel.Text = "Excel Format";
		this._optPayslipExcel.UseVisualStyleBackColor = true;
		this._optPayslipHorizontal.AutoSize = true;
		this._optPayslipHorizontal.Checked = true;
		this._optPayslipHorizontal.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._optPayslipHorizontal.ForeColor = System.Drawing.Color.Black;
		this._optPayslipHorizontal.Location = new System.Drawing.Point(27, 18);
		this._optPayslipHorizontal.Name = "optPayslipHorizontal";
		this._optPayslipHorizontal.Size = new System.Drawing.Size(81, 19);
		this._optPayslipHorizontal.TabIndex = 188;
		this._optPayslipHorizontal.TabStop = true;
		this._optPayslipHorizontal.Text = "Horizontal";
		this._optPayslipHorizontal.UseVisualStyleBackColor = true;
		this._lblCustomReportPayroll.AutoSize = true;
		this._lblCustomReportPayroll.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCustomReportPayroll.ForeColor = System.Drawing.Color.Green;
		this._lblCustomReportPayroll.Location = new System.Drawing.Point(367, 194);
		this._lblCustomReportPayroll.Name = "lblCustomReportPayroll";
		this._lblCustomReportPayroll.Size = new System.Drawing.Size(92, 15);
		this._lblCustomReportPayroll.TabIndex = 183;
		this._lblCustomReportPayroll.Text = "Report - Payroll";
		this._btnCustomReportPayroll.BackColor = System.Drawing.Color.White;
		this._btnCustomReportPayroll.Enabled = false;
		this._btnCustomReportPayroll.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._btnCustomReportPayroll.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this._btnCustomReportPayroll.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this._btnCustomReportPayroll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnCustomReportPayroll.Font = new System.Drawing.Font("Century Gothic", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnCustomReportPayroll.ForeColor = System.Drawing.Color.Black;
		this._btnCustomReportPayroll.Location = new System.Drawing.Point(353, 212);
		this._btnCustomReportPayroll.Name = "btnCustomReportPayroll";
		this._btnCustomReportPayroll.Size = new System.Drawing.Size(332, 2);
		this._btnCustomReportPayroll.TabIndex = 182;
		this._btnCustomReportPayroll.TabStop = false;
		this._btnCustomReportPayroll.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._btnCustomReportPayroll.UseVisualStyleBackColor = false;
		this._lblCustomTransactionPayslipModule.AutoSize = true;
		this._lblCustomTransactionPayslipModule.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCustomTransactionPayslipModule.ForeColor = System.Drawing.Color.Green;
		this._lblCustomTransactionPayslipModule.Location = new System.Drawing.Point(19, 252);
		this._lblCustomTransactionPayslipModule.Name = "lblCustomTransactionPayslipModule";
		this._lblCustomTransactionPayslipModule.Size = new System.Drawing.Size(160, 15);
		this._lblCustomTransactionPayslipModule.TabIndex = 181;
		this._lblCustomTransactionPayslipModule.Text = "Transaction - Payslip Module";
		this._btnCustomTransactionPayslipModule.BackColor = System.Drawing.Color.White;
		this._btnCustomTransactionPayslipModule.Enabled = false;
		this._btnCustomTransactionPayslipModule.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._btnCustomTransactionPayslipModule.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this._btnCustomTransactionPayslipModule.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this._btnCustomTransactionPayslipModule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnCustomTransactionPayslipModule.Font = new System.Drawing.Font("Century Gothic", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnCustomTransactionPayslipModule.ForeColor = System.Drawing.Color.Black;
		this._btnCustomTransactionPayslipModule.Location = new System.Drawing.Point(5, 270);
		this._btnCustomTransactionPayslipModule.Name = "btnCustomTransactionPayslipModule";
		this._btnCustomTransactionPayslipModule.Size = new System.Drawing.Size(332, 2);
		this._btnCustomTransactionPayslipModule.TabIndex = 180;
		this._btnCustomTransactionPayslipModule.TabStop = false;
		this._btnCustomTransactionPayslipModule.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._btnCustomTransactionPayslipModule.UseVisualStyleBackColor = false;
		this._lblCustomTransactionPayrollModule.AutoSize = true;
		this._lblCustomTransactionPayrollModule.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCustomTransactionPayrollModule.ForeColor = System.Drawing.Color.Green;
		this._lblCustomTransactionPayrollModule.Location = new System.Drawing.Point(19, 23);
		this._lblCustomTransactionPayrollModule.Name = "lblCustomTransactionPayrollModule";
		this._lblCustomTransactionPayrollModule.Size = new System.Drawing.Size(160, 15);
		this._lblCustomTransactionPayrollModule.TabIndex = 179;
		this._lblCustomTransactionPayrollModule.Text = "Transaction - Payroll Module";
		this._btnCustomTransactionPayrollModule.BackColor = System.Drawing.Color.White;
		this._btnCustomTransactionPayrollModule.Enabled = false;
		this._btnCustomTransactionPayrollModule.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._btnCustomTransactionPayrollModule.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this._btnCustomTransactionPayrollModule.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this._btnCustomTransactionPayrollModule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnCustomTransactionPayrollModule.Font = new System.Drawing.Font("Century Gothic", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnCustomTransactionPayrollModule.ForeColor = System.Drawing.Color.Black;
		this._btnCustomTransactionPayrollModule.Location = new System.Drawing.Point(5, 41);
		this._btnCustomTransactionPayrollModule.Name = "btnCustomTransactionPayrollModule";
		this._btnCustomTransactionPayrollModule.Size = new System.Drawing.Size(332, 2);
		this._btnCustomTransactionPayrollModule.TabIndex = 76;
		this._btnCustomTransactionPayrollModule.TabStop = false;
		this._btnCustomTransactionPayrollModule.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._btnCustomTransactionPayrollModule.UseVisualStyleBackColor = false;
		this._chkShowAttendancePerDay.AutoSize = true;
		this._chkShowAttendancePerDay.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkShowAttendancePerDay.ForeColor = System.Drawing.Color.Black;
		this._chkShowAttendancePerDay.Location = new System.Drawing.Point(634, 217);
		this._chkShowAttendancePerDay.Name = "chkShowAttendancePerDay";
		this._chkShowAttendancePerDay.Size = new System.Drawing.Size(44, 19);
		this._chkShowAttendancePerDay.TabIndex = 13;
		this._chkShowAttendancePerDay.Text = "Yes";
		this._chkShowAttendancePerDay.UseVisualStyleBackColor = true;
		this._lblShowAttendanceUnitasPerDay.AutoSize = true;
		this._lblShowAttendanceUnitasPerDay.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblShowAttendanceUnitasPerDay.ForeColor = System.Drawing.Color.Black;
		this._lblShowAttendanceUnitasPerDay.Location = new System.Drawing.Point(370, 217);
		this._lblShowAttendanceUnitasPerDay.Name = "lblShowAttendanceUnitasPerDay";
		this._lblShowAttendanceUnitasPerDay.Size = new System.Drawing.Size(188, 15);
		this._lblShowAttendanceUnitasPerDay.TabIndex = 153;
		this._lblShowAttendanceUnitasPerDay.Text = "Show Attendance Unit as Per Day";
		this._lblNoHour.AutoSize = true;
		this._lblNoHour.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNoHour.ForeColor = System.Drawing.Color.Black;
		this._lblNoHour.Location = new System.Drawing.Point(381, 308);
		this._lblNoHour.Name = "lblNoHour";
		this._lblNoHour.Size = new System.Drawing.Size(70, 15);
		this._lblNoHour.TabIndex = 88;
		this._lblNoHour.Text = "No. of Hour";
		this._chkUseDefaultAttendance.AutoSize = true;
		this._chkUseDefaultAttendance.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkUseDefaultAttendance.ForeColor = System.Drawing.Color.Black;
		this._chkUseDefaultAttendance.Location = new System.Drawing.Point(285, 87);
		this._chkUseDefaultAttendance.Name = "chkUseDefaultAttendance";
		this._chkUseDefaultAttendance.Size = new System.Drawing.Size(44, 19);
		this._chkUseDefaultAttendance.TabIndex = 2;
		this._chkUseDefaultAttendance.Text = "Yes";
		this._chkUseDefaultAttendance.UseVisualStyleBackColor = true;
		this._lblTardinessUndertime.AutoSize = true;
		this._lblTardinessUndertime.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblTardinessUndertime.ForeColor = System.Drawing.Color.Black;
		this._lblTardinessUndertime.Location = new System.Drawing.Point(22, 67);
		this._lblTardinessUndertime.Name = "lblTardinessUndertime";
		this._lblTardinessUndertime.Size = new System.Drawing.Size(171, 15);
		this._lblTardinessUndertime.TabIndex = 146;
		this._lblTardinessUndertime.Text = "Tardiness && Undertime Enable";
		this._lblUseDefaultAttendance.AutoSize = true;
		this._lblUseDefaultAttendance.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblUseDefaultAttendance.ForeColor = System.Drawing.Color.Black;
		this._lblUseDefaultAttendance.Location = new System.Drawing.Point(22, 88);
		this._lblUseDefaultAttendance.Name = "lblUseDefaultAttendance";
		this._lblUseDefaultAttendance.Size = new System.Drawing.Size(136, 15);
		this._lblUseDefaultAttendance.TabIndex = 148;
		this._lblUseDefaultAttendance.Text = "Use Default Attendance";
		this._chkAllowMultipleHoliday.AutoSize = true;
		this._chkAllowMultipleHoliday.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkAllowMultipleHoliday.ForeColor = System.Drawing.Color.Black;
		this._chkAllowMultipleHoliday.Location = new System.Drawing.Point(285, 47);
		this._chkAllowMultipleHoliday.Name = "chkAllowMultipleHoliday";
		this._chkAllowMultipleHoliday.Size = new System.Drawing.Size(44, 19);
		this._chkAllowMultipleHoliday.TabIndex = 0;
		this._chkAllowMultipleHoliday.Text = "Yes";
		this._chkAllowMultipleHoliday.UseVisualStyleBackColor = true;
		this._lblAllowComputationTax.AutoSize = true;
		this._lblAllowComputationTax.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAllowComputationTax.ForeColor = System.Drawing.Color.Black;
		this._lblAllowComputationTax.Location = new System.Drawing.Point(22, 276);
		this._lblAllowComputationTax.Name = "lblAllowComputationTax";
		this._lblAllowComputationTax.Size = new System.Drawing.Size(196, 15);
		this._lblAllowComputationTax.TabIndex = 149;
		this._lblAllowComputationTax.Text = "Allow Advance Computation of Tax";
		this._txtNoHour.BackColor = System.Drawing.Color.White;
		this._txtNoHour.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtNoHour.ForeColor = System.Drawing.Color.Black;
		this._txtNoHour.Location = new System.Drawing.Point(594, 305);
		this._txtNoHour.MaxLength = 15;
		this._txtNoHour.Name = "txtNoHour";
		this._txtNoHour.Size = new System.Drawing.Size(81, 23);
		this._txtNoHour.TabIndex = 14;
		this._txtNoHour.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblShowERContribution.AutoSize = true;
		this._lblShowERContribution.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblShowERContribution.ForeColor = System.Drawing.Color.Black;
		this._lblShowERContribution.Location = new System.Drawing.Point(22, 296);
		this._lblShowERContribution.Name = "lblShowERContribution";
		this._lblShowERContribution.Size = new System.Drawing.Size(259, 15);
		this._lblShowERContribution.TabIndex = 147;
		this._lblShowERContribution.Text = "Show ER+EE Contribution in Horizontal Format";
		this._lblAllowMultipleHoliday.AutoSize = true;
		this._lblAllowMultipleHoliday.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblAllowMultipleHoliday.ForeColor = System.Drawing.Color.Black;
		this._lblAllowMultipleHoliday.Location = new System.Drawing.Point(22, 47);
		this._lblAllowMultipleHoliday.Name = "lblAllowMultipleHoliday";
		this._lblAllowMultipleHoliday.Size = new System.Drawing.Size(189, 15);
		this._lblAllowMultipleHoliday.TabIndex = 151;
		this._lblAllowMultipleHoliday.Text = "Allow Multiple Holiday in one day";
		this._chkTardinessUndertime.AutoSize = true;
		this._chkTardinessUndertime.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkTardinessUndertime.ForeColor = System.Drawing.Color.Black;
		this._chkTardinessUndertime.Location = new System.Drawing.Point(285, 67);
		this._chkTardinessUndertime.Name = "chkTardinessUndertime";
		this._chkTardinessUndertime.Size = new System.Drawing.Size(44, 19);
		this._chkTardinessUndertime.TabIndex = 1;
		this._chkTardinessUndertime.Text = "Yes";
		this._chkTardinessUndertime.UseVisualStyleBackColor = true;
		this._chkAllowComputationTax.AutoSize = true;
		this._chkAllowComputationTax.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkAllowComputationTax.ForeColor = System.Drawing.Color.Black;
		this._chkAllowComputationTax.Location = new System.Drawing.Point(286, 276);
		this._chkAllowComputationTax.Name = "chkAllowComputationTax";
		this._chkAllowComputationTax.Size = new System.Drawing.Size(44, 19);
		this._chkAllowComputationTax.TabIndex = 6;
		this._chkAllowComputationTax.Text = "Yes";
		this._chkAllowComputationTax.UseVisualStyleBackColor = true;
		this._chkShowERContribution.AutoSize = true;
		this._chkShowERContribution.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._chkShowERContribution.ForeColor = System.Drawing.Color.Black;
		this._chkShowERContribution.Location = new System.Drawing.Point(286, 296);
		this._chkShowERContribution.Name = "chkShowERContribution";
		this._chkShowERContribution.Size = new System.Drawing.Size(44, 19);
		this._chkShowERContribution.TabIndex = 7;
		this._chkShowERContribution.Text = "Yes";
		this._chkShowERContribution.UseVisualStyleBackColor = true;
		this._btnReportCustomDisplay.BackColor = System.Drawing.Color.FromArgb(192, 255, 192);
		this._btnReportCustomDisplay.FlatAppearance.BorderSize = 0;
		this._btnReportCustomDisplay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnReportCustomDisplay.Font = new System.Drawing.Font("Calibri", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnReportCustomDisplay.ForeColor = System.Drawing.Color.Black;
		this._btnReportCustomDisplay.Location = new System.Drawing.Point(480, 44);
		this._btnReportCustomDisplay.Name = "btnReportCustomDisplay";
		this._btnReportCustomDisplay.Size = new System.Drawing.Size(150, 37);
		this._btnReportCustomDisplay.TabIndex = 3;
		this._btnReportCustomDisplay.Text = "REPORT CUSTOM DISPLAY";
		this._btnReportCustomDisplay.UseVisualStyleBackColor = false;
		this._pnlReportCustomDisplay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlReportCustomDisplay.Controls.Add(this._grp2316);
		this._pnlReportCustomDisplay.Controls.Add(this._GroupBox4);
		this._pnlReportCustomDisplay.Location = new System.Drawing.Point(12, 85);
		this._pnlReportCustomDisplay.Name = "pnlReportCustomDisplay";
		this._pnlReportCustomDisplay.Size = new System.Drawing.Size(755, 478);
		this._pnlReportCustomDisplay.TabIndex = 77;
		this._pnlReportCustomDisplay.Visible = false;
		this._grp2316.Controls.Add(this._txtFileName);
		this._grp2316.Controls.Add(this._Label9);
		this._grp2316.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grp2316.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._grp2316.Location = new System.Drawing.Point(17, 276);
		this._grp2316.Name = "grp2316";
		this._grp2316.Size = new System.Drawing.Size(444, 62);
		this._grp2316.TabIndex = 1;
		this._grp2316.TabStop = false;
		this._grp2316.Text = "2316 Form Excel";
		this._txtFileName.BackColor = System.Drawing.Color.White;
		this._txtFileName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtFileName.ForeColor = System.Drawing.Color.Black;
		this._txtFileName.Location = new System.Drawing.Point(105, 23);
		this._txtFileName.MaxLength = 60;
		this._txtFileName.Name = "txtFileName";
		this._txtFileName.Size = new System.Drawing.Size(319, 23);
		this._txtFileName.TabIndex = 1;
		this._Label9.AutoSize = true;
		this._Label9.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._Label9.ForeColor = System.Drawing.Color.Black;
		this._Label9.Location = new System.Drawing.Point(6, 24);
		this._Label9.Name = "Label9";
		this._Label9.Size = new System.Drawing.Size(62, 15);
		this._Label9.TabIndex = 85;
		this._Label9.Text = "File Name";
		this._GroupBox4.Controls.Add(this._lblDoleSenderPosition);
		this._GroupBox4.Controls.Add(this._txtDoleSenderPosition);
		this._GroupBox4.Controls.Add(this._lblDoleSenderAddress);
		this._GroupBox4.Controls.Add(this._txtDoleSenderAddress);
		this._GroupBox4.Controls.Add(this._lblDoleSenderName);
		this._GroupBox4.Controls.Add(this._txtDoleSenderName);
		this._GroupBox4.Controls.Add(this._lblDoleSenderNumber);
		this._GroupBox4.Controls.Add(this._txtDoleSenderNumber);
		this._GroupBox4.Controls.Add(this._lblDoleHeader);
		this._GroupBox4.Controls.Add(this._txtDoleHeader);
		this._GroupBox4.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._GroupBox4.ForeColor = System.Drawing.Color.FromArgb(255, 153, 51);
		this._GroupBox4.Location = new System.Drawing.Point(17, 18);
		this._GroupBox4.Name = "GroupBox4";
		this._GroupBox4.Size = new System.Drawing.Size(444, 250);
		this._GroupBox4.TabIndex = 0;
		this._GroupBox4.TabStop = false;
		this._GroupBox4.Text = "P.D. 851 Report";
		this._lblDoleSenderPosition.AutoSize = true;
		this._lblDoleSenderPosition.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDoleSenderPosition.ForeColor = System.Drawing.Color.Black;
		this._lblDoleSenderPosition.Location = new System.Drawing.Point(5, 188);
		this._lblDoleSenderPosition.Name = "lblDoleSenderPosition";
		this._lblDoleSenderPosition.Size = new System.Drawing.Size(51, 15);
		this._lblDoleSenderPosition.TabIndex = 96;
		this._lblDoleSenderPosition.Text = "Position";
		this._txtDoleSenderPosition.BackColor = System.Drawing.Color.White;
		this._txtDoleSenderPosition.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtDoleSenderPosition.ForeColor = System.Drawing.Color.Black;
		this._txtDoleSenderPosition.Location = new System.Drawing.Point(106, 183);
		this._txtDoleSenderPosition.MaxLength = 40;
		this._txtDoleSenderPosition.Name = "txtDoleSenderPosition";
		this._txtDoleSenderPosition.Size = new System.Drawing.Size(250, 23);
		this._txtDoleSenderPosition.TabIndex = 3;
		this._lblDoleSenderAddress.AutoSize = true;
		this._lblDoleSenderAddress.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDoleSenderAddress.ForeColor = System.Drawing.Color.Black;
		this._lblDoleSenderAddress.Location = new System.Drawing.Point(7, 154);
		this._lblDoleSenderAddress.Name = "lblDoleSenderAddress";
		this._lblDoleSenderAddress.Size = new System.Drawing.Size(51, 15);
		this._lblDoleSenderAddress.TabIndex = 95;
		this._lblDoleSenderAddress.Text = "Address";
		this._txtDoleSenderAddress.BackColor = System.Drawing.Color.White;
		this._txtDoleSenderAddress.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtDoleSenderAddress.ForeColor = System.Drawing.Color.Black;
		this._txtDoleSenderAddress.Location = new System.Drawing.Point(106, 151);
		this._txtDoleSenderAddress.MaxLength = 100;
		this._txtDoleSenderAddress.Name = "txtDoleSenderAddress";
		this._txtDoleSenderAddress.Size = new System.Drawing.Size(318, 23);
		this._txtDoleSenderAddress.TabIndex = 2;
		this._lblDoleSenderName.AutoSize = true;
		this._lblDoleSenderName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDoleSenderName.ForeColor = System.Drawing.Color.Black;
		this._lblDoleSenderName.Location = new System.Drawing.Point(5, 121);
		this._lblDoleSenderName.Name = "lblDoleSenderName";
		this._lblDoleSenderName.Size = new System.Drawing.Size(40, 15);
		this._lblDoleSenderName.TabIndex = 94;
		this._lblDoleSenderName.Text = "Name";
		this._txtDoleSenderName.BackColor = System.Drawing.Color.White;
		this._txtDoleSenderName.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtDoleSenderName.ForeColor = System.Drawing.Color.Black;
		this._txtDoleSenderName.Location = new System.Drawing.Point(106, 119);
		this._txtDoleSenderName.MaxLength = 60;
		this._txtDoleSenderName.Name = "txtDoleSenderName";
		this._txtDoleSenderName.Size = new System.Drawing.Size(250, 23);
		this._txtDoleSenderName.TabIndex = 1;
		this._lblDoleSenderNumber.AutoSize = true;
		this._lblDoleSenderNumber.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDoleSenderNumber.ForeColor = System.Drawing.Color.Black;
		this._lblDoleSenderNumber.Location = new System.Drawing.Point(6, 220);
		this._lblDoleSenderNumber.Name = "lblDoleSenderNumber";
		this._lblDoleSenderNumber.Size = new System.Drawing.Size(98, 15);
		this._lblDoleSenderNumber.TabIndex = 87;
		this._lblDoleSenderNumber.Text = "Contact Number";
		this._txtDoleSenderNumber.BackColor = System.Drawing.Color.White;
		this._txtDoleSenderNumber.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtDoleSenderNumber.ForeColor = System.Drawing.Color.Black;
		this._txtDoleSenderNumber.Location = new System.Drawing.Point(106, 215);
		this._txtDoleSenderNumber.MaxLength = 15;
		this._txtDoleSenderNumber.Name = "txtDoleSenderNumber";
		this._txtDoleSenderNumber.Size = new System.Drawing.Size(158, 23);
		this._txtDoleSenderNumber.TabIndex = 4;
		this._lblDoleHeader.AutoSize = true;
		this._lblDoleHeader.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDoleHeader.ForeColor = System.Drawing.Color.Black;
		this._lblDoleHeader.Location = new System.Drawing.Point(6, 24);
		this._lblDoleHeader.Name = "lblDoleHeader";
		this._lblDoleHeader.Size = new System.Drawing.Size(75, 15);
		this._lblDoleHeader.TabIndex = 85;
		this._lblDoleHeader.Text = "Dole Header";
		this._txtDoleHeader.AcceptsReturn = true;
		this._txtDoleHeader.BackColor = System.Drawing.Color.White;
		this._txtDoleHeader.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtDoleHeader.ForeColor = System.Drawing.Color.Black;
		this._txtDoleHeader.Location = new System.Drawing.Point(106, 24);
		this._txtDoleHeader.MaxLength = 300;
		this._txtDoleHeader.Multiline = true;
		this._txtDoleHeader.Name = "txtDoleHeader";
		this._txtDoleHeader.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._txtDoleHeader.Size = new System.Drawing.Size(318, 86);
		this._txtDoleHeader.TabIndex = 0;
		this._Label10.AutoSize = true;
		this._Label10.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this._Label10.ForeColor = System.Drawing.Color.Green;
		this._Label10.Location = new System.Drawing.Point(12, 646);
		this._Label10.Name = "Label10";
		this._Label10.Size = new System.Drawing.Size(188, 15);
		this._Label10.TabIndex = 200;
		this._Label10.Text = "Note: Payslip Type Start On 2025";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(784, 680);
		base.Controls.Add(this._Label10);
		base.Controls.Add(this._btnReportCustomDisplay);
		base.Controls.Add(this._btnPagibig);
		base.Controls.Add(this._btnPayroll);
		base.Controls.Add(this._btnCompany);
		base.Controls.Add(this._pnlPayroll);
		base.Controls.Add(this._pnlPagibig);
		base.Controls.Add(this._pnlReportCustomDisplay);
		base.Controls.Add(this._pnlCompany);
		base.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		base.Name = "frmUTCompanyProfile";
		base.Controls.SetChildIndex(this._pnlCompany, 0);
		base.Controls.SetChildIndex(this._pnlReportCustomDisplay, 0);
		base.Controls.SetChildIndex(this._pnlPagibig, 0);
		base.Controls.SetChildIndex(this._pnlPayroll, 0);
		base.Controls.SetChildIndex(this._btnCompany, 0);
		base.Controls.SetChildIndex(this._btnPayroll, 0);
		base.Controls.SetChildIndex(this._btnPagibig, 0);
		base.Controls.SetChildIndex(this._btnReportCustomDisplay, 0);
		base.Controls.SetChildIndex(this._Label10, 0);
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnOK, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		groupBox.ResumeLayout(false);
		groupBox.PerformLayout();
		groupBox2.ResumeLayout(false);
		groupBox2.PerformLayout();
		groupBox3.ResumeLayout(false);
		groupBox3.PerformLayout();
		this._pnlCompany.ResumeLayout(false);
		this._pnlCompany.PerformLayout();
		this._grpTaxpayerType.ResumeLayout(false);
		this._grpTaxpayerType.PerformLayout();
		this._grpBusinessDetail.ResumeLayout(false);
		this._grpBusinessDetail.PerformLayout();
		this._grpName.ResumeLayout(false);
		this._grpName.PerformLayout();
		this._grpContact.ResumeLayout(false);
		this._grpContact.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._picDefault).EndInit();
		((System.ComponentModel.ISupportInitialize)this._picProfile).EndInit();
		this._grpGovernmentIDDetail.ResumeLayout(false);
		this._grpGovernmentIDDetail.PerformLayout();
		this._pnlPayroll.ResumeLayout(false);
		this._optAdvanceContribution.ResumeLayout(false);
		this._optAdvanceContribution.PerformLayout();
		this._pnlWeekDetail.ResumeLayout(false);
		this._pnlWeekDetail.PerformLayout();
		this._pnlType.ResumeLayout(false);
		this._pnlType.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._nudAdvanceContributionDay).EndInit();
		this._grpInclude.ResumeLayout(false);
		this._grpInclude.PerformLayout();
		this._grpSignatory.ResumeLayout(false);
		this._grpSignatory.PerformLayout();
		this._grpPayrollComputation.ResumeLayout(false);
		this._pnlSchedule.ResumeLayout(false);
		this._pnlSchedule.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._nudOtherMonth).EndInit();
		((System.ComponentModel.ISupportInitialize)this._nudOtherDay).EndInit();
		this._grpDayTypeStatus.ResumeLayout(false);
		this._grpDayTypeStatus.PerformLayout();
		this._grpSourceRate.ResumeLayout(false);
		this._grpSourceRate.PerformLayout();
		this._pnlPagibig.ResumeLayout(false);
		this._GroupBox2.ResumeLayout(false);
		this._GroupBox2.PerformLayout();
		this._grpOtherComputation.ResumeLayout(false);
		this._grpOtherComputation.PerformLayout();
		this._grpSSSDetail.ResumeLayout(false);
		this._grpSSSDetail.PerformLayout();
		this._grpSecurity.ResumeLayout(false);
		this._grpSecurity.PerformLayout();
		this._grpCustomSetup.ResumeLayout(false);
		this._grpCustomSetup.PerformLayout();
		this._grpStylePayslip.ResumeLayout(false);
		this._grpStylePayslip.PerformLayout();
		this._pnlReportCustomDisplay.ResumeLayout(false);
		this._grp2316.ResumeLayout(false);
		this._grp2316.PerformLayout();
		this._GroupBox4.ResumeLayout(false);
		this._GroupBox4.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void ClearPanel()
	{
		pnlCompany.Visible = false;
		pnlPayroll.Visible = false;
		pnlPagibig.Visible = false;
		pnlReportCustomDisplay.Visible = false;
	}

	private void OpenPictureDialog()
	{
		if (OFDialog.ShowDialog() == DialogResult.OK)
		{
			if (Operators.CompareString(new FileInfo(OFDialog.FileName).Extension.ToUpper(), ".JPG", TextCompare: false) != 0)
			{
				txtPath.Clear();
				picDefault.Visible = true;
				modMessages.FileTypeError("Picture File", "a jpg");
			}
			else
			{
				txtPath.Text = OFDialog.FileName;
				picDefault.Visible = false;
				picProfile.Image = Image.FromFile(txtPath.Text);
			}
		}
	}

	public override void ProcessOK()
	{
		SqlConnection myConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = myConnection;
		blnPass = true;
		ValidateData();
		if (!blnPass || modMessages.SetMessage() != 1)
		{
			return;
		}
		Enabled = false;
		myConnection.Open();
		SqlTransaction mySQLTransaction = myConnection.BeginTransaction();
		sqlCommand.CommandText = "UPDATE Company_Profile SET business_name = @business_name, nature_business = @nature_business, rod_code = @rod_code, last_name = @last_name, first_name = @first_name, middle_name = @middle_name, suffix = @suffix, phone = @phone, email = @email, province = @province, city = @city, street = @street, zip_code = @zip_code, taxpayer_type = @taxpayer_type, tin = @tin, sss = @sss, philhealth = @philhealth, pagibig = @pagibig, admin_signatory = @admin_signatory, admin_title = @admin_title, paymaster_signatory = @paymaster_signatory, paymaster_title = @paymaster_title, bir_form_signatory = @bir_form_signatory, bir_form_title = @bir_form_title, picture_path = @picture_path FROM Company_Profile WHERE code = @code";
		sqlCommand.Parameters.AddWithValue("@code", 1);
		sqlCommand.Parameters.AddWithValue("@business_name", txtBusinessName.Text);
		sqlCommand.Parameters.AddWithValue("@nature_business", txtNatureBusiness.Text);
		sqlCommand.Parameters.AddWithValue("@rod_code", txtRODCode.Text);
		sqlCommand.Parameters.AddWithValue("@last_name", txtLastName.Text);
		sqlCommand.Parameters.AddWithValue("@first_name", txtFirstName.Text);
		sqlCommand.Parameters.AddWithValue("@middle_name", txtMiddleName.Text);
		sqlCommand.Parameters.AddWithValue("@suffix", txtSuffix.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@province", RuntimeHelpers.GetObjectValue(cmbProvince.SelectedValue));
		sqlCommand.Parameters.AddWithValue("@city", RuntimeHelpers.GetObjectValue(cmbCity.SelectedValue));
		sqlCommand.Parameters.AddWithValue("@street", txtStreet.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@zip_code", txtZipCode.Text);
		if (optIndividual.Checked)
		{
			sqlCommand.Parameters.AddWithValue("@taxpayer_type", "I");
		}
		else
		{
			sqlCommand.Parameters.AddWithValue("@taxpayer_type", "N");
		}
		sqlCommand.Parameters.AddWithValue("@tin", txtTIN.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@sss", txtSSS.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@philhealth", txtPhilhealth.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@pagibig", txtPagibig.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@admin_signatory", txtAdminSignatory.Text);
		sqlCommand.Parameters.AddWithValue("@admin_title", txtAdminTitle.Text);
		sqlCommand.Parameters.AddWithValue("@paymaster_signatory", txtPayrollPaymasterSignatory.Text);
		sqlCommand.Parameters.AddWithValue("@paymaster_title", txtPayrollPaymasterTitle.Text);
		sqlCommand.Parameters.AddWithValue("@bir_form_signatory", txtBIRFormSignatory.Text);
		sqlCommand.Parameters.AddWithValue("@bir_form_title", txtBIRFormTitle.Text);
		sqlCommand.Parameters.AddWithValue("@picture_path", txtPath.Text);
		sqlCommand.Transaction = mySQLTransaction;
		sqlCommand.ExecuteNonQuery();
		sqlCommand.CommandText = "UPDATE Company_Policy SET period_schedule = @period_schedule, period_other_month = @period_other_month, period_other_day = @period_other_day, no_hour = @no_hour, allow_multiple_holiday = @allow_multiple_holiday, tardiness_undertime = @tardiness_undertime, use_default_attendance = @use_default_attendance, allow_advance_computation_tax = @allow_advance_computation_tax, show_er_contribution = @show_er_contribution, show_monthly_salary = @show_monthly_salary, monthly_salary_include_adjustment = @monthly_salary_include_adjustment, show_leave_per_day = @show_leave_per_day, show_attendance_per_day = @show_attendance_per_day, style_payslip = @style_payslip, style_payroll = @style_payroll, style_payroll_summary = @style_payroll_summary, start_day_week = @start_day_week, monthly_minimum_day = @monthly_minimum_day, trip_feature_on = @trip_feature_on, benefit_uo_on = @benefit_uo_on, hmo_on = @hmo_on, show_loan_balance = @show_loan_balance, payslip_type = @payslip_type, source_rate = @source_rate WHERE code = 1";
		if (optRegular.Checked)
		{
			sqlCommand.Parameters.AddWithValue("@period_schedule", "R");
		}
		else
		{
			sqlCommand.Parameters.AddWithValue("@period_schedule", "I");
		}
		sqlCommand.Parameters.AddWithValue("@period_other_month", nudOtherMonth.Value);
		sqlCommand.Parameters.AddWithValue("@period_other_day", nudOtherDay.Value);
		sqlCommand.Parameters.AddWithValue("@no_hour", txtNoHour.Text);
		if (chkAllowMultipleHoliday.Checked)
		{
			sqlCommand.Parameters.AddWithValue("@allow_multiple_holiday", "Y");
		}
		else
		{
			sqlCommand.Parameters.AddWithValue("@allow_multiple_holiday", "N");
		}
		if (chkTardinessUndertime.Checked)
		{
			sqlCommand.Parameters.AddWithValue("@tardiness_undertime", "Y");
		}
		else
		{
			sqlCommand.Parameters.AddWithValue("@tardiness_undertime", "N");
		}
		if (chkUseDefaultAttendance.Checked)
		{
			sqlCommand.Parameters.AddWithValue("@use_default_attendance", "Y");
		}
		else
		{
			sqlCommand.Parameters.AddWithValue("@use_default_attendance", "N");
		}
		if (chkAllowComputationTax.Checked)
		{
			sqlCommand.Parameters.AddWithValue("@allow_advance_computation_tax", "Y");
		}
		else
		{
			sqlCommand.Parameters.AddWithValue("@allow_advance_computation_tax", "N");
		}
		if (chkShowERContribution.Checked)
		{
			sqlCommand.Parameters.AddWithValue("@show_er_contribution", "Y");
		}
		else
		{
			sqlCommand.Parameters.AddWithValue("@show_er_contribution", "N");
		}
		if (chkShowTakeHomePay.Checked)
		{
			sqlCommand.Parameters.AddWithValue("@show_monthly_salary", "Y");
			sqlCommand.Parameters.AddWithValue("@monthly_salary_include_adjustment", RuntimeHelpers.GetObjectValue(cmbAdjustment.SelectedValue));
		}
		else
		{
			sqlCommand.Parameters.AddWithValue("@show_monthly_salary", "N");
			sqlCommand.Parameters.AddWithValue("@monthly_salary_include_adjustment", 0);
		}
		if (chkShowLeavePerDay.Checked)
		{
			sqlCommand.Parameters.AddWithValue("@show_leave_per_day", "Y");
		}
		else
		{
			sqlCommand.Parameters.AddWithValue("@show_leave_per_day", "N");
		}
		if (chkShowAttendancePerDay.Checked)
		{
			sqlCommand.Parameters.AddWithValue("@show_attendance_per_day", "Y");
		}
		else
		{
			sqlCommand.Parameters.AddWithValue("@show_attendance_per_day", "N");
		}
		if (optPayslipHorizontal.Checked)
		{
			sqlCommand.Parameters.AddWithValue("@style_payslip", "H");
		}
		else if (optPayslipExcel.Checked)
		{
			sqlCommand.Parameters.AddWithValue("@style_payslip", "E");
		}
		else if (optPayslipVertical2C.Checked)
		{
			sqlCommand.Parameters.AddWithValue("@style_payslip", "2");
		}
		else
		{
			sqlCommand.Parameters.AddWithValue("@style_payslip", "3");
		}
		if (optPayrollHorizontal.Checked)
		{
			sqlCommand.Parameters.AddWithValue("@style_payroll", "H");
		}
		else if (optPayrollExcel.Checked)
		{
			sqlCommand.Parameters.AddWithValue("@style_payroll", "E");
		}
		else if (optPayrollVertical.Checked)
		{
			sqlCommand.Parameters.AddWithValue("@style_payroll", "V");
		}
		if (optMonthly.Checked)
		{
			sqlCommand.Parameters.AddWithValue("@style_payroll_summary", "M");
		}
		else
		{
			sqlCommand.Parameters.AddWithValue("@style_payroll_summary", "W");
		}
		switch (cmbStartDayWeek.Text)
		{
		case "Monday":
			sqlCommand.Parameters.AddWithValue("@start_day_week", 1);
			break;
		case "Tuesday":
			sqlCommand.Parameters.AddWithValue("@start_day_week", 2);
			break;
		case "Wednesday":
			sqlCommand.Parameters.AddWithValue("@start_day_week", 3);
			break;
		case "Thursday":
			sqlCommand.Parameters.AddWithValue("@start_day_week", 4);
			break;
		case "Friday":
			sqlCommand.Parameters.AddWithValue("@start_day_week", 5);
			break;
		case "Saturday":
			sqlCommand.Parameters.AddWithValue("@start_day_week", 6);
			break;
		case "Sunday":
			sqlCommand.Parameters.AddWithValue("@start_day_week", 7);
			break;
		}
		sqlCommand.Parameters.AddWithValue("@monthly_minimum_day", txtMonthlyMinimumDay.Text.Trim());
		if (chkTripFeature.Checked)
		{
			sqlCommand.Parameters.AddWithValue("@trip_feature_on", "Y");
		}
		else
		{
			sqlCommand.Parameters.AddWithValue("@trip_feature_on", "N");
		}
		if (chkBenefitUO.Checked)
		{
			sqlCommand.Parameters.AddWithValue("@benefit_uo_on", "Y");
		}
		else
		{
			sqlCommand.Parameters.AddWithValue("@benefit_uo_on", "N");
		}
		if (chkHMO.Checked)
		{
			sqlCommand.Parameters.AddWithValue("@hmo_on", "Y");
		}
		else
		{
			sqlCommand.Parameters.AddWithValue("@hmo_on", "N");
		}
		if (chkLoanBalanceDisplay.Checked)
		{
			sqlCommand.Parameters.AddWithValue("@show_loan_balance", "Y");
		}
		else
		{
			sqlCommand.Parameters.AddWithValue("@show_loan_balance", "N");
		}
		if (optPayslipNoSeparation.Checked)
		{
			sqlCommand.Parameters.AddWithValue("@payslip_type", "1");
		}
		else if (optPayslipTwoWay.Checked)
		{
			sqlCommand.Parameters.AddWithValue("@payslip_type", "2");
		}
		else
		{
			sqlCommand.Parameters.AddWithValue("@payslip_type", "3");
		}
		if (opt1SourceRate.Checked)
		{
			sqlCommand.Parameters.AddWithValue("@source_rate", "1");
		}
		else
		{
			sqlCommand.Parameters.AddWithValue("@source_rate", "2");
		}
		sqlCommand.ExecuteNonQuery();
		int num = 1;
		do
		{
			sqlCommand.Parameters.Clear();
			sqlCommand.CommandText = "UPDATE Company_Day_Type_Status SET status = @status WHERE code = 1 AND day_type_code = @day_type_code";
			sqlCommand.Parameters.AddWithValue("@day_type_code", num);
			if (Conversions.ToBoolean(NewLateBinding.LateGet(arrRate[num], null, "Checked", new object[0], null, null, null)))
			{
				sqlCommand.Parameters.AddWithValue("@status", "Y");
			}
			else
			{
				sqlCommand.Parameters.AddWithValue("@status", "N");
			}
			sqlCommand.ExecuteNonQuery();
			num = checked(num + 1);
		}
		while (num <= 44);
		sqlCommand.CommandText = "UPDATE Company_Pagibig SET sb_employer_id = @sb_employer_id, sb_branch_code = @sb_branch_code, sb_header_code = @sb_header_code, sb_detail_code = @sb_detail_code, sss_branch_code = @sss_branch_code WHERE code = 1";
		sqlCommand.Parameters.AddWithValue("@sb_employer_id", txtSBEmployerID.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@sb_branch_code", txtSBBranchCode.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@sb_header_code", txtSBHeaderCode.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@sb_detail_code", txtSBDetailCode.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@sss_branch_code", txtSSSBranchCode.Text.Trim());
		sqlCommand.ExecuteNonQuery();
		sqlCommand.CommandText = "UPDATE Company_Report_Display SET dole_header = @dole_header, dole_sender_name = @dole_sender_name, dole_sender_address = @dole_sender_address, dole_sender_position = @dole_sender_position, dole_sender_number = @dole_sender_number WHERE code = 1";
		sqlCommand.Parameters.AddWithValue("@dole_header", txtDoleHeader.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@dole_sender_name", txtDoleSenderName.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@dole_sender_address", txtDoleSenderAddress.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@dole_sender_position", txtDoleSenderPosition.Text.Trim());
		sqlCommand.Parameters.AddWithValue("@dole_sender_number", txtDoleSenderNumber.Text.Trim());
		sqlCommand.ExecuteNonQuery();
		sqlCommand.CommandText = "UPDATE Company_Advance_Contribution SET advance_contribution = @advance_contribution, advance_type = @advance_type, first_day = @first_day, day_week = @day_week, amount = @amount, include_monthly = @include_monthly, include_daily = @include_daily, remark_1 = @remark_1, remark_2 = @remark_2, remark_3 = @remark_3, base_1 = @base_1, base_2 = @base_2, base_3 = @base_3, amount_1 = @amount_1, amount_2 = @amount_2, amount_3 = @amount_3 WHERE code = 1";
		if (optNo.Checked)
		{
			sqlCommand.Parameters.AddWithValue("@advance_contribution", "N");
			sqlCommand.Parameters.AddWithValue("@advance_type", "");
			sqlCommand.Parameters.AddWithValue("@first_day", 0);
			sqlCommand.Parameters.AddWithValue("@day_week", 0);
			sqlCommand.Parameters.AddWithValue("@amount", 0);
			sqlCommand.Parameters.AddWithValue("@include_monthly", "N");
			sqlCommand.Parameters.AddWithValue("@include_daily", "N");
			sqlCommand.Parameters.AddWithValue("@remark_1", "");
			sqlCommand.Parameters.AddWithValue("@remark_2", "");
			sqlCommand.Parameters.AddWithValue("@remark_3", "");
			sqlCommand.Parameters.AddWithValue("@base_1", "");
			sqlCommand.Parameters.AddWithValue("@base_2", "");
			sqlCommand.Parameters.AddWithValue("@base_3", "");
			sqlCommand.Parameters.AddWithValue("@amount_1", 0);
			sqlCommand.Parameters.AddWithValue("@amount_2", 0);
			sqlCommand.Parameters.AddWithValue("@amount_3", 0);
		}
		else if (optYesSemi.Checked)
		{
			sqlCommand.Parameters.AddWithValue("@advance_contribution", "Y");
			sqlCommand.Parameters.AddWithValue("@advance_type", "S");
			sqlCommand.Parameters.AddWithValue("@first_day", nudAdvanceContributionDay.Value);
			sqlCommand.Parameters.AddWithValue("@day_week", 0);
			sqlCommand.Parameters.AddWithValue("@amount", txtAdvanceContribution.Text.Trim());
			if (chkMonthly.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@include_monthly", "Y");
			}
			else
			{
				sqlCommand.Parameters.AddWithValue("@include_monthly", "N");
			}
			if (chkDaily.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@include_daily", "Y");
			}
			else
			{
				sqlCommand.Parameters.AddWithValue("@include_daily", "N");
			}
			sqlCommand.Parameters.AddWithValue("@remark_1", "");
			sqlCommand.Parameters.AddWithValue("@remark_2", "");
			sqlCommand.Parameters.AddWithValue("@remark_3", "");
			sqlCommand.Parameters.AddWithValue("@base_1", "");
			sqlCommand.Parameters.AddWithValue("@base_2", "");
			sqlCommand.Parameters.AddWithValue("@base_3", "");
			sqlCommand.Parameters.AddWithValue("@amount_1", 0);
			sqlCommand.Parameters.AddWithValue("@amount_2", 0);
			sqlCommand.Parameters.AddWithValue("@amount_3", 0);
		}
		else if (optYesWeekly.Checked)
		{
			sqlCommand.Parameters.AddWithValue("@advance_contribution", "Y");
			sqlCommand.Parameters.AddWithValue("@advance_type", "W");
			sqlCommand.Parameters.AddWithValue("@first_day", 0);
			switch (lblDayWeekData.Text.Trim())
			{
			case "Monday":
				sqlCommand.Parameters.AddWithValue("@day_week", 1);
				break;
			case "Tuesday":
				sqlCommand.Parameters.AddWithValue("@day_week", 2);
				break;
			case "Wednesday":
				sqlCommand.Parameters.AddWithValue("@day_week", 3);
				break;
			case "Thursday":
				sqlCommand.Parameters.AddWithValue("@day_week", 4);
				break;
			case "Friday":
				sqlCommand.Parameters.AddWithValue("@day_week", 5);
				break;
			case "Saturday":
				sqlCommand.Parameters.AddWithValue("@day_week", 6);
				break;
			case "Sunday":
				sqlCommand.Parameters.AddWithValue("@day_week", 7);
				break;
			}
			sqlCommand.Parameters.AddWithValue("@amount", txtAdvanceContribution.Text.Trim());
			if (chkMonthly.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@include_monthly", "Y");
			}
			else
			{
				sqlCommand.Parameters.AddWithValue("@include_monthly", "N");
			}
			if (chkDaily.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@include_daily", "Y");
			}
			else
			{
				sqlCommand.Parameters.AddWithValue("@include_daily", "N");
			}
			sqlCommand.Parameters.AddWithValue("@remark_1", "");
			sqlCommand.Parameters.AddWithValue("@remark_2", "");
			sqlCommand.Parameters.AddWithValue("@remark_3", "");
			sqlCommand.Parameters.AddWithValue("@base_1", "");
			sqlCommand.Parameters.AddWithValue("@base_2", "");
			sqlCommand.Parameters.AddWithValue("@base_3", "");
			sqlCommand.Parameters.AddWithValue("@amount_1", 0);
			sqlCommand.Parameters.AddWithValue("@amount_2", 0);
			sqlCommand.Parameters.AddWithValue("@amount_3", 0);
		}
		else if (optYesWeeklySpecific.Checked)
		{
			sqlCommand.Parameters.AddWithValue("@advance_contribution", "Y");
			sqlCommand.Parameters.AddWithValue("@advance_type", "D");
			sqlCommand.Parameters.AddWithValue("@first_day", 0);
			switch (lblDayWeekData.Text.Trim())
			{
			case "Monday":
				sqlCommand.Parameters.AddWithValue("@day_week", 1);
				break;
			case "Tuesday":
				sqlCommand.Parameters.AddWithValue("@day_week", 2);
				break;
			case "Wednesday":
				sqlCommand.Parameters.AddWithValue("@day_week", 3);
				break;
			case "Thursday":
				sqlCommand.Parameters.AddWithValue("@day_week", 4);
				break;
			case "Friday":
				sqlCommand.Parameters.AddWithValue("@day_week", 5);
				break;
			case "Saturday":
				sqlCommand.Parameters.AddWithValue("@day_week", 6);
				break;
			case "Sunday":
				sqlCommand.Parameters.AddWithValue("@day_week", 7);
				break;
			}
			sqlCommand.Parameters.AddWithValue("@amount", 0);
			if (chkMonthly.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@include_monthly", "Y");
			}
			else
			{
				sqlCommand.Parameters.AddWithValue("@include_monthly", "N");
			}
			if (chkDaily.Checked)
			{
				sqlCommand.Parameters.AddWithValue("@include_daily", "Y");
			}
			else
			{
				sqlCommand.Parameters.AddWithValue("@include_daily", "N");
			}
			sqlCommand.Parameters.AddWithValue("@remark_1", txtRemark1.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@remark_2", txtRemark2.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@remark_3", txtRemark3.Text.Trim());
			switch (cmbBase1.Text)
			{
			case "Specific":
				sqlCommand.Parameters.AddWithValue("@base_1", "T");
				sqlCommand.Parameters.AddWithValue("@amount_1", txtAdvance1.Text.Trim());
				break;
			case "Est. Salary SSS":
				sqlCommand.Parameters.AddWithValue("@base_1", "S");
				sqlCommand.Parameters.AddWithValue("@amount_1", 0);
				break;
			case "Est. Salary HDMF":
				sqlCommand.Parameters.AddWithValue("@base_1", "H");
				sqlCommand.Parameters.AddWithValue("@amount_1", 0);
				break;
			case "Est. Salary Pagibig":
				sqlCommand.Parameters.AddWithValue("@base_1", "P");
				sqlCommand.Parameters.AddWithValue("@amount_1", 0);
				break;
			case "None":
				sqlCommand.Parameters.AddWithValue("@base_1", "N");
				sqlCommand.Parameters.AddWithValue("@amount_1", 0);
				break;
			}
			switch (cmbBase2.Text)
			{
			case "Specific":
				sqlCommand.Parameters.AddWithValue("@base_2", "T");
				sqlCommand.Parameters.AddWithValue("@amount_2", txtAdvance2.Text.Trim());
				break;
			case "Est. Salary SSS":
				sqlCommand.Parameters.AddWithValue("@base_2", "S");
				sqlCommand.Parameters.AddWithValue("@amount_2", 0);
				break;
			case "Est. Salary HDMF":
				sqlCommand.Parameters.AddWithValue("@base_2", "H");
				sqlCommand.Parameters.AddWithValue("@amount_2", 0);
				break;
			case "Est. Salary Pagibig":
				sqlCommand.Parameters.AddWithValue("@base_2", "P");
				sqlCommand.Parameters.AddWithValue("@amount_2", 0);
				break;
			case "None":
				sqlCommand.Parameters.AddWithValue("@base_3", "N");
				sqlCommand.Parameters.AddWithValue("@amount_3", 0);
				break;
			}
			switch (cmbBase3.Text)
			{
			case "Specific":
				sqlCommand.Parameters.AddWithValue("@base_3", "T");
				sqlCommand.Parameters.AddWithValue("@amount_3", txtAdvance3.Text.Trim());
				break;
			case "Est. Salary SSS":
				sqlCommand.Parameters.AddWithValue("@base_3", "S");
				sqlCommand.Parameters.AddWithValue("@amount_3", 0);
				break;
			case "Est. Salary HDMF":
				sqlCommand.Parameters.AddWithValue("@base_3", "H");
				sqlCommand.Parameters.AddWithValue("@amount_3", 0);
				break;
			case "Est. Salary Pagibig":
				sqlCommand.Parameters.AddWithValue("@base_3", "P");
				sqlCommand.Parameters.AddWithValue("@amount_3", 0);
				break;
			case "None":
				sqlCommand.Parameters.AddWithValue("@base_3", "N");
				sqlCommand.Parameters.AddWithValue("@amount_3", 0);
				break;
			}
		}
		else
		{
			sqlCommand.Parameters.AddWithValue("@advance_contribution", "Y");
			string left = lblTypeScheduleData.Text.Trim();
			if (Operators.CompareString(left, "Semi-Monthly", TextCompare: false) != 0)
			{
				if (Operators.CompareString(left, "Weekly", TextCompare: false) == 0)
				{
					sqlCommand.Parameters.AddWithValue("@advance_type", "W");
					sqlCommand.Parameters.AddWithValue("@first_day", 0);
					switch (lblDayWeekData.Text.Trim())
					{
					case "Monday":
						sqlCommand.Parameters.AddWithValue("@day_week", 1);
						break;
					case "Tuesday":
						sqlCommand.Parameters.AddWithValue("@day_week", 2);
						break;
					case "Wednesday":
						sqlCommand.Parameters.AddWithValue("@day_week", 3);
						break;
					case "Thursday":
						sqlCommand.Parameters.AddWithValue("@day_week", 4);
						break;
					case "Friday":
						sqlCommand.Parameters.AddWithValue("@day_week", 5);
						break;
					case "Saturday":
						sqlCommand.Parameters.AddWithValue("@day_week", 6);
						break;
					case "Sunday":
						sqlCommand.Parameters.AddWithValue("@day_week", 7);
						break;
					}
				}
			}
			else
			{
				sqlCommand.Parameters.AddWithValue("@advance_type", "S");
				sqlCommand.Parameters.AddWithValue("@first_day", nudAdvanceContributionDay.Value);
				sqlCommand.Parameters.AddWithValue("@day_week", 0);
			}
			sqlCommand.Parameters.AddWithValue("@amount", txtAdvanceContribution.Text.Trim());
		}
		sqlCommand.ExecuteNonQuery();
		modFunctions.AddProcess(strAccessForm, 3, 1m, ref myConnection, ref mySQLTransaction);
		mySQLTransaction.Commit();
		myConnection.Close();
		Enabled = true;
		modMessages.DoneSetInfo();
		txtBusinessName.Focus();
	}

	private void ValidateData()
	{
		txtBusinessName.Text = Strings.Replace(txtBusinessName.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtNatureBusiness.Text = Strings.Replace(txtNatureBusiness.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtRODCode.Text = Strings.Replace(txtRODCode.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtLastName.Text = Strings.Replace(txtLastName.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtFirstName.Text = Strings.Replace(txtFirstName.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtMiddleName.Text = Strings.Replace(txtMiddleName.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtSuffix.Text = Strings.Replace(txtSuffix.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtPhone.Text = Strings.Replace(txtPhone.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtEmail.Text = Strings.Replace(txtEmail.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtStreet.Text = Strings.Replace(txtStreet.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtZipCode.Text = Strings.Replace(txtZipCode.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtTIN.Text = Strings.Replace(txtTIN.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtSSS.Text = Strings.Replace(txtSSS.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtPhilhealth.Text = Strings.Replace(txtPhilhealth.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtPagibig.Text = Strings.Replace(txtPagibig.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtAdminSignatory.Text = Strings.Replace(txtAdminSignatory.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtAdminTitle.Text = Strings.Replace(txtAdminTitle.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtPayrollPaymasterSignatory.Text = Strings.Replace(txtPayrollPaymasterSignatory.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtPayrollPaymasterTitle.Text = Strings.Replace(txtPayrollPaymasterTitle.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtBIRFormSignatory.Text = Strings.Replace(txtBIRFormSignatory.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtBIRFormTitle.Text = Strings.Replace(txtBIRFormTitle.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtAdvanceContribution.Text = Strings.Replace(txtAdvanceContribution.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtRemark1.Text = Strings.Replace(txtRemark1.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtRemark2.Text = Strings.Replace(txtRemark2.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtRemark3.Text = Strings.Replace(txtRemark3.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtAdvance1.Text = Strings.Replace(txtAdvance1.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtAdvance2.Text = Strings.Replace(txtAdvance2.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtAdvance3.Text = Strings.Replace(txtAdvance3.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtNoHour.Text = Strings.Replace(txtNoHour.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtMonthlyMinimumDay.Text = Strings.Replace(txtMonthlyMinimumDay.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtPath.Text = Strings.Replace(txtPath.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtSBEmployerID.Text = Strings.Replace(txtSBEmployerID.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtSBBranchCode.Text = Strings.Replace(txtSBBranchCode.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtSBHeaderCode.Text = Strings.Replace(txtSBHeaderCode.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtSBDetailCode.Text = Strings.Replace(txtSBDetailCode.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtDoleHeader.Text = Strings.Replace(txtDoleHeader.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtDoleSenderName.Text = Strings.Replace(txtDoleSenderName.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtDoleSenderAddress.Text = Strings.Replace(txtDoleSenderAddress.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtDoleSenderPosition.Text = Strings.Replace(txtDoleSenderPosition.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtDoleSenderNumber.Text = Strings.Replace(txtDoleSenderNumber.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		txtSSSBranchCode.Text = Strings.Replace(txtSSSBranchCode.Text.Trim(), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text);
		string strFieldName = lblBusinessName.Text;
		ref bool reference = ref blnPass;
		TextBox o = txtBusinessName;
		modValidation.NotBlank(strFieldName, ref reference, ref o);
		txtBusinessName = (ccTextBox)o;
		string strFieldName2 = lblNatureBusiness.Text;
		ref bool reference2 = ref blnPass;
		o = txtNatureBusiness;
		modValidation.NotBlank(strFieldName2, ref reference2, ref o);
		txtNatureBusiness = (ccTextBox)o;
		string strFieldName3 = lblRODCode.Text;
		ref bool reference3 = ref blnPass;
		o = txtRODCode;
		modValidation.NotBlank(strFieldName3, ref reference3, ref o);
		txtRODCode = (ccTextBox)o;
		string strFieldName4 = lblFirstName.Text;
		ref bool reference4 = ref blnPass;
		o = txtFirstName;
		modValidation.NotBlank(strFieldName4, ref reference4, ref o);
		txtFirstName = (ccTextBox)o;
		string strFieldName5 = lblMiddleName.Text;
		ref bool reference5 = ref blnPass;
		o = txtMiddleName;
		modValidation.NotBlank(strFieldName5, ref reference5, ref o);
		txtMiddleName = (ccTextBox)o;
		string strFieldName6 = lblLastName.Text;
		ref bool reference6 = ref blnPass;
		o = txtLastName;
		modValidation.NotBlank(strFieldName6, ref reference6, ref o);
		txtLastName = (ccTextBox)o;
		string strFieldName7 = lblZipCode.Text;
		ref bool reference7 = ref blnPass;
		o = txtZipCode;
		modValidation.NotBlank(strFieldName7, ref reference7, ref o);
		txtZipCode = (ccTextBox)o;
		string strFieldName8 = lblTIN.Text;
		ref bool reference8 = ref blnPass;
		o = txtTIN;
		modValidation.NotBlank(strFieldName8, ref reference8, ref o);
		txtTIN = (ccTextBox)o;
		string strFieldName9 = lblSSS.Text;
		ref bool reference9 = ref blnPass;
		o = txtSSS;
		modValidation.NotBlank(strFieldName9, ref reference9, ref o);
		txtSSS = (ccTextBox)o;
		string strFieldName10 = lblPhilhealth.Text;
		ref bool reference10 = ref blnPass;
		o = txtPhilhealth;
		modValidation.NotBlank(strFieldName10, ref reference10, ref o);
		txtPhilhealth = (ccTextBox)o;
		string strFieldName11 = lblPagibig.Text;
		ref bool reference11 = ref blnPass;
		o = txtPagibig;
		modValidation.NotBlank(strFieldName11, ref reference11, ref o);
		txtPagibig = (ccTextBox)o;
		string strFieldName12 = lblAdminSignatory.Text;
		ref bool reference12 = ref blnPass;
		o = txtAdminSignatory;
		modValidation.NotBlank(strFieldName12, ref reference12, ref o);
		txtAdminSignatory = (ccTextBox)o;
		string strFieldName13 = lblAdminTitle.Text;
		ref bool reference13 = ref blnPass;
		o = txtAdminTitle;
		modValidation.NotBlank(strFieldName13, ref reference13, ref o);
		txtAdminTitle = (ccTextBox)o;
		string strFieldName14 = lblPaymasterSignatory.Text;
		ref bool reference14 = ref blnPass;
		o = txtPayrollPaymasterSignatory;
		modValidation.NotBlank(strFieldName14, ref reference14, ref o);
		txtPayrollPaymasterSignatory = (ccTextBox)o;
		string strFieldName15 = lblPayrollPaymasterTitle.Text;
		ref bool reference15 = ref blnPass;
		o = txtPayrollPaymasterTitle;
		modValidation.NotBlank(strFieldName15, ref reference15, ref o);
		txtPayrollPaymasterTitle = (ccTextBox)o;
		if (optYesSemi.Checked | optYesWeekly.Checked)
		{
			string strFieldName16 = lblAdvanceAmount.Text;
			ref bool reference16 = ref blnPass;
			o = txtAdvanceContribution;
			modValidation.NotNumberNegativeOK(strFieldName16, ref reference16, ref o, blnRequired: true);
			txtAdvanceContribution = (ccTextBox)o;
		}
		else if (optYesWeeklySpecific.Checked)
		{
			if (Operators.CompareString(cmbBase1.Text, "None", TextCompare: false) != 0)
			{
				ref bool reference17 = ref blnPass;
				o = txtRemark1;
				modValidation.NotBlank("Remark 1", ref reference17, ref o);
				txtRemark1 = (ccTextBox)o;
			}
			if (Operators.CompareString(cmbBase2.Text, "None", TextCompare: false) != 0)
			{
				ref bool reference18 = ref blnPass;
				o = txtRemark2;
				modValidation.NotBlank("Remark 2", ref reference18, ref o);
				txtRemark2 = (ccTextBox)o;
			}
			if (Operators.CompareString(cmbBase3.Text, "None", TextCompare: false) != 0)
			{
				ref bool reference19 = ref blnPass;
				o = txtRemark3;
				modValidation.NotBlank("Remark 3", ref reference19, ref o);
				txtRemark3 = (ccTextBox)o;
			}
			if (Operators.CompareString(cmbBase1.Text, "Specific", TextCompare: false) == 0)
			{
				ref bool reference20 = ref blnPass;
				o = txtAdvance1;
				modValidation.NotNumberNegativeOK("Advance 1", ref reference20, ref o, blnRequired: true);
				txtAdvance1 = (ccTextBox)o;
			}
			if (Operators.CompareString(cmbBase2.Text, "Specific", TextCompare: false) == 0)
			{
				ref bool reference21 = ref blnPass;
				o = txtAdvance2;
				modValidation.NotNumberNegativeOK("Advance 2", ref reference21, ref o, blnRequired: true);
				txtAdvance2 = (ccTextBox)o;
			}
			if (Operators.CompareString(cmbBase3.Text, "Specific", TextCompare: false) == 0)
			{
				ref bool reference22 = ref blnPass;
				o = txtAdvance3;
				modValidation.NotNumberNegativeOK("Advance 3", ref reference22, ref o, blnRequired: true);
				txtAdvance3 = (ccTextBox)o;
			}
		}
		string strFieldName17 = lblNoHour.Text;
		ref bool reference23 = ref blnPass;
		o = txtNoHour;
		modValidation.NotFractionalNumber(strFieldName17, ref reference23, ref o, blnRequired: true, blnFraction: false);
		txtNoHour = (ccTextBox)o;
		string strFieldName18 = lblMonthlyMinimumDay.Text;
		ref bool reference24 = ref blnPass;
		o = txtMonthlyMinimumDay;
		modValidation.NotFractionalNumber(strFieldName18, ref reference24, ref o, blnRequired: true, blnFraction: false);
		txtMonthlyMinimumDay = (ccTextBox)o;
		string strFieldName19 = lblSSSBranchCode.Text;
		ref bool reference25 = ref blnPass;
		o = txtSSSBranchCode;
		modValidation.NotNumberZeroOK(strFieldName19, ref reference25, ref o, blnRequired: true, blnFraction: false);
		txtSSSBranchCode = (ccTextBox)o;
		if (txtSSSBranchCode.TextLength != 3)
		{
			blnPass = false;
			modMessages.FormatError(lblSSSBranchCode.Text, " should be in ### format.");
			txtSSSBranchCode.Focus();
		}
	}

	private void btnCompany_Click(object sender, EventArgs e)
	{
		ClearPanel();
		pnlCompany.Visible = true;
	}

	private void btnPayroll_Click(object sender, EventArgs e)
	{
		ClearPanel();
		pnlPayroll.Visible = true;
	}

	private void btnPagibig_Click(object sender, EventArgs e)
	{
		ClearPanel();
		pnlPagibig.Visible = true;
	}

	private void btnReportCustomDisplay_Click(object sender, EventArgs e)
	{
		ClearPanel();
		pnlReportCustomDisplay.Visible = true;
	}

	private void chkShowTakeHomePay_CheckedChanged(object sender, EventArgs e)
	{
		if (chkShowTakeHomePay.Checked)
		{
			cmbAdjustment.Enabled = true;
		}
		else
		{
			cmbAdjustment.Enabled = false;
		}
	}

	private void cmbAdjustment_EnabledChanged(object sender, EventArgs e)
	{
		if (cmbAdjustment.Enabled)
		{
			lblIncludeAdjustment.ForeColor = Color.Black;
		}
		else
		{
			lblIncludeAdjustment.ForeColor = Color.Gray;
		}
	}

	private void cmbBase1_SelectedIndexChanged(object sender, EventArgs e)
	{
		txtRemark1.Enabled = true;
		if (Operators.CompareString(cmbBase1.Text, "Specific", TextCompare: false) == 0)
		{
			txtAdvance1.Enabled = true;
		}
		else if (Operators.CompareString(cmbBase1.Text, "None", TextCompare: false) == 0)
		{
			txtRemark1.Enabled = false;
			txtRemark1.Clear();
			txtAdvance1.Enabled = false;
			txtAdvance1.Clear();
		}
		else
		{
			txtAdvance1.Enabled = false;
			txtAdvance1.Clear();
		}
	}

	private void cmbBase2_SelectedIndexChanged(object sender, EventArgs e)
	{
		txtRemark2.Enabled = true;
		if (Operators.CompareString(cmbBase2.Text, "Specific", TextCompare: false) == 0)
		{
			txtAdvance2.Enabled = true;
		}
		else if (Operators.CompareString(cmbBase2.Text, "None", TextCompare: false) == 0)
		{
			txtRemark2.Enabled = false;
			txtRemark2.Clear();
			txtAdvance2.Enabled = false;
			txtAdvance2.Clear();
		}
		else
		{
			txtAdvance2.Enabled = false;
			txtAdvance2.Clear();
		}
	}

	private void cmbBase3_SelectedIndexChanged(object sender, EventArgs e)
	{
		txtRemark3.Enabled = true;
		if (Operators.CompareString(cmbBase3.Text, "Specific", TextCompare: false) == 0)
		{
			txtAdvance3.Enabled = true;
		}
		else if (Operators.CompareString(cmbBase3.Text, "None", TextCompare: false) == 0)
		{
			txtRemark3.Enabled = false;
			txtRemark3.Clear();
			txtAdvance3.Enabled = false;
			txtAdvance3.Clear();
		}
		else
		{
			txtAdvance3.Enabled = false;
			txtAdvance3.Clear();
		}
	}

	private void cmbProvince_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (cmbProvince.Items.Count > 0)
		{
			ComboBox o = cmbCity;
			modFunctions.FillGlobalCombo("City", ref o, Conversions.ToString(cmbProvince.SelectedValue), "", "");
			cmbCity = o;
			cmbCity.SelectedIndex = 0;
		}
	}

	private void cmbStartDayWeek_SelectedValueChanged(object sender, EventArgs e)
	{
		lblDayWeekData.Text = cmbStartDayWeek.Text.Trim();
	}

	private void lblTypeScheduleData_TextChanged(object sender, EventArgs e)
	{
		if (optRegular.Checked)
		{
			lblFirstDayData.Text = Conversions.ToString(1);
		}
		else
		{
			lblFirstDayData.Text = Conversions.ToString(nudOtherDay.Value);
		}
		string left = lblTypeScheduleData.Text.Trim();
		if (Operators.CompareString(left, "Semi-Monthly", TextCompare: false) != 0)
		{
			if (Operators.CompareString(left, "Weekly", TextCompare: false) == 0)
			{
				lblFirstDay.Visible = false;
				lblFirstDayData.Visible = false;
				lblDayofWeek.Visible = true;
				lblDayWeekData.Visible = true;
				nudAdvanceContributionDay.Visible = true;
				nudAdvanceContributionDay.Maximum = 7m;
				lblDayWeekData.Visible = true;
			}
		}
		else
		{
			lblFirstDay.Visible = true;
			lblFirstDayData.Visible = true;
			lblDayofWeek.Visible = false;
			lblDayWeekData.Visible = false;
			nudAdvanceContributionDay.Visible = true;
			nudAdvanceContributionDay.Maximum = 28m;
			lblDayWeekData.Visible = false;
		}
	}

	private void frmUTCompanyProfile_Load(object sender, EventArgs e)
	{
		txtBusinessName.lblAssign = lblBusinessName;
		txtNatureBusiness.lblAssign = lblNatureBusiness;
		txtRODCode.lblAssign = lblRODCode;
		txtFirstName.lblAssign = lblFirstName;
		txtMiddleName.lblAssign = lblMiddleName;
		txtLastName.lblAssign = lblLastName;
		txtSuffix.lblAssign = lblSuffix;
		txtPhone.lblAssign = lblPhone;
		txtEmail.lblAssign = lblEmail;
		txtZipCode.lblAssign = lblZipCode;
		txtTIN.lblAssign = lblTIN;
		txtSSS.lblAssign = lblSSS;
		txtPhilhealth.lblAssign = lblPhilhealth;
		txtPagibig.lblAssign = lblPagibig;
		txtAdminSignatory.lblAssign = lblAdminSignatory;
		txtAdminTitle.lblAssign = lblAdminTitle;
		txtPayrollPaymasterSignatory.lblAssign = lblPaymasterSignatory;
		txtPayrollPaymasterTitle.lblAssign = lblPayrollPaymasterTitle;
		txtBIRFormSignatory.lblAssign = lblBIRFormSignatory;
		txtBIRFormTitle.lblAssign = lblBIRFormTitle;
		txtNoHour.lblAssign = lblNoHour;
		txtMonthlyMinimumDay.lblAssign = lblMonthlyMinimumDay;
		txtSBEmployerID.lblAssign = lblSBEmployerID;
		txtSBBranchCode.lblAssign = lblSBBranchCode;
		txtSBHeaderCode.lblAssign = lblSBHeader;
		txtSBDetailCode.lblAssign = lblSBDetail;
		txtSSSBranchCode.lblAssign = lblSSSBranchCode;
		txtDoleHeader.lblAssign = lblDoleHeader;
		txtDoleSenderName.lblAssign = lblDoleSenderName;
		txtDoleSenderAddress.lblAssign = lblDoleSenderAddress;
		txtDoleSenderPosition.lblAssign = lblDoleSenderPosition;
		txtDoleSenderNumber.lblAssign = lblDoleSenderNumber;
		txtAdvanceContribution.lblAssign = lblAdvanceAmount;
		ComboBox o = cmbProvince;
		modFunctions.FillGlobalCombo("Province", ref o, "", "", "");
		cmbProvince = o;
		cmbProvince.SelectedValue = 83;
		o = cmbAdjustment;
		modFunctions.FillGlobalCombo("Salary Adjustment Other", ref o, "", "", "");
		cmbAdjustment = o;
		arrRate.Add(chkOO);
		arrRate.Add(chkORD);
		arrRate.Add(chkOSH);
		arrRate.Add(chkORH);
		arrRate.Add(chkOSHRD);
		arrRate.Add(chkORHRD);
		arrRate.Add(chkODH);
		arrRate.Add(chkODHRD);
		arrRate.Add(chkOTO);
		arrRate.Add(chkOTRD);
		arrRate.Add(chkOTSH);
		arrRate.Add(chkOTRH);
		arrRate.Add(chkOTSHRD);
		arrRate.Add(chkOTRHRD);
		arrRate.Add(chkOTDH);
		arrRate.Add(chkOTDHRD);
		arrRate.Add(chkNDO);
		arrRate.Add(chkNDRD);
		arrRate.Add(chkNDSH);
		arrRate.Add(chkNDRH);
		arrRate.Add(chkNDSHRD);
		arrRate.Add(chkNDRHRD);
		arrRate.Add(chkNDDH);
		arrRate.Add(chkNDDHRD);
		arrRate.Add(chkNDOTO);
		arrRate.Add(chkNDOTRD);
		arrRate.Add(chkNDOTSH);
		arrRate.Add(chkNDOTRH);
		arrRate.Add(chkNDOTSHRD);
		arrRate.Add(chkNDOTRHRD);
		arrRate.Add(chkNDOTDH);
		arrRate.Add(chkNDOTDHRD);
		arrRate.Add(chkORHSH);
		arrRate.Add(chkORHSHRD);
		arrRate.Add(chkOTRHSH);
		arrRate.Add(chkOTRHSHRD);
		arrRate.Add(chkNDRHSH);
		arrRate.Add(chkNDRHSHRD);
		arrRate.Add(chkNDOTRHSH);
		arrRate.Add(chkNDOTRHSHRD);
		arrRate.Add(chkMonthORD);
		arrRate.Add(chkMonthOTRD);
		arrRate.Add(chkMonthNDRD);
		arrRate.Add(chkMonthNDOTRD);
		modVariable.strShareOverwriteAccess = "";
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlConnection.Open();
		sqlCommand.Connection = sqlConnection;
		sqlCommand.CommandText = "SELECT * FROM Company_Profile WHERE code = 1";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			lblCodeNumber.Text = Conversions.ToString(sqlDataReader.GetValue(0));
			txtBusinessName.Text = sqlDataReader.GetString(1).Trim();
			txtNatureBusiness.Text = sqlDataReader.GetString(2).Trim();
			txtRODCode.Text = sqlDataReader.GetString(3).Trim();
			txtPhone.Text = sqlDataReader.GetString(4).Trim();
			txtEmail.Text = sqlDataReader.GetString(5).Trim();
			cmbProvince.SelectedValue = RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(6));
			cmbCity.SelectedValue = RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(7));
			txtStreet.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(8)));
			txtZipCode.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(9)));
			txtLastName.Text = sqlDataReader.GetString(10).Trim();
			txtFirstName.Text = sqlDataReader.GetString(11).Trim();
			txtMiddleName.Text = sqlDataReader.GetString(12).Trim();
			txtSuffix.Text = sqlDataReader.GetString(13).Trim();
			object value = sqlDataReader.GetValue(14);
			if (Operators.ConditionalCompareObjectEqual(value, "I", TextCompare: false))
			{
				optIndividual.Checked = true;
			}
			else if (Operators.ConditionalCompareObjectEqual(value, "N", TextCompare: false))
			{
				optCorporation.Checked = true;
			}
			txtTIN.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(15)));
			txtSSS.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(16)));
			txtPhilhealth.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(17)));
			txtPagibig.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(18)));
			txtAdminSignatory.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(19)));
			txtAdminTitle.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(20)));
			txtPayrollPaymasterSignatory.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(21)));
			txtPayrollPaymasterTitle.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(22)));
			txtBIRFormSignatory.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(23)));
			txtBIRFormTitle.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(24)));
			txtPath.Text = sqlDataReader.GetString(25).Trim();
			if (modFileProperty.IsExistFilename(txtPath.Text))
			{
				FileStream fileStream = new FileStream(txtPath.Text, FileMode.Open, FileAccess.Read);
				picProfile.Image = Image.FromStream(fileStream);
				fileStream.Close();
				picDefault.Visible = false;
			}
			else
			{
				picDefault.Visible = true;
			}
		}
		sqlDataReader.Close();
		sqlCommand.CommandText = "SELECT * FROM Company_Policy WHERE code = 1";
		sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			object value2 = sqlDataReader.GetValue(1);
			if (Operators.ConditionalCompareObjectEqual(value2, "R", TextCompare: false))
			{
				optRegular.Checked = true;
			}
			else if (Operators.ConditionalCompareObjectEqual(value2, "I", TextCompare: false))
			{
				optIrregular.Checked = true;
				nudOtherMonth.Value = Conversions.ToDecimal(sqlDataReader.GetValue(2));
				nudOtherDay.Value = Conversions.ToDecimal(sqlDataReader.GetValue(3));
			}
			txtNoHour.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(4)), "#,###.##");
			object value3 = sqlDataReader.GetValue(5);
			if (Operators.ConditionalCompareObjectEqual(value3, "Y", TextCompare: false))
			{
				chkAllowMultipleHoliday.Checked = true;
			}
			else if (Operators.ConditionalCompareObjectEqual(value3, "N", TextCompare: false))
			{
				chkAllowMultipleHoliday.Checked = false;
			}
			object value4 = sqlDataReader.GetValue(6);
			if (Operators.ConditionalCompareObjectEqual(value4, "Y", TextCompare: false))
			{
				chkTardinessUndertime.Checked = true;
			}
			else if (Operators.ConditionalCompareObjectEqual(value4, "N", TextCompare: false))
			{
				chkTardinessUndertime.Checked = false;
			}
			object value5 = sqlDataReader.GetValue(7);
			if (Operators.ConditionalCompareObjectEqual(value5, "Y", TextCompare: false))
			{
				chkUseDefaultAttendance.Checked = true;
			}
			else if (Operators.ConditionalCompareObjectEqual(value5, "N", TextCompare: false))
			{
				chkUseDefaultAttendance.Checked = false;
			}
			object value6 = sqlDataReader.GetValue(8);
			if (Operators.ConditionalCompareObjectEqual(value6, "Y", TextCompare: false))
			{
				chkAllowComputationTax.Checked = true;
			}
			else if (Operators.ConditionalCompareObjectEqual(value6, "N", TextCompare: false))
			{
				chkAllowComputationTax.Checked = false;
			}
			object value7 = sqlDataReader.GetValue(9);
			if (Operators.ConditionalCompareObjectEqual(value7, "Y", TextCompare: false))
			{
				chkShowERContribution.Checked = true;
			}
			else if (Operators.ConditionalCompareObjectEqual(value7, "N", TextCompare: false))
			{
				chkShowERContribution.Checked = false;
			}
			object value8 = sqlDataReader.GetValue(10);
			if (Operators.ConditionalCompareObjectEqual(value8, "Y", TextCompare: false))
			{
				chkShowTakeHomePay.Checked = true;
				cmbAdjustment.Enabled = true;
				cmbAdjustment.SelectedValue = RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(11));
			}
			else if (Operators.ConditionalCompareObjectEqual(value8, "N", TextCompare: false))
			{
				chkShowTakeHomePay.Checked = false;
				cmbAdjustment.Enabled = false;
				cmbAdjustment.SelectedValue = 0;
			}
			object value9 = sqlDataReader.GetValue(12);
			if (Operators.ConditionalCompareObjectEqual(value9, "Y", TextCompare: false))
			{
				chkShowLeavePerDay.Checked = true;
			}
			else if (Operators.ConditionalCompareObjectEqual(value9, "N", TextCompare: false))
			{
				chkShowLeavePerDay.Checked = false;
			}
			object value10 = sqlDataReader.GetValue(13);
			if (Operators.ConditionalCompareObjectEqual(value10, "Y", TextCompare: false))
			{
				chkShowAttendancePerDay.Checked = true;
			}
			else if (Operators.ConditionalCompareObjectEqual(value10, "N", TextCompare: false))
			{
				chkShowAttendancePerDay.Checked = false;
			}
			object value11 = sqlDataReader.GetValue(14);
			if (Operators.ConditionalCompareObjectEqual(value11, "H", TextCompare: false))
			{
				optPayslipHorizontal.Checked = true;
			}
			else if (Operators.ConditionalCompareObjectEqual(value11, "E", TextCompare: false))
			{
				optPayslipExcel.Checked = true;
			}
			else if (Operators.ConditionalCompareObjectEqual(value11, "2", TextCompare: false))
			{
				optPayslipVertical2C.Checked = true;
			}
			else if (Operators.ConditionalCompareObjectEqual(value11, "3", TextCompare: false))
			{
				optPayslipVertical3C.Checked = true;
			}
			object value12 = sqlDataReader.GetValue(15);
			if (Operators.ConditionalCompareObjectEqual(value12, "H", TextCompare: false))
			{
				optPayrollHorizontal.Checked = true;
			}
			else if (Operators.ConditionalCompareObjectEqual(value12, "E", TextCompare: false))
			{
				optPayrollExcel.Checked = true;
			}
			else if (Operators.ConditionalCompareObjectEqual(value12, "V", TextCompare: false))
			{
				optPayrollVertical.Checked = true;
			}
			object value13 = sqlDataReader.GetValue(16);
			if (Operators.ConditionalCompareObjectEqual(value13, "M", TextCompare: false))
			{
				optMonthly.Checked = true;
			}
			else if (Operators.ConditionalCompareObjectEqual(value13, "W", TextCompare: false))
			{
				optWeekly.Checked = true;
			}
			object value14 = sqlDataReader.GetValue(17);
			if (Operators.ConditionalCompareObjectEqual(value14, 1, TextCompare: false))
			{
				cmbStartDayWeek.Text = "Monday";
			}
			else if (Operators.ConditionalCompareObjectEqual(value14, 2, TextCompare: false))
			{
				cmbStartDayWeek.Text = "Tuesday";
			}
			else if (Operators.ConditionalCompareObjectEqual(value14, 3, TextCompare: false))
			{
				cmbStartDayWeek.Text = "Wednesday";
			}
			else if (Operators.ConditionalCompareObjectEqual(value14, 4, TextCompare: false))
			{
				cmbStartDayWeek.Text = "Thursday";
			}
			else if (Operators.ConditionalCompareObjectEqual(value14, 5, TextCompare: false))
			{
				cmbStartDayWeek.Text = "Friday";
			}
			else if (Operators.ConditionalCompareObjectEqual(value14, 6, TextCompare: false))
			{
				cmbStartDayWeek.Text = "Saturday";
			}
			else if (Operators.ConditionalCompareObjectEqual(value14, 7, TextCompare: false))
			{
				cmbStartDayWeek.Text = "Sunday";
			}
			txtMonthlyMinimumDay.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(18)), "#,###");
			object value15 = sqlDataReader.GetValue(19);
			if (Operators.ConditionalCompareObjectEqual(value15, "Y", TextCompare: false))
			{
				chkTripFeature.Checked = true;
			}
			else if (Operators.ConditionalCompareObjectEqual(value15, "N", TextCompare: false))
			{
				chkTripFeature.Checked = false;
			}
			object value16 = sqlDataReader.GetValue(20);
			if (Operators.ConditionalCompareObjectEqual(value16, "Y", TextCompare: false))
			{
				chkBenefitUO.Checked = true;
			}
			else if (Operators.ConditionalCompareObjectEqual(value16, "N", TextCompare: false))
			{
				chkBenefitUO.Checked = false;
			}
			object value17 = sqlDataReader.GetValue(21);
			if (Operators.ConditionalCompareObjectEqual(value17, "Y", TextCompare: false))
			{
				chkHMO.Checked = true;
			}
			else if (Operators.ConditionalCompareObjectEqual(value17, "N", TextCompare: false))
			{
				chkHMO.Checked = false;
			}
			object value18 = sqlDataReader.GetValue(22);
			if (Operators.ConditionalCompareObjectEqual(value18, "Y", TextCompare: false))
			{
				chkLoanBalanceDisplay.Checked = true;
			}
			else if (Operators.ConditionalCompareObjectEqual(value18, "N", TextCompare: false))
			{
				chkLoanBalanceDisplay.Checked = false;
			}
			object value19 = sqlDataReader.GetValue(23);
			if (Operators.ConditionalCompareObjectEqual(value19, "1", TextCompare: false))
			{
				optPayslipNoSeparation.Checked = true;
			}
			else if (Operators.ConditionalCompareObjectEqual(value19, "2", TextCompare: false))
			{
				optPayslipTwoWay.Checked = true;
			}
			else if (Operators.ConditionalCompareObjectEqual(value19, "3", TextCompare: false))
			{
				optPayslipThreeWay.Checked = true;
			}
			object value20 = sqlDataReader.GetValue(24);
			if (Operators.ConditionalCompareObjectEqual(value20, "1", TextCompare: false))
			{
				opt1SourceRate.Checked = true;
			}
			else if (Operators.ConditionalCompareObjectEqual(value20, "2", TextCompare: false))
			{
				opt2SourceRate.Checked = true;
			}
		}
		sqlDataReader.Close();
		sqlCommand.CommandText = "SELECT day_type_code, status FROM Company_Day_Type_Status WHERE code = 1";
		sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			do
			{
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(1))))
				{
					NewLateBinding.LateSetComplex(arrRate[RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0))], null, "Checked", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
				}
				else if (Operators.ConditionalCompareObjectEqual(sqlDataReader.GetValue(1), "Y", TextCompare: false))
				{
					NewLateBinding.LateSetComplex(arrRate[RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0))], null, "Checked", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				}
				else
				{
					NewLateBinding.LateSetComplex(arrRate[RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(0))], null, "Checked", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
				}
			}
			while (sqlDataReader.Read());
		}
		sqlDataReader.Close();
		sqlCommand.CommandText = "SELECT sb_employer_id, sb_branch_code, sb_header_code, sb_detail_code, sss_branch_code FROM Company_Pagibig WHERE code = 1";
		sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			txtSBEmployerID.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0)));
			txtSBBranchCode.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1)));
			txtSBHeaderCode.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2)));
			txtSBDetailCode.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3)));
			txtSSSBranchCode.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4)));
		}
		sqlDataReader.Close();
		sqlCommand.CommandText = "SELECT dole_header, dole_sender_name, dole_sender_address, dole_sender_position, dole_sender_number FROM Company_Report_Display WHERE code = 1";
		sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			txtDoleHeader.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(0)));
			txtDoleSenderName.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(1)));
			txtDoleSenderAddress.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(2)));
			txtDoleSenderPosition.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(3)));
			txtDoleSenderNumber.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(4)));
		}
		sqlDataReader.Close();
		sqlCommand.CommandText = "SELECT advance_contribution, advance_type, first_day, day_week, amount, include_monthly, include_daily, remark_1, remark_2, remark_3, base_1, base_2, base_3, amount_1, amount_2, amount_3 FROM Company_Advance_Contribution WHERE code = 1";
		sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			if (Operators.ConditionalCompareObjectEqual(sqlDataReader.GetValue(0), "N", TextCompare: false))
			{
				optNo.Checked = true;
			}
			object value21 = sqlDataReader.GetValue(1);
			if (Operators.ConditionalCompareObjectEqual(value21, "S", TextCompare: false))
			{
				optYesSemi.Checked = true;
				lblTypeScheduleData.Text = "Semi-Monthly";
				if (optRegular.Checked)
				{
					nudAdvanceContributionDay.Value = Conversions.ToDecimal(sqlDataReader.GetValue(2));
				}
				else
				{
					nudAdvanceContributionDay.Value = Conversions.ToDecimal(sqlDataReader.GetValue(2));
				}
				object value22 = sqlDataReader.GetValue(5);
				if (Operators.ConditionalCompareObjectEqual(value22, "Y", TextCompare: false))
				{
					chkMonthly.Checked = true;
				}
				else if (Operators.ConditionalCompareObjectEqual(value22, "N", TextCompare: false))
				{
					chkMonthly.Checked = false;
				}
				object value23 = sqlDataReader.GetValue(6);
				if (Operators.ConditionalCompareObjectEqual(value23, "Y", TextCompare: false))
				{
					chkDaily.Checked = true;
				}
				else if (Operators.ConditionalCompareObjectEqual(value23, "N", TextCompare: false))
				{
					chkDaily.Checked = false;
				}
			}
			else if (Operators.ConditionalCompareObjectEqual(value21, "W", TextCompare: false))
			{
				optYesWeekly.Checked = true;
				lblTypeScheduleData.Text = "Weekly";
				nudAdvanceContributionDay.Value = Conversions.ToDecimal(sqlDataReader.GetValue(3));
				object value24 = sqlDataReader.GetValue(3);
				if (Operators.ConditionalCompareObjectEqual(value24, 1, TextCompare: false))
				{
					lblDayWeekData.Text = "Monday";
				}
				else if (Operators.ConditionalCompareObjectEqual(value24, 2, TextCompare: false))
				{
					lblDayWeekData.Text = "Tuesday";
				}
				else if (Operators.ConditionalCompareObjectEqual(value24, 3, TextCompare: false))
				{
					lblDayWeekData.Text = "Wednesday";
				}
				else if (Operators.ConditionalCompareObjectEqual(value24, 4, TextCompare: false))
				{
					lblDayWeekData.Text = "Thursday";
				}
				else if (Operators.ConditionalCompareObjectEqual(value24, 5, TextCompare: false))
				{
					lblDayWeekData.Text = "Friday";
				}
				else if (Operators.ConditionalCompareObjectEqual(value24, 6, TextCompare: false))
				{
					lblDayWeekData.Text = "Saturday";
				}
				else if (Operators.ConditionalCompareObjectEqual(value24, 7, TextCompare: false))
				{
					lblDayWeekData.Text = "Sunday";
				}
				object value25 = sqlDataReader.GetValue(5);
				if (Operators.ConditionalCompareObjectEqual(value25, "Y", TextCompare: false))
				{
					chkMonthly.Checked = true;
				}
				else if (Operators.ConditionalCompareObjectEqual(value25, "N", TextCompare: false))
				{
					chkMonthly.Checked = false;
				}
				object value26 = sqlDataReader.GetValue(6);
				if (Operators.ConditionalCompareObjectEqual(value26, "Y", TextCompare: false))
				{
					chkDaily.Checked = true;
				}
				else if (Operators.ConditionalCompareObjectEqual(value26, "N", TextCompare: false))
				{
					chkDaily.Checked = false;
				}
			}
			else if (Operators.ConditionalCompareObjectEqual(value21, "D", TextCompare: false))
			{
				optYesWeeklySpecific.Checked = true;
				lblTypeScheduleData.Text = "Weekly";
				nudAdvanceContributionDay.Value = Conversions.ToDecimal(sqlDataReader.GetValue(3));
				object value27 = sqlDataReader.GetValue(3);
				if (Operators.ConditionalCompareObjectEqual(value27, 1, TextCompare: false))
				{
					lblDayWeekData.Text = "Monday";
				}
				else if (Operators.ConditionalCompareObjectEqual(value27, 2, TextCompare: false))
				{
					lblDayWeekData.Text = "Tuesday";
				}
				else if (Operators.ConditionalCompareObjectEqual(value27, 3, TextCompare: false))
				{
					lblDayWeekData.Text = "Wednesday";
				}
				else if (Operators.ConditionalCompareObjectEqual(value27, 4, TextCompare: false))
				{
					lblDayWeekData.Text = "Thursday";
				}
				else if (Operators.ConditionalCompareObjectEqual(value27, 5, TextCompare: false))
				{
					lblDayWeekData.Text = "Friday";
				}
				else if (Operators.ConditionalCompareObjectEqual(value27, 6, TextCompare: false))
				{
					lblDayWeekData.Text = "Saturday";
				}
				else if (Operators.ConditionalCompareObjectEqual(value27, 7, TextCompare: false))
				{
					lblDayWeekData.Text = "Sunday";
				}
				object value28 = sqlDataReader.GetValue(5);
				if (Operators.ConditionalCompareObjectEqual(value28, "Y", TextCompare: false))
				{
					chkMonthly.Checked = true;
				}
				else if (Operators.ConditionalCompareObjectEqual(value28, "N", TextCompare: false))
				{
					chkMonthly.Checked = false;
				}
				object value29 = sqlDataReader.GetValue(6);
				if (Operators.ConditionalCompareObjectEqual(value29, "Y", TextCompare: false))
				{
					chkDaily.Checked = true;
				}
				else if (Operators.ConditionalCompareObjectEqual(value29, "N", TextCompare: false))
				{
					chkDaily.Checked = false;
				}
				txtRemark1.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(7)));
				txtRemark2.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(8)));
				txtRemark3.Text = Strings.Trim(Conversions.ToString(sqlDataReader.GetValue(9)));
				object value30 = sqlDataReader.GetValue(10);
				if (Operators.ConditionalCompareObjectEqual(value30, "T", TextCompare: false))
				{
					cmbBase1.SelectedIndex = 0;
					txtAdvance1.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(13)), "#,##0.00");
				}
				else if (Operators.ConditionalCompareObjectEqual(value30, "S", TextCompare: false))
				{
					cmbBase1.SelectedIndex = 1;
					txtAdvance1.Clear();
				}
				else if (Operators.ConditionalCompareObjectEqual(value30, "H", TextCompare: false))
				{
					cmbBase1.SelectedIndex = 2;
					txtAdvance1.Clear();
				}
				else if (Operators.ConditionalCompareObjectEqual(value30, "P", TextCompare: false))
				{
					cmbBase1.SelectedIndex = 3;
					txtAdvance1.Clear();
				}
				else if (Operators.ConditionalCompareObjectEqual(value30, "N", TextCompare: false))
				{
					cmbBase1.SelectedIndex = 4;
					txtAdvance1.Clear();
				}
				object value31 = sqlDataReader.GetValue(11);
				if (Operators.ConditionalCompareObjectEqual(value31, "T", TextCompare: false))
				{
					cmbBase2.SelectedIndex = 0;
					txtAdvance2.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(14)), "#,##0.00");
				}
				else if (Operators.ConditionalCompareObjectEqual(value31, "S", TextCompare: false))
				{
					cmbBase2.SelectedIndex = 1;
					txtAdvance2.Clear();
				}
				else if (Operators.ConditionalCompareObjectEqual(value31, "H", TextCompare: false))
				{
					cmbBase2.SelectedIndex = 2;
					txtAdvance2.Clear();
				}
				else if (Operators.ConditionalCompareObjectEqual(value31, "P", TextCompare: false))
				{
					cmbBase2.SelectedIndex = 3;
					txtAdvance2.Clear();
				}
				else if (Operators.ConditionalCompareObjectEqual(value31, "N", TextCompare: false))
				{
					cmbBase2.SelectedIndex = 4;
					txtAdvance2.Clear();
				}
				object value32 = sqlDataReader.GetValue(12);
				if (Operators.ConditionalCompareObjectEqual(value32, "T", TextCompare: false))
				{
					cmbBase3.SelectedIndex = 0;
					txtAdvance3.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(15)), "#,##0.00");
				}
				else if (Operators.ConditionalCompareObjectEqual(value32, "S", TextCompare: false))
				{
					cmbBase3.SelectedIndex = 1;
					txtAdvance3.Clear();
				}
				else if (Operators.ConditionalCompareObjectEqual(value32, "H", TextCompare: false))
				{
					cmbBase3.SelectedIndex = 2;
					txtAdvance3.Clear();
				}
				else if (Operators.ConditionalCompareObjectEqual(value32, "P", TextCompare: false))
				{
					cmbBase3.SelectedIndex = 3;
					txtAdvance3.Clear();
				}
				else if (Operators.ConditionalCompareObjectEqual(value32, "N", TextCompare: false))
				{
					cmbBase3.SelectedIndex = 4;
					txtAdvance3.Clear();
				}
			}
			txtAdvanceContribution.Text = Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(4)), "#,##0.00");
		}
		sqlDataReader.Close();
		sqlConnection.Close();
	}

	private void optRegular_CheckedChanged(object sender, EventArgs e)
	{
		if (optRegular.Checked)
		{
			nudOtherMonth.Enabled = false;
			nudOtherDay.Enabled = false;
		}
	}

	private void optOther_CheckedChanged(object sender, EventArgs e)
	{
		if (optIrregular.Checked)
		{
			nudOtherMonth.Enabled = true;
			nudOtherDay.Enabled = true;
		}
	}

	private void picDefault_DoubleClick(object sender, EventArgs e)
	{
		OpenPictureDialog();
	}

	private void picProfile_DoubleClick(object sender, EventArgs e)
	{
		OpenPictureDialog();
	}

	private void optNo_CheckedChanged(object sender, EventArgs e)
	{
		if (optNo.Checked)
		{
			lblTypeofSchedule.ForeColor = Color.Gray;
			lblFirstDay.ForeColor = Color.Gray;
			lblDayofWeek.ForeColor = Color.Gray;
			lblAdvanceAmount.ForeColor = Color.Gray;
			lblTypeScheduleData.Enabled = false;
			lblFirstDayData.Enabled = false;
			lblDayWeekData.Enabled = false;
			grpInclude.Enabled = false;
			chkMonthly.Checked = false;
			chkDaily.Checked = false;
			txtAdvanceContribution.Enabled = false;
			nudAdvanceContributionDay.Enabled = false;
			pnlWeekDetail.Enabled = false;
		}
	}

	private void optYes_CheckedChanged(object sender, EventArgs e)
	{
		if (optYesSemi.Checked | optYesWeekly.Checked | optYesWeeklySpecific.Checked)
		{
			lblTypeofSchedule.ForeColor = Color.Black;
			lblFirstDay.ForeColor = Color.Black;
			lblDayofWeek.ForeColor = Color.Black;
			lblTypeScheduleData.Enabled = true;
			lblFirstDayData.Enabled = true;
			lblDayWeekData.Enabled = true;
			nudAdvanceContributionDay.Enabled = true;
			grpInclude.Enabled = true;
		}
		if (optYesSemi.Checked)
		{
			lblTypeScheduleData.Text = "Semi-Monthly";
			nudAdvanceContributionDay.Maximum = 28m;
			lblAdvanceAmount.ForeColor = Color.Black;
			txtAdvanceContribution.Enabled = true;
			pnlWeekDetail.Enabled = false;
		}
		else if (optYesWeekly.Checked)
		{
			lblTypeScheduleData.Text = "Weekly";
			nudAdvanceContributionDay.Maximum = 7m;
			lblAdvanceAmount.ForeColor = Color.Black;
			txtAdvanceContribution.Enabled = true;
			pnlWeekDetail.Enabled = false;
		}
		else if (optYesWeeklySpecific.Checked)
		{
			lblTypeScheduleData.Text = "Weekly";
			nudAdvanceContributionDay.Maximum = 7m;
			lblAdvanceAmount.ForeColor = Color.Gray;
			txtAdvanceContribution.Enabled = false;
			pnlWeekDetail.Enabled = true;
		}
	}
}
