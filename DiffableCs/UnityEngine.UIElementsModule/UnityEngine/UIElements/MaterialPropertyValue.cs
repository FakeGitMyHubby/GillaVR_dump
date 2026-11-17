namespace UnityEngine.UIElements;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal struct MaterialPropertyValue : T
{
	public string name; //Field offset: 0x0
	public MaterialPropertyValueType type; //Field offset: 0x8
	public Vector4 packedValue; //Field offset: 0xC
	public Texture textureValue; //Field offset: 0x20

	public override bool Equals(object obj) { }

	public bool Equals(MaterialPropertyValue other) { }

	public Color GetColor() { }

	public float GetFloat() { }

	public override int GetHashCode() { }

	public Vector4 GetVector() { }

	public static bool op_Inequality(MaterialPropertyValue lhs, MaterialPropertyValue rhs) { }

	public override string ToString() { }

}

