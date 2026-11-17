namespace UnityEngine;

[NativeClass("TextRendering::Font")]
[NativeHeader("Modules/TextRendering/Public/Font.h")]
[NativeHeader("Modules/TextRendering/Public/FontImpl.h")]
[StaticAccessor("TextRenderingPrivate", 2)]
public sealed class Font : Object
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToNative(TextGenerator textGenerator) { }

	}

	[CompilerGenerated]
	private static Action<Font> textureRebuilt; //Field offset: 0x0
	[CompilerGenerated]
	private FontTextureRebuildCallback m_FontTextureRebuildCallback; //Field offset: 0x18

	public static event Action<Font> textureRebuilt
	{
		[CompilerGenerated]
		 add { } //Length: 204
		[CompilerGenerated]
		 remove { } //Length: 204
	}

	public bool dynamic
	{
		 get { } //Length: 120
	}

	public int fontSize
	{
		 get { } //Length: 120
	}

	public Material material
	{
		 get { } //Length: 148
	}

	public Font() { }

	[CompilerGenerated]
	public static void add_textureRebuilt(Action<Font> value) { }

	public bool get_dynamic() { }

	private static bool get_dynamic_Injected(nint _unity_self) { }

	public int get_fontSize() { }

	private static int get_fontSize_Injected(nint _unity_self) { }

	public Material get_material() { }

	private static nint get_material_Injected(nint _unity_self) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.TextRenderingModule", "UnityEngine.TextCoreTextEngineModule"})]
	internal static Font GetDefault() { }

	private static nint GetDefault_Injected() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.TextCoreTextEngineModule"})]
	internal static string[] GetOSFallbacks() { }

	public static string[] GetPathsToOSFonts() { }

	private bool HasCharacter(int c) { }

	public bool HasCharacter(char c) { }

	private static bool HasCharacter_Injected(nint _unity_self, int c) { }

	private static void Internal_CreateFont(Font self, string name) { }

	private static void Internal_CreateFont_Injected(Font self, ref ManagedSpanWrapper name) { }

	[RequiredByNativeCode]
	internal static void InvokeTextureRebuilt_Internal(Font font) { }

	[CompilerGenerated]
	public static void remove_textureRebuilt(Action<Font> value) { }

}

