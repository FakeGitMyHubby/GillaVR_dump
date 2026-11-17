namespace Oculus.Platform.Models;

[Preserve]
public class PaidOffer
{
	[CompilerGenerated]
	private Price <Price>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private OfferTerm <SubscriptionTerm>k__BackingField; //Field offset: 0x18

	[JsonProperty("price")]
	[Preserve]
	public Price Price
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonConverter(typeof(EnumDescriptionConverter`1<Oculus.Platform.OfferTerm>))]
	[JsonProperty("subscription_term")]
	[Preserve]
	public OfferTerm SubscriptionTerm
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public PaidOffer() { }

	[CompilerGenerated]
	public Price get_Price() { }

	[CompilerGenerated]
	public OfferTerm get_SubscriptionTerm() { }

	[CompilerGenerated]
	public void set_Price(Price value) { }

	[CompilerGenerated]
	public void set_SubscriptionTerm(OfferTerm value) { }

	public string ToJson() { }

}

