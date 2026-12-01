namespace Fusion.Analyzer;

public class StaticFieldAttribute : Attribute
{
	private readonly StaticFieldResetMode <Reset>k__BackingField; //Field offset: 0x10

	public StaticFieldResetMode Reset
	{
		 get { } //Length: 8
	}

	public StaticFieldAttribute(StaticFieldResetMode resetMode) { }

	public StaticFieldAttribute() { }

	public StaticFieldResetMode get_Reset() { }

}

