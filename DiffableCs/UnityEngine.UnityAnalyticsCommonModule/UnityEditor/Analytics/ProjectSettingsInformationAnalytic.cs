namespace UnityEditor.Analytics;

public class ProjectSettingsInformationAnalytic : AnalyticsEventBase
{
	private int agent_types_count; //Field offset: 0x2C
	private int areas_count; //Field offset: 0x30

	public ProjectSettingsInformationAnalytic() { }

	internal static ProjectSettingsInformationAnalytic CreateProjectSettingsInformationAnalytic() { }

}

