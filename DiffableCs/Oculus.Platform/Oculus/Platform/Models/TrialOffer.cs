namespace Oculus.Platform.Models;

public class TrialOffer
{
	private int <MaxTermCount>k__BackingField; //Field offset: 0x10
	private Price <Price>k__BackingField; //Field offset: 0x18
	private OfferTerm <TrialTerm>k__BackingField; //Field offset: 0x20
	private OfferType <TrialType>k__BackingField; //Field offset: 0x24

	public int MaxTermCount
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Price Price
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public OfferTerm TrialTerm
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public OfferType TrialType
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public TrialOffer() { }

	public int get_MaxTermCount() { }

	public Price get_Price() { }

	public OfferTerm get_TrialTerm() { }

	public OfferType get_TrialType() { }

	public void set_MaxTermCount(int value) { }

	public void set_Price(Price value) { }

	public void set_TrialTerm(OfferTerm value) { }

	public void set_TrialType(OfferType value) { }

	public string ToJson() { }

}

