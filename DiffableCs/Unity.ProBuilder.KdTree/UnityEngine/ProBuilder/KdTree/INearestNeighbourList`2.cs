namespace UnityEngine.ProBuilder.KdTree;

internal interface INearestNeighbourList`2
{

	public int Count
	{
		 get { } //Length: 0
	}

	public int MaxCapacity
	{
		 get { } //Length: 0
	}

	public bool Add(TValue item, T distance) { }

	public int get_Count() { }

	public int get_MaxCapacity() { }

	public TValue GetFurtherest() { }

	public TValue RemoveFurtherest() { }

}

