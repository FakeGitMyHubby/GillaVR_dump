namespace UnityEngine.ProBuilder;

internal class Changelog
{
	private const string k_ChangelogEntryPattern = null; //Field offset: 0x0
	private const string k_VersionInfoPattern = null; //Field offset: 0x0
	private const string k_VersionDatePattern = null; //Field offset: 0x0
	[SerializeField]
	private List<ChangelogEntry> m_Entries; //Field offset: 0x10

	public ReadOnlyCollection<ChangelogEntry> entries
	{
		 get { } //Length: 124
	}

	public Changelog(string log) { }

	private ChangelogEntry CreateEntry(string version, string contents) { }

	public ReadOnlyCollection<ChangelogEntry> get_entries() { }

}

