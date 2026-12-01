namespace UnityEngine.UIElements;

internal struct TransitionData : IEnumerator<TValue>, T
{
	public UnmanagedRefCountedList<TimeValue> transitionDelay; //Field offset: 0x0
	public UnmanagedRefCountedList<TimeValue> transitionDuration; //Field offset: 0x8
	public UnmanagedRefCountedList<StylePropertyId> transitionProperty; //Field offset: 0x10
	public UnmanagedRefCountedList<EasingFunction> transitionTimingFunction; //Field offset: 0x18

	public TransitionData Copy() { }

	public void CopyFrom(ref TransitionData other) { }

	public void Dispose() { }

	public bool Equals(TransitionData other) { }

	public override bool Equals(object obj) { }

	public TransitionData GetDefault() { }

	public override int GetHashCode() { }

	public static bool op_Equality(TransitionData lhs, TransitionData rhs) { }

}

