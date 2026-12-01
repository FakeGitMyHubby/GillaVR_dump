namespace UnityEngine.InputForUI;

internal struct CommandEvent : T
{
	public enum Type : int
	{
		Validate = null,
		Execute = null,
	}

	public Type type; //Field offset: 0x0
	public Command command; //Field offset: 0x4
	private DiscreteTime <timestamp>k__BackingField; //Field offset: 0x8
	private EventSource <eventSource>k__BackingField; //Field offset: 0x10
	private uint <playerId>k__BackingField; //Field offset: 0x14
	private EventModifiers <eventModifiers>k__BackingField; //Field offset: 0x18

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

