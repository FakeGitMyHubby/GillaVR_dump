namespace System.Reflection;

[Flags]
internal enum PInfo : int
{
	Attributes = null,
	GetMethod = null,
	SetMethod = null,
	ReflectedType = null,
	DeclaringType = null,
	Name = null,
}

