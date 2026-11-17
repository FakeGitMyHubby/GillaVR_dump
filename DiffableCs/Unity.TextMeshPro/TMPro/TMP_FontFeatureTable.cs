namespace TMPro;

public class TMP_FontFeatureTable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public int left; //Field offset: 0x10
		public int right; //Field offset: 0x14

		public <>c__DisplayClass5_0() { }

		internal bool <RemoveKerningPair>b__0(KerningPair item) { }

	}

	[SerializeField]
	internal List<MultipleSubstitutionRecord> m_MultipleSubstitutionRecords; //Field offset: 0x10
	[SerializeField]
	internal List<LigatureSubstitutionRecord> m_LigatureSubstitutionRecords; //Field offset: 0x18
	[SerializeField]
	internal List<GlyphPairAdjustmentRecord> m_GlyphPairAdjustmentRecords; //Field offset: 0x20
	[SerializeField]
	internal List<MarkToBaseAdjustmentRecord> m_MarkToBaseAdjustmentRecords; //Field offset: 0x28
	[SerializeField]
	internal List<MarkToMarkAdjustmentRecord> m_MarkToMarkAdjustmentRecords; //Field offset: 0x30
	internal Dictionary<uint, List<LigatureSubstitutionRecord>> m_LigatureSubstitutionRecordLookup; //Field offset: 0x38
	internal Dictionary<uint, GlyphPairAdjustmentRecord> m_GlyphPairAdjustmentRecordLookup; //Field offset: 0x40
	internal Dictionary<uint, MarkToBaseAdjustmentRecord> m_MarkToBaseAdjustmentRecordLookup; //Field offset: 0x48
	internal Dictionary<uint, MarkToMarkAdjustmentRecord> m_MarkToMarkAdjustmentRecordLookup; //Field offset: 0x50

	public List<GlyphPairAdjustmentRecord> glyphPairAdjustmentRecords
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public List<LigatureSubstitutionRecord> ligatureRecords
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public List<MarkToBaseAdjustmentRecord> MarkToBaseAdjustmentRecords
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public List<MarkToMarkAdjustmentRecord> MarkToMarkAdjustmentRecords
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public List<MultipleSubstitutionRecord> multipleSubstitutionRecords
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public TMP_FontFeatureTable() { }

	public List<GlyphPairAdjustmentRecord> get_glyphPairAdjustmentRecords() { }

	public List<LigatureSubstitutionRecord> get_ligatureRecords() { }

	public List<MarkToBaseAdjustmentRecord> get_MarkToBaseAdjustmentRecords() { }

	public List<MarkToMarkAdjustmentRecord> get_MarkToMarkAdjustmentRecords() { }

	public List<MultipleSubstitutionRecord> get_multipleSubstitutionRecords() { }

	public void set_glyphPairAdjustmentRecords(List<GlyphPairAdjustmentRecord> value) { }

	public void set_ligatureRecords(List<LigatureSubstitutionRecord> value) { }

	public void set_MarkToBaseAdjustmentRecords(List<MarkToBaseAdjustmentRecord> value) { }

	public void set_MarkToMarkAdjustmentRecords(List<MarkToMarkAdjustmentRecord> value) { }

	public void set_multipleSubstitutionRecords(List<MultipleSubstitutionRecord> value) { }

	public void SortGlyphPairAdjustmentRecords() { }

	public void SortMarkToBaseAdjustmentRecords() { }

	public void SortMarkToMarkAdjustmentRecords() { }

}

