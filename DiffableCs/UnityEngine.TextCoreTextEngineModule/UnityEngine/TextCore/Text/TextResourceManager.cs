namespace UnityEngine.TextCore.Text;

internal class TextResourceManager
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<TextGenerationSettings> <>9__3_0; //Field offset: 0x8
		public static Func<TextGenerator> <>9__3_1; //Field offset: 0x10
		public static Func<TextInfo> <>9__3_2; //Field offset: 0x18
		public static Func<TextGenerationSettings> <>9__6_0; //Field offset: 0x20
		public static Func<TextGenerator> <>9__9_0; //Field offset: 0x28
		public static Func<TextInfo> <>9__12_0; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal TextGenerator <get_generators>b__9_0() { }

		internal TextGenerationSettings <get_settingsArray>b__6_0() { }

		internal TextInfo <get_textInfosCommon>b__12_0() { }

		internal TextGenerationSettings <InitThreadArrays>b__3_0() { }

		internal TextGenerator <InitThreadArrays>b__3_1() { }

		internal TextInfo <InitThreadArrays>b__3_2() { }

	}

	private static readonly Dictionary<EntityId, FontAssetRef> s_FontAssetReferences; //Field offset: 0x0
	private static readonly Dictionary<int, FontAsset> s_FontAssetNameReferenceLookup; //Field offset: 0x8
	private static readonly Dictionary<long, FontAsset> s_FontAssetFamilyNameAndStyleReferenceLookup; //Field offset: 0x10
	private static readonly List<EntityId> s_FontAssetRemovalList; //Field offset: 0x18
	private static readonly int k_RegularStyleHashCode; //Field offset: 0x20

	private static TextResourceManager() { }

	internal static void AddFontAsset(FontAsset fontAsset) { }

}

