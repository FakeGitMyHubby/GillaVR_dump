namespace Oculus.Platform.Models;

public class BillingPlan
{
	private PaidOffer <PaidOffer>k__BackingField; //Field offset: 0x10
	private TrialOfferList <TrialOffersOptional>k__BackingField; //Field offset: 0x18

	public PaidOffer PaidOffer
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public TrialOfferList TrialOffersOptional
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public BillingPlan() { }

	public PaidOffer get_PaidOffer() { }

	public TrialOfferList get_TrialOffersOptional() { }

	public void set_PaidOffer(PaidOffer value) { }

	public void set_TrialOffersOptional(TrialOfferList value) { }

	public string ToJson() { }

}

