namespace System.Reflection;

[Flags]
public enum ExceptionHandlingClauseOptions : int
{
	Clause = null,
	Filter = null,
	Finally = null,
	Fault = null,
}

