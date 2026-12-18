using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Payroll_App.My.Resources;

namespace Payroll_App;

[DesignerGenerated]
public class frmRFDayTypeRateUO : frmAUD
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("txtNDRD")]
	private TextBox _txtNDRD;

	[CompilerGenerated]
	[AccessedThroughProperty("txtORD")]
	private TextBox _txtORD;

	[CompilerGenerated]
	[AccessedThroughProperty("lblRegularHoliday")]
	private Label _lblRegularHoliday;

	[CompilerGenerated]
	[AccessedThroughProperty("txtOTRD")]
	private TextBox _txtOTRD;

	[CompilerGenerated]
	[AccessedThroughProperty("pnlData")]
	private Panel _pnlData;

	[CompilerGenerated]
	[AccessedThroughProperty("dtpDate")]
	private DateTimePicker _dtpDate;

	[CompilerGenerated]
	[AccessedThroughProperty("lblDate")]
	private Label _lblDate;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCodeNumber")]
	private Label _lblCodeNumber;

	[CompilerGenerated]
	[AccessedThroughProperty("lblCode")]
	private Label _lblCode;

	[CompilerGenerated]
	[AccessedThroughProperty("picLock")]
	private PictureBox _picLock;

	[CompilerGenerated]
	[AccessedThroughProperty("lblSpecialHoliday")]
	private Label _lblSpecialHoliday;

	[CompilerGenerated]
	[AccessedThroughProperty("txtOSH")]
	private TextBox _txtOSH;

	[CompilerGenerated]
	[AccessedThroughProperty("txtORH")]
	private TextBox _txtORH;

	[CompilerGenerated]
	[AccessedThroughProperty("lblRestDay")]
	private Label _lblRestDay;

	[CompilerGenerated]
	[AccessedThroughProperty("txtNDOTDHRD")]
	private TextBox _txtNDOTDHRD;

	[CompilerGenerated]
	[AccessedThroughProperty("txtNDOTDH")]
	private TextBox _txtNDOTDH;

	[CompilerGenerated]
	[AccessedThroughProperty("txtNDOTRHRD")]
	private TextBox _txtNDOTRHRD;

	[CompilerGenerated]
	[AccessedThroughProperty("txtNDOTSHRD")]
	private TextBox _txtNDOTSHRD;

	[CompilerGenerated]
	[AccessedThroughProperty("txtNDOTRH")]
	private TextBox _txtNDOTRH;

	[CompilerGenerated]
	[AccessedThroughProperty("txtNDOTSH")]
	private TextBox _txtNDOTSH;

	[CompilerGenerated]
	[AccessedThroughProperty("txtNDOTRD")]
	private TextBox _txtNDOTRD;

	[CompilerGenerated]
	[AccessedThroughProperty("txtOTRH")]
	private TextBox _txtOTRH;

	[CompilerGenerated]
	[AccessedThroughProperty("txtOTSH")]
	private TextBox _txtOTSH;

	[CompilerGenerated]
	[AccessedThroughProperty("txtNDRH")]
	private TextBox _txtNDRH;

	[CompilerGenerated]
	[AccessedThroughProperty("txtNDSH")]
	private TextBox _txtNDSH;

	[CompilerGenerated]
	[AccessedThroughProperty("txtOTDHRD")]
	private TextBox _txtOTDHRD;

	[CompilerGenerated]
	[AccessedThroughProperty("txtOTDH")]
	private TextBox _txtOTDH;

	[CompilerGenerated]
	[AccessedThroughProperty("txtOTRHRD")]
	private TextBox _txtOTRHRD;

	[CompilerGenerated]
	[AccessedThroughProperty("txtOTSHRD")]
	private TextBox _txtOTSHRD;

	[CompilerGenerated]
	[AccessedThroughProperty("txtNDDHRD")]
	private TextBox _txtNDDHRD;

	[CompilerGenerated]
	[AccessedThroughProperty("txtNDDH")]
	private TextBox _txtNDDH;

	[CompilerGenerated]
	[AccessedThroughProperty("txtNDRHRD")]
	private TextBox _txtNDRHRD;

	[CompilerGenerated]
	[AccessedThroughProperty("txtNDSHRD")]
	private TextBox _txtNDSHRD;

	[CompilerGenerated]
	[AccessedThroughProperty("txtODHRD")]
	private TextBox _txtODHRD;

	[CompilerGenerated]
	[AccessedThroughProperty("txtODH")]
	private TextBox _txtODH;

	[CompilerGenerated]
	[AccessedThroughProperty("txtORHRD")]
	private TextBox _txtORHRD;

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
	[AccessedThroughProperty("txtOSHRD")]
	private TextBox _txtOSHRD;

	[CompilerGenerated]
	[AccessedThroughProperty("lblSpecialHolidayRestDay")]
	private Label _lblSpecialHolidayRestDay;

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
	[AccessedThroughProperty("txtNDOTO")]
	private TextBox _txtNDOTO;

	[CompilerGenerated]
	[AccessedThroughProperty("txtNDO")]
	private TextBox _txtNDO;

	[CompilerGenerated]
	[AccessedThroughProperty("txtOO")]
	private TextBox _txtOO;

	[CompilerGenerated]
	[AccessedThroughProperty("txtOTO")]
	private TextBox _txtOTO;

	[CompilerGenerated]
	[AccessedThroughProperty("lblOrdinary")]
	private Label _lblOrdinary;

	[CompilerGenerated]
	[AccessedThroughProperty("lblRate")]
	private Label _lblRate;

	[CompilerGenerated]
	[AccessedThroughProperty("txtNDOTRHSHRD")]
	private TextBox _txtNDOTRHSHRD;

	[CompilerGenerated]
	[AccessedThroughProperty("txtNDOTRHSH")]
	private TextBox _txtNDOTRHSH;

	[CompilerGenerated]
	[AccessedThroughProperty("txtOTRHSHRD")]
	private TextBox _txtOTRHSHRD;

	[CompilerGenerated]
	[AccessedThroughProperty("txtOTRHSH")]
	private TextBox _txtOTRHSH;

	[CompilerGenerated]
	[AccessedThroughProperty("txtNDRHSHRD")]
	private TextBox _txtNDRHSHRD;

	[CompilerGenerated]
	[AccessedThroughProperty("txtNDRHSH")]
	private TextBox _txtNDRHSH;

	[CompilerGenerated]
	[AccessedThroughProperty("txtORHSHRD")]
	private TextBox _txtORHSHRD;

	[CompilerGenerated]
	[AccessedThroughProperty("txtORHSH")]
	private TextBox _txtORHSH;

	[CompilerGenerated]
	[AccessedThroughProperty("lblRegularandSpecialRestDay")]
	private Label _lblRegularandSpecialRestDay;

	[CompilerGenerated]
	[AccessedThroughProperty("lblRegularandSpecialHoliday")]
	private Label _lblRegularandSpecialHoliday;

	[CompilerGenerated]
	[AccessedThroughProperty("txtMonthNDOTRD")]
	private TextBox _txtMonthNDOTRD;

	[CompilerGenerated]
	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[CompilerGenerated]
	[AccessedThroughProperty("txtMonthNDRD")]
	private TextBox _txtMonthNDRD;

	[CompilerGenerated]
	[AccessedThroughProperty("txtMonthRD")]
	private TextBox _txtMonthRD;

	[CompilerGenerated]
	[AccessedThroughProperty("txtMonthOTRD")]
	private TextBox _txtMonthOTRD;

	[CompilerGenerated]
	[AccessedThroughProperty("lblMonthlyRate")]
	private Label _lblMonthlyRate;

	private Collection arrRate;

	private bool blnPass;

	internal virtual TextBox txtNDRD
	{
		[CompilerGenerated]
		get
		{
			return _txtNDRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNDRD = value;
		}
	}

	internal virtual TextBox txtORD
	{
		[CompilerGenerated]
		get
		{
			return _txtORD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtORD = value;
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

	internal virtual TextBox txtOTRD
	{
		[CompilerGenerated]
		get
		{
			return _txtOTRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtOTRD = value;
		}
	}

	internal virtual Panel pnlData
	{
		[CompilerGenerated]
		get
		{
			return _pnlData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlData = value;
		}
	}

	internal virtual DateTimePicker dtpDate
	{
		[CompilerGenerated]
		get
		{
			return _dtpDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_dtpDate = value;
		}
	}

	internal virtual Label lblDate
	{
		[CompilerGenerated]
		get
		{
			return _lblDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDate = value;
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

	internal virtual PictureBox picLock
	{
		[CompilerGenerated]
		get
		{
			return _picLock;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_picLock = value;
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

	internal virtual TextBox txtOSH
	{
		[CompilerGenerated]
		get
		{
			return _txtOSH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtOSH = value;
		}
	}

	internal virtual TextBox txtORH
	{
		[CompilerGenerated]
		get
		{
			return _txtORH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtORH = value;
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

	internal virtual TextBox txtNDOTDHRD
	{
		[CompilerGenerated]
		get
		{
			return _txtNDOTDHRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNDOTDHRD = value;
		}
	}

	internal virtual TextBox txtNDOTDH
	{
		[CompilerGenerated]
		get
		{
			return _txtNDOTDH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNDOTDH = value;
		}
	}

	internal virtual TextBox txtNDOTRHRD
	{
		[CompilerGenerated]
		get
		{
			return _txtNDOTRHRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNDOTRHRD = value;
		}
	}

	internal virtual TextBox txtNDOTSHRD
	{
		[CompilerGenerated]
		get
		{
			return _txtNDOTSHRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNDOTSHRD = value;
		}
	}

	internal virtual TextBox txtNDOTRH
	{
		[CompilerGenerated]
		get
		{
			return _txtNDOTRH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNDOTRH = value;
		}
	}

	internal virtual TextBox txtNDOTSH
	{
		[CompilerGenerated]
		get
		{
			return _txtNDOTSH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNDOTSH = value;
		}
	}

	internal virtual TextBox txtNDOTRD
	{
		[CompilerGenerated]
		get
		{
			return _txtNDOTRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNDOTRD = value;
		}
	}

	internal virtual TextBox txtOTRH
	{
		[CompilerGenerated]
		get
		{
			return _txtOTRH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtOTRH = value;
		}
	}

	internal virtual TextBox txtOTSH
	{
		[CompilerGenerated]
		get
		{
			return _txtOTSH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtOTSH = value;
		}
	}

	internal virtual TextBox txtNDRH
	{
		[CompilerGenerated]
		get
		{
			return _txtNDRH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNDRH = value;
		}
	}

	internal virtual TextBox txtNDSH
	{
		[CompilerGenerated]
		get
		{
			return _txtNDSH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNDSH = value;
		}
	}

	internal virtual TextBox txtOTDHRD
	{
		[CompilerGenerated]
		get
		{
			return _txtOTDHRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtOTDHRD = value;
		}
	}

	internal virtual TextBox txtOTDH
	{
		[CompilerGenerated]
		get
		{
			return _txtOTDH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtOTDH = value;
		}
	}

	internal virtual TextBox txtOTRHRD
	{
		[CompilerGenerated]
		get
		{
			return _txtOTRHRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtOTRHRD = value;
		}
	}

	internal virtual TextBox txtOTSHRD
	{
		[CompilerGenerated]
		get
		{
			return _txtOTSHRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtOTSHRD = value;
		}
	}

	internal virtual TextBox txtNDDHRD
	{
		[CompilerGenerated]
		get
		{
			return _txtNDDHRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNDDHRD = value;
		}
	}

	internal virtual TextBox txtNDDH
	{
		[CompilerGenerated]
		get
		{
			return _txtNDDH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNDDH = value;
		}
	}

	internal virtual TextBox txtNDRHRD
	{
		[CompilerGenerated]
		get
		{
			return _txtNDRHRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNDRHRD = value;
		}
	}

	internal virtual TextBox txtNDSHRD
	{
		[CompilerGenerated]
		get
		{
			return _txtNDSHRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNDSHRD = value;
		}
	}

	internal virtual TextBox txtODHRD
	{
		[CompilerGenerated]
		get
		{
			return _txtODHRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtODHRD = value;
		}
	}

	internal virtual TextBox txtODH
	{
		[CompilerGenerated]
		get
		{
			return _txtODH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtODH = value;
		}
	}

	internal virtual TextBox txtORHRD
	{
		[CompilerGenerated]
		get
		{
			return _txtORHRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtORHRD = value;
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

	internal virtual TextBox txtOSHRD
	{
		[CompilerGenerated]
		get
		{
			return _txtOSHRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtOSHRD = value;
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

	internal virtual TextBox txtNDOTO
	{
		[CompilerGenerated]
		get
		{
			return _txtNDOTO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNDOTO = value;
		}
	}

	internal virtual TextBox txtNDO
	{
		[CompilerGenerated]
		get
		{
			return _txtNDO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNDO = value;
		}
	}

	internal virtual TextBox txtOO
	{
		[CompilerGenerated]
		get
		{
			return _txtOO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtOO = value;
		}
	}

	internal virtual TextBox txtOTO
	{
		[CompilerGenerated]
		get
		{
			return _txtOTO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtOTO = value;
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

	internal virtual Label lblRate
	{
		[CompilerGenerated]
		get
		{
			return _lblRate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblRate = value;
		}
	}

	internal virtual TextBox txtNDOTRHSHRD
	{
		[CompilerGenerated]
		get
		{
			return _txtNDOTRHSHRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNDOTRHSHRD = value;
		}
	}

	internal virtual TextBox txtNDOTRHSH
	{
		[CompilerGenerated]
		get
		{
			return _txtNDOTRHSH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNDOTRHSH = value;
		}
	}

	internal virtual TextBox txtOTRHSHRD
	{
		[CompilerGenerated]
		get
		{
			return _txtOTRHSHRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtOTRHSHRD = value;
		}
	}

	internal virtual TextBox txtOTRHSH
	{
		[CompilerGenerated]
		get
		{
			return _txtOTRHSH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtOTRHSH = value;
		}
	}

	internal virtual TextBox txtNDRHSHRD
	{
		[CompilerGenerated]
		get
		{
			return _txtNDRHSHRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNDRHSHRD = value;
		}
	}

	internal virtual TextBox txtNDRHSH
	{
		[CompilerGenerated]
		get
		{
			return _txtNDRHSH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNDRHSH = value;
		}
	}

	internal virtual TextBox txtORHSHRD
	{
		[CompilerGenerated]
		get
		{
			return _txtORHSHRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtORHSHRD = value;
		}
	}

	internal virtual TextBox txtORHSH
	{
		[CompilerGenerated]
		get
		{
			return _txtORHSH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtORHSH = value;
		}
	}

	internal virtual Label lblRegularandSpecialRestDay
	{
		[CompilerGenerated]
		get
		{
			return _lblRegularandSpecialRestDay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblRegularandSpecialRestDay = value;
		}
	}

	internal virtual Label lblRegularandSpecialHoliday
	{
		[CompilerGenerated]
		get
		{
			return _lblRegularandSpecialHoliday;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblRegularandSpecialHoliday = value;
		}
	}

	internal virtual TextBox txtMonthNDOTRD
	{
		[CompilerGenerated]
		get
		{
			return _txtMonthNDOTRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtMonthNDOTRD = value;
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

	internal virtual TextBox txtMonthNDRD
	{
		[CompilerGenerated]
		get
		{
			return _txtMonthNDRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtMonthNDRD = value;
		}
	}

	internal virtual TextBox txtMonthRD
	{
		[CompilerGenerated]
		get
		{
			return _txtMonthRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtMonthRD = value;
		}
	}

	internal virtual TextBox txtMonthOTRD
	{
		[CompilerGenerated]
		get
		{
			return _txtMonthOTRD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtMonthOTRD = value;
		}
	}

	internal virtual Label lblMonthlyRate
	{
		[CompilerGenerated]
		get
		{
			return _lblMonthlyRate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblMonthlyRate = value;
		}
	}

	public frmRFDayTypeRateUO()
	{
		Load += frmRFOvertimeRate_Load;
		Activated += frmRFTablePagibig_Activated;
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
		this._txtNDRD = new System.Windows.Forms.TextBox();
		this._txtORD = new System.Windows.Forms.TextBox();
		this._lblRegularHoliday = new System.Windows.Forms.Label();
		this._txtOTRD = new System.Windows.Forms.TextBox();
		this._pnlData = new System.Windows.Forms.Panel();
		this._txtMonthNDOTRD = new System.Windows.Forms.TextBox();
		this._Label1 = new System.Windows.Forms.Label();
		this._txtMonthNDRD = new System.Windows.Forms.TextBox();
		this._txtMonthRD = new System.Windows.Forms.TextBox();
		this._txtMonthOTRD = new System.Windows.Forms.TextBox();
		this._lblMonthlyRate = new System.Windows.Forms.Label();
		this._txtNDOTRHSHRD = new System.Windows.Forms.TextBox();
		this._txtNDOTRHSH = new System.Windows.Forms.TextBox();
		this._txtOTRHSHRD = new System.Windows.Forms.TextBox();
		this._txtOTRHSH = new System.Windows.Forms.TextBox();
		this._txtNDRHSHRD = new System.Windows.Forms.TextBox();
		this._txtNDRHSH = new System.Windows.Forms.TextBox();
		this._txtORHSHRD = new System.Windows.Forms.TextBox();
		this._txtORHSH = new System.Windows.Forms.TextBox();
		this._lblRegularandSpecialRestDay = new System.Windows.Forms.Label();
		this._lblRegularandSpecialHoliday = new System.Windows.Forms.Label();
		this._lblRate = new System.Windows.Forms.Label();
		this._lblOrdinary = new System.Windows.Forms.Label();
		this._txtNDOTO = new System.Windows.Forms.TextBox();
		this._txtNDO = new System.Windows.Forms.TextBox();
		this._txtOO = new System.Windows.Forms.TextBox();
		this._txtOTO = new System.Windows.Forms.TextBox();
		this._lblO = new System.Windows.Forms.Label();
		this._lblNightDifferentialOvertime = new System.Windows.Forms.Label();
		this._lblNightDifferential = new System.Windows.Forms.Label();
		this._lblOvertime = new System.Windows.Forms.Label();
		this._txtNDOTDHRD = new System.Windows.Forms.TextBox();
		this._txtNDOTDH = new System.Windows.Forms.TextBox();
		this._txtNDOTRHRD = new System.Windows.Forms.TextBox();
		this._txtNDOTSHRD = new System.Windows.Forms.TextBox();
		this._txtNDOTRH = new System.Windows.Forms.TextBox();
		this._txtNDOTSH = new System.Windows.Forms.TextBox();
		this._txtNDOTRD = new System.Windows.Forms.TextBox();
		this._txtOTRH = new System.Windows.Forms.TextBox();
		this._txtOTSH = new System.Windows.Forms.TextBox();
		this._txtNDRH = new System.Windows.Forms.TextBox();
		this._txtNDSH = new System.Windows.Forms.TextBox();
		this._txtOTDHRD = new System.Windows.Forms.TextBox();
		this._txtOTDH = new System.Windows.Forms.TextBox();
		this._txtOTRHRD = new System.Windows.Forms.TextBox();
		this._txtOTSHRD = new System.Windows.Forms.TextBox();
		this._txtNDDHRD = new System.Windows.Forms.TextBox();
		this._txtNDDH = new System.Windows.Forms.TextBox();
		this._txtNDRHRD = new System.Windows.Forms.TextBox();
		this._txtNDSHRD = new System.Windows.Forms.TextBox();
		this._txtODHRD = new System.Windows.Forms.TextBox();
		this._txtODH = new System.Windows.Forms.TextBox();
		this._txtORHRD = new System.Windows.Forms.TextBox();
		this._lblDoubleHolidayRestDay = new System.Windows.Forms.Label();
		this._lblDoubleHoliday = new System.Windows.Forms.Label();
		this._lblRegularHolidayRestDay = new System.Windows.Forms.Label();
		this._txtOSHRD = new System.Windows.Forms.TextBox();
		this._lblSpecialHolidayRestDay = new System.Windows.Forms.Label();
		this._txtOSH = new System.Windows.Forms.TextBox();
		this._txtORH = new System.Windows.Forms.TextBox();
		this._lblRestDay = new System.Windows.Forms.Label();
		this._lblSpecialHoliday = new System.Windows.Forms.Label();
		this._lblDate = new System.Windows.Forms.Label();
		this._dtpDate = new System.Windows.Forms.DateTimePicker();
		this._lblCodeNumber = new System.Windows.Forms.Label();
		this._lblCode = new System.Windows.Forms.Label();
		this._picLock = new System.Windows.Forms.PictureBox();
		this._pnlData.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._picLock).BeginInit();
		base.SuspendLayout();
		this.btnAdd.FlatAppearance.BorderSize = 0;
		this.btnAdd.Location = new System.Drawing.Point(324, 573);
		this.btnAdd.TabIndex = 1;
		this.btnUpdate.FlatAppearance.BorderSize = 0;
		this.btnUpdate.Location = new System.Drawing.Point(324, 573);
		this.btnUpdate.TabIndex = 2;
		this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(403, 12);
		this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(373, 12);
		this.btnTitle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.btnTitle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
		this.btnTitle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
		this.btnTitle.Font = new System.Drawing.Font("Century Gothic", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnTitle.Size = new System.Drawing.Size(355, 25);
		this.btnTitle.Text = "REFERENCE - DAY TYPE RATE UO";
		this.btnDelete.FlatAppearance.BorderSize = 0;
		this.btnDelete.Location = new System.Drawing.Point(34, 573);
		this.btnDelete.TabIndex = 3;
		this.btnF2.FlatAppearance.BorderSize = 0;
		this.btnF2.Location = new System.Drawing.Point(291, 13);
		this.btnF5.FlatAppearance.BorderSize = 0;
		this.btnF5.Location = new System.Drawing.Point(198, 13);
		this._txtNDRD.BackColor = System.Drawing.Color.White;
		this._txtNDRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtNDRD.ForeColor = System.Drawing.Color.Black;
		this._txtNDRD.Location = new System.Drawing.Point(263, 142);
		this._txtNDRD.MaxLength = 5;
		this._txtNDRD.Name = "txtNDRD";
		this._txtNDRD.Size = new System.Drawing.Size(40, 23);
		this._txtNDRD.TabIndex = 22;
		this._txtNDRD.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtORD.BackColor = System.Drawing.Color.White;
		this._txtORD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtORD.ForeColor = System.Drawing.Color.Black;
		this._txtORD.Location = new System.Drawing.Point(171, 142);
		this._txtORD.MaxLength = 5;
		this._txtORD.Name = "txtORD";
		this._txtORD.Size = new System.Drawing.Size(40, 23);
		this._txtORD.TabIndex = 2;
		this._txtORD.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblRegularHoliday.AutoSize = true;
		this._lblRegularHoliday.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblRegularHoliday.Location = new System.Drawing.Point(16, 207);
		this._lblRegularHoliday.Name = "lblRegularHoliday";
		this._lblRegularHoliday.Size = new System.Drawing.Size(91, 15);
		this._lblRegularHoliday.TabIndex = 79;
		this._lblRegularHoliday.Text = "Regular Holiday";
		this._txtOTRD.BackColor = System.Drawing.Color.White;
		this._txtOTRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtOTRD.ForeColor = System.Drawing.Color.Black;
		this._txtOTRD.Location = new System.Drawing.Point(217, 142);
		this._txtOTRD.MaxLength = 5;
		this._txtOTRD.Name = "txtOTRD";
		this._txtOTRD.Size = new System.Drawing.Size(40, 23);
		this._txtOTRD.TabIndex = 12;
		this._txtOTRD.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlData.Controls.Add(this._txtMonthNDOTRD);
		this._pnlData.Controls.Add(this._Label1);
		this._pnlData.Controls.Add(this._txtMonthNDRD);
		this._pnlData.Controls.Add(this._txtMonthRD);
		this._pnlData.Controls.Add(this._txtMonthOTRD);
		this._pnlData.Controls.Add(this._lblMonthlyRate);
		this._pnlData.Controls.Add(this._txtNDOTRHSHRD);
		this._pnlData.Controls.Add(this._txtNDOTRHSH);
		this._pnlData.Controls.Add(this._txtOTRHSHRD);
		this._pnlData.Controls.Add(this._txtOTRHSH);
		this._pnlData.Controls.Add(this._txtNDRHSHRD);
		this._pnlData.Controls.Add(this._txtNDRHSH);
		this._pnlData.Controls.Add(this._txtORHSHRD);
		this._pnlData.Controls.Add(this._txtORHSH);
		this._pnlData.Controls.Add(this._lblRegularandSpecialRestDay);
		this._pnlData.Controls.Add(this._lblRegularandSpecialHoliday);
		this._pnlData.Controls.Add(this._lblRate);
		this._pnlData.Controls.Add(this._lblOrdinary);
		this._pnlData.Controls.Add(this._txtNDOTO);
		this._pnlData.Controls.Add(this._txtNDO);
		this._pnlData.Controls.Add(this._txtOO);
		this._pnlData.Controls.Add(this._txtOTO);
		this._pnlData.Controls.Add(this._lblO);
		this._pnlData.Controls.Add(this._lblNightDifferentialOvertime);
		this._pnlData.Controls.Add(this._lblNightDifferential);
		this._pnlData.Controls.Add(this._lblOvertime);
		this._pnlData.Controls.Add(this._txtNDOTDHRD);
		this._pnlData.Controls.Add(this._txtNDOTDH);
		this._pnlData.Controls.Add(this._txtNDOTRHRD);
		this._pnlData.Controls.Add(this._txtNDOTSHRD);
		this._pnlData.Controls.Add(this._txtNDOTRH);
		this._pnlData.Controls.Add(this._txtNDOTSH);
		this._pnlData.Controls.Add(this._txtNDOTRD);
		this._pnlData.Controls.Add(this._txtOTRH);
		this._pnlData.Controls.Add(this._txtOTSH);
		this._pnlData.Controls.Add(this._txtNDRH);
		this._pnlData.Controls.Add(this._txtNDSH);
		this._pnlData.Controls.Add(this._txtOTDHRD);
		this._pnlData.Controls.Add(this._txtOTDH);
		this._pnlData.Controls.Add(this._txtOTRHRD);
		this._pnlData.Controls.Add(this._txtOTSHRD);
		this._pnlData.Controls.Add(this._txtNDDHRD);
		this._pnlData.Controls.Add(this._txtNDDH);
		this._pnlData.Controls.Add(this._txtNDRHRD);
		this._pnlData.Controls.Add(this._txtNDSHRD);
		this._pnlData.Controls.Add(this._txtODHRD);
		this._pnlData.Controls.Add(this._txtODH);
		this._pnlData.Controls.Add(this._txtORHRD);
		this._pnlData.Controls.Add(this._lblDoubleHolidayRestDay);
		this._pnlData.Controls.Add(this._lblDoubleHoliday);
		this._pnlData.Controls.Add(this._lblRegularHolidayRestDay);
		this._pnlData.Controls.Add(this._txtOSHRD);
		this._pnlData.Controls.Add(this._lblSpecialHolidayRestDay);
		this._pnlData.Controls.Add(this._txtOSH);
		this._pnlData.Controls.Add(this._txtORH);
		this._pnlData.Controls.Add(this._lblRestDay);
		this._pnlData.Controls.Add(this._lblSpecialHoliday);
		this._pnlData.Controls.Add(this._lblDate);
		this._pnlData.Controls.Add(this._dtpDate);
		this._pnlData.Controls.Add(this._txtNDRD);
		this._pnlData.Controls.Add(this._lblRegularHoliday);
		this._pnlData.Controls.Add(this._txtORD);
		this._pnlData.Controls.Add(this._txtOTRD);
		this._pnlData.Controls.Add(this._lblCodeNumber);
		this._pnlData.Controls.Add(this._lblCode);
		this._pnlData.Location = new System.Drawing.Point(34, 85);
		this._pnlData.Name = "pnlData";
		this._pnlData.Size = new System.Drawing.Size(370, 482);
		this._pnlData.TabIndex = 0;
		this._txtMonthNDOTRD.BackColor = System.Drawing.Color.White;
		this._txtMonthNDOTRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtMonthNDOTRD.ForeColor = System.Drawing.Color.Black;
		this._txtMonthNDOTRD.Location = new System.Drawing.Point(309, 445);
		this._txtMonthNDOTRD.MaxLength = 5;
		this._txtMonthNDOTRD.Name = "txtMonthNDOTRD";
		this._txtMonthNDOTRD.Size = new System.Drawing.Size(40, 23);
		this._txtMonthNDOTRD.TabIndex = 141;
		this._txtMonthNDOTRD.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._Label1.AutoSize = true;
		this._Label1.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._Label1.Location = new System.Drawing.Point(16, 446);
		this._Label1.Name = "Label1";
		this._Label1.Size = new System.Drawing.Size(54, 15);
		this._Label1.TabIndex = 142;
		this._Label1.Text = "Rest Day";
		this._txtMonthNDRD.BackColor = System.Drawing.Color.White;
		this._txtMonthNDRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtMonthNDRD.ForeColor = System.Drawing.Color.Black;
		this._txtMonthNDRD.Location = new System.Drawing.Point(263, 445);
		this._txtMonthNDRD.MaxLength = 5;
		this._txtMonthNDRD.Name = "txtMonthNDRD";
		this._txtMonthNDRD.Size = new System.Drawing.Size(40, 23);
		this._txtMonthNDRD.TabIndex = 140;
		this._txtMonthNDRD.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtMonthRD.BackColor = System.Drawing.Color.White;
		this._txtMonthRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtMonthRD.ForeColor = System.Drawing.Color.Black;
		this._txtMonthRD.Location = new System.Drawing.Point(171, 445);
		this._txtMonthRD.MaxLength = 5;
		this._txtMonthRD.Name = "txtMonthRD";
		this._txtMonthRD.Size = new System.Drawing.Size(40, 23);
		this._txtMonthRD.TabIndex = 138;
		this._txtMonthRD.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtMonthOTRD.BackColor = System.Drawing.Color.White;
		this._txtMonthOTRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtMonthOTRD.ForeColor = System.Drawing.Color.Black;
		this._txtMonthOTRD.Location = new System.Drawing.Point(217, 445);
		this._txtMonthOTRD.MaxLength = 5;
		this._txtMonthOTRD.Name = "txtMonthOTRD";
		this._txtMonthOTRD.Size = new System.Drawing.Size(40, 23);
		this._txtMonthOTRD.TabIndex = 139;
		this._txtMonthOTRD.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblMonthlyRate.BackColor = System.Drawing.Color.Transparent;
		this._lblMonthlyRate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblMonthlyRate.Location = new System.Drawing.Point(171, 426);
		this._lblMonthlyRate.Name = "lblMonthlyRate";
		this._lblMonthlyRate.Size = new System.Drawing.Size(178, 16);
		this._lblMonthlyRate.TabIndex = 137;
		this._lblMonthlyRate.Text = "MONTHLY RATE";
		this._lblMonthlyRate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._txtNDOTRHSHRD.BackColor = System.Drawing.Color.White;
		this._txtNDOTRHSHRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtNDOTRHSHRD.ForeColor = System.Drawing.Color.Black;
		this._txtNDOTRHSHRD.Location = new System.Drawing.Point(309, 398);
		this._txtNDOTRHSHRD.MaxLength = 5;
		this._txtNDOTRHSHRD.Name = "txtNDOTRHSHRD";
		this._txtNDOTRHSHRD.Size = new System.Drawing.Size(40, 23);
		this._txtNDOTRHSHRD.TabIndex = 40;
		this._txtNDOTRHSHRD.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtNDOTRHSH.BackColor = System.Drawing.Color.White;
		this._txtNDOTRHSH.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtNDOTRHSH.ForeColor = System.Drawing.Color.Black;
		this._txtNDOTRHSH.Location = new System.Drawing.Point(309, 366);
		this._txtNDOTRHSH.MaxLength = 5;
		this._txtNDOTRHSH.Name = "txtNDOTRHSH";
		this._txtNDOTRHSH.Size = new System.Drawing.Size(40, 23);
		this._txtNDOTRHSH.TabIndex = 39;
		this._txtNDOTRHSH.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtOTRHSHRD.BackColor = System.Drawing.Color.White;
		this._txtOTRHSHRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtOTRHSHRD.ForeColor = System.Drawing.Color.Black;
		this._txtOTRHSHRD.Location = new System.Drawing.Point(217, 398);
		this._txtOTRHSHRD.MaxLength = 5;
		this._txtOTRHSHRD.Name = "txtOTRHSHRD";
		this._txtOTRHSHRD.Size = new System.Drawing.Size(40, 23);
		this._txtOTRHSHRD.TabIndex = 20;
		this._txtOTRHSHRD.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtOTRHSH.BackColor = System.Drawing.Color.White;
		this._txtOTRHSH.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtOTRHSH.ForeColor = System.Drawing.Color.Black;
		this._txtOTRHSH.Location = new System.Drawing.Point(217, 366);
		this._txtOTRHSH.MaxLength = 5;
		this._txtOTRHSH.Name = "txtOTRHSH";
		this._txtOTRHSH.Size = new System.Drawing.Size(40, 23);
		this._txtOTRHSH.TabIndex = 19;
		this._txtOTRHSH.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtNDRHSHRD.BackColor = System.Drawing.Color.White;
		this._txtNDRHSHRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtNDRHSHRD.ForeColor = System.Drawing.Color.Black;
		this._txtNDRHSHRD.Location = new System.Drawing.Point(263, 398);
		this._txtNDRHSHRD.MaxLength = 5;
		this._txtNDRHSHRD.Name = "txtNDRHSHRD";
		this._txtNDRHSHRD.Size = new System.Drawing.Size(40, 23);
		this._txtNDRHSHRD.TabIndex = 30;
		this._txtNDRHSHRD.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtNDRHSH.BackColor = System.Drawing.Color.White;
		this._txtNDRHSH.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtNDRHSH.ForeColor = System.Drawing.Color.Black;
		this._txtNDRHSH.Location = new System.Drawing.Point(263, 366);
		this._txtNDRHSH.MaxLength = 5;
		this._txtNDRHSH.Name = "txtNDRHSH";
		this._txtNDRHSH.Size = new System.Drawing.Size(40, 23);
		this._txtNDRHSH.TabIndex = 29;
		this._txtNDRHSH.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtORHSHRD.BackColor = System.Drawing.Color.White;
		this._txtORHSHRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtORHSHRD.ForeColor = System.Drawing.Color.Black;
		this._txtORHSHRD.Location = new System.Drawing.Point(171, 398);
		this._txtORHSHRD.MaxLength = 5;
		this._txtORHSHRD.Name = "txtORHSHRD";
		this._txtORHSHRD.Size = new System.Drawing.Size(40, 23);
		this._txtORHSHRD.TabIndex = 10;
		this._txtORHSHRD.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtORHSH.BackColor = System.Drawing.Color.White;
		this._txtORHSH.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtORHSH.ForeColor = System.Drawing.Color.Black;
		this._txtORHSH.Location = new System.Drawing.Point(171, 366);
		this._txtORHSH.MaxLength = 5;
		this._txtORHSH.Name = "txtORHSH";
		this._txtORHSH.Size = new System.Drawing.Size(40, 23);
		this._txtORHSH.TabIndex = 9;
		this._txtORHSH.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblRegularandSpecialRestDay.AutoSize = true;
		this._lblRegularandSpecialRestDay.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblRegularandSpecialRestDay.Location = new System.Drawing.Point(16, 399);
		this._lblRegularandSpecialRestDay.Name = "lblRegularandSpecialRestDay";
		this._lblRegularandSpecialRestDay.Size = new System.Drawing.Size(150, 15);
		this._lblRegularandSpecialRestDay.TabIndex = 136;
		this._lblRegularandSpecialRestDay.Text = "Regular && Special Rest Day";
		this._lblRegularandSpecialHoliday.AutoSize = true;
		this._lblRegularandSpecialHoliday.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblRegularandSpecialHoliday.Location = new System.Drawing.Point(16, 367);
		this._lblRegularandSpecialHoliday.Name = "lblRegularandSpecialHoliday";
		this._lblRegularandSpecialHoliday.Size = new System.Drawing.Size(143, 15);
		this._lblRegularandSpecialHoliday.TabIndex = 135;
		this._lblRegularandSpecialHoliday.Text = "Regular && Special Holiday";
		this._lblRate.BackColor = System.Drawing.Color.Transparent;
		this._lblRate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblRate.Location = new System.Drawing.Point(168, 75);
		this._lblRate.Name = "lblRate";
		this._lblRate.Size = new System.Drawing.Size(181, 16);
		this._lblRate.TabIndex = 126;
		this._lblRate.Text = "RATE";
		this._lblRate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblOrdinary.AutoSize = true;
		this._lblOrdinary.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblOrdinary.Location = new System.Drawing.Point(16, 111);
		this._lblOrdinary.Name = "lblOrdinary";
		this._lblOrdinary.Size = new System.Drawing.Size(78, 15);
		this._lblOrdinary.TabIndex = 125;
		this._lblOrdinary.Text = "Ordinary Day";
		this._txtNDOTO.BackColor = System.Drawing.Color.White;
		this._txtNDOTO.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtNDOTO.ForeColor = System.Drawing.Color.Black;
		this._txtNDOTO.Location = new System.Drawing.Point(309, 110);
		this._txtNDOTO.MaxLength = 5;
		this._txtNDOTO.Name = "txtNDOTO";
		this._txtNDOTO.Size = new System.Drawing.Size(40, 23);
		this._txtNDOTO.TabIndex = 31;
		this._txtNDOTO.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtNDO.BackColor = System.Drawing.Color.White;
		this._txtNDO.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtNDO.ForeColor = System.Drawing.Color.Black;
		this._txtNDO.Location = new System.Drawing.Point(263, 110);
		this._txtNDO.MaxLength = 5;
		this._txtNDO.Name = "txtNDO";
		this._txtNDO.Size = new System.Drawing.Size(40, 23);
		this._txtNDO.TabIndex = 21;
		this._txtNDO.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtOO.BackColor = System.Drawing.Color.White;
		this._txtOO.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtOO.ForeColor = System.Drawing.Color.Black;
		this._txtOO.Location = new System.Drawing.Point(171, 110);
		this._txtOO.MaxLength = 5;
		this._txtOO.Name = "txtOO";
		this._txtOO.Size = new System.Drawing.Size(40, 23);
		this._txtOO.TabIndex = 1;
		this._txtOO.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtOTO.BackColor = System.Drawing.Color.White;
		this._txtOTO.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtOTO.ForeColor = System.Drawing.Color.Black;
		this._txtOTO.Location = new System.Drawing.Point(217, 110);
		this._txtOTO.MaxLength = 5;
		this._txtOTO.Name = "txtOTO";
		this._txtOTO.Size = new System.Drawing.Size(40, 23);
		this._txtOTO.TabIndex = 11;
		this._txtOTO.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblO.BackColor = System.Drawing.Color.Transparent;
		this._lblO.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblO.Location = new System.Drawing.Point(171, 91);
		this._lblO.Name = "lblO";
		this._lblO.Size = new System.Drawing.Size(40, 16);
		this._lblO.TabIndex = 120;
		this._lblO.Text = "O";
		this._lblO.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblNightDifferentialOvertime.BackColor = System.Drawing.Color.Transparent;
		this._lblNightDifferentialOvertime.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNightDifferentialOvertime.Location = new System.Drawing.Point(309, 91);
		this._lblNightDifferentialOvertime.Name = "lblNightDifferentialOvertime";
		this._lblNightDifferentialOvertime.Size = new System.Drawing.Size(40, 16);
		this._lblNightDifferentialOvertime.TabIndex = 119;
		this._lblNightDifferentialOvertime.Text = "NDOT";
		this._lblNightDifferentialOvertime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblNightDifferential.BackColor = System.Drawing.Color.Transparent;
		this._lblNightDifferential.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblNightDifferential.Location = new System.Drawing.Point(263, 91);
		this._lblNightDifferential.Name = "lblNightDifferential";
		this._lblNightDifferential.Size = new System.Drawing.Size(40, 16);
		this._lblNightDifferential.TabIndex = 118;
		this._lblNightDifferential.Text = "ND";
		this._lblNightDifferential.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblOvertime.BackColor = System.Drawing.Color.Transparent;
		this._lblOvertime.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblOvertime.Location = new System.Drawing.Point(217, 91);
		this._lblOvertime.Name = "lblOvertime";
		this._lblOvertime.Size = new System.Drawing.Size(40, 16);
		this._lblOvertime.TabIndex = 117;
		this._lblOvertime.Text = "OT";
		this._lblOvertime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._txtNDOTDHRD.BackColor = System.Drawing.Color.White;
		this._txtNDOTDHRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtNDOTDHRD.ForeColor = System.Drawing.Color.Black;
		this._txtNDOTDHRD.Location = new System.Drawing.Point(309, 334);
		this._txtNDOTDHRD.MaxLength = 5;
		this._txtNDOTDHRD.Name = "txtNDOTDHRD";
		this._txtNDOTDHRD.Size = new System.Drawing.Size(40, 23);
		this._txtNDOTDHRD.TabIndex = 38;
		this._txtNDOTDHRD.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtNDOTDH.BackColor = System.Drawing.Color.White;
		this._txtNDOTDH.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtNDOTDH.ForeColor = System.Drawing.Color.Black;
		this._txtNDOTDH.Location = new System.Drawing.Point(309, 302);
		this._txtNDOTDH.MaxLength = 5;
		this._txtNDOTDH.Name = "txtNDOTDH";
		this._txtNDOTDH.Size = new System.Drawing.Size(40, 23);
		this._txtNDOTDH.TabIndex = 37;
		this._txtNDOTDH.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtNDOTRHRD.BackColor = System.Drawing.Color.White;
		this._txtNDOTRHRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtNDOTRHRD.ForeColor = System.Drawing.Color.Black;
		this._txtNDOTRHRD.Location = new System.Drawing.Point(309, 270);
		this._txtNDOTRHRD.MaxLength = 5;
		this._txtNDOTRHRD.Name = "txtNDOTRHRD";
		this._txtNDOTRHRD.Size = new System.Drawing.Size(40, 23);
		this._txtNDOTRHRD.TabIndex = 36;
		this._txtNDOTRHRD.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtNDOTSHRD.BackColor = System.Drawing.Color.White;
		this._txtNDOTSHRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtNDOTSHRD.ForeColor = System.Drawing.Color.Black;
		this._txtNDOTSHRD.Location = new System.Drawing.Point(309, 238);
		this._txtNDOTSHRD.MaxLength = 5;
		this._txtNDOTSHRD.Name = "txtNDOTSHRD";
		this._txtNDOTSHRD.Size = new System.Drawing.Size(40, 23);
		this._txtNDOTSHRD.TabIndex = 35;
		this._txtNDOTSHRD.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtNDOTRH.BackColor = System.Drawing.Color.White;
		this._txtNDOTRH.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtNDOTRH.ForeColor = System.Drawing.Color.Black;
		this._txtNDOTRH.Location = new System.Drawing.Point(309, 206);
		this._txtNDOTRH.MaxLength = 5;
		this._txtNDOTRH.Name = "txtNDOTRH";
		this._txtNDOTRH.Size = new System.Drawing.Size(40, 23);
		this._txtNDOTRH.TabIndex = 34;
		this._txtNDOTRH.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtNDOTSH.BackColor = System.Drawing.Color.White;
		this._txtNDOTSH.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtNDOTSH.ForeColor = System.Drawing.Color.Black;
		this._txtNDOTSH.Location = new System.Drawing.Point(309, 174);
		this._txtNDOTSH.MaxLength = 5;
		this._txtNDOTSH.Name = "txtNDOTSH";
		this._txtNDOTSH.Size = new System.Drawing.Size(40, 23);
		this._txtNDOTSH.TabIndex = 33;
		this._txtNDOTSH.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtNDOTRD.BackColor = System.Drawing.Color.White;
		this._txtNDOTRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtNDOTRD.ForeColor = System.Drawing.Color.Black;
		this._txtNDOTRD.Location = new System.Drawing.Point(309, 142);
		this._txtNDOTRD.MaxLength = 5;
		this._txtNDOTRD.Name = "txtNDOTRD";
		this._txtNDOTRD.Size = new System.Drawing.Size(40, 23);
		this._txtNDOTRD.TabIndex = 32;
		this._txtNDOTRD.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtOTRH.BackColor = System.Drawing.Color.White;
		this._txtOTRH.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtOTRH.ForeColor = System.Drawing.Color.Black;
		this._txtOTRH.Location = new System.Drawing.Point(217, 206);
		this._txtOTRH.MaxLength = 5;
		this._txtOTRH.Name = "txtOTRH";
		this._txtOTRH.Size = new System.Drawing.Size(40, 23);
		this._txtOTRH.TabIndex = 14;
		this._txtOTRH.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtOTSH.BackColor = System.Drawing.Color.White;
		this._txtOTSH.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtOTSH.ForeColor = System.Drawing.Color.Black;
		this._txtOTSH.Location = new System.Drawing.Point(217, 174);
		this._txtOTSH.MaxLength = 5;
		this._txtOTSH.Name = "txtOTSH";
		this._txtOTSH.Size = new System.Drawing.Size(40, 23);
		this._txtOTSH.TabIndex = 13;
		this._txtOTSH.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtNDRH.BackColor = System.Drawing.Color.White;
		this._txtNDRH.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtNDRH.ForeColor = System.Drawing.Color.Black;
		this._txtNDRH.Location = new System.Drawing.Point(263, 206);
		this._txtNDRH.MaxLength = 5;
		this._txtNDRH.Name = "txtNDRH";
		this._txtNDRH.Size = new System.Drawing.Size(40, 23);
		this._txtNDRH.TabIndex = 24;
		this._txtNDRH.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtNDSH.BackColor = System.Drawing.Color.White;
		this._txtNDSH.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtNDSH.ForeColor = System.Drawing.Color.Black;
		this._txtNDSH.Location = new System.Drawing.Point(263, 174);
		this._txtNDSH.MaxLength = 5;
		this._txtNDSH.Name = "txtNDSH";
		this._txtNDSH.Size = new System.Drawing.Size(40, 23);
		this._txtNDSH.TabIndex = 23;
		this._txtNDSH.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtOTDHRD.BackColor = System.Drawing.Color.White;
		this._txtOTDHRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtOTDHRD.ForeColor = System.Drawing.Color.Black;
		this._txtOTDHRD.Location = new System.Drawing.Point(217, 334);
		this._txtOTDHRD.MaxLength = 5;
		this._txtOTDHRD.Name = "txtOTDHRD";
		this._txtOTDHRD.Size = new System.Drawing.Size(40, 23);
		this._txtOTDHRD.TabIndex = 18;
		this._txtOTDHRD.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtOTDH.BackColor = System.Drawing.Color.White;
		this._txtOTDH.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtOTDH.ForeColor = System.Drawing.Color.Black;
		this._txtOTDH.Location = new System.Drawing.Point(217, 302);
		this._txtOTDH.MaxLength = 5;
		this._txtOTDH.Name = "txtOTDH";
		this._txtOTDH.Size = new System.Drawing.Size(40, 23);
		this._txtOTDH.TabIndex = 17;
		this._txtOTDH.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtOTRHRD.BackColor = System.Drawing.Color.White;
		this._txtOTRHRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtOTRHRD.ForeColor = System.Drawing.Color.Black;
		this._txtOTRHRD.Location = new System.Drawing.Point(217, 270);
		this._txtOTRHRD.MaxLength = 5;
		this._txtOTRHRD.Name = "txtOTRHRD";
		this._txtOTRHRD.Size = new System.Drawing.Size(40, 23);
		this._txtOTRHRD.TabIndex = 16;
		this._txtOTRHRD.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtOTSHRD.BackColor = System.Drawing.Color.White;
		this._txtOTSHRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtOTSHRD.ForeColor = System.Drawing.Color.Black;
		this._txtOTSHRD.Location = new System.Drawing.Point(217, 238);
		this._txtOTSHRD.MaxLength = 5;
		this._txtOTSHRD.Name = "txtOTSHRD";
		this._txtOTSHRD.Size = new System.Drawing.Size(40, 23);
		this._txtOTSHRD.TabIndex = 15;
		this._txtOTSHRD.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtNDDHRD.BackColor = System.Drawing.Color.White;
		this._txtNDDHRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtNDDHRD.ForeColor = System.Drawing.Color.Black;
		this._txtNDDHRD.Location = new System.Drawing.Point(263, 334);
		this._txtNDDHRD.MaxLength = 5;
		this._txtNDDHRD.Name = "txtNDDHRD";
		this._txtNDDHRD.Size = new System.Drawing.Size(40, 23);
		this._txtNDDHRD.TabIndex = 28;
		this._txtNDDHRD.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtNDDH.BackColor = System.Drawing.Color.White;
		this._txtNDDH.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtNDDH.ForeColor = System.Drawing.Color.Black;
		this._txtNDDH.Location = new System.Drawing.Point(263, 302);
		this._txtNDDH.MaxLength = 5;
		this._txtNDDH.Name = "txtNDDH";
		this._txtNDDH.Size = new System.Drawing.Size(40, 23);
		this._txtNDDH.TabIndex = 27;
		this._txtNDDH.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtNDRHRD.BackColor = System.Drawing.Color.White;
		this._txtNDRHRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtNDRHRD.ForeColor = System.Drawing.Color.Black;
		this._txtNDRHRD.Location = new System.Drawing.Point(263, 270);
		this._txtNDRHRD.MaxLength = 5;
		this._txtNDRHRD.Name = "txtNDRHRD";
		this._txtNDRHRD.Size = new System.Drawing.Size(40, 23);
		this._txtNDRHRD.TabIndex = 26;
		this._txtNDRHRD.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtNDSHRD.BackColor = System.Drawing.Color.White;
		this._txtNDSHRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtNDSHRD.ForeColor = System.Drawing.Color.Black;
		this._txtNDSHRD.Location = new System.Drawing.Point(263, 238);
		this._txtNDSHRD.MaxLength = 5;
		this._txtNDSHRD.Name = "txtNDSHRD";
		this._txtNDSHRD.Size = new System.Drawing.Size(40, 23);
		this._txtNDSHRD.TabIndex = 25;
		this._txtNDSHRD.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtODHRD.BackColor = System.Drawing.Color.White;
		this._txtODHRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtODHRD.ForeColor = System.Drawing.Color.Black;
		this._txtODHRD.Location = new System.Drawing.Point(171, 334);
		this._txtODHRD.MaxLength = 5;
		this._txtODHRD.Name = "txtODHRD";
		this._txtODHRD.Size = new System.Drawing.Size(40, 23);
		this._txtODHRD.TabIndex = 8;
		this._txtODHRD.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtODH.BackColor = System.Drawing.Color.White;
		this._txtODH.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtODH.ForeColor = System.Drawing.Color.Black;
		this._txtODH.Location = new System.Drawing.Point(171, 302);
		this._txtODH.MaxLength = 5;
		this._txtODH.Name = "txtODH";
		this._txtODH.Size = new System.Drawing.Size(40, 23);
		this._txtODH.TabIndex = 7;
		this._txtODH.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtORHRD.BackColor = System.Drawing.Color.White;
		this._txtORHRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtORHRD.ForeColor = System.Drawing.Color.Black;
		this._txtORHRD.Location = new System.Drawing.Point(171, 270);
		this._txtORHRD.MaxLength = 5;
		this._txtORHRD.Name = "txtORHRD";
		this._txtORHRD.Size = new System.Drawing.Size(40, 23);
		this._txtORHRD.TabIndex = 6;
		this._txtORHRD.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblDoubleHolidayRestDay.AutoSize = true;
		this._lblDoubleHolidayRestDay.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDoubleHolidayRestDay.Location = new System.Drawing.Point(16, 335);
		this._lblDoubleHolidayRestDay.Name = "lblDoubleHolidayRestDay";
		this._lblDoubleHolidayRestDay.Size = new System.Drawing.Size(139, 15);
		this._lblDoubleHolidayRestDay.TabIndex = 93;
		this._lblDoubleHolidayRestDay.Text = "Double Holiday Rest Day";
		this._lblDoubleHoliday.AutoSize = true;
		this._lblDoubleHoliday.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDoubleHoliday.Location = new System.Drawing.Point(16, 303);
		this._lblDoubleHoliday.Name = "lblDoubleHoliday";
		this._lblDoubleHoliday.Size = new System.Drawing.Size(89, 15);
		this._lblDoubleHoliday.TabIndex = 92;
		this._lblDoubleHoliday.Text = "Double Holiday";
		this._lblRegularHolidayRestDay.AutoSize = true;
		this._lblRegularHolidayRestDay.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblRegularHolidayRestDay.Location = new System.Drawing.Point(16, 271);
		this._lblRegularHolidayRestDay.Name = "lblRegularHolidayRestDay";
		this._lblRegularHolidayRestDay.Size = new System.Drawing.Size(141, 15);
		this._lblRegularHolidayRestDay.TabIndex = 91;
		this._lblRegularHolidayRestDay.Text = "Regular Holiday Rest Day";
		this._txtOSHRD.BackColor = System.Drawing.Color.White;
		this._txtOSHRD.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtOSHRD.ForeColor = System.Drawing.Color.Black;
		this._txtOSHRD.Location = new System.Drawing.Point(171, 238);
		this._txtOSHRD.MaxLength = 5;
		this._txtOSHRD.Name = "txtOSHRD";
		this._txtOSHRD.Size = new System.Drawing.Size(40, 23);
		this._txtOSHRD.TabIndex = 5;
		this._txtOSHRD.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblSpecialHolidayRestDay.AutoSize = true;
		this._lblSpecialHolidayRestDay.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblSpecialHolidayRestDay.Location = new System.Drawing.Point(16, 239);
		this._lblSpecialHolidayRestDay.Name = "lblSpecialHolidayRestDay";
		this._lblSpecialHolidayRestDay.Size = new System.Drawing.Size(137, 15);
		this._lblSpecialHolidayRestDay.TabIndex = 89;
		this._lblSpecialHolidayRestDay.Text = "Special Holiday Rest Day";
		this._txtOSH.BackColor = System.Drawing.Color.White;
		this._txtOSH.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtOSH.ForeColor = System.Drawing.Color.Black;
		this._txtOSH.Location = new System.Drawing.Point(171, 174);
		this._txtOSH.MaxLength = 5;
		this._txtOSH.Name = "txtOSH";
		this._txtOSH.Size = new System.Drawing.Size(40, 23);
		this._txtOSH.TabIndex = 3;
		this._txtOSH.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._txtORH.BackColor = System.Drawing.Color.White;
		this._txtORH.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtORH.ForeColor = System.Drawing.Color.Black;
		this._txtORH.Location = new System.Drawing.Point(171, 206);
		this._txtORH.MaxLength = 5;
		this._txtORH.Name = "txtORH";
		this._txtORH.Size = new System.Drawing.Size(40, 23);
		this._txtORH.TabIndex = 4;
		this._txtORH.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._lblRestDay.AutoSize = true;
		this._lblRestDay.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblRestDay.Location = new System.Drawing.Point(16, 143);
		this._lblRestDay.Name = "lblRestDay";
		this._lblRestDay.Size = new System.Drawing.Size(54, 15);
		this._lblRestDay.TabIndex = 88;
		this._lblRestDay.Text = "Rest Day";
		this._lblSpecialHoliday.AutoSize = true;
		this._lblSpecialHoliday.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblSpecialHoliday.Location = new System.Drawing.Point(16, 175);
		this._lblSpecialHoliday.Name = "lblSpecialHoliday";
		this._lblSpecialHoliday.Size = new System.Drawing.Size(87, 15);
		this._lblSpecialHoliday.TabIndex = 87;
		this._lblSpecialHoliday.Text = "Special Holiday";
		this._lblDate.AutoSize = true;
		this._lblDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblDate.Location = new System.Drawing.Point(16, 48);
		this._lblDate.Name = "lblDate";
		this._lblDate.Size = new System.Drawing.Size(33, 15);
		this._lblDate.TabIndex = 83;
		this._lblDate.Text = "Date";
		this._dtpDate.CalendarFont = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpDate.CalendarForeColor = System.Drawing.Color.Black;
		this._dtpDate.CalendarMonthBackground = System.Drawing.Color.White;
		this._dtpDate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(104, 239, 173);
		this._dtpDate.CalendarTitleForeColor = System.Drawing.Color.Black;
		this._dtpDate.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._dtpDate.CustomFormat = "MM/dd/yyyy";
		this._dtpDate.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this._dtpDate.Location = new System.Drawing.Point(164, 44);
		this._dtpDate.MinDate = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
		this._dtpDate.Name = "dtpDate";
		this._dtpDate.Size = new System.Drawing.Size(90, 23);
		this._dtpDate.TabIndex = 0;
		this._lblCodeNumber.BackColor = System.Drawing.Color.White;
		this._lblCodeNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._lblCodeNumber.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCodeNumber.Location = new System.Drawing.Point(164, 12);
		this._lblCodeNumber.Name = "lblCodeNumber";
		this._lblCodeNumber.Size = new System.Drawing.Size(90, 23);
		this._lblCodeNumber.TabIndex = 84;
		this._lblCodeNumber.Text = "NEW";
		this._lblCodeNumber.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._lblCode.AutoSize = true;
		this._lblCode.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblCode.Location = new System.Drawing.Point(16, 15);
		this._lblCode.Name = "lblCode";
		this._lblCode.Size = new System.Drawing.Size(35, 15);
		this._lblCode.TabIndex = 85;
		this._lblCode.Text = "Code";
		this._picLock.BackgroundImage = Payroll_App.My.Resources.Resources.Lock;
		this._picLock.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._picLock.Location = new System.Drawing.Point(12, 43);
		this._picLock.Name = "picLock";
		this._picLock.Size = new System.Drawing.Size(36, 36);
		this._picLock.TabIndex = 77;
		this._picLock.TabStop = false;
		this._picLock.Visible = false;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.ClientSize = new System.Drawing.Size(439, 609);
		base.Controls.Add(this._picLock);
		base.Controls.Add(this._pnlData);
		base.Name = "frmRFDayTypeRateUO";
		base.Controls.SetChildIndex(this.btnTitle, 0);
		base.Controls.SetChildIndex(this.btnF5, 0);
		base.Controls.SetChildIndex(this.btnF2, 0);
		base.Controls.SetChildIndex(this._pnlData, 0);
		base.Controls.SetChildIndex(this.btnClose, 0);
		base.Controls.SetChildIndex(this.btnMinimize, 0);
		base.Controls.SetChildIndex(this.btnAdd, 0);
		base.Controls.SetChildIndex(this.btnDelete, 0);
		base.Controls.SetChildIndex(this.btnUpdate, 0);
		base.Controls.SetChildIndex(this._picLock, 0);
		this._pnlData.ResumeLayout(false);
		this._pnlData.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._picLock).EndInit();
		base.ResumeLayout(false);
	}

	public override void AdditionalAdd()
	{
		picLock.Visible = false;
	}

	public override void AdditionalEdit()
	{
		picLock.Visible = false;
	}

	private void ClearInfo()
	{
		lblCodeNumber.Text = "NEW";
		dtpDate.Value = DateAndTime.Now;
		int num = 1;
		do
		{
			NewLateBinding.LateCall(arrRate[num], null, "Clear", new object[0], null, null, null, IgnoreReturn: true);
			num = checked(num + 1);
		}
		while (num <= 40);
	}

	public override void PressF5()
	{
		ClearInfo();
		ModeAdd();
		dtpDate.Focus();
	}

	public override void ProcessAdd()
	{
		SqlConnection myConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		blnPass = true;
		ValidateData();
		if (!blnPass)
		{
			return;
		}
		myConnection.Open();
		sqlCommand.Connection = myConnection;
		sqlCommand.CommandText = "SELECT * FROM Day_Type_Rate_UO WHERE [date] = '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modMessages.ExistError("DATE");
			dtpDate.Focus();
			return;
		}
		sqlDataReader.Close();
		myConnection.Close();
		if (modMessages.AddMessage() == 1)
		{
			Enabled = false;
			myConnection.Open();
			sqlCommand.Connection = myConnection;
			SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
			sqlCommand.CommandText = "INSERT INTO Day_Type_Rate_UO ([date]) VALUES (@date); SELECT SCOPE_IDENTITY()";
			sqlCommand.Parameters.AddWithValue("@date", Strings.Format(dtpDate.Value, "MM/dd/yyyy"));
			lblCodeNumber.Text = Conversions.ToString(sqlCommand.ExecuteScalar());
			int num = 1;
			do
			{
				sqlCommand.CommandText = "INSERT INTO Day_Type_Rate_UO_Detail (ref_code, day_type_code, rate_value) VALUES (@ref_code, @day_type_code, @rate_value)";
				sqlCommand.Parameters.Clear();
				sqlCommand.Parameters.AddWithValue("@ref_code", lblCodeNumber.Text);
				sqlCommand.Parameters.AddWithValue("@day_type_code", num);
				sqlCommand.Parameters.AddWithValue("@rate_value", RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(arrRate[num], null, "Text", new object[0], null, null, null)));
				sqlCommand.ExecuteNonQuery();
				num = checked(num + 1);
			}
			while (num <= 44);
			modFunctions.AddProcess(strAccessForm, 1, Conversions.ToDecimal(lblCodeNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneAddInfo();
			ModeEnable();
			ModeEdit();
			dtpDate.Focus();
		}
	}

	public override void ProcessDelete()
	{
		SqlConnection myConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		blnPass = true;
		ValidateData();
		if (modMessages.DeleteMessage() == 1)
		{
			Enabled = false;
			myConnection.Open();
			sqlCommand.Connection = myConnection;
			SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
			sqlCommand.CommandText = "DELETE FROM Day_Type_Rate_UO_Detail WHERE ref_code = @code";
			sqlCommand.Parameters.AddWithValue("@code", lblCodeNumber.Text.Trim());
			sqlCommand.ExecuteNonQuery();
			sqlCommand.CommandText = "DELETE FROM Day_Type_Rate_UO WHERE code = @code";
			sqlCommand.ExecuteNonQuery();
			modFunctions.AddProcess(strAccessForm, 2, Conversions.ToDecimal(lblCodeNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneDeleteInfo();
			ClearInfo();
			ModeAdd();
			dtpDate.Focus();
		}
	}

	public override void ProcessUpdate()
	{
		SqlConnection myConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = myConnection;
		blnPass = true;
		ValidateData();
		if (!blnPass)
		{
			return;
		}
		myConnection.Open();
		sqlCommand.CommandText = "SELECT * FROM Day_Type_Rate_UO WHERE code <> " + lblCodeNumber.Text.Trim() + " AND [date] = '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "'";
		SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			modMessages.ExistError("DATE");
			dtpDate.Focus();
			return;
		}
		sqlDataReader.Close();
		myConnection.Close();
		if (modMessages.UpdateMessage() == 1)
		{
			Enabled = false;
			myConnection.Open();
			SqlTransaction mySQLTransaction = (sqlCommand.Transaction = myConnection.BeginTransaction());
			sqlCommand.CommandText = "UPDATE Day_Type_Rate_UO SET date = @date WHERE code = @code";
			sqlCommand.Parameters.AddWithValue("@code", lblCodeNumber.Text.Trim());
			sqlCommand.Parameters.AddWithValue("@date", Strings.Format(dtpDate.Value, "MM/dd/yyyy"));
			sqlCommand.ExecuteNonQuery();
			int num = 1;
			do
			{
				sqlCommand.Parameters.Clear();
				sqlCommand.CommandText = "UPDATE Day_Type_Rate_UO_Detail SET rate_value = @rate_value WHERE ref_code = @ref_code AND day_type_code = @day_type_code";
				sqlCommand.Parameters.AddWithValue("@ref_code", lblCodeNumber.Text.Trim());
				sqlCommand.Parameters.AddWithValue("@day_type_code", num);
				sqlCommand.Parameters.AddWithValue("@rate_value", RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(arrRate[num], null, "Text", new object[0], null, null, null)));
				sqlCommand.ExecuteNonQuery();
				num = checked(num + 1);
			}
			while (num <= 44);
			modFunctions.AddProcess(strAccessForm, 3, Conversions.ToDecimal(lblCodeNumber.Text.Trim()), ref myConnection, ref mySQLTransaction);
			mySQLTransaction.Commit();
			myConnection.Close();
			Enabled = true;
			modMessages.DoneUpdateInfo();
			dtpDate.Focus();
		}
	}

	private void ValidateData()
	{
		string[] array = new string[10] { "Ordinary", "Rest Day", "Special Holiday", "Regular Holiday", "Special Holiday Rest Day", "Regular Holiday Rest Day", "Double Holiday", "Double Holiday Rest Day", "Regular and Special Holiday", "Regular and Special Holiday Rest Day" };
		string[] array2 = new string[4] { "O", "OT", "ND", "NDOT" };
		int num = 1;
		checked
		{
			do
			{
				NewLateBinding.LateSetComplex(arrRate[num], null, "Text", new object[1] { Strings.Replace(Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(arrRate[num], null, "Text", new object[0], null, null, null), null, "Trim", new object[0], null, null, null)), "'", Conversions.ToString(Strings.Chr(180)), 1, -1, CompareMethod.Text) }, null, null, OptimisticSet: false, RValueBase: true);
				num++;
			}
			while (num <= 44);
			int num2 = 0;
			int num3 = 1;
			do
			{
				if ((double)num3 / 8.0 > 3.0)
				{
					num2 = 3;
				}
				else if ((double)num3 / 8.0 > 2.0)
				{
					num2 = 2;
				}
				else if ((double)num3 / 8.0 > 1.0)
				{
					num2 = 1;
				}
				int num4;
				if (num3 <= 8)
				{
					num4 = num3 - 1;
				}
				else
				{
					num4 = ((unchecked(num3 % 8) != 0) ? (unchecked(num3 % 8) - 1) : 7);
				}
				string strFieldName = array[num4] + " [" + array2[num2] + "]";
				ref bool reference = ref blnPass;
				TextBox o = (TextBox)arrRate[num3];
				modValidation.NotPercent(strFieldName, ref reference, ref o, blnRequired: true, blnFraction: true);
				num3++;
			}
			while (num3 <= 32);
			int num5 = 33;
			do
			{
				switch (num5)
				{
				case 33:
				case 34:
					num2 = 0;
					break;
				case 35:
				case 36:
					num2 = 1;
					break;
				case 37:
				case 38:
					num2 = 2;
					break;
				case 39:
				case 40:
					num2 = 3;
					break;
				}
				int num4 = ((unchecked(num5 % 2) != 0) ? 8 : 9);
				string strFieldName2 = array[num4] + " [" + array2[num2] + "]";
				ref bool reference2 = ref blnPass;
				TextBox o = (TextBox)arrRate[num5];
				modValidation.NotPercent(strFieldName2, ref reference2, ref o, blnRequired: true, blnFraction: true);
				num5++;
			}
			while (num5 <= 40);
			int num6 = 41;
			do
			{
				switch (num6)
				{
				case 41:
					num2 = 0;
					break;
				case 42:
					num2 = 1;
					break;
				case 43:
					num2 = 2;
					break;
				case 44:
					num2 = 3;
					break;
				}
				string strFieldName3 = "Monthly Rate Rest Day [" + array2[num2] + "]";
				ref bool reference3 = ref blnPass;
				TextBox o = (TextBox)arrRate[num6];
				modValidation.NotPercent(strFieldName3, ref reference3, ref o, blnRequired: true, blnFraction: true);
				num6++;
			}
			while (num6 <= 44);
			if (modFunctions.DeterminePost(dtpDate.Value))
			{
				modMessages.PostError(Conversions.ToDate(Strings.Format(dtpDate.Value, "MM/dd/yyyy")));
				blnPass = false;
			}
		}
	}

	private void frmRFOvertimeRate_Load(object sender, EventArgs e)
	{
		arrRate.Add(txtOO);
		arrRate.Add(txtORD);
		arrRate.Add(txtOSH);
		arrRate.Add(txtORH);
		arrRate.Add(txtOSHRD);
		arrRate.Add(txtORHRD);
		arrRate.Add(txtODH);
		arrRate.Add(txtODHRD);
		arrRate.Add(txtOTO);
		arrRate.Add(txtOTRD);
		arrRate.Add(txtOTSH);
		arrRate.Add(txtOTRH);
		arrRate.Add(txtOTSHRD);
		arrRate.Add(txtOTRHRD);
		arrRate.Add(txtOTDH);
		arrRate.Add(txtOTDHRD);
		arrRate.Add(txtNDO);
		arrRate.Add(txtNDRD);
		arrRate.Add(txtNDSH);
		arrRate.Add(txtNDRH);
		arrRate.Add(txtNDSHRD);
		arrRate.Add(txtNDRHRD);
		arrRate.Add(txtNDDH);
		arrRate.Add(txtNDDHRD);
		arrRate.Add(txtNDOTO);
		arrRate.Add(txtNDOTRD);
		arrRate.Add(txtNDOTSH);
		arrRate.Add(txtNDOTRH);
		arrRate.Add(txtNDOTSHRD);
		arrRate.Add(txtNDOTRHRD);
		arrRate.Add(txtNDOTDH);
		arrRate.Add(txtNDOTDHRD);
		arrRate.Add(txtORHSH);
		arrRate.Add(txtORHSHRD);
		arrRate.Add(txtOTRHSH);
		arrRate.Add(txtOTRHSHRD);
		arrRate.Add(txtNDRHSH);
		arrRate.Add(txtNDRHSHRD);
		arrRate.Add(txtNDOTRHSH);
		arrRate.Add(txtNDOTRHSHRD);
		arrRate.Add(txtMonthRD);
		arrRate.Add(txtMonthOTRD);
		arrRate.Add(txtMonthNDRD);
		arrRate.Add(txtMonthNDOTRD);
		dtpDate.Value = DateAndTime.Now;
	}

	private void frmRFTablePagibig_Activated(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(modVariable.strConnection);
		SqlCommand sqlCommand = new SqlCommand();
		if (Operators.CompareString(modVariable.strShareSearchCodeNumber, "", TextCompare: false) != 0)
		{
			ModeEdit();
			ModeEnable();
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			sqlCommand.CommandText = "SELECT * FROM Day_Type_Rate_UO WHERE code = " + modVariable.strShareSearchCodeNumber;
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				lblCodeNumber.Text = Conversions.ToString(sqlDataReader.GetValue(0));
				dtpDate.Value = Conversions.ToDate(Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(1)), "MM/dd/yyyy"));
			}
			sqlDataReader.Close();
			sqlCommand.CommandText = "SELECT day_type_code, rate_value FROM Day_Type_Rate_UO_Detail WHERE ref_code = " + modVariable.strShareSearchCodeNumber;
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				do
				{
					int index = Conversions.ToInteger(sqlDataReader.GetValue(0));
					NewLateBinding.LateSetComplex(arrRate[index], null, "Text", new object[1] { Strings.Format(RuntimeHelpers.GetObjectValue(sqlDataReader.GetValue(1)), "0.###") }, null, null, OptimisticSet: false, RValueBase: true);
				}
				while (sqlDataReader.Read());
			}
			sqlDataReader.Close();
			string[] array = new string[2] { "Payroll_Attendance", "Off_Payroll_Attendance" };
			int num = 0;
			do
			{
				if (btnDelete.Enabled)
				{
					sqlCommand.CommandText = "SELECT * FROM " + array[num] + " WHERE '" + Strings.Format(dtpDate.Value, "MM/dd/yyyy") + "' <= date_day";
					sqlDataReader = sqlCommand.ExecuteReader();
					if (sqlDataReader.Read())
					{
						sqlDataReader.Close();
						break;
					}
					sqlDataReader.Close();
				}
				num = checked(num + 1);
			}
			while (num <= 1);
			sqlConnection.Close();
			if (modFunctions.DeterminePost(dtpDate.Value))
			{
				picLock.Visible = true;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
			}
			else
			{
				picLock.Visible = false;
			}
			modVariable.strShareSearchCodeNumber = "";
			dtpDate.Focus();
		}
		else if (Operators.CompareString(modVariable.strShareOverwriteAccess, "Y", TextCompare: false) == 0)
		{
			modVariable.strShareOverwriteAccess = "";
			if (Operators.CompareString(modVariable.strShareFormAccess, "ADD", TextCompare: false) == 0)
			{
				ProcessAdd();
			}
			else if (Operators.CompareString(modVariable.strShareFormAccess, "UPDATE", TextCompare: false) == 0)
			{
				ProcessUpdate();
			}
			else if (Operators.CompareString(modVariable.strShareFormAccess, "DELETE", TextCompare: false) == 0)
			{
				ProcessDelete();
			}
			modVariable.strShareFormAccess = "";
		}
	}
}
