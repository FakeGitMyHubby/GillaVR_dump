namespace Oculus.Platform.Models;

public class PurchaseItem
{
	private string <Sku>k__BackingField; //Field offset: 0x10
	private ProductType <Type>k__BackingField; //Field offset: 0x18

	public string Sku
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ProductType Type
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public PurchaseItem() { }

	public string get_Sku() { }

	public ProductType get_Type() { }

	public void set_Sku(string value) { }

	public void set_Type(ProductType value) { }

	public string ToJson() { }

}

