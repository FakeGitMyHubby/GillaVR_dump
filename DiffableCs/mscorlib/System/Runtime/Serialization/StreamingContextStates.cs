namespace System.Runtime.Serialization;

[ComVisible(True)]
[Flags]
public enum StreamingContextStates : int
{
	CrossProcess = null,
	CrossMachine = null,
	File = null,
	Persistence = null,
	Remoting = null,
	Other = null,
	Clone = null,
	CrossAppDomain = null,
	All = null,
}

