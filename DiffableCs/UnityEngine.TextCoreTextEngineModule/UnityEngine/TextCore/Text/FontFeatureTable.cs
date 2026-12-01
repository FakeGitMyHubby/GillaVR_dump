namespace UnityEngine.TextCore.Text;

public class FontFeatureTable
{
	internal class ParseError : List<Chunk>
	{
		public readonly int position; //Field offset: 0x10
		public readonly string message; //Field offset: 0x18

		protected virtual Type EqualityContract
		{
			 get { } //Length: 96
		}

		internal ParseError(string message, int position) { }

		public override bool Equals(object obj) { }

		public virtual bool Equals(ParseError other) { }

		protected virtual Type get_EqualityContract() { }

		public override int GetHashCode() { }

		protected virtual bool PrintMembers(StringBuilder builder) { }

		public override string ToString() { }

	}

	internal List<MultipleSubstitutionRecord> m_MultipleSubstitutionRecords; //Field offset: 0x10
	internal List<LigatureSubstitutionRecord> m_LigatureSubstitutionRecords; //Field offset: 0x18
	private List<GlyphPairAdjustmentRecord> m_GlyphPairAdjustmentRecords; //Field offset: 0x20
	internal List<MarkToBaseAdjustmentRecord> m_MarkToBaseAdjustmentRecords; //Field offset: 0x28
	internal List<MarkToMarkAdjustmentRecord> m_MarkToMarkAdjustmentRecords; //Field offset: 0x30
	internal Dictionary<uint, List<LigatureSubstitutionRecord>> m_LigatureSubstitutionRecordLookup; //Field offset: 0x38
	internal Dictionary<uint, GlyphPairAdjustmentRecord> m_GlyphPairAdjustmentRecordLookup; //Field offset: 0x40
	internal Dictionary<uint, MarkToBaseAdjustmentRecord> m_MarkToBaseAdjustmentRecordLookup; //Field offset: 0x48
	internal Dictionary<uint, MarkToMarkAdjustmentRecord> m_MarkToMarkAdjustmentRecordLookup; //Field offset: 0x50

	internal List<GlyphPairAdjustmentRecord> glyphPairAdjustmentRecords
	{
		 get { } //Length: 8
	}

	internal List<MarkToBaseAdjustmentRecord> MarkToBaseAdjustmentRecords
	{
		 get { } //Length: 8
	}

	internal List<MarkToMarkAdjustmentRecord> MarkToMarkAdjustmentRecords
	{
		 get { } //Length: 8
	}

	internal FontFeatureTable() { }

	internal List<GlyphPairAdjustmentRecord> get_glyphPairAdjustmentRecords() { }

	internal List<MarkToBaseAdjustmentRecord> get_MarkToBaseAdjustmentRecords() { }

	internal List<MarkToMarkAdjustmentRecord> get_MarkToMarkAdjustmentRecords() { }

	public void SortGlyphPairAdjustmentRecords() { }

	public void SortMarkToBaseAdjustmentRecords() { }

	public void SortMarkToMarkAdjustmentRecords() { }

}

