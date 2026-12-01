namespace UnityEngine.UIElements;

internal struct VisualData : IEnumerator<T>, T
{
	public Color backgroundColor; //Field offset: 0x0
	public Color borderBottomColor; //Field offset: 0x10
	public Color borderLeftColor; //Field offset: 0x20
	public Color borderRightColor; //Field offset: 0x30
	public Color borderTopColor; //Field offset: 0x40
	public EntityId backgroundImage; //Field offset: 0x50
	public BackgroundRepeat backgroundRepeat; //Field offset: 0x58
	public Length borderBottomLeftRadius; //Field offset: 0x60
	public Length borderBottomRightRadius; //Field offset: 0x68
	public Length borderTopLeftRadius; //Field offset: 0x70
	public Length borderTopRightRadius; //Field offset: 0x78
	public BackgroundPosition backgroundPositionX; //Field offset: 0x80
	public BackgroundPosition backgroundPositionY; //Field offset: 0x8C
	public BackgroundSize backgroundSize; //Field offset: 0x98
	public float opacity; //Field offset: 0xAC

	public VisualData Copy() { }

	public void CopyFrom(ref VisualData other) { }

	public bool Equals(VisualData other) { }

	public override bool Equals(object obj) { }

	public VisualData GetDefault() { }

	public override int GetHashCode() { }

	public static bool op_Equality(VisualData lhs, VisualData rhs) { }

}

