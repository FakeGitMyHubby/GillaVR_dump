namespace UnityEngine.Rendering;

internal static class LightmapUtils
{
	public const short LightmapIndexNull = null; //Field offset: 0x0
	public const short LightmapIndexInfluenceOnly = null; //Field offset: 0x0
	public static readonly float4 kDefaultLightmapST; //Field offset: 0x0

	private static LightmapUtils() { }

	public static bool AffectsLightmaps(int lightmapIndex) { }

	public static bool IsInfluenceOnly(int lightmapIndex) { }

	public static bool IsNull(int lightmapIndex) { }

	public static bool UsesLightmaps(int lightmapIndex) { }

}

