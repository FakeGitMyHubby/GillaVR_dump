namespace Newtonsoft.Json.Utilities;

internal class NoThrowSetBinderMember : SetMemberBinder
{
	private readonly SetMemberBinder _innerBinder; //Field offset: 0x28

	public NoThrowSetBinderMember(SetMemberBinder innerBinder) { }

	public override DynamicMetaObject FallbackSetMember(DynamicMetaObject target, DynamicMetaObject value, DynamicMetaObject errorSuggestion) { }

}

