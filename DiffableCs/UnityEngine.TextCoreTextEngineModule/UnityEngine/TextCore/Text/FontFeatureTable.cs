namespace UnityEngine.TextCore.Text;

[Obsolete("Font feature tables and OTL feature tags are obsolete. OpenType layout is now handled natively by Advanced Text Generator (ATG).", False)]
public class FontFeatureTable
{
	[Nullable(0)]
	internal class ParseError : T
	{
		public readonly int position; //Field offset: 0x10
		public readonly string message; //Field offset: 0x18

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 96
		}

		internal ParseError(string message, int position) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ParseError other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public override int GetHashCode() { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public override string ToString() { }

	}

	[SerializeField]
	internal List<MultipleSubstitutionRecord> m_MultipleSubstitutionRecords; //Field offset: 0x10
	[SerializeField]
	internal List<LigatureSubstitutionRecord> m_LigatureSubstitutionRecords; //Field offset: 0x18
	[SerializeField]
	private List<GlyphPairAdjustmentRecord> m_GlyphPairAdjustmentRecords; //Field offset: 0x20
	[SerializeField]
	internal List<MarkToBaseAdjustmentRecord> m_MarkToBaseAdjustmentRecords; //Field offset: 0x28
	[SerializeField]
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

