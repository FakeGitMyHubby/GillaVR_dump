namespace UnityEditor.Analytics;

internal class AssetImportAnalytic : AnalyticsEventBase
{
	public string package_name; //Field offset: 0x30
	public int package_import_choice; //Field offset: 0x38

	public AssetImportAnalytic() { }

	public static AssetImportAnalytic CreateAssetImportAnalytic() { }

}

