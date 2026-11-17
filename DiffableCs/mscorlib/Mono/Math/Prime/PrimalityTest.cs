namespace Mono.Math.Prime;

internal delegate PrimalityTest
{

	public PrimalityTest(object object, nint method) { }

	public virtual bool Invoke(BigInteger bi, ConfidenceFactor confidence) { }

}

