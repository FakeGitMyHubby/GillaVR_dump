namespace UnityEngine.ProBuilder.KdTree;

internal interface IKdTree`2 : T, PlayFabRequestEvent<RegisterEventHubFunctionRequest>
{

	public int Count
	{
		 get { } //Length: 0
	}

	public bool Add(T[] point, T value) { }

	public void Clear() { }

	public T[] FindValue(T value) { }

	public T FindValueAt(T[] point) { }

	public int get_Count() { }

	public KdTreeNode<T, T>[] GetNearestNeighbours(T[] point, int count = null) { }

	public KdTreeNode<T, T>[] RadialSearch(T[] center, T radius, int count) { }

	public void RemoveAt(T[] point) { }

	public bool TryFindValue(T value, out T[] point) { }

	public bool TryFindValueAt(T[] point, out T value) { }

}

