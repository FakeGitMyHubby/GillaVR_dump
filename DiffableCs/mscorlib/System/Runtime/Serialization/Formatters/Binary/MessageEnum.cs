namespace System.Runtime.Serialization.Formatters.Binary;

[Flags]
internal enum MessageEnum : int
{
	NoArgs = null,
	ArgsInline = null,
	ArgsIsArray = null,
	ArgsInArray = null,
	NoContext = null,
	ContextInline = null,
	ContextInArray = null,
	MethodSignatureInArray = null,
	PropertyInArray = null,
	NoReturnValue = null,
	ReturnValueVoid = null,
	ReturnValueInline = null,
	ReturnValueInArray = null,
	ExceptionInArray = null,
	GenericMethod = null,
}

