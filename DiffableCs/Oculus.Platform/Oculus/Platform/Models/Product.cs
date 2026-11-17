namespace Oculus.Platform.Models;

[Preserve]
public class Product
{
	[CompilerGenerated]
	private BillingPlanList <BillingPlansOptional>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ContentRating <ContentRatingOptional>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <CoverUrl>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <Description>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <FormattedPrice>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <IconUrl>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private Price <Price>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private string <ShortDescription>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private string <Sku>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private ProductType <Type>k__BackingField; //Field offset: 0x60

	[JsonProperty("billing_plans")]
	[Preserve]
	public BillingPlanList BillingPlansOptional
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("content_rating")]
	[Preserve]
	public ContentRating ContentRatingOptional
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("cover_url")]
	[Preserve]
	public string CoverUrl
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("description")]
	[Preserve]
	public string Description
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("formatted_price")]
	[Preserve]
	public string FormattedPrice
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("icon_url")]
	[Preserve]
	public string IconUrl
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("name")]
	[Preserve]
	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("price")]
	[Preserve]
	public Price Price
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("short_description")]
	[Preserve]
	public string ShortDescription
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

	[JsonConverter(typeof(EnumDescriptionConverter`1<Oculus.Platform.ProductType>))]
	[JsonProperty("type")]
	[Preserve]
	public ProductType Type
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Product() { }

	[CompilerGenerated]
	public BillingPlanList get_BillingPlansOptional() { }

	[CompilerGenerated]
	public ContentRating get_ContentRatingOptional() { }

	[CompilerGenerated]
	public string get_CoverUrl() { }

	[CompilerGenerated]
	public string get_Description() { }

	[CompilerGenerated]
	public string get_FormattedPrice() { }

	[CompilerGenerated]
	public string get_IconUrl() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public Price get_Price() { }

	[CompilerGenerated]
	public string get_ShortDescription() { }

	[CompilerGenerated]
	public string get_Sku() { }

	[CompilerGenerated]
	public ProductType get_Type() { }

	[CompilerGenerated]
	public void set_BillingPlansOptional(BillingPlanList value) { }

	[CompilerGenerated]
	public void set_ContentRatingOptional(ContentRating value) { }

	[CompilerGenerated]
	public void set_CoverUrl(string value) { }

	[CompilerGenerated]
	public void set_Description(string value) { }

	[CompilerGenerated]
	public void set_FormattedPrice(string value) { }

	[CompilerGenerated]
	public void set_IconUrl(string value) { }

	[CompilerGenerated]
	public void set_Name(string value) { }

	[CompilerGenerated]
	public void set_Price(Price value) { }

	[CompilerGenerated]
	public void set_ShortDescription(string value) { }

	[CompilerGenerated]
	public void set_Sku(string value) { }

	[CompilerGenerated]
	public void set_Type(ProductType value) { }

	public string ToJson() { }

}

