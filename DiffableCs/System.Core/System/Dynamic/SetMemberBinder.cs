namespace System.Dynamic;

public abstract class SetMemberBinder : DynamicMetaObjectBinder
{
	private readonly string <Name>k__BackingField; //Field offset: 0x18
	private readonly bool <IgnoreCase>k__BackingField; //Field offset: 0x20

	public bool IgnoreCase
	{
		 get { } //Length: 8
	}

	internal sealed override bool IsStandardBinder
	{
		 get { } //Length: 8
	}

	public string Name
	{
		 get { } //Length: 8
	}

	public sealed override Type ReturnType
	{
		 get { } //Length: 48
	}

	protected SetMemberBinder(string name, bool ignoreCase) { }

	public sealed override DynamicMetaObject Bind(DynamicMetaObject target, DynamicMetaObject[] args) { }

	public DynamicMetaObject FallbackSetMember(DynamicMetaObject target, DynamicMetaObject value) { }

	public abstract DynamicMetaObject FallbackSetMember(DynamicMetaObject target, DynamicMetaObject value, DynamicMetaObject errorSuggestion) { }

	public bool get_IgnoreCase() { }

	internal sealed override bool get_IsStandardBinder() { }

	public string get_Name() { }

	public sealed override Type get_ReturnType() { }

}

