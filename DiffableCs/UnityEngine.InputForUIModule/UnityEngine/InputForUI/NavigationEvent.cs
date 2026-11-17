namespace UnityEngine.InputForUI;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
internal struct NavigationEvent : IEquatable<T>
{
	public struct ButtonsState
	{
		[CompilerGenerated]
		private sealed class <GetAllPressed>d__8 : IEquatable<TKey>, T, IEquatable<T>, T, IEquatable<T>
		{
			private int <>1__state; //Field offset: 0x10
			private KeyCode <>2__current; //Field offset: 0x14
			private int <>l__initialThreadId; //Field offset: 0x18
			public ButtonsState <>4__this; //Field offset: 0x1C
			public ButtonsState <>3__<>4__this; //Field offset: 0x44
			private uint <index>5__2; //Field offset: 0x6C

			private KeyCode System.Collections.Generic.IEnumerator<UnityEngine.KeyCode>.Current
			{
				[DebuggerHidden]
				 get { } //Length: 8
			}

			private object System.Collections.IEnumerator.Current
			{
				[DebuggerHidden]
				 get { } //Length: 92
			}

			[DebuggerHidden]
			public <GetAllPressed>d__8(int <>1__state) { }

			private bool MoveNext() { }

			[DebuggerHidden]
			private IEnumerator<KeyCode> System.Collections.Generic.IEnumerable<UnityEngine.KeyCode>.GetEnumerator() { }

			[DebuggerHidden]
			private KeyCode System.Collections.Generic.IEnumerator<UnityEngine.KeyCode>.get_Current() { }

			[DebuggerHidden]
			private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

			[DebuggerHidden]
			private object System.Collections.IEnumerator.get_Current() { }

			[DebuggerHidden]
			private void System.Collections.IEnumerator.Reset() { }

			[DebuggerHidden]
			private void System.IDisposable.Dispose() { }

		}

		[Flags]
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

		[FixedBuffer(typeof(byte), 40)]
		private <buttons>e__FixedBuffer buttons; //Field offset: 0x0

		private void ClearUnchecked(uint index) { }

		[IteratorStateMachine(typeof(<GetAllPressed>d__8))]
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
	[CompilerGenerated]
	private DiscreteTime <timestamp>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private EventSource <eventSource>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private uint <playerId>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private EventModifiers <eventModifiers>k__BackingField; //Field offset: 0x20

	public EventModifiers eventModifiers
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public EventSource eventSource
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public uint playerId
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public DiscreteTime timestamp
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal static Direction DetermineMoveDirection(Vector2 vec, float deadZone = null) { }

	[CompilerGenerated]
	[IsReadOnly]
	public EventModifiers get_eventModifiers() { }

	[CompilerGenerated]
	[IsReadOnly]
	public EventSource get_eventSource() { }

	[CompilerGenerated]
	public void set_eventModifiers(EventModifiers value) { }

	[CompilerGenerated]
	public void set_eventSource(EventSource value) { }

	[CompilerGenerated]
	public void set_playerId(uint value) { }

	[CompilerGenerated]
	public void set_timestamp(DiscreteTime value) { }

	public override string ToString() { }

}

