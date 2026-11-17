namespace System.Diagnostics.Contracts;

public static class Contract
{

	[ReliabilityContract(3, 1)]
	public static bool ForAll(IEnumerable<T> collection, Predicate<T> predicate) { }

}

