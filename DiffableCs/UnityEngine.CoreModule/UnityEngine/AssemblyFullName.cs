namespace UnityEngine;

[NativeHeader("Runtime/Mono/AssemblyFullName.h")]
[RequiredByNativeCode(GenerateProxy = True)]
internal struct AssemblyFullName
{
	[NativeName("name")]
	public string Name; //Field offset: 0x0
	[NativeName("version")]
	public AssemblyVersion Version; //Field offset: 0x8
	[NativeName("publicKeyToken")]
	public string PublicKeyToken; //Field offset: 0x10
	[NativeName("culture")]
	public string Culture; //Field offset: 0x18

	public override bool Equals(object other) { }

	public override int GetHashCode() { }

	public override string ToString() { }

}

