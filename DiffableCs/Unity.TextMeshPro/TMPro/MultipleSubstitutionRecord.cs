namespace TMPro;

public struct MultipleSubstitutionRecord
{
	[SerializeField]
	private uint m_TargetGlyphID; //Field offset: 0x0
	[SerializeField]
	private uint[] m_SubstituteGlyphIDs; //Field offset: 0x8

	public uint[] substituteGlyphIDs
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public uint targetGlyphID
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public uint[] get_substituteGlyphIDs() { }

	public uint get_targetGlyphID() { }

	public void set_substituteGlyphIDs(uint[] value) { }

	public void set_targetGlyphID(uint value) { }

}

