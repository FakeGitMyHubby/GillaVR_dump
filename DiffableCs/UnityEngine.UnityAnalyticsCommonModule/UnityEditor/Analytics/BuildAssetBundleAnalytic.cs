namespace UnityEditor.Analytics;

public class BuildAssetBundleAnalytic : AnalyticsEventBase
{
	public bool success; //Field offset: 0x2C
	public string error; //Field offset: 0x30

	public BuildAssetBundleAnalytic() { }

	internal static BuildAssetBundleAnalytic CreateBuildAssetBundleAnalytic() { }

}

