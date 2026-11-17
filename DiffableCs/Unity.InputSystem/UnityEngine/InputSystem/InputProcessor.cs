namespace UnityEngine.InputSystem;

public abstract class InputProcessor
{
	[CompilerGenerated]
	private sealed class <Parse>d__34 : T11, T, T11, T, T12
	{
		private int <>1__state; //Field offset: 0x10
		private ParsedPathComponent <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x68
		private string path; //Field offset: 0x70
		public string <>3__path; //Field offset: 0x78
		private PathParser <parser>5__2; //Field offset: 0x80

		private ParsedPathComponent System.Collections.Generic.IEnumerator<UnityEngine.InputSystem.InputControlPath.ParsedPathComponent>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 16
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 100
		}

		[DebuggerHidden]
		public <Parse>d__34(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<ParsedPathComponent> System.Collections.Generic.IEnumerable<UnityEngine.InputSystem.InputControlPath.ParsedPathComponent>.GetEnumerator() { }

		[DebuggerHidden]
		private ParsedPathComponent System.Collections.Generic.IEnumerator<UnityEngine.InputSystem.InputControlPath.ParsedPathComponent>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	internal static TypeTable s_Processors; //Field offset: 0x0

	public virtual CachingPolicy cachingPolicy
	{
		 get { } //Length: 8
	}

	protected InputProcessor() { }

	public virtual CachingPolicy get_cachingPolicy() { }

	internal static Type GetValueTypeFromType(Type processorType) { }

	public abstract void Process(void* buffer, int bufferSize, InputControl control) { }

	public abstract object ProcessAsObject(object value, InputControl control) { }

}

