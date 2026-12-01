namespace System.Runtime.CompilerServices;

public sealed class DecimalConstantAttribute : Attribute
{
	private decimal _dec; //Field offset: 0x10

	public decimal Value
	{
		 get { } //Length: 12
	}

	public DecimalConstantAttribute(byte scale, byte sign, uint hi, uint mid, uint low) { }

	public decimal get_Value() { }

}

