namespace Mono.Math.Prime;

public delegate PrimalityTest
{

	public PrimalityTest(object object, nint method) { }

	public virtual bool Invoke(BigInteger bi, ConfidenceFactor confidence) { }

}

