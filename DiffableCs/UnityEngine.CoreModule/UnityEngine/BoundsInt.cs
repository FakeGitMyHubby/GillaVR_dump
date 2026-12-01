namespace UnityEngine;

public struct BoundsInt : JaggedSpan<ushort>, T
{
	private Vector3Int m_Position; //Field offset: 0x0
	private Vector3Int m_Size; //Field offset: 0xC

	public Vector3Int position
	{
		 get { } //Length: 16
		 set { } //Length: 12
	}

	public Vector3Int size
	{
		 get { } //Length: 16
		 set { } //Length: 12
	}

	public override bool Equals(object other) { }

	public bool Equals(BoundsInt other) { }

	public bool Equals(in BoundsInt other) { }

	public Vector3Int get_position() { }

	public Vector3Int get_size() { }

	public override int GetHashCode() { }

	public void set_position(Vector3Int value) { }

	public void set_size(Vector3Int value) { }

	public override string ToString() { }

	public string ToString(string format, IFormatProvider formatProvider) { }

}

