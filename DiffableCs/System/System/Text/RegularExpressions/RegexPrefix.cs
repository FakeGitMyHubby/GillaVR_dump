namespace System.Text.RegularExpressions;

internal struct RegexPrefix
{
	private static readonly RegexPrefix <Empty>k__BackingField; //Field offset: 0x0
	private readonly bool <CaseInsensitive>k__BackingField; //Field offset: 0x0
	private readonly string <Prefix>k__BackingField; //Field offset: 0x8

	internal bool CaseInsensitive
	{
		 get { } //Length: 8
	}

	internal static RegexPrefix Empty
	{
		 get { } //Length: 88
	}

	internal string Prefix
	{
		 get { } //Length: 8
	}

	private static RegexPrefix() { }

	internal RegexPrefix(string prefix, bool ci) { }

	internal bool get_CaseInsensitive() { }

	internal static RegexPrefix get_Empty() { }

	internal string get_Prefix() { }

}

