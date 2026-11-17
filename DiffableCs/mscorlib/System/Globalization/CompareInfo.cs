namespace System.Globalization;

public class CompareInfo : T
{
	private const CompareOptions ValidIndexMaskOffFlags = null; //Field offset: 0x0
	private const CompareOptions ValidCompareMaskOffFlags = null; //Field offset: 0x0
	private const CompareOptions ValidHashCodeOfStringMaskOffFlags = null; //Field offset: 0x0
	private const CompareOptions ValidSortkeyCtorMaskOffFlags = null; //Field offset: 0x0
	internal static readonly CompareInfo Invariant; //Field offset: 0x0
	private static Dictionary<string, ISimpleCollator> collators; //Field offset: 0x8
	private static bool managedCollation; //Field offset: 0x10
	private static bool managedCollationChecked; //Field offset: 0x11
	[OptionalField(VersionAdded = 2)]
	private string m_name; //Field offset: 0x10
	private string _sortName; //Field offset: 0x18
	[OptionalField(VersionAdded = 3)]
	private SortVersion m_SortVersion; //Field offset: 0x20
	private int culture; //Field offset: 0x28
	private ISimpleCollator collator; //Field offset: 0x30

	public virtual string Name
	{
		 get { } //Length: 140
	}

	private static bool UseManagedCollation
	{
		 get { } //Length: 332
	}

	private static CompareInfo() { }

	internal CompareInfo() { }

	internal CompareInfo(CultureInfo culture) { }

	public virtual int Compare(string string1, int offset1, int length1, string string2, int offset2, int length2, CompareOptions options) { }

	internal int Compare(ReadOnlySpan<char> string1, string string2, CompareOptions options) { }

	public virtual int Compare(string string1, string string2, CompareOptions options) { }

	public virtual int Compare(string string1, string string2) { }

	internal int CompareOptionIgnoreCase(ReadOnlySpan<char> string1, ReadOnlySpan<char> string2) { }

	internal int CompareOptionNone(ReadOnlySpan<char> string1, ReadOnlySpan<char> string2) { }

	internal static int CompareOrdinalIgnoreCase(ReadOnlySpan<char> strA, ReadOnlySpan<char> strB) { }

	internal static int CompareOrdinalIgnoreCase(string strA, int indexA, int lengthA, string strB, int indexB, int lengthB) { }

	private int CompareString(ReadOnlySpan<char> string1, ReadOnlySpan<char> string2, CompareOptions options) { }

	private int CompareString(ReadOnlySpan<char> string1, string string2, CompareOptions options) { }

	private static int CompareStringOrdinalIgnoreCase(char* pString1, int length1, char* pString2, int length2) { }

	private SortKey CreateSortKey(string source, CompareOptions options) { }

	private SortKey CreateSortKeyCore(string source, CompareOptions options) { }

	private bool EndsWith(string source, string suffix, CompareOptions options) { }

	private bool EndsWith(ReadOnlySpan<char> source, ReadOnlySpan<char> suffix, CompareOptions options) { }

	public override bool Equals(object value) { }

	public virtual string get_Name() { }

	private static bool get_UseManagedCollation() { }

	private ISimpleCollator GetCollator() { }

	public static CompareInfo GetCompareInfo(string name) { }

	public override int GetHashCode() { }

	public virtual int GetHashCode(string source, CompareOptions options) { }

	internal int GetHashCodeOfString(string source, CompareOptions options) { }

	internal int GetHashCodeOfStringCore(string source, CompareOptions options) { }

	internal static int GetIgnoreCaseHash(string source) { }

	public virtual SortKey GetSortKey(string source, CompareOptions options) { }

	public virtual int IndexOf(string source, char value, CompareOptions options) { }

	public virtual int IndexOf(string source, string value, CompareOptions options) { }

	public virtual int IndexOf(string source, char value, int startIndex, int count, CompareOptions options) { }

	public virtual int IndexOf(string source, string value, int startIndex, int count, CompareOptions options) { }

