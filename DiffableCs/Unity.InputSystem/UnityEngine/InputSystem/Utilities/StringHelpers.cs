namespace UnityEngine.InputSystem.Utilities;

[Extension]
internal static class StringHelpers
{
	[CompilerGenerated]
	private sealed class <Split>d__9 : Action<FrameOut<T>>, T, Action<FrameOut<T>>, T, Action<FrameOut<float>>
	{
		private int <>1__state; //Field offset: 0x10
		private string <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private string str; //Field offset: 0x28
		public string <>3__str; //Field offset: 0x30
		private Func<char, bool> predicate; //Field offset: 0x38
		public Func<char, bool> <>3__predicate; //Field offset: 0x40
		private int <length>5__2; //Field offset: 0x48
		private int <position>5__3; //Field offset: 0x4C

		private string System.Collections.Generic.IEnumerator<System.String>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <Split>d__9(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<string> System.Collections.Generic.IEnumerable<System.String>.GetEnumerator() { }

		[DebuggerHidden]
		private string System.Collections.Generic.IEnumerator<System.String>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	public delegate TypedRestore
	{

		public TypedRestore(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(ref T state, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(ref T state, IAsyncResult result) { }

		public virtual void Invoke(ref T state) { }

	}


	public static bool CharacterSeparatedListsHaveAtLeastOneCommonElement(string firstList, string secondList, char separator) { }

	[Extension]
	public static bool Contains(string str, char ch) { }

	[Extension]
	public static bool Contains(string str, string text, StringComparison comparison) { }

	[Extension]
	public static int CountOccurrences(string str, char ch) { }

	[Extension]
	public static string Escape(string str, string chars = null, string replacements = null) { }

	public static string ExpandTemplateString(string template, Func<string, string> mapFunc) { }

	public static bool FromNicifiedMemorySize(string text, out long result, long defaultMultiplier = null) { }

	[Extension]
	public static string GetPlural(string str) { }

	[Extension]
	public static bool InvariantEqualsIgnoreCase(string left, string right) { }

	[Extension]
	public static bool IsPrintable(char ch) { }

	public static string Join(IEnumerable<TValue> values, string separator) { }

	public static string Join(string separator, TValue[] values) { }

	public static string MakeUniqueName(string baseName, IEnumerable<TExisting> existingSet, Func<TExisting, string> getNameFunc) { }

	public static string NicifyMemorySize(long numBytes) { }

	public static int ParseInt(string str, int pos) { }

	public static string ReadStringFromBuffer(nint buffer, int bufferSize) { }

	public static string ReadStringFromBuffer(nint buffer, int bufferSize, ref uint offset) { }

	[Extension]
	[IteratorStateMachine(typeof(<Split>d__9))]
	public static IEnumerable<string> Split(string str, Func<char, bool> predicate) { }

	[Extension]
	[IteratorStateMachine(typeof(<Tokenize>d__8))]
	public static IEnumerable<Substring> Tokenize(string str) { }

	[Extension]
	public static string Unescape(string str, string chars = null, string replacements = null) { }

	[Extension]
	public static string WithAllWhitespaceStripped(string str) { }

	public static bool WriteStringToBuffer(string text, nint buffer, int bufferSizeInCharacters) { }

	public static bool WriteStringToBuffer(string text, nint buffer, int bufferSizeInCharacters, ref uint offset) { }

}

