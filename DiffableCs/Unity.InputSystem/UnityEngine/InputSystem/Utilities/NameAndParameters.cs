namespace UnityEngine.InputSystem.Utilities;

public struct NameAndParameters
{
	[CompilerGenerated]
	private sealed class <EveryNth>d__1`1 : Action<TResult>, T, Action<TState>, T, Action<T>
	{
		private int <>1__state; //Field offset: 0x0
		private TValue <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private IEnumerable<TValue> enumerable; //Field offset: 0x0
		public IEnumerable<TValue> <>3__enumerable; //Field offset: 0x0
		private int start; //Field offset: 0x0
		public int <>3__start; //Field offset: 0x0
		private int n; //Field offset: 0x0
		public int <>3__n; //Field offset: 0x0
		private int <index>5__2; //Field offset: 0x0
		private IEnumerator<TValue> <>7__wrap2; //Field offset: 0x0

		private TValue System.Collections.Generic.IEnumerator<TValue>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 68
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 164
		}

		[DebuggerHidden]
		public <EveryNth>d__1`1(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<TValue> System.Collections.Generic.IEnumerable<TValue>.GetEnumerator() { }

		[DebuggerHidden]
		private TValue System.Collections.Generic.IEnumerator<TValue>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private string <name>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ReadOnlyArray<NamedValue> <parameters>k__BackingField; //Field offset: 0x8

	public string name
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ReadOnlyArray<NamedValue> parameters
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 12
	}

	internal static NameAndParameters Create(string name, IList<NamedValue> parameters) { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_name() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ReadOnlyArray<NamedValue> get_parameters() { }

	public static NameAndParameters Parse(string text) { }

	public static IEnumerable<NameAndParameters> ParseMultiple(string text) { }

	internal static bool ParseMultiple(string text, ref List<NameAndParameters> list) { }

	internal static string ParseName(string text) { }

	private static NameAndParameters ParseNameAndParameters(string text, ref int index, bool nameOnly = null) { }

	[CompilerGenerated]
	public void set_name(string value) { }

	[CompilerGenerated]
	public void set_parameters(ReadOnlyArray<NamedValue> value) { }

	internal static string ToSerializableString(IEnumerable<NameAndParameters> list) { }

	public override string ToString() { }

}

