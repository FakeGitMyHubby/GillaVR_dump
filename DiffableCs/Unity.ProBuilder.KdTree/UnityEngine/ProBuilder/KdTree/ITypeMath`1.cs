namespace UnityEngine.ProBuilder.KdTree;

internal interface ITypeMath`1
{

	public TKey MaxValue
	{
		 get { } //Length: 0
	}

	public TKey MinValue
	{
		 get { } //Length: 0
	}

	public TKey NegativeInfinity
	{
		 get { } //Length: 0
	}

	public TKey PositiveInfinity
	{
		 get { } //Length: 0
	}

	public TKey Zero
	{
		 get { } //Length: 0
	}

	public TKey Add(TKey a, TKey b) { }

	public bool AreEqual(TKey a, TKey b) { }

	public bool AreEqual(TKey[] a, TKey[] b) { }

	public int Compare(TKey a, TKey b) { }

	public TKey DistanceSquaredBetweenPoints(TKey[] a, TKey[] b) { }

	public TKey get_MaxValue() { }

	public TKey get_MinValue() { }

	public TKey get_NegativeInfinity() { }

	public TKey get_PositiveInfinity() { }

	public TKey get_Zero() { }

	public TKey Max(TKey a, TKey b) { }

	public TKey Min(TKey a, TKey b) { }

	public TKey Multiply(TKey a, TKey b) { }

	public TKey Subtract(TKey a, TKey b) { }

}

