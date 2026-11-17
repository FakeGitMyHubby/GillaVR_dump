namespace System.Reflection;

public class ManifestResourceInfo
{
	[CompilerGenerated]
	private readonly Assembly <ReferencedAssembly>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <FileName>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly ResourceLocation <ResourceLocation>k__BackingField; //Field offset: 0x20

	public virtual string FileName
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public virtual Assembly ReferencedAssembly
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public virtual ResourceLocation ResourceLocation
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ManifestResourceInfo(Assembly containingAssembly, string containingFileName, ResourceLocation resourceLocation) { }

	[CompilerGenerated]
	public virtual string get_FileName() { }

	[CompilerGenerated]
	public virtual Assembly get_ReferencedAssembly() { }

	[CompilerGenerated]
	public virtual ResourceLocation get_ResourceLocation() { }

}

