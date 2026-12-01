namespace UnityEngine.InputSystem;

public abstract class InputProcessor
{
	private sealed class <Parse>d__34 : T, IEquatable<ShadowSplitData>, T, IEquatable<float>, T
	{
		private int <>1__state; //Field offset: 0x10
		private ParsedPathComponent <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x68
		private string path; //Field offset: 0x70
		public string <>3__path; //Field offset: 0x78
		private PathParser <parser>5__2; //Field offset: 0x80

		private ParsedPathComponent System.Collections.Generic.IEnumerator<UnityEngine.InputSystem.InputControlPath.ParsedPathComponent>.Current
		{
			 get { } //Length: 16
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 100
		}

		public <Parse>d__34(int <>1__state) { }

		private bool MoveNext() { }

		private IEnumerator<ParsedPathComponent> System.Collections.Generic.IEnumerable<UnityEngine.InputSystem.InputControlPath.ParsedPathComponent>.GetEnumerator() { }

		private ParsedPathComponent System.Collections.Generic.IEnumerator<UnityEngine.InputSystem.InputControlPath.ParsedPathComponent>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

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

