namespace Mono.Math.Prime.Generator;

internal abstract class PrimeGeneratorBase
{

	public virtual ConfidenceFactor Confidence
	{
		 get { } //Length: 8
	}

	public virtual PrimalityTest PrimalityTest
	{
		 get { } //Length: 108
	}

	public virtual int TrialDivisionBounds
	{
		 get { } //Length: 8
	}

	protected PrimeGeneratorBase() { }

	public abstract BigInteger GenerateNewPrime(int bits) { }

	public virtual ConfidenceFactor get_Confidence() { }

	public virtual PrimalityTest get_PrimalityTest() { }

	public virtual int get_TrialDivisionBounds() { }

}

