namespace Fusion.Analyzer;

[AttributeUsage(32)]
[Conditional("false")]
public class StaticConstructorAttribute : Attribute
{

	public StaticConstructorAttribute() { }

}

