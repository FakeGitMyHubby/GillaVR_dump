namespace System.Runtime.ConstrainedExecution;

public enum Consistency : int
{
	MayCorruptProcess = null,
	MayCorruptAppDomain = null,
	MayCorruptInstance = null,
	WillNotCorruptState = null,
}

