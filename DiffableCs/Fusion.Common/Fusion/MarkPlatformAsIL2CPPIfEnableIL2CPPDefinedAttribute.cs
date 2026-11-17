namespace Fusion;

[AttributeUsage(1)]
[Conditional("ENABLE_IL2CPP")]
[Preserve]
public class MarkPlatformAsIL2CPPIfEnableIL2CPPDefinedAttribute : Attribute
{

	public MarkPlatformAsIL2CPPIfEnableIL2CPPDefinedAttribute() { }

}

