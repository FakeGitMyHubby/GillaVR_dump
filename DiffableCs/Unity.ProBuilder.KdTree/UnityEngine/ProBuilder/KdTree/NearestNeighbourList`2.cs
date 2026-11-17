namespace UnityEngine.ProBuilder.KdTree;

internal class NearestNeighbourList`2 : IEquatable<InstanceHandle>
{
	private PriorityQueue<TItem, TDistance> queue; //Field offset: 0x0
	private ITypeMath<TDistance> distanceMath; //Field offset: 0x0
	private int maxCapacity; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 24
	}

	public bool IsCapacityReached
	{
		 get { } //Length: 36
	}

	public int MaxCapacity
	{
		 get { } //Length: 8
	}

	public NearestNeighbourList`2(int maxCapacity, ITypeMath<TDistance> distanceMath) { }

	public bool Add(TItem item, TDistance distance) { }

	public int get_Count() { }

	public bool get_IsCapacityReached() { }

	public int get_MaxCapacity() { }

	public TItem GetFurtherest() { }

	public TDistance GetFurtherestDistance() { }

	public TItem RemoveFurtherest() { }

}

