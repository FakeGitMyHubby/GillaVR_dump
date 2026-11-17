namespace Unity.IntegerTime;

[NativeHeader("Runtime/Input/RationalTime.h")]
public struct RationalTime
{
	internal delegate PanicFunction_
	{

		public PanicFunction_(object object, nint method) { }

		public virtual void Invoke() { }

	}

	[SerializeField]
	private long m_Count; //Field offset: 0x0
	[SerializeField]
	private TicksPerSecond m_TicksPerSecond; //Field offset: 0x8

	public long Count
	{
		 get { } //Length: 8
	}

	public long get_Count() { }

	public static DiscreteTime op_Explicit(RationalTime t) { }

}

