namespace System.Runtime.InteropServices;

[Flags]
public enum DllImportSearchPath : int
{
	UseDllDirectoryForDependencies = null,
	ApplicationDirectory = null,
	UserDirectories = null,
	System32 = null,
	SafeDirectories = null,
	AssemblyDirectory = null,
	LegacyBehavior = null,
}

