namespace UnityEngine.ProBuilder.KdTree;

internal interface IPriorityQueue`2
{

	public int Count
	{
		 get { } //Length: 0
	}

	public TKey Dequeue() { }

	public void Enqueue(TKey item, TValue priority) { }

	public int get_Count() { }

}

