namespace System;

internal class PointerSpec : IComparer<U>
{
	private int pointer_level; //Field offset: 0x10

	internal PointerSpec(int pointer_level) { }

	public StringBuilder Append(StringBuilder sb) { }

	public Type Resolve(Type type) { }

	public override string ToString() { }

}

