namespace Unity.U2D.Physics;

public struct PhysicsAABB
{
	private Vector2 m_LowerBound; //Field offset: 0x0
	private Vector2 m_UpperBound; //Field offset: 0x8

	public bool isValid
	{
		 get { } //Length: 12
	}

	public Vector2 lowerBound
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Vector2 upperBound
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool get_isValid() { }

	public Vector2 get_lowerBound() { }

	public Vector2 get_upperBound() { }

	public void set_lowerBound(Vector2 value) { }

	public void set_upperBound(Vector2 value) { }

	public override string ToString() { }

}

