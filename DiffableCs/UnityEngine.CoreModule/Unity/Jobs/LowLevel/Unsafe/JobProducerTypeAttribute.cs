namespace Unity.Jobs.LowLevel.Unsafe;

[AttributeUsage(1024)]
public sealed class JobProducerTypeAttribute : Attribute
{
	[CompilerGenerated]
	private readonly Type <ProducerType>k__BackingField; //Field offset: 0x10

	public JobProducerTypeAttribute(Type producerType) { }

}

