namespace UnityEngine.InputSystem.LowLevel;

public struct InputEventListener : <>c__55<TKey, TValue>
{
	private struct Enumerator : <>c__3<TKey, TValue>, T, <>c__3<TEvent, TResult>
	{
		private readonly InputEvent* m_Buffer; //Field offset: 0x0
		private readonly int m_EventCount; //Field offset: 0x8
		private InputEvent* m_CurrentEvent; //Field offset: 0x10
		private int m_CurrentIndex; //Field offset: 0x18

		public InputEventPtr Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 92
		}

		public Enumerator(InputEventBuffer buffer) { }

		public void Dispose() { }

		public InputEventPtr get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	internal class ObserverState
	{
		public InlinedArray<IObserver<InputEventPtr>> observers; //Field offset: 0x10
		public Action<InputEventPtr, InputDevice> onEventDelegate; //Field offset: 0x28

		public ObserverState() { }

		[CompilerGenerated]
		private void <.ctor>b__2_0(InputEventPtr eventPtr, InputDevice device) { }

	}

	internal static ObserverState s_ObserverState; //Field offset: 0x0

	public static InputEventListener op_Addition(InputEventListener _, Action<InputEventPtr, InputDevice> callback) { }

	public static InputEventListener op_Subtraction(InputEventListener _, Action<InputEventPtr, InputDevice> callback) { }

	public IDisposable Subscribe(IObserver<InputEventPtr> observer) { }

}

