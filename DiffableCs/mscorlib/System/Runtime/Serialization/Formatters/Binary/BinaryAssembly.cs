namespace System.Runtime.Serialization.Formatters.Binary;

internal sealed class BinaryAssembly
{
	internal int assemId; //Field offset: 0x10
	internal string assemblyString; //Field offset: 0x18

	internal BinaryAssembly() { }

	public void Dump() { }

	public void Read(__BinaryParser input) { }

	internal void Set(int assemId, string assemblyString) { }

	public void Write(__BinaryWriter sout) { }

}

