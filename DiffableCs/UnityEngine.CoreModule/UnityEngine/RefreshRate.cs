namespace UnityEngine;

public struct RefreshRate : JobFilterProducer<T>, T
{
	public uint numerator; //Field offset: 0x0
	public uint denominator; //Field offset: 0x4

	public double value
	{
		 get { } //Length: 20
	}

	public int CompareTo(RefreshRate other) { }

	public bool Equals(RefreshRate other) { }

	public double get_value() { }

	public override string ToString() { }

}

