namespace System;

public sealed class CLSCompliantAttribute : Attribute
{
	private bool _compliant; //Field offset: 0x10

	public CLSCompliantAttribute(bool isCompliant) { }

}

