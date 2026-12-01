namespace UnityEngine.ProBuilder.KdTree;

internal class PriorityQueue`2 : PlayFabRequestEvent<RegisterHttpFunctionRequest>
{
	private ITypeMath<TPriority> priorityMath; //Field offset: 0x0
	private ItemPriority<TItem, TPriority>[] queue; //Field offset: 0x0
	private int capacity; //Field offset: 0x0
	private int count; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 8
	}

	public PriorityQueue`2(int capacity, ITypeMath<TPriority> priorityMath) { }

	public TItem Dequeue() { }

	public void Enqueue(TItem item, TPriority priority) { }

	private void ExpandCapacity() { }

	public int get_Count() { }

	public TItem GetHighest() { }

	public TPriority GetHighestPriority() { }

	private void ReorderItem(int index, int direction) { }

}

