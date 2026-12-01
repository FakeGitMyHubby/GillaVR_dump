namespace UnityEngine.Bindings;

internal struct BlittableArrayWrapper
{
	internal MarshalledArray arrayWrapper; //Field offset: 0x0

	public BlittableArrayWrapper(void* data, int size) { }

	internal void Unmarshal(ref TBlittable[] array) { }

}

