namespace Oculus.Platform.Models;

[Preserve]
public class PurchaseItem
{
	[CompilerGenerated]
	private string <Sku>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ProductType <Type>k__BackingField; //Field offset: 0x18

	[JsonProperty("sku")]
	[Preserve]
	public string Sku
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("type")]
	[Preserve]
	public ProductType Type
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public PurchaseItem() { }

	[CompilerGenerated]
	public string get_Sku() { }

	[CompilerGenerated]
	public ProductType get_Type() { }

	[CompilerGenerated]
	public void set_Sku(string value) { }

	[CompilerGenerated]
	public void set_Type(ProductType value) { }

	public string ToJson() { }

}

