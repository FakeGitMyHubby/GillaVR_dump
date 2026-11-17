namespace UnityEngine.TextCore;

[NativeHeader("Modules/TextCoreTextEngine/Native/TextGenerationSettings.h")]
[UsedByNativeCode("TextGenerationSettings")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
internal struct NativeTextGenerationSettings
{
	private enum Direction : int
	{
		Forward = null,
		Backward = null,
	}

	public nint fontAsset; //Field offset: 0x0
	public nint textSettings; //Field offset: 0x8
	public string text; //Field offset: 0x10
	public int screenWidth; //Field offset: 0x18
	public int screenHeight; //Field offset: 0x1C
	public bool wordWrapEnabled; //Field offset: 0x20
	public TextOverflow overflow; //Field offset: 0x24
	public LanguageDirection languageDirection; //Field offset: 0x28
	public int vertexPadding; //Field offset: 0x2C
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "UnityEngine.IMGUIModule"})]
	internal HorizontalAlignment horizontalAlignment; //Field offset: 0x30
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "UnityEngine.IMGUIModule"})]
	internal VerticalAlignment verticalAlignment; //Field offset: 0x34
	public int fontSize; //Field offset: 0x38
	public bool bestFit; //Field offset: 0x3C
	public int maxFontSize; //Field offset: 0x40
	public int minFontSize; //Field offset: 0x44
	public FontStyles fontStyle; //Field offset: 0x48
	public TextFontWeight fontWeight; //Field offset: 0x4C
	public TextSpan[] textSpans; //Field offset: 0x50
	public Color32 color; //Field offset: 0x58
	public int characterSpacing; //Field offset: 0x5C
	public int wordSpacing; //Field offset: 0x60
	public int paragraphSpacing; //Field offset: 0x64
	public PreProcessFlags preProcessFlags; //Field offset: 0x68
	public bool disableAdvancedFontFeatures; //Field offset: 0x6C
	public bool richTextEnabled; //Field offset: 0x6D

	public static NativeTextGenerationSettings Default
	{
		 get { } //Length: 84
	}

	public bool hasLink
	{
		 get { } //Length: 276
	}

	[IsReadOnly]
	public TextSpan CreateTextSpan() { }

	public static NativeTextGenerationSettings get_Default() { }

	public bool get_hasLink() { }

	public override int GetHashCode() { }

	public override string ToString() { }

}

