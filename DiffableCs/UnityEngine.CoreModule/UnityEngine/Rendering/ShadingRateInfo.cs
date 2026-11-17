namespace UnityEngine.Rendering;

[NativeHeader("Runtime/Graphics/ShadingRateInfo.h")]
public static class ShadingRateInfo
{

	public static ShadingRateFragmentSize[] availableFragmentSizes
	{
		 get { } //Length: 4
	}

	public static Vector2Int imageTileSize
	{
		 get { } //Length: 68
	}

	public static bool supportsPerDrawCall
	{
		 get { } //Length: 40
	}

	public static bool supportsPerImageTile
	{
		 get { } //Length: 40
	}

	public static ShadingRateFragmentSize[] get_availableFragmentSizes() { }

	public static Vector2Int get_imageTileSize() { }

	public static bool get_supportsPerDrawCall() { }

	public static bool get_supportsPerImageTile() { }

	[FreeFunction("ShadingRateInfo::GetAvailableFragmentSizes")]
	private static ShadingRateFragmentSize[] GetAvailableFragmentSizes() { }

	private static void GetAvailableFragmentSizes_Injected(out BlittableArrayWrapper ret) { }

	[FreeFunction("ShadingRateInfo::GetImageTileSize")]
	private static Vector2Int GetImageTileSize() { }

	private static void GetImageTileSize_Injected(out Vector2Int ret) { }

	[FreeFunction("ShadingRateInfo::QueryNativeValue")]
	public static byte QueryNativeValue(ShadingRateFragmentSize fragmentSize) { }

	[FreeFunction("ShadingRateInfo::SupportsPerDrawCall")]
	private static bool SupportsPerDrawCall() { }

	[FreeFunction("ShadingRateInfo::SupportsPerImageTile")]
	private static bool SupportsPerImageTile() { }

}

