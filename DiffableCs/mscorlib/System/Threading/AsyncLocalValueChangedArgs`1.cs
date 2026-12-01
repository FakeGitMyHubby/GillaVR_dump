namespace System.Threading;

public struct AsyncLocalValueChangedArgs`1
{
	private readonly T <PreviousValue>k__BackingField; //Field offset: 0x0
	private readonly T <CurrentValue>k__BackingField; //Field offset: 0x0
	private readonly bool <ThreadContextChanged>k__BackingField; //Field offset: 0x0

	internal AsyncLocalValueChangedArgs`1(T previousValue, T currentValue, bool contextChanged) { }

}

