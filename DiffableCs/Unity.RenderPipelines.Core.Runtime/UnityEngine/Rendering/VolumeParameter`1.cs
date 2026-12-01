namespace UnityEngine.Rendering;

public class VolumeParameter`1 : VolumeParameter, IEquatable<ValueTuple<T5, T6, T1, T2, T3, T4, T5, T6>>
{
	protected T m_Value; //Field offset: 0x0

	public virtual T value
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public VolumeParameter`1() { }

	protected VolumeParameter`1(T value, bool overrideState = null) { }

	public override object Clone() { }

	public bool Equals(VolumeParameter<T> other) { }

	public override bool Equals(object obj) { }

	public virtual T get_value() { }

	public override int GetHashCode() { }

	internal override void Interp(VolumeParameter from, VolumeParameter to, float t) { }

	public virtual void Interp(T from, T to, float t) { }

	public static bool op_Equality(VolumeParameter<T> lhs, T rhs) { }

	public static T op_Explicit(VolumeParameter<T> prop) { }

	public static bool op_Inequality(VolumeParameter<T> lhs, T rhs) { }

	public void Override(T x) { }

	public virtual void set_value(T value) { }

	public override void SetValue(VolumeParameter parameter) { }

	public override string ToString() { }

}

