namespace UnityEngine.InputSystem;

[Extension]
public static class InputControlPath
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Substring, string> <>9__7_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <get_usages>b__7_0(Substring x) { }

	}

	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Substring, string> <>9__9_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <TryGetDeviceUsages>b__9_0(Substring x) { }

	}

	[Flags]
	public enum HumanReadableStringOptions : int
	{
		None = null,
		OmitDevice = null,
		UseShortNames = null,
	}

	public struct ParsedPathComponent
	{
		private struct Enumerator : T11, T, T11
		{
			private readonly ulong* m_Indices; //Field offset: 0x0
			private readonly int m_Count; //Field offset: 0x0
			private int m_Current; //Field offset: 0x0

			public TControl Current
			{
				 get { } //Length: 136
			}

			private object System.Collections.IEnumerator.Current
			{
				 get { } //Length: 56
			}

			public Enumerator(InputControlList<TControl> list) { }

			public void Dispose() { }

			public TControl get_Current() { }

			public bool MoveNext() { }

			public void Reset() { }

			private object System.Collections.IEnumerator.get_Current() { }

		}

		internal Substring m_Layout; //Field offset: 0x0
		internal InlinedArray<Substring> m_Usages; //Field offset: 0x10
		internal Substring m_Name; //Field offset: 0x30
		internal Substring m_DisplayName; //Field offset: 0x40

		public string displayName
		{
			 get { } //Length: 12
		}

		internal bool isDoubleWildcard
		{
			 get { } //Length: 100
		}

		internal bool isWildcard
		{
			 get { } //Length: 100
		}

		public string layout
		{
			 get { } //Length: 8
		}

		public string name
		{
			 get { } //Length: 12
		}

		public IEnumerable<string> usages
		{
			 get { } //Length: 312
		}

		private static bool ComparePathElementToString(Substring pathElement, string element) { }

		public string get_displayName() { }

		internal bool get_isDoubleWildcard() { }

		internal bool get_isWildcard() { }

		public string get_layout() { }

		public string get_name() { }

		public IEnumerable<string> get_usages() { }

		public bool Matches(InputControl control) { }

		internal string ToHumanReadableString(string parentLayoutName, string parentControlPath, out string referencedLayoutName, out string controlPath, HumanReadableStringOptions options) { }

		private static string ToHumanReadableString(Substring substring) { }

	}

	internal enum PathComponentType : int
	{
		Name = null,
		DisplayName = null,
		Usage = null,
		Layout = null,
	}

	private struct PathParser
	{
		private string path; //Field offset: 0x0
		private int length; //Field offset: 0x8
		private int leftIndexInPath; //Field offset: 0xC
		private int rightIndexInPath; //Field offset: 0x10
		public ParsedPathComponent current; //Field offset: 0x18

		public bool isAtEnd
		{
			 get { } //Length: 20
		}

		public PathParser(string path) { }

		public bool get_isAtEnd() { }

		public bool MoveToNextComponent() { }

		private Substring ParseComponentPart(char terminator) { }

	}

	public const string Wildcard = null; //Field offset: 0x0
	public const string DoubleWildcard = null; //Field offset: 0x0
	public const char Separator = null; //Field offset: 0x0
	internal const char SeparatorReplacement = null; //Field offset: 0x0

	[Extension]
	internal static string CleanSlashes(string pathComponent) { }

	public static string Combine(InputControl parent, string path) { }

	private static bool ControlLayoutMatchesPathComponent(ref ControlItem controlItem, ref PathParser parser) { }

	private static string FindControlLayoutRecursive(ref PathParser parser, string layoutName) { }

	private static string FindControlLayoutRecursive(ref PathParser parser, InputControlLayout layout) { }

	private static TControl MatchByUsageAtDeviceRootRecursive(InputDevice device, string path, int indexInPath, ref InputControlList<TControl> matches, bool matchMultiple) { }

	private static TControl MatchChildrenRecursive(InputControl control, string path, int indexInPath, ref InputControlList<TControl> matches, bool matchMultiple) { }

	internal static bool MatchControlComponent(ref ParsedPathComponent expectedControlComponent, ref ControlItem controlItem, bool matchAlias = null) { }

	private static TControl MatchControlsRecursive(InputControl control, string path, int indexInPath, ref InputControlList<TControl> matches, bool matchMultiple) { }

	public static bool Matches(string expected, InputControl control) { }

	public static bool MatchesPrefix(string expected, InputControl control) { }

	private static bool MatchesRecursive(ref PathParser parser, InputControl currentControl, bool prefixOnly = null) { }

	internal static bool MatchPathComponent(string component, string path, ref int indexInPath, PathComponentType componentType, int startIndexInComponent = null) { }

	[IteratorStateMachine(typeof(<Parse>d__34))]
	public static IEnumerable<ParsedPathComponent> Parse(string path) { }

	private static bool PathComponentCanYieldMultipleMatches(string path, int indexInPath) { }

	private static bool StringMatches(Substring str, InternedString matchTo) { }

	public static string ToHumanReadableString(string path, out string deviceLayoutName, out string controlPath, HumanReadableStringOptions options = null, InputControl control = null) { }

	public static string ToHumanReadableString(string path, HumanReadableStringOptions options = null, InputControl control = null) { }

	public static InputControl TryFindChild(InputControl control, string path, int indexInPath = null) { }

	public static TControl TryFindChild(InputControl control, string path, int indexInPath = null) { }

	public static TControl TryFindControl(InputControl control, string path, int indexInPath = null) { }

	public static InputControl TryFindControl(InputControl control, string path, int indexInPath = null) { }

	public static int TryFindControls(InputControl control, string path, int indexInPath, ref InputControlList<TControl> matches) { }

	public static InputControl[] TryFindControls(InputControl control, string path, int indexInPath = null) { }

	public static int TryFindControls(InputControl control, string path, ref InputControlList<InputControl> matches, int indexInPath = null) { }

	public static string TryGetControlLayout(string path) { }

	public static string TryGetDeviceLayout(string path) { }

	public static string[] TryGetDeviceUsages(string path) { }

}

