namespace UnityEngine.ProBuilder.KdTree.Math;

internal abstract class TypeMath`1 : T
{

	public abstract TItem MaxValue
	{
		 get { } //Length: 0
	}

	public abstract TItem MinValue
	{
		 get { } //Length: 0
	}

	public abstract TItem NegativeInfinity
	{
		 get { } //Length: 0
	}

	public abstract TItem PositiveInfinity
	{
		 get { } //Length: 0
	}

	public abstract TItem Zero
	{
		 get { } //Length: 0
	}

	protected TypeMath`1() { }

	public abstract TItem Add(TItem a, TItem b) { }

	public abstract bool AreEqual(TItem a, TItem b) { }

	public virtual bool AreEqual(TItem[] a, TItem[] b) { }

	public abstract int Compare(TItem a, TItem b) { }

	public abstract TItem DistanceSquaredBetweenPoints(TItem[] a, TItem[] b) { }

	public abstract TItem get_MaxValue() { }

	public abstract TItem get_MinValue() { }

	public abstract TItem get_NegativeInfinity() { }

	public abstract TItem get_PositiveInfinity() { }

	public abstract TItem get_Zero() { }

	public TItem Max(TItem a, TItem b) { }

	public TItem Min(TItem a, TItem b) { }

	public abstract TItem Multiply(TItem a, TItem b) { }

	public abstract TItem Subtract(TItem a, TItem b) { }

}

