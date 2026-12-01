namespace JetBrains.Annotations;

public sealed class UsedImplicitlyAttribute : Attribute
{
	private readonly ImplicitUseKindFlags <UseKindFlags>k__BackingField; //Field offset: 0x10
	private readonly ImplicitUseTargetFlags <TargetFlags>k__BackingField; //Field offset: 0x14

	public UsedImplicitlyAttribute() { }

	public UsedImplicitlyAttribute(ImplicitUseKindFlags useKindFlags, ImplicitUseTargetFlags targetFlags) { }

}

