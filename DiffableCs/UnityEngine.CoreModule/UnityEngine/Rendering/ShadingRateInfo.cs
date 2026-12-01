namespace UnityEngine.Rendering;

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

	private static ShadingRateFragmentSize[] GetAvailableFragmentSizes() { }

	private static void GetAvailableFragmentSizes_Injected(out BlittableArrayWrapper ret) { }

	private static Vector2Int GetImageTileSize() { }

	private static void GetImageTileSize_Injected(out Vector2Int ret) { }

	public static byte QueryNativeValue(ShadingRateFragmentSize fragmentSize) { }

	private static bool SupportsPerDrawCall() { }

	private static bool SupportsPerImageTile() { }

}

