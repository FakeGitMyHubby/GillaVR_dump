namespace System.Linq.Expressions;

public abstract class MemberBinding
{
	private readonly MemberBindingType <BindingType>k__BackingField; //Field offset: 0x10
	private readonly MemberInfo <Member>k__BackingField; //Field offset: 0x18

	public MemberBindingType BindingType
	{
		 get { } //Length: 8
	}

	public MemberInfo Member
	{
		 get { } //Length: 8
	}

	public MemberBindingType get_BindingType() { }

	public MemberInfo get_Member() { }

}

