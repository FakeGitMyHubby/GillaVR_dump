namespace System.Reflection;

[Flags]
public enum MemberTypes : int
{
	Constructor = null,
	Event = null,
	Field = null,
	Method = null,
	Property = null,
	TypeInfo = null,
	Custom = null,
	NestedType = null,
	All = null,
}

