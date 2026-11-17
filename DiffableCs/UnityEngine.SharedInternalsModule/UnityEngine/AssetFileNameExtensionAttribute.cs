namespace UnityEngine;

[AttributeUsage(4, Inherited = False)]
[VisibleToOtherModules]
internal sealed class AssetFileNameExtensionAttribute : Attribute
{
	[CompilerGenerated]
	private readonly string <preferredExtension>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IEnumerable<string> <otherExtensions>k__BackingField; //Field offset: 0x18

	public AssetFileNameExtensionAttribute(string preferredExtension, string[] otherExtensions) { }

}

