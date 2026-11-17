namespace UnityEngine.InputForUI;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
internal struct CommandEvent : IEquatable<T>
{
	public enum Type : int
	{
		Validate = null,
		Execute = null,
	}

	public Type type; //Field offset: 0x0
	public Command command; //Field offset: 0x4
	[CompilerGenerated]
	private DiscreteTime <timestamp>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private EventSource <eventSource>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private uint <playerId>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private EventModifiers <eventModifiers>k__BackingField; //Field offset: 0x18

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

