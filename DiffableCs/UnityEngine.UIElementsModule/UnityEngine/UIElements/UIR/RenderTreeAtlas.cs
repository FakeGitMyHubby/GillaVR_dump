namespace UnityEngine.UIElements.UIR;

internal static class RenderTreeAtlas
{
	[Flags]
	internal enum AllowedClasses : int
	{
		Clipping = null,
		Opacity = null,
		Color = null,
		TransformSize = null,
		Visuals = null,
		All = null,
	}


	public static bool CreateTextureForAtlasBlock(ref AtlasBlock block, bool forceGammaRendering, out bool allocatedNewTexture) { }

	public static bool ReserveSize(int width, int height, out AtlasBlock block) { }

}

