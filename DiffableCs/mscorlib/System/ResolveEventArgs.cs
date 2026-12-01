namespace System;

public class ResolveEventArgs : EventArgs
{
	private readonly string <Name>k__BackingField; //Field offset: 0x10
	private readonly Assembly <RequestingAssembly>k__BackingField; //Field offset: 0x18

	public ResolveEventArgs(string name) { }

	public ResolveEventArgs(string name, Assembly requestingAssembly) { }

}

