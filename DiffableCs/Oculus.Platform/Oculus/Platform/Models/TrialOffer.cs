namespace Oculus.Platform.Models;

[Preserve]
public class TrialOffer
{
	[CompilerGenerated]
	private int <MaxTermCount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Price <Price>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private OfferTerm <TrialTerm>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private OfferType <TrialType>k__BackingField; //Field offset: 0x24

	[JsonProperty("max_term_count")]
	[Preserve]
	public int MaxTermCount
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

	[JsonConverter(typeof(EnumDescriptionConverter`1<Oculus.Platform.OfferTerm>))]
	[JsonProperty("trial_term")]
	[Preserve]
	public OfferTerm TrialTerm
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonConverter(typeof(EnumDescriptionConverter`1<Oculus.Platform.OfferType>))]
	[JsonProperty("trial_type")]
	[Preserve]
	public OfferType TrialType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public TrialOffer() { }

	[CompilerGenerated]
	public int get_MaxTermCount() { }

	[CompilerGenerated]
	public Price get_Price() { }

	[CompilerGenerated]
	public OfferTerm get_TrialTerm() { }

	[CompilerGenerated]
	public OfferType get_TrialType() { }

	[CompilerGenerated]
	public void set_MaxTermCount(int value) { }

	[CompilerGenerated]
	public void set_Price(Price value) { }

	[CompilerGenerated]
	public void set_TrialTerm(OfferTerm value) { }

	[CompilerGenerated]
	public void set_TrialType(OfferType value) { }

	public string ToJson() { }

}

