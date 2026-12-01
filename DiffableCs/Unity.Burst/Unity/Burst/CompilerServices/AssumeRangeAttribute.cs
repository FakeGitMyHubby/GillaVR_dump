namespace Unity.Burst.CompilerServices;

public class AssumeRangeAttribute : Attribute
{

	public AssumeRangeAttribute(long min, long max) { }

	public AssumeRangeAttribute(ulong min, ulong max) { }

}

