namespace UnityEngine;

public struct Ray : T
{
	private Vector3 m_Origin; //Field offset: 0x0
	private Vector3 m_Direction; //Field offset: 0xC

	public Vector3 direction
	{
		[IsReadOnly]
		 get { } //Length: 12
		 set { } //Length: 208
	}

	public Vector3 origin
	{
		[IsReadOnly]
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public Ray(Vector3 origin, Vector3 direction) { }

	[IsReadOnly]
	public Vector3 get_direction() { }

	[IsReadOnly]
	public Vector3 get_origin() { }

	[IsReadOnly]
	public Vector3 GetPoint(float distance) { }

	public void set_direction(Vector3 value) { }

	public void set_origin(Vector3 value) { }

	[IsReadOnly]
	public override string ToString() { }

	[IsReadOnly]
	public string ToString(string format, IFormatProvider formatProvider) { }

}

