namespace UnityEngine.Rendering;

[NativeHeader("Runtime/2D/Sorting/SortingGroup.h")]
[RequireComponent(typeof(Transform))]
public sealed class SortingGroup : Behaviour
{

	[StaticAccessor("SortingGroup", 2)]
	internal static int invalidSortingGroupID
	{
		 get { } //Length: 40
	}

	public int sortingLayerID
	{
		 get { } //Length: 120
	}

	public int sortingOrder
	{
		 get { } //Length: 120
	}

	internal static int get_invalidSortingGroupID() { }

	public int get_sortingLayerID() { }

	private static int get_sortingLayerID_Injected(nint _unity_self) { }

	public int get_sortingOrder() { }

	private static int get_sortingOrder_Injected(nint _unity_self) { }

	[StaticAccessor("SortingGroup", 2)]
	internal static SortingGroup GetSortingGroupByIndex(int index) { }

	private static nint GetSortingGroupByIndex_Injected(int index) { }

}

