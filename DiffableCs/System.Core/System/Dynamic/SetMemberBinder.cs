namespace System.Dynamic;

public abstract class SetMemberBinder : DynamicMetaObjectBinder
{
	[CompilerGenerated]
	private readonly string <Name>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly bool <IgnoreCase>k__BackingField; //Field offset: 0x20

	public bool IgnoreCase
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal sealed override bool IsStandardBinder
	{
		 get { } //Length: 8
	}

	public string Name
	{
		[CompilerGenerated]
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

	[CompilerGenerated]
	public bool get_IgnoreCase() { }

	internal sealed override bool get_IsStandardBinder() { }

	[CompilerGenerated]
	public string get_Name() { }

	public sealed override Type get_ReturnType() { }

}

