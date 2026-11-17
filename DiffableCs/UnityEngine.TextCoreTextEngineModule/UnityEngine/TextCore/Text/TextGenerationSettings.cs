namespace UnityEngine.TextCore.Text;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
internal class TextGenerationSettings : IElementReaderWriter<string>
{
	internal static readonly List<OTL_FeatureTag> fontFeatures; //Field offset: 0x0
	private RenderedText m_RenderedText; //Field offset: 0x10
	private string m_CachedRenderedText; //Field offset: 0x30
	public Rect screenRect; //Field offset: 0x38
	public FontAsset fontAsset; //Field offset: 0x48
	public FontStyles fontStyle; //Field offset: 0x50
	public TextSettings textSettings; //Field offset: 0x58
	public TextAlignment textAlignment; //Field offset: 0x60
	public TextOverflowMode overflowMode; //Field offset: 0x64
	public Color color; //Field offset: 0x68
	public bool shouldConvertToLinearSpace; //Field offset: 0x78
	public int fontSize; //Field offset: 0x7C
	public bool emojiFallbackSupport; //Field offset: 0x80
	public bool richText; //Field offset: 0x81
	public bool isRightToLeft; //Field offset: 0x82
	public float extraPadding; //Field offset: 0x84
	public bool parseControlCharacters; //Field offset: 0x88
	public bool isPlaceholder; //Field offset: 0x89
	public float characterSpacing; //Field offset: 0x8C
	public float wordSpacing; //Field offset: 0x90
	public float paragraphSpacing; //Field offset: 0x94
	public TextWrappingMode textWrappingMode; //Field offset: 0x98
	public TextFontWeight fontWeight; //Field offset: 0x9C
	public bool isIMGUI; //Field offset: 0xA0
	public float pixelsPerPoint; //Field offset: 0xA4

	public RenderedText renderedText
	{
		 get { } //Length: 12
		 set { } //Length: 44
	}

	public string text
	{
		 get { } //Length: 96
		 set { } //Length: 80
	}

	private static TextGenerationSettings() { }

	public TextGenerationSettings() { }

	public bool Equals(TextGenerationSettings other) { }

	public override bool Equals(object obj) { }

	public RenderedText get_renderedText() { }

	public string get_text() { }

	public override int GetHashCode() { }

	public void set_renderedText(RenderedText value) { }

	public void set_text(string value) { }

	public override string ToString() { }

}

