namespace Oculus.Platform.Models;

public class PurchaseV0
{
	private string <DeveloperPayload>k__BackingField; //Field offset: 0x10
	private DateTime <ExpirationTime>k__BackingField; //Field offset: 0x18
	private DateTime <GrantTime>k__BackingField; //Field offset: 0x20
	private string <PurchaseId>k__BackingField; //Field offset: 0x28
	private string <ReportingId>k__BackingField; //Field offset: 0x30
	private PurchaseItem <Item>k__BackingField; //Field offset: 0x38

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

	public PurchaseItem Item
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string PurchaseId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string ReportingId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public PurchaseV0() { }

	public string get_DeveloperPayload() { }

	public DateTime get_ExpirationTime() { }

	public DateTime get_GrantTime() { }

	public PurchaseItem get_Item() { }

	public string get_PurchaseId() { }

	public string get_ReportingId() { }

	public void set_DeveloperPayload(string value) { }

	public void set_ExpirationTime(DateTime value) { }

	public void set_GrantTime(DateTime value) { }

	public void set_Item(PurchaseItem value) { }

	public void set_PurchaseId(string value) { }

	public void set_ReportingId(string value) { }

	public string ToJson() { }

}

