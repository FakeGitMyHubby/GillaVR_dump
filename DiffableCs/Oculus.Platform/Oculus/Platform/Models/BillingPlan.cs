namespace Oculus.Platform.Models;

[Preserve]
public class BillingPlan
{
	[CompilerGenerated]
	private PaidOffer <PaidOffer>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private TrialOfferList <TrialOffersOptional>k__BackingField; //Field offset: 0x18

	[JsonProperty("paid_offer")]
	[Preserve]
	public PaidOffer PaidOffer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("trial_offers")]
	[Preserve]
	public TrialOfferList TrialOffersOptional
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public BillingPlan() { }

	[CompilerGenerated]
	public PaidOffer get_PaidOffer() { }

	[CompilerGenerated]
	public TrialOfferList get_TrialOffersOptional() { }

	[CompilerGenerated]
	public void set_PaidOffer(PaidOffer value) { }

	[CompilerGenerated]
	public void set_TrialOffersOptional(TrialOfferList value) { }

	public string ToJson() { }

}

