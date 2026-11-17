namespace Oculus.Platform.Models;

[Preserve]
public class Price
{
	[CompilerGenerated]
	private uint <AmountInHundredths>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Currency>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <Formatted>k__BackingField; //Field offset: 0x20

	[JsonProperty("amount_in_hundredths")]
	[Preserve]
	public uint AmountInHundredths
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("currency")]
	[Preserve]
	public string Currency
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("formatted")]
	[Preserve]
	public string Formatted
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Price() { }

	[CompilerGenerated]
	public uint get_AmountInHundredths() { }

	[CompilerGenerated]
	public string get_Currency() { }

	[CompilerGenerated]
	public string get_Formatted() { }

	[CompilerGenerated]
	public void set_AmountInHundredths(uint value) { }

	[CompilerGenerated]
	public void set_Currency(string value) { }

	[CompilerGenerated]
	public void set_Formatted(string value) { }

	public string ToJson() { }

}

