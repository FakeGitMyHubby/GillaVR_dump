namespace System.IO;

public class EnumerationOptions
{
	private static readonly EnumerationOptions <Compatible>k__BackingField; //Field offset: 0x0
	private static readonly EnumerationOptions <CompatibleRecursive>k__BackingField; //Field offset: 0x8
	private static readonly EnumerationOptions <Default>k__BackingField; //Field offset: 0x10
	private bool <RecurseSubdirectories>k__BackingField; //Field offset: 0x10
	private bool <IgnoreInaccessible>k__BackingField; //Field offset: 0x11
	private FileAttributes <AttributesToSkip>k__BackingField; //Field offset: 0x14
	private MatchType <MatchType>k__BackingField; //Field offset: 0x18
	private MatchCasing <MatchCasing>k__BackingField; //Field offset: 0x1C
	private bool <ReturnSpecialDirectories>k__BackingField; //Field offset: 0x20

	public FileAttributes AttributesToSkip
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal static EnumerationOptions Compatible
	{
		 get { } //Length: 88
	}

	internal static EnumerationOptions Default
	{
		 get { } //Length: 88
	}

	public bool IgnoreInaccessible
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public MatchCasing MatchCasing
	{
		 get { } //Length: 8
	}

	public MatchType MatchType
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool RecurseSubdirectories
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool ReturnSpecialDirectories
	{
		 get { } //Length: 8
	}

	private static EnumerationOptions() { }

	public EnumerationOptions() { }

	public FileAttributes get_AttributesToSkip() { }

	internal static EnumerationOptions get_Compatible() { }

	internal static EnumerationOptions get_Default() { }

	public bool get_IgnoreInaccessible() { }

	public MatchCasing get_MatchCasing() { }

	public MatchType get_MatchType() { }

	public bool get_RecurseSubdirectories() { }

	public bool get_ReturnSpecialDirectories() { }

	public void set_AttributesToSkip(FileAttributes value) { }

	public void set_IgnoreInaccessible(bool value) { }

	public void set_MatchType(MatchType value) { }

	public void set_RecurseSubdirectories(bool value) { }

}

