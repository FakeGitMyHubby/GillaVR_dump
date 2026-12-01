namespace System.ComponentModel.Design.Serialization;

public sealed class InstanceDescriptor
{
	private readonly ICollection <Arguments>k__BackingField; //Field offset: 0x10
	private readonly bool <IsComplete>k__BackingField; //Field offset: 0x18
	private readonly MemberInfo <MemberInfo>k__BackingField; //Field offset: 0x20

	public ICollection Arguments
	{
		 get { } //Length: 8
	}

	public MemberInfo MemberInfo
	{
		 get { } //Length: 8
	}

	public InstanceDescriptor(MemberInfo member, ICollection arguments) { }

	public InstanceDescriptor(MemberInfo member, ICollection arguments, bool isComplete) { }

	public ICollection get_Arguments() { }

	public MemberInfo get_MemberInfo() { }

	public object Invoke() { }

}

