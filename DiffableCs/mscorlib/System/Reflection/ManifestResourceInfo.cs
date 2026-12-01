namespace System.Reflection;

public class ManifestResourceInfo
{
	private readonly Assembly <ReferencedAssembly>k__BackingField; //Field offset: 0x10
	private readonly string <FileName>k__BackingField; //Field offset: 0x18
	private readonly ResourceLocation <ResourceLocation>k__BackingField; //Field offset: 0x20

	public virtual string FileName
	{
		 get { } //Length: 8
	}

	public virtual Assembly ReferencedAssembly
	{
		 get { } //Length: 8
	}

	public virtual ResourceLocation ResourceLocation
	{
		 get { } //Length: 8
	}

	public ManifestResourceInfo(Assembly containingAssembly, string containingFileName, ResourceLocation resourceLocation) { }

	public virtual string get_FileName() { }

	public virtual Assembly get_ReferencedAssembly() { }

	public virtual ResourceLocation get_ResourceLocation() { }

}

