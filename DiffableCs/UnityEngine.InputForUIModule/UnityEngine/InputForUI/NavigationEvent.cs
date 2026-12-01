namespace UnityEngine.InputForUI;

internal struct NavigationEvent : T
{
	public struct ButtonsState
	{
		private sealed class <GetAllPressed>d__8 : T, PlayFabRequestEvent<LoginWithAndroidDeviceIDRequest>, T, PlayFabRequestEvent<LoginWithAppleRequest>, T
		{
			private int <>1__state; //Field offset: 0x10
			private KeyCode <>2__current; //Field offset: 0x14
			private int <>l__initialThreadId; //Field offset: 0x18
			public ButtonsState <>4__this; //Field offset: 0x1C
			public ButtonsState <>3__<>4__this; //Field offset: 0x44
			private uint <index>5__2; //Field offset: 0x6C

			private KeyCode System.Collections.Generic.IEnumerator<UnityEngine.KeyCode>.Current
			{
				 get { } //Length: 8
			}

			private object System.Collections.IEnumerator.Current
			{
				 get { } //Length: 92
			}

			public <GetAllPressed>d__8(int <>1__state) { }

			private bool MoveNext() { }

			private IEnumerator<KeyCode> System.Collections.Generic.IEnumerable<UnityEngine.KeyCode>.GetEnumerator() { }

			private KeyCode System.Collections.Generic.IEnumerator<UnityEngine.KeyCode>.get_Current() { }

			private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

			private object System.Collections.IEnumerator.get_Current() { }

			private void System.Collections.IEnumerator.Reset() { }

			private void System.IDisposable.Dispose() { }

		}

		public enum Modifiers : uint
		{
			LeftShift = null,
			RightShift = null,
			Shift = null,
			LeftCtrl = null,
			RightCtrl = null,
			Ctrl = null,
			LeftAlt = null,
			RightAlt = null,
			Alt = null,
			LeftMeta = null,
			RightMeta = null,
			Meta = null,
			CapsLock = null,
			Numlock = null,
			FunctionKey = null,
			Numeric = null,
		}

		private <buttons>e__FixedBuffer buttons; //Field offset: 0x0

		private void ClearUnchecked(uint index) { }

		public IEnumerable<KeyCode> GetAllPressed() { }

		private bool GetUnchecked(uint index) { }

		public bool IsPressed(KeyCode keyCode) { }

		public void Reset() { }

		public void SetPressed(KeyCode keyCode, bool pressed) { }

		private void SetUnchecked(uint index) { }

		internal static bool ShouldBeProcessed(KeyCode keyCode) { }

		public override string ToString() { }

	}

	public enum Type : int
	{
		Move = null,
		Submit = null,
		Cancel = null,
	}

	public Type type; //Field offset: 0x0
	public Direction direction; //Field offset: 0x4
	public bool shouldBeUsed; //Field offset: 0x8
	private DiscreteTime <timestamp>k__BackingField; //Field offset: 0x10
	private EventSource <eventSource>k__BackingField; //Field offset: 0x18
	private uint <playerId>k__BackingField; //Field offset: 0x1C
	private EventModifiers <eventModifiers>k__BackingField; //Field offset: 0x20

	public EventModifiers eventModifiers
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public EventSource eventSource
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public uint playerId
	{
		 set { } //Length: 8
	}

	public DiscreteTime timestamp
	{
		 set { } //Length: 8
	}

	internal static Direction DetermineMoveDirection(Vector2 vec, float deadZone = null) { }

	public EventModifiers get_eventModifiers() { }

	public EventSource get_eventSource() { }

	public void set_eventModifiers(EventModifiers value) { }

	public void set_eventSource(EventSource value) { }

	public void set_playerId(uint value) { }

	public void set_timestamp(DiscreteTime value) { }

	public override string ToString() { }

}

