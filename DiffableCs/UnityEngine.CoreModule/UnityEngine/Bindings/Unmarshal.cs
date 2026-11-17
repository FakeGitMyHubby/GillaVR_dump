namespace UnityEngine.Bindings;

[VisibleToOtherModules]
internal struct Unmarshal
{

	public static GCHandle FromIntPtrUnsafe(nint gcHandle) { }

	public static T UnmarshalUnityObject(nint gcHandlePtr) { }

}

