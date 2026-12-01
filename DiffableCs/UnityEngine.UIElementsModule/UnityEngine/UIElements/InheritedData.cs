namespace UnityEngine.UIElements;

internal struct InheritedData : IEnumerator<TValue>, T
{
	public Color color; //Field offset: 0x0
	public UnmanagedMaterialDefinition unityMaterial; //Field offset: 0x10
	public Color unityTextOutlineColor; //Field offset: 0x20
	public Length fontSize; //Field offset: 0x30
	public Length letterSpacing; //Field offset: 0x38
	public EntityId unityFont; //Field offset: 0x40
	public EntityId unityFontDefinition; //Field offset: 0x48
	public Length unityParagraphSpacing; //Field offset: 0x50
	public Length wordSpacing; //Field offset: 0x58
	public TextShadow textShadow; //Field offset: 0x60
	public EditorTextRenderingMode unityEditorTextRenderingMode; //Field offset: 0x7C
	public FontStyle unityFontStyleAndWeight; //Field offset: 0x80
	public TextAnchor unityTextAlign; //Field offset: 0x84
	public TextAutoSize unityTextAutoSize; //Field offset: 0x88
	public TextGeneratorType unityTextGenerator; //Field offset: 0x9C
	public float unityTextOutlineWidth; //Field offset: 0xA0
	public Visibility visibility; //Field offset: 0xA4
	public WhiteSpace whiteSpace; //Field offset: 0xA8
	private int __dummy; //Field offset: 0xAC

	public InheritedData Copy() { }

	public void CopyFrom(ref InheritedData other) { }

	public void Dispose() { }

	public bool Equals(InheritedData other) { }

	public override bool Equals(object obj) { }

	public InheritedData GetDefault() { }

	public override int GetHashCode() { }

	public static bool op_Equality(InheritedData lhs, InheritedData rhs) { }

}

