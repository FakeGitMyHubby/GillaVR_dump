namespace UnityEngine.UIElements;

internal struct RareData : IEnumerator<T>, T
{
	public Color unityBackgroundImageTintColor; //Field offset: 0x0
	public Cursor cursor; //Field offset: 0x10
	public UnmanagedRefCountedList<UnmanagedFilterFunction> filter; //Field offset: 0x28
	public TextOverflow textOverflow; //Field offset: 0x30
	public OverflowClipBox unityOverflowClipBox; //Field offset: 0x34
	public int unitySliceBottom; //Field offset: 0x38
	public int unitySliceLeft; //Field offset: 0x3C
	public int unitySliceRight; //Field offset: 0x40
	public float unitySliceScale; //Field offset: 0x44
	public int unitySliceTop; //Field offset: 0x48
	public SliceType unitySliceType; //Field offset: 0x4C
	public TextOverflowPosition unityTextOverflowPosition; //Field offset: 0x50
	private int __dummy; //Field offset: 0x54

	public RareData Copy() { }

	public void CopyFrom(ref RareData other) { }

	public void Dispose() { }

	public bool Equals(RareData other) { }

	public override bool Equals(object obj) { }

	public RareData GetDefault() { }

	public override int GetHashCode() { }

	public static bool op_Equality(RareData lhs, RareData rhs) { }

}

