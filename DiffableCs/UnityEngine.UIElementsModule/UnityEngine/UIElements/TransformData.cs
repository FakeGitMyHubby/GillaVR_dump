namespace UnityEngine.UIElements;

internal struct TransformData : IEnumerator<TKey>, T
{
	public Scale scale; //Field offset: 0x0
	public Rotate rotate; //Field offset: 0x10
	public Translate translate; //Field offset: 0x28
	public TransformOrigin transformOrigin; //Field offset: 0x40
	private int __dummy; //Field offset: 0x54

	public TransformData Copy() { }

	public void CopyFrom(ref TransformData other) { }

	public bool Equals(TransformData other) { }

	public override bool Equals(object obj) { }

	public TransformData GetDefault() { }

	public override int GetHashCode() { }

	public static bool op_Equality(TransformData lhs, TransformData rhs) { }

}

