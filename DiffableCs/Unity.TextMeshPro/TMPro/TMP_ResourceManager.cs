namespace TMPro;

public class TMP_ResourceManager
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public Material stencilMaterial; //Field offset: 0x10

		public <>c__DisplayClass9_0() { }

		internal bool <GetBaseMaterial>b__0(MaskingMaterial item) { }

	}

	private static TMP_Settings s_TextSettings; //Field offset: 0x0
	private static readonly Dictionary<EntityId, FontAssetRef> s_FontAssetReferences; //Field offset: 0x8
	private static readonly Dictionary<int, TMP_FontAsset> s_FontAssetNameReferenceLookup; //Field offset: 0x10
	private static readonly Dictionary<long, TMP_FontAsset> s_FontAssetFamilyNameAndStyleReferenceLookup; //Field offset: 0x18
	private static readonly List<EntityId> s_FontAssetRemovalList; //Field offset: 0x20
	private static readonly int k_RegularStyleHashCode; //Field offset: 0x28

	private static TMP_ResourceManager() { }

	public TMP_ResourceManager() { }

	public static void AddFontAsset(TMP_FontAsset fontAsset) { }

	public static void ClearFontAssetGlyphCache() { }

	internal static TMP_Settings GetTextSettings() { }

	internal static void RebuildFontAssetCache() { }

	public static void RemoveFontAsset(TMP_FontAsset fontAsset) { }

	internal static bool TryGetFontAssetByFamilyName(int familyNameHashCode, int styleNameHashCode, out TMP_FontAsset fontAsset) { }

	internal static bool TryGetFontAssetByName(int nameHashcode, out TMP_FontAsset fontAsset) { }

}

