using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Payroll_App.My.Resources;

[StandardModule]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "15.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
[HideModuleName]
public sealed class Resources
{
	private static ResourceManager resourceMan;

	private static CultureInfo resourceCulture;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static ResourceManager ResourceManager
	{
		get
		{
			if (object.ReferenceEquals(resourceMan, null))
			{
				resourceMan = new ResourceManager("Payroll_App.Resources", typeof(Resources).Assembly);
			}
			return resourceMan;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static CultureInfo Culture
	{
		get
		{
			return resourceCulture;
		}
		set
		{
			resourceCulture = value;
		}
	}

	public static Bitmap _Error => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Error", resourceCulture));

	public static Bitmap Approved => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Approved", resourceCulture));

	public static Bitmap Approved_Disabled => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Approved Disabled", resourceCulture));

	public static Bitmap Arrow_Down => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Arrow Down", resourceCulture));

	public static Bitmap Arrow_Down_Disabled => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Arrow Down Disabled", resourceCulture));

	public static Bitmap Arrow_Green2 => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Arrow Green2", resourceCulture));

	public static Bitmap Arrow_Greener => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Arrow Greener", resourceCulture));

	public static Bitmap Arrow_Greener2 => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Arrow Greener2", resourceCulture));

	public static Bitmap Arrow_Up => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Arrow Up", resourceCulture));

	public static Bitmap Arrow_Up_Disabled => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Arrow Up Disabled", resourceCulture));

	public static Bitmap Close => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Close", resourceCulture));

	public static Bitmap Document => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Document", resourceCulture));

	public static Bitmap Document_Disabled => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Document Disabled", resourceCulture));

	public static Bitmap Double_Arrow_Down => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Double Arrow Down", resourceCulture));

	public static Bitmap Double_Arrow_Down_Disabled => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Double Arrow Down Disabled", resourceCulture));

	public static Bitmap Info => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Info", resourceCulture));

	public static Bitmap InsertAll => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("InsertAll", resourceCulture));

	public static Bitmap InsertAll_Disabled => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("InsertAll Disabled", resourceCulture));

	public static Bitmap Invoice => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Invoice", resourceCulture));

	public static Bitmap Leave => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Leave", resourceCulture));

	public static Bitmap Lock => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Lock", resourceCulture));

	public static Bitmap Minimize => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Minimize", resourceCulture));

	public static Bitmap Official_Worker => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Official Worker", resourceCulture));

	public static Bitmap Preview => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Preview", resourceCulture));

	public static Bitmap Preview_Disabled => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Preview Disabled", resourceCulture));

	public static Bitmap Reject => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Reject", resourceCulture));

	public static Bitmap Reject_Disabled => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Reject Disabled", resourceCulture));

	public static Bitmap Reverse => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Reverse", resourceCulture));

	public static Bitmap Search => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Search", resourceCulture));

	public static Bitmap Search_Disabled => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Search Disabled", resourceCulture));

	public static Bitmap Search1 => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Search1", resourceCulture));

	public static Bitmap Switch1 => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Switch1", resourceCulture));

	public static Bitmap Switch2 => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Switch2", resourceCulture));

	public static Bitmap Unofficial_Worker => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Unofficial Worker", resourceCulture));

	public static Bitmap Warning => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Warning", resourceCulture));

	public static Bitmap Worker => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Worker", resourceCulture));
}
