using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace Payroll_App;

[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
public class CachedcrpRPPayrollHorizontalOtherBenefitPerDay : Component, ICachedReport
{
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public virtual bool IsCacheable
	{
		get
		{
			return true;
		}
		set
		{
		}
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public virtual bool ShareDBLogonInfo
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public virtual TimeSpan CacheTimeOut
	{
		get
		{
			return CachedReportConstants.DEFAULT_TIMEOUT;
		}
		set
		{
		}
	}

	public virtual ReportDocument CreateReport()
	{
		crpRPPayrollHorizontalOtherBenefitPerDay crpRPPayrollHorizontalOtherBenefitPerDay2 = new crpRPPayrollHorizontalOtherBenefitPerDay();
		((ReportDocument)crpRPPayrollHorizontalOtherBenefitPerDay2).Site = Site;
		return (ReportDocument)(object)crpRPPayrollHorizontalOtherBenefitPerDay2;
	}

	public virtual string GetCustomizedCacheKey(RequestContext request)
	{
		return null;
	}
}
