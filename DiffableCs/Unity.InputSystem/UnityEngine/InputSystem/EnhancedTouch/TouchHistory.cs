namespace UnityEngine.InputSystem.EnhancedTouch;

public struct TouchHistory : T, IEquatable<AdjustmentRule>, T, IEventWithResult<TResult>
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static TypedRestore<GlobalState> <>9__80_0; //Field offset: 0x8
		public static Action <>9__80_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <SaveAndResetState>b__80_0(ref GlobalState state) { }

		internal void <SaveAndResetState>b__80_1() { }

	}

	private readonly InputStateHistory<TouchState> m_History; //Field offset: 0x0
	private readonly Finger m_Finger; //Field offset: 0x8
	private readonly int m_Count; //Field offset: 0x10
	private readonly int m_StartIndex; //Field offset: 0x14
	private readonly uint m_Version; //Field offset: 0x18

	public int Count
	{
		 get { } //Length: 8
	}

	public Touch Item
	{
		 get { } //Length: 356
	}

	internal TouchHistory(Finger finger, InputStateHistory<TouchState> history, int startIndex = null, int count = null) { }

	internal void CheckValid() { }

	public int get_Count() { }

	public Touch get_Item(int index) { }

	public IEnumerator<Touch> GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

