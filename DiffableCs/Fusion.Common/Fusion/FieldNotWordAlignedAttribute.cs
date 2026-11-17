namespace Fusion;

[AttributeUsage(256, Inherited = False, AllowMultiple = False)]
[Conditional("FUSION_ANALYZER")]
internal sealed class FieldNotWordAlignedAttribute : Attribute
{

	public FieldNotWordAlignedAttribute() { }

}

