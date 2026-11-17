namespace Oculus.Platform.Models;

[Preserve]
public class Purchase
{
	[CompilerGenerated]
	private string <DeveloperPayload>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private DateTime <ExpirationTime>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private DateTime <GrantTime>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <ID>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <ReportingId>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <Sku>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private ProductType <Type>k__BackingField; //Field offset: 0x40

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

	[JsonProperty("id")]
	[Preserve]
	public string ID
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

	public Purchase() { }

	[CompilerGenerated]
	public string get_DeveloperPayload() { }

	[CompilerGenerated]
	public DateTime get_ExpirationTime() { }

	[CompilerGenerated]
	public DateTime get_GrantTime() { }

	[CompilerGenerated]
	public string get_ID() { }

	[CompilerGenerated]
	public string get_ReportingId() { }

	[CompilerGenerated]
	public string get_Sku() { }

	[CompilerGenerated]
	public ProductType get_Type() { }

	[CompilerGenerated]
	public void set_DeveloperPayload(string value) { }

	[CompilerGenerated]
	public void set_ExpirationTime(DateTime value) { }

	[CompilerGenerated]
	public void set_GrantTime(DateTime value) { }

	[CompilerGenerated]
	public void set_ID(string value) { }

	[CompilerGenerated]
	public void set_ReportingId(string value) { }

	[CompilerGenerated]
	public void set_Sku(string value) { }

	[CompilerGenerated]
	public void set_Type(ProductType value) { }

	public string ToJson() { }

}

