namespace System.Text.RegularExpressions;

internal sealed class RegexCode
{
	public readonly int[] Codes; //Field offset: 0x10
	public readonly string[] Strings; //Field offset: 0x18
	public readonly int TrackCount; //Field offset: 0x20
	public readonly Hashtable Caps; //Field offset: 0x28
	public readonly int CapSize; //Field offset: 0x30
	public readonly Nullable<RegexPrefix> FCPrefix; //Field offset: 0x38
	public readonly RegexBoyerMoore BMPrefix; //Field offset: 0x50
	public readonly int Anchors; //Field offset: 0x58
	public readonly bool RightToLeft; //Field offset: 0x5C

	public RegexCode(int[] codes, List<string> stringlist, int trackcount, Hashtable caps, int capsize, RegexBoyerMoore bmPrefix, Nullable<RegexPrefix> fcPrefix, int anchors, bool rightToLeft) { }

	public static bool OpcodeBacktracks(int Op) { }

}

