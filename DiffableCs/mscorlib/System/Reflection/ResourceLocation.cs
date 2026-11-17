namespace System.Reflection;

[Flags]
public enum ResourceLocation : int
{
	ContainedInAnotherAssembly = null,
	ContainedInManifestFile = null,
	Embedded = null,
}

