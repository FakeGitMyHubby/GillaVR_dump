namespace UnityEngine.InputForUI;

internal struct KeyEvent : PlayFabRequestEvent<LoginWithAppleRequest>
{
	public struct <buttons>e__FixedBuffer
	{
		public byte FixedElementField; //Field offset: 0x0

	}

	public enum Type : int
	{
		KeyPressed = null,
		KeyRepeated = null,
		KeyReleased = null,
		State = null,
	}

	public Type type; //Field offset: 0x0
	public KeyCode keyCode; //Field offset: 0x4
	public ButtonsState buttonsState; //Field offset: 0x8
	private DiscreteTime <timestamp>k__BackingField; //Field offset: 0x30
	private EventSource <eventSource>k__BackingField; //Field offset: 0x38
	private uint <playerId>k__BackingField; //Field offset: 0x3C
	private EventModifiers <eventModifiers>k__BackingField; //Field offset: 0x40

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

	public EventModifiers get_eventModifiers() { }

	public EventSource get_eventSource() { }

	public void set_eventModifiers(EventModifiers value) { }

	public void set_eventSource(EventSource value) { }

	public void set_playerId(uint value) { }

	public void set_timestamp(DiscreteTime value) { }

	public override string ToString() { }

}

