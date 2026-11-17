namespace UnityEngine.TextCore;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "UnityEngine.IMGUIModule"})]
internal struct TextSpan
{
	public int startIndex; //Field offset: 0x0
	public int length; //Field offset: 0x4
	public nint fontAsset; //Field offset: 0x8
	public nint gradientAsset; //Field offset: 0x10
	public int fontSize; //Field offset: 0x18
	public Color32 color; //Field offset: 0x1C
	public FontStyles fontStyle; //Field offset: 0x20
	public TextFontWeight fontWeight; //Field offset: 0x24
	public int mspace; //Field offset: 0x28
	public TagUnitType mspaceUnitType; //Field offset: 0x2C
	public int cspace; //Field offset: 0x30
	public TagUnitType cspaceUnitType; //Field offset: 0x34
	public int linkID; //Field offset: 0x38
	public HorizontalAlignment alignment; //Field offset: 0x3C
	public Color32 highlightColor; //Field offset: 0x40
	public Vector4 highlightPadding; //Field offset: 0x44
	public GlyphMetrics spriteMetrics; //Field offset: 0x54
	public EntityId spriteID; //Field offset: 0x68
	public bool spriteTint; //Field offset: 0x70
	public int spriteScale; //Field offset: 0x74
	public Color32 spriteColor; //Field offset: 0x78
	public int margin; //Field offset: 0x7C
	public MarginDirection marginDirection; //Field offset: 0x80
	public TagUnitType marginUnitType; //Field offset: 0x84
	public int lineHeight; //Field offset: 0x88
	public TagUnitType lineHeightUnitType; //Field offset: 0x8C
	public int indent; //Field offset: 0x90
	public TagUnitType indentUnitType; //Field offset: 0x94
	public int vOffset; //Field offset: 0x98
	public TagUnitType vOffsetUnitType; //Field offset: 0x9C
	public sbyte subscriptNestingLevel; //Field offset: 0xA0
	public sbyte superscriptNestingLevel; //Field offset: 0xA1

	public override string ToString() { }

}

