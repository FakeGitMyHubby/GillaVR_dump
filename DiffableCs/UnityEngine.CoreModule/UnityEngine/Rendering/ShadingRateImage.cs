namespace UnityEngine.Rendering;

[NativeHeader("Runtime/Graphics/ShadingRateImage.h")]
public static class ShadingRateImage
{

	[FreeFunction("ShadingRateImage::GetAllocSizeInternal")]
	internal static void GetAllocSizeInternal(int pixelWidth, int pixelHeight, out int tileWidth, out int tileHeight) { }

	public static Vector2Int GetAllocTileSize(Vector2Int pixelSize) { }

	public static Vector2Int GetAllocTileSize(int pixelWidth, int pixelHeight) { }

}

