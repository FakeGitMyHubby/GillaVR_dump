namespace Oculus.Platform.Models;

public class PaidOffer
{
	private Price <Price>k__BackingField; //Field offset: 0x10
	private OfferTerm <SubscriptionTerm>k__BackingField; //Field offset: 0x18

	public Price Price
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public OfferTerm SubscriptionTerm
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public PaidOffer() { }

	public Price get_Price() { }

	public OfferTerm get_SubscriptionTerm() { }

	public void set_Price(Price value) { }

	public void set_SubscriptionTerm(OfferTerm value) { }

	public string ToJson() { }

}

