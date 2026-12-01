namespace Newtonsoft.Json.Utilities;

internal class NoThrowGetBinderMember : GetMemberBinder
{
	private readonly GetMemberBinder _innerBinder; //Field offset: 0x28

	public NoThrowGetBinderMember(GetMemberBinder innerBinder) { }

	public override DynamicMetaObject FallbackGetMember(DynamicMetaObject target, DynamicMetaObject errorSuggestion) { }

}

