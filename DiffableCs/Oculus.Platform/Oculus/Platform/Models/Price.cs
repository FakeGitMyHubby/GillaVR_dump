namespace Oculus.Platform.Models;

public class Price
{
	private uint <AmountInHundredths>k__BackingField; //Field offset: 0x10
	private string <Currency>k__BackingField; //Field offset: 0x18
	private string <Formatted>k__BackingField; //Field offset: 0x20

	public uint AmountInHundredths
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string Currency
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string Formatted
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Price() { }

	public uint get_AmountInHundredths() { }

	public string get_Currency() { }

	public string get_Formatted() { }

	public void set_AmountInHundredths(uint value) { }

	public void set_Currency(string value) { }

	public void set_Formatted(string value) { }

	public string ToJson() { }

}

