namespace Fusion;

public static class NetworkAssetSourceAssetBundle
{
	public static Func<string, AssetBundle> AssetBundleRequested; //Field offset: 0x0
	public static Action<Object> AssetUnloaded; //Field offset: 0x8

	internal static T FindAsset(T[] assets, string assetName) { }

	internal static object LoadAssetFromBundle(AssetBundle bundle, string assetName, string nestedAssetName, bool synchronous) { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ResetStaticFields() { }

}

