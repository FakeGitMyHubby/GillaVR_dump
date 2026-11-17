namespace Unity.U2D.Physics;

[MovedFrom(True, "UnityEngine.LowLevelPhysics2D", "UnityEngine.Physics2DModule", null)]
public struct PhysicsAABB
{
	[SerializeField]
	private Vector2 m_LowerBound; //Field offset: 0x0
	[SerializeField]
	private Vector2 m_UpperBound; //Field offset: 0x8

	public bool isValid
	{
		[IsReadOnly]
		 get { } //Length: 12
	}

	public Vector2 lowerBound
	{
		[IsReadOnly]
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Vector2 upperBound
	{
		[IsReadOnly]
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[IsReadOnly]
	public bool get_isValid() { }

	[IsReadOnly]
	public Vector2 get_lowerBound() { }

	[IsReadOnly]
	public Vector2 get_upperBound() { }

	public void set_lowerBound(Vector2 value) { }

	public void set_upperBound(Vector2 value) { }

	[IsReadOnly]
	public override string ToString() { }

}

