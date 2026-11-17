namespace System.Diagnostics;

[AttributeUsage(32767)]
public class MonitoringDescriptionAttribute : DescriptionAttribute
{

	public override string Description
	{
		 get { } //Length: 8
	}

	public MonitoringDescriptionAttribute(string description) { }

	public override string get_Description() { }

}

