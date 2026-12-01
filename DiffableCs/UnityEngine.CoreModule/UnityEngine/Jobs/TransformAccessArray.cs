namespace UnityEngine.Jobs;

public struct TransformAccessArray : KVPair<T, T>
{
	private nint m_TransformArray; //Field offset: 0x0

	public bool isCreated
	{
		 get { } //Length: 16
	}

	public Transform Item
	{
		 get { } //Length: 8
	}

	public int length
	{
		 get { } //Length: 60
	}

	public TransformAccessArray(int capacity, int desiredJobCount = null) { }

	private static void Add(nint transformArrayIntPtr, Transform transform) { }

	public void Add(Transform transform) { }

	private static void Add_Injected(nint transformArrayIntPtr, nint transform) { }

	public static void Allocate(int capacity, int desiredJobCount, out TransformAccessArray array) { }

	private static nint Create(int capacity, int desiredJobCount) { }

	private static void DestroyTransformAccessArray(nint transformArray) { }

	public void Dispose() { }

	public bool get_isCreated() { }

	public Transform get_Item(int index) { }

	public int get_length() { }

	internal static int GetLength(nint transformArrayIntPtr) { }

	internal static nint GetSortedToUserIndex(nint transformArrayIntPtr) { }

	internal static nint GetSortedTransformAccess(nint transformArrayIntPtr) { }

	internal static Transform GetTransform(nint transformArrayIntPtr, int index) { }

	private static nint GetTransform_Injected(nint transformArrayIntPtr, int index) { }

	internal nint GetTransformAccessArrayForSchedule() { }

	public void RemoveAtSwapBack(int index) { }

	private static void RemoveAtSwapBack(nint transformArrayIntPtr, int index) { }

}