	internal int IndexOf(ReadOnlySpan<char> source, ReadOnlySpan<char> value, CompareOptions options) { }

	internal int IndexOf(string source, string value, int startIndex, int count, CompareOptions options, int* matchLengthPtr) { }

	private int IndexOfCore(string source, string target, int startIndex, int count, CompareOptions options, int* matchLengthPtr) { }

	private int IndexOfCore(ReadOnlySpan<char> source, ReadOnlySpan<char> target, CompareOptions options, int* matchLengthPtr) { }

	internal int IndexOfOrdinal(ReadOnlySpan<char> source, ReadOnlySpan<char> value, bool ignoreCase) { }

	internal int IndexOfOrdinal(string source, string value, int startIndex, int count, bool ignoreCase) { }

	internal static int IndexOfOrdinalCore(string source, string value, int startIndex, int count, bool ignoreCase) { }

	private int IndexOfOrdinalCore(ReadOnlySpan<char> source, ReadOnlySpan<char> value, bool ignoreCase) { }

	private void InitSort(CultureInfo culture) { }

	private static int internal_compare(string str1, int offset1, int length1, string str2, int offset2, int length2, CompareOptions options) { }

	private static int internal_compare_icall(char* str1, int length1, char* str2, int length2, CompareOptions options) { }

	private int internal_compare_managed(string str1, int offset1, int length1, string str2, int offset2, int length2, CompareOptions options) { }

	private int internal_compare_switch(string str1, int offset1, int length1, string str2, int offset2, int length2, CompareOptions options) { }

	private static int internal_index(string source, int sindex, int count, string value, bool first) { }

	private static int internal_index_icall(char* source, int sindex, int count, char* value, int value_length, bool first) { }

	private int internal_index_managed(string s1, int sindex, int count, string s2, CompareOptions opt, bool first) { }

	private int internal_index_switch(string s1, int sindex, int count, string s2, CompareOptions opt, bool first) { }

	private SortKey InvariantCreateSortKey(string source, CompareOptions options) { }

	private static int InvariantFindString(char* source, int sourceCount, char* value, int valueCount, bool ignoreCase, bool start) { }

	internal static int InvariantIndexOf(string source, string value, int startIndex, int count, bool ignoreCase) { }

	internal static int InvariantIndexOf(ReadOnlySpan<char> source, ReadOnlySpan<char> value, bool ignoreCase) { }

	internal static int InvariantLastIndexOf(string source, string value, int startIndex, int count, bool ignoreCase) { }

	private static char InvariantToUpper(char c) { }

	internal bool IsPrefix(ReadOnlySpan<char> source, ReadOnlySpan<char> prefix, CompareOptions options) { }

	public virtual bool IsPrefix(string source, string prefix, CompareOptions options) { }

	internal bool IsSuffix(ReadOnlySpan<char> source, ReadOnlySpan<char> suffix, CompareOptions options) { }

	public virtual bool IsSuffix(string source, string suffix, CompareOptions options) { }

	public virtual int LastIndexOf(string source, string value, int startIndex, int count, CompareOptions options) { }

	private int LastIndexOfCore(string source, string target, int startIndex, int count, CompareOptions options) { }

	internal int LastIndexOfOrdinal(string source, string value, int startIndex, int count, bool ignoreCase) { }

	internal static int LastIndexOfOrdinalCore(string source, string value, int startIndex, int count, bool ignoreCase) { }

	private void OnDeserialized() { }

	[OnDeserialized]
	private void OnDeserialized(StreamingContext ctx) { }

	[OnDeserializing]
	private void OnDeserializing(StreamingContext ctx) { }

	[OnSerializing]
	private void OnSerializing(StreamingContext ctx) { }

	private bool StartsWith(string source, string prefix, CompareOptions options) { }

	private bool StartsWith(ReadOnlySpan<char> source, ReadOnlySpan<char> prefix, CompareOptions options) { }

	private void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

	public override string ToString() { }

}

