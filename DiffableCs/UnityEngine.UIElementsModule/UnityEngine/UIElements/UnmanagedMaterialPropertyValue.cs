namespace UnityEngine.UIElements;

internal struct UnmanagedMaterialPropertyValue : T
{
	public int name; //Field offset: 0x0
	public MaterialPropertyValueType type; //Field offset: 0x4
	public Vector4 packedValue; //Field offset: 0x8
	public EntityId textureValue; //Field offset: 0x18

	public bool Equals(UnmanagedMaterialPropertyValue other) { }

	public Color GetColor() { }

	public float GetFloat() { }

	public Vector4 GetVector() { }

	public static UnmanagedMaterialPropertyValue op_Implicit(MaterialPropertyValue mpv) { }

}

