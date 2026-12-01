namespace System.Runtime.ConstrainedExecution;

public sealed class ReliabilityContractAttribute : Attribute
{
	private readonly Consistency <ConsistencyGuarantee>k__BackingField; //Field offset: 0x10
	private readonly Cer <Cer>k__BackingField; //Field offset: 0x14

	public ReliabilityContractAttribute(Consistency consistencyGuarantee, Cer cer) { }

}

