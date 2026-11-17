namespace System.Text.RegularExpressions;

public class Match : Group
{
	[CompilerGenerated]
	private static readonly Match <Empty>k__BackingField; //Field offset: 0x0
	internal GroupCollection _groupcoll; //Field offset: 0x38
	internal Regex _regex; //Field offset: 0x40
	internal int _textbeg; //Field offset: 0x48
	internal int _textpos; //Field offset: 0x4C
	internal int _textend; //Field offset: 0x50
	internal int _textstart; //Field offset: 0x54
	internal int[][] _matches; //Field offset: 0x58
	internal int[] _matchcount; //Field offset: 0x60
	internal bool _balancing; //Field offset: 0x68

	public static Match Empty
	{
		[CompilerGenerated]
		 get { } //Length: 88
	}

	public virtual GroupCollection Groups
	{
		 get { } //Length: 120
	}

	private static Match() { }

	internal Match(Regex regex, int capcount, string text, int begpos, int len, int startpos) { }

	internal Match() { }

	internal virtual void AddMatch(int cap, int start, int len) { }

	internal virtual void BalanceMatch(int cap) { }

	[CompilerGenerated]
	public static Match get_Empty() { }

	public virtual GroupCollection get_Groups() { }

	internal virtual ReadOnlySpan<char> GroupToStringImpl(int groupnum) { }

	internal virtual bool IsMatched(int cap) { }

	internal ReadOnlySpan<char> LastGroupToStringImpl() { }

	internal virtual int MatchIndex(int cap) { }

	internal virtual int MatchLength(int cap) { }

	public Match NextMatch() { }

	internal virtual void RemoveMatch(int cap) { }

	internal virtual void Reset(Regex regex, string text, int textbeg, int textend, int textstart) { }

	internal virtual void Tidy(int textpos) { }

}

