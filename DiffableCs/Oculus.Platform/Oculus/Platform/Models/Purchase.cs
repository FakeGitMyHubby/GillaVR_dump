namespace Oculus.Platform.Models;

public class Purchase
{
	private string <DeveloperPayload>k__BackingField; //Field offset: 0x10
	private DateTime <ExpirationTime>k__BackingField; //Field offset: 0x18
	private DateTime <GrantTime>k__BackingField; //Field offset: 0x20
	private string <ID>k__BackingField; //Field offset: 0x28
	private string <ReportingId>k__BackingField; //Field offset: 0x30
	private string <Sku>k__BackingField; //Field offset: 0x38
	private ProductType <Type>k__BackingField; //Field offset: 0x40

	public string DeveloperPayload
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DateTime ExpirationTime
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DateTime GrantTime
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string ID
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string ReportingId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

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

	public Purchase() { }

	public string get_DeveloperPayload() { }

	public DateTime get_ExpirationTime() { }

	public DateTime get_GrantTime() { }

	public string get_ID() { }

	public string get_ReportingId() { }

	public string get_Sku() { }

	public ProductType get_Type() { }

	public void set_DeveloperPayload(string value) { }

	public void set_ExpirationTime(DateTime value) { }

	public void set_GrantTime(DateTime value) { }

	public void set_ID(string value) { }

	public void set_ReportingId(string value) { }

	public void set_Sku(string value) { }

	public void set_Type(ProductType value) { }

	public string ToJson() { }

}

