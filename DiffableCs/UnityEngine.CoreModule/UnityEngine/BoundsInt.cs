namespace UnityEngine;

[UsedByNativeCode]
public struct BoundsInt : T, Action<WebClient, UploadDataCompletedEventHandler>
{
	[SerializeField]
	private Vector3Int m_Position; //Field offset: 0x0
	[SerializeField]
	private Vector3Int m_Size; //Field offset: 0xC

	public Vector3Int position
	{
		[IsReadOnly]
		 get { } //Length: 16
		 set { } //Length: 12
	}

	public Vector3Int size
	{
		[IsReadOnly]
		 get { } //Length: 16
		 set { } //Length: 12
	}

	[IsReadOnly]
	public override bool Equals(object other) { }

	[IsReadOnly]
	public bool Equals(BoundsInt other) { }

	[IsReadOnly]
	public bool Equals(in BoundsInt other) { }

	[IsReadOnly]
	public Vector3Int get_position() { }

	[IsReadOnly]
	public Vector3Int get_size() { }

	[IsReadOnly]
	public override int GetHashCode() { }

	public void set_position(Vector3Int value) { }

	public void set_size(Vector3Int value) { }

	[IsReadOnly]
	public override string ToString() { }

	[IsReadOnly]
	public string ToString(string format, IFormatProvider formatProvider) { }

}

