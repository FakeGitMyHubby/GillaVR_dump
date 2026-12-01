namespace UnityEditor.Analytics;

public class SendGameBuildAnalytic : AnalyticsEventBase
{
	private int navmesh_count; //Field offset: 0x2C

	public SendGameBuildAnalytic() { }

	internal static SendGameBuildAnalytic CreateSendGameBuildAnalytic() { }

}

