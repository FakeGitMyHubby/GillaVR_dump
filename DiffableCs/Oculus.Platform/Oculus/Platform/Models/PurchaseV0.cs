namespace Oculus.Platform.Models;

[Preserve]
public class PurchaseV0
{
	[CompilerGenerated]
	private string <DeveloperPayload>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private DateTime <ExpirationTime>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private DateTime <GrantTime>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <PurchaseId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <ReportingId>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private PurchaseItem <Item>k__BackingField; //Field offset: 0x38

	[JsonProperty("developer_payload")]
	[Preserve]
	public string DeveloperPayload
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonConverter(typeof(UnixDateTimeConverter))]
	[JsonProperty("expiration_time")]
	[Preserve]
	public DateTime ExpirationTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonConverter(typeof(UnixDateTimeConverter))]
	[JsonProperty("grant_time")]
	[Preserve]
	public DateTime GrantTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("item")]
	[Preserve]
	public PurchaseItem Item
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("id")]
	[Preserve]
	public string PurchaseId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("reporting_id")]
	[Preserve]
	public string ReportingId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public PurchaseV0() { }

	[CompilerGenerated]
	public string get_DeveloperPayload() { }

	[CompilerGenerated]
	public DateTime get_ExpirationTime() { }

	[CompilerGenerated]
	public DateTime get_GrantTime() { }

	[CompilerGenerated]
	public PurchaseItem get_Item() { }

	[CompilerGenerated]
	public string get_PurchaseId() { }

	[CompilerGenerated]
	public string get_ReportingId() { }

	[CompilerGenerated]
	public void set_DeveloperPayload(string value) { }

	[CompilerGenerated]
	public void set_ExpirationTime(DateTime value) { }

	[CompilerGenerated]
	public void set_GrantTime(DateTime value) { }

	[CompilerGenerated]
	public void set_Item(PurchaseItem value) { }

	[CompilerGenerated]
	public void set_PurchaseId(string value) { }

	[CompilerGenerated]
	public void set_ReportingId(string value) { }

	public string ToJson() { }

}

