namespace UnityEngine.TextCore.LowLevel;

public struct GlyphAdjustmentRecord : PlayFabRequestEvent<RedeemGooglePlayInventoryItemsRequest>
{
	private uint m_GlyphIndex; //Field offset: 0x0
	private GlyphValueRecord m_GlyphValueRecord; //Field offset: 0x4

	public uint glyphIndex
	{
		 get { } //Length: 8
	}

	public GlyphValueRecord glyphValueRecord
	{
		 get { } //Length: 12
	}

	public GlyphAdjustmentRecord(uint glyphIndex, GlyphValueRecord glyphValueRecord) { }

	public override bool Equals(object obj) { }

	public bool Equals(GlyphAdjustmentRecord other) { }

	public uint get_glyphIndex() { }

	public GlyphValueRecord get_glyphValueRecord() { }

	public override int GetHashCode() { }

}

