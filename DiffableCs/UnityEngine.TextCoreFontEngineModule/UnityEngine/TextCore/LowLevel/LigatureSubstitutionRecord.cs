namespace UnityEngine.TextCore.LowLevel;

[UsedByNativeCode]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.TextCoreTextEngineModule", "UnityEditor.TextCoreTextEngineModule"})]
internal struct LigatureSubstitutionRecord : T
{
	[NativeName("componentGlyphs")]
	[SerializeField]
	private uint[] m_ComponentGlyphIDs; //Field offset: 0x0
	[NativeName("ligatureGlyph")]
	[SerializeField]
	private uint m_LigatureGlyphID; //Field offset: 0x8

	public uint[] componentGlyphIDs
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public uint ligatureGlyphID
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool Equals(LigatureSubstitutionRecord other) { }

	public override bool Equals(object obj) { }

	public uint[] get_componentGlyphIDs() { }

	public uint get_ligatureGlyphID() { }

	public override int GetHashCode() { }

	public static bool op_Equality(LigatureSubstitutionRecord lhs, LigatureSubstitutionRecord rhs) { }

	public void set_componentGlyphIDs(uint[] value) { }

	public void set_ligatureGlyphID(uint value) { }

}

