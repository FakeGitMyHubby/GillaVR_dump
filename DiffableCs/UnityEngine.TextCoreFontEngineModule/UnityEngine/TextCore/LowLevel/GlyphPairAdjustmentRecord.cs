namespace UnityEngine.TextCore.LowLevel;

[DebuggerDisplay("First glyphIndex = {m_FirstAdjustmentRecord.m_GlyphIndex},  Second glyphIndex = {m_SecondAdjustmentRecord.m_GlyphIndex}")]
[UsedByNativeCode]
public struct GlyphPairAdjustmentRecord : IEquatable<AnimationMotionXToDeltaPlayable>
{
	[NativeName("firstAdjustmentRecord")]
	[SerializeField]
	private GlyphAdjustmentRecord m_FirstAdjustmentRecord; //Field offset: 0x0
	[NativeName("secondAdjustmentRecord")]
	[SerializeField]
	private GlyphAdjustmentRecord m_SecondAdjustmentRecord; //Field offset: 0x14
	[SerializeField]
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

	[ExcludeFromDocs]
	public override bool Equals(object obj) { }

	[ExcludeFromDocs]
	public bool Equals(GlyphPairAdjustmentRecord other) { }

	public FontFeatureLookupFlags get_featureLookupFlags() { }

	public GlyphAdjustmentRecord get_firstAdjustmentRecord() { }

	public GlyphAdjustmentRecord get_secondAdjustmentRecord() { }

	[ExcludeFromDocs]
	public override int GetHashCode() { }

	public void set_firstAdjustmentRecord(GlyphAdjustmentRecord value) { }

}

