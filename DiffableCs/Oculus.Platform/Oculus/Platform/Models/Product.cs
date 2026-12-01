namespace Oculus.Platform.Models;

public class Product
{
	private BillingPlanList <BillingPlansOptional>k__BackingField; //Field offset: 0x10
	private ContentRating <ContentRatingOptional>k__BackingField; //Field offset: 0x18
	private string <CoverUrl>k__BackingField; //Field offset: 0x20
	private string <Description>k__BackingField; //Field offset: 0x28
	private string <FormattedPrice>k__BackingField; //Field offset: 0x30
	private string <IconUrl>k__BackingField; //Field offset: 0x38
	private string <Name>k__BackingField; //Field offset: 0x40
	private Price <Price>k__BackingField; //Field offset: 0x48
	private string <ShortDescription>k__BackingField; //Field offset: 0x50
	private string <Sku>k__BackingField; //Field offset: 0x58
	private ProductType <Type>k__BackingField; //Field offset: 0x60

	public BillingPlanList BillingPlansOptional
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ContentRating ContentRatingOptional
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string CoverUrl
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string Description
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string FormattedPrice
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string IconUrl
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string Name
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Price Price
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string ShortDescription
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

	public Product() { }

	public BillingPlanList get_BillingPlansOptional() { }

	public ContentRating get_ContentRatingOptional() { }

	public string get_CoverUrl() { }

	public string get_Description() { }

	public string get_FormattedPrice() { }

	public string get_IconUrl() { }

	public string get_Name() { }

	public Price get_Price() { }

	public string get_ShortDescription() { }

	public string get_Sku() { }

	public ProductType get_Type() { }

	public void set_BillingPlansOptional(BillingPlanList value) { }

	public void set_ContentRatingOptional(ContentRating value) { }

	public void set_CoverUrl(string value) { }

	public void set_Description(string value) { }

	public void set_FormattedPrice(string value) { }

	public void set_IconUrl(string value) { }

	public void set_Name(string value) { }

	public void set_Price(Price value) { }

	public void set_ShortDescription(string value) { }

	public void set_Sku(string value) { }

	public void set_Type(ProductType value) { }

	public string ToJson() { }

}

