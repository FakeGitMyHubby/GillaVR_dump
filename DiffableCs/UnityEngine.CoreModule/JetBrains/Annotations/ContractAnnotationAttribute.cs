namespace JetBrains.Annotations;

[AttributeUsage(64, AllowMultiple = True)]
public sealed class ContractAnnotationAttribute : Attribute
{
	[CompilerGenerated]
	private readonly string <Contract>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <ForceFullStates>k__BackingField; //Field offset: 0x18

	public ContractAnnotationAttribute(string contract) { }

	public ContractAnnotationAttribute(string contract, bool forceFullStates) { }

}

