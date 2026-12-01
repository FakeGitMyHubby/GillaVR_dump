namespace UnityEngine;

internal struct AssemblyFullName
{
	public string Name; //Field offset: 0x0
	public AssemblyVersion Version; //Field offset: 0x8
	public string PublicKeyToken; //Field offset: 0x10
	public string Culture; //Field offset: 0x18

	public override bool Equals(object other) { }

	public override int GetHashCode() { }

	public override string ToString() { }

}

