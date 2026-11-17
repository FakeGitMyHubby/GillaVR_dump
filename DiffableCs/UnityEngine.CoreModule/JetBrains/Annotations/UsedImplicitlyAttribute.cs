namespace JetBrains.Annotations;

[AttributeUsage(32767, Inherited = False)]
public sealed class UsedImplicitlyAttribute : Attribute
{
	[CompilerGenerated]
	private readonly ImplicitUseKindFlags <UseKindFlags>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ImplicitUseTargetFlags <TargetFlags>k__BackingField; //Field offset: 0x14

	public UsedImplicitlyAttribute() { }

	public UsedImplicitlyAttribute(ImplicitUseKindFlags useKindFlags, ImplicitUseTargetFlags targetFlags) { }

}

