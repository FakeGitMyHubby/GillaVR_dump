namespace UnityEngine.TextCore.Text;

[Obsolete("Unicode line breaking rules are now handled natively by Advanced Text Generator (ATG). This type is no longer required.", False)]
public class UnicodeLineBreakingRules
{
	[SerializeField]
	private TextAsset m_UnicodeLineBreakingRules; //Field offset: 0x10
	[SerializeField]
	private TextAsset m_LeadingCharacters; //Field offset: 0x18
	[SerializeField]
	private TextAsset m_FollowingCharacters; //Field offset: 0x20
	[SerializeField]
	private bool m_UseModernHangulLineBreakingRules; //Field offset: 0x28
	private HashSet<uint> m_LeadingCharactersLookup; //Field offset: 0x30
	private HashSet<uint> m_FollowingCharactersLookup; //Field offset: 0x38

	internal HashSet<uint> followingCharactersLookup
	{
		 get { } //Length: 36
	}

	internal HashSet<uint> leadingCharactersLookup
	{
		 get { } //Length: 36
	}

	public bool useModernHangulLineBreakingRules
	{
		 get { } //Length: 8
	}

	public UnicodeLineBreakingRules() { }

	internal HashSet<uint> get_followingCharactersLookup() { }

	internal HashSet<uint> get_leadingCharactersLookup() { }

	public bool get_useModernHangulLineBreakingRules() { }

	private static HashSet<uint> GetCharacters(TextAsset file) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal void LoadLineBreakingRules() { }

}

