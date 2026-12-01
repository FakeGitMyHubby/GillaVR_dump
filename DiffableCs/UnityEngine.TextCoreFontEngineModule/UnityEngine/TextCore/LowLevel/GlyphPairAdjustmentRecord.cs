namespace UnityEngine.TextCore.LowLevel;

public struct GlyphPairAdjustmentRecord : T
{
	private GlyphAdjustmentRecord m_FirstAdjustmentRecord; //Field offset: 0x0
	private GlyphAdjustmentRecord m_SecondAdjustmentRecord; //Field offset: 0x14
	private FontFeatureLookupFlags m_FeatureLookupFlags; //Field offset: 0x28

	public FontFeatureLookupFlags featureLookupFlags
	{
		 get { } //Length: 8
	}

	public GlyphAdjustmentRecord firstAdjustmentRecord
	{
		 get { } //Length: 20
		 set { } //Length: 20
	}

	public GlyphAdjustmentRecord secondAdjustmentRecord
	{
		 get { } //Length: 20
	}

	public GlyphPairAdjustmentRecord(GlyphAdjustmentRecord firstAdjustmentRecord, GlyphAdjustmentRecord secondAdjustmentRecord) { }

	public override bool Equals(object obj) { }

	public bool Equals(GlyphPairAdjustmentRecord other) { }

	public FontFeatureLookupFlags get_featureLookupFlags() { }

	public GlyphAdjustmentRecord get_firstAdjustmentRecord() { }

	public GlyphAdjustmentRecord get_secondAdjustmentRecord() { }

	public override int GetHashCode() { }

	public void set_firstAdjustmentRecord(GlyphAdjustmentRecord value) { }

}

