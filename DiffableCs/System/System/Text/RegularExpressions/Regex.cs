namespace System.Text.RegularExpressions;

public class Regex : T
{
	internal struct CachedCodeEntryKey : IEqualityComparer<TSource>
	{
		private readonly RegexOptions _options; //Field offset: 0x0
		private readonly string _cultureKey; //Field offset: 0x8
		private readonly string _pattern; //Field offset: 0x10

		public CachedCodeEntryKey(RegexOptions options, string cultureKey, string pattern) { }

		public override bool Equals(object obj) { }

		public bool Equals(CachedCodeEntryKey other) { }

		public override int GetHashCode() { }

		public static bool op_Equality(CachedCodeEntryKey left, CachedCodeEntryKey right) { }

	}

	private sealed class Enumerator : T, IEqualityComparer<TValue>, T
	{
		private readonly MatchCollection _collection; //Field offset: 0x10
		private int _index; //Field offset: 0x18

		public Match Current
		{
			 get { } //Length: 104
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 4
		}

		internal Enumerator(MatchCollection collection) { }

		public Match get_Current() { }

		public bool MoveNext() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private static int s_cacheSize; //Field offset: 0x0
	private static readonly Dictionary<CachedCodeEntryKey, CachedCodeEntry> s_cache; //Field offset: 0x8
	private static int s_cacheCount; //Field offset: 0x10
	private static CachedCodeEntry s_cacheFirst; //Field offset: 0x18
	private static CachedCodeEntry s_cacheLast; //Field offset: 0x20
	private static readonly TimeSpan s_maximumMatchTimeout; //Field offset: 0x28
	internal static readonly TimeSpan s_defaultMatchTimeout; //Field offset: 0x30
	public static readonly TimeSpan InfiniteMatchTimeout; //Field offset: 0x38
	protected internal TimeSpan internalMatchTimeout; //Field offset: 0x10
	protected internal string pattern; //Field offset: 0x18
	protected internal RegexOptions roptions; //Field offset: 0x20
	protected internal RegexRunnerFactory factory; //Field offset: 0x28
	protected internal Hashtable caps; //Field offset: 0x30
	protected internal Hashtable capnames; //Field offset: 0x38
	protected internal string[] capslist; //Field offset: 0x40
	protected internal int capsize; //Field offset: 0x48
	internal ExclusiveReference _runnerref; //Field offset: 0x50
	internal WeakReference<RegexReplacement> _replref; //Field offset: 0x58
	internal RegexCode _code; //Field offset: 0x60
	internal bool _refsInitialized; //Field offset: 0x68

	public RegexOptions Options
	{
		 get { } //Length: 8
	}

	public bool RightToLeft
	{
		 get { } //Length: 12
	}

	private static Regex() { }

	protected Regex() { }

	public Regex(string pattern) { }

	public Regex(string pattern, RegexOptions options) { }

	private Regex(string pattern, RegexOptions options, TimeSpan matchTimeout, bool addToCache) { }

	public static string Escape(string str) { }

	private void FillCacheDictionary() { }

	public RegexOptions get_Options() { }

	public bool get_RightToLeft() { }

	private CachedCodeEntry GetCachedCode(CachedCodeEntryKey key, bool isToAdd) { }

	private CachedCodeEntry GetCachedCodeEntryInternal(CachedCodeEntryKey key, bool isToAdd) { }

	public string GroupNameFromNumber(int i) { }

	public int GroupNumberFromName(string name) { }

	private static TimeSpan InitDefaultMatchTimeout() { }

	protected void InitializeReferences() { }

	public bool IsMatch(string input) { }

	public static bool IsMatch(string input, string pattern, RegexOptions options, TimeSpan matchTimeout) { }

	public static bool IsMatch(string input, string pattern) { }

	public bool IsMatch(string input, int startat) { }

	private static CachedCodeEntry LookupCachedAndPromote(CachedCodeEntryKey key) { }

	public static Match Match(string input, string pattern) { }

	public static Match Match(string input, string pattern, RegexOptions options, TimeSpan matchTimeout) { }

	public Match Match(string input, int startat) { }

	public Match Match(string input) { }

	public MatchCollection Matches(string input) { }

	public MatchCollection Matches(string input, int startat) { }

	public static string Replace(string input, string pattern, MatchEvaluator evaluator) { }

	public static string Replace(string input, string pattern, string replacement, RegexOptions options, TimeSpan matchTimeout) { }

	public string Replace(string input, MatchEvaluator evaluator, int count, int startat) { }

	public string Replace(string input, MatchEvaluator evaluator) { }

	public static string Replace(string input, string pattern, MatchEvaluator evaluator, RegexOptions options, TimeSpan matchTimeout) { }

	public string Replace(string input, string replacement, int count, int startat) { }

	public string Replace(string input, string replacement) { }

	private static string Replace(MatchEvaluator evaluator, Regex regex, string input, int count, int startat) { }

	public static string Replace(string input, string pattern, string replacement, RegexOptions options) { }

	public static string Replace(string input, string pattern, string replacement) { }

	internal Match Run(bool quick, int prevlen, string input, int beginning, int length, int startat) { }

	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo si, StreamingContext context) { }

	public override string ToString() { }

	private static bool TryGetCacheValue(CachedCodeEntryKey key, out CachedCodeEntry entry) { }

	private static bool TryGetCacheValueSmall(CachedCodeEntryKey key, out CachedCodeEntry entry) { }

	internal bool UseOptionInvariant() { }

	protected internal bool UseOptionR() { }

	protected internal static void ValidateMatchTimeout(TimeSpan matchTimeout) { }

}

