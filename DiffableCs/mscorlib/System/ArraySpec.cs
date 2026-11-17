namespace System;

internal class ArraySpec : T
{
	private int dimensions; //Field offset: 0x10
	private bool bound; //Field offset: 0x14

	internal ArraySpec(int dimensions, bool bound) { }

	public StringBuilder Append(StringBuilder sb) { }

	public Type Resolve(Type type) { }

	public override string ToString() { }

}

