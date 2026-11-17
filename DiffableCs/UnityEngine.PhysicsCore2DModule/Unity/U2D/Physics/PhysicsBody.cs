namespace Unity.U2D.Physics;

[IsReadOnly]
[MovedFrom(True, "UnityEngine.LowLevelPhysics2D", "UnityEngine.Physics2DModule", null)]
public struct PhysicsBody : T
{
	[Flags]
	public enum BodyConstraints : int
	{
		None = null,
		PositionX = null,
		PositionY = null,
		Rotation = null,
		Position = null,
		All = null,
	}

	public enum BodyType : int
	{
		Dynamic = null,
		Kinematic = null,
		Static = null,
	}

	public struct DrawColors
	{
		[IsReadOnly]
		public struct PointElement
		{
			public readonly Vector2 position; //Field offset: 0x0
			public readonly float radius; //Field offset: 0x8
			public readonly float elementDepth; //Field offset: 0xC
			public readonly Color color; //Field offset: 0x10

			public static int Size() { }

		}

		public Color transformAxisX; //Field offset: 0x0
		public Color transformAxisY; //Field offset: 0x10
		public Color bodyBad; //Field offset: 0x20
		public Color bodyDisabled; //Field offset: 0x30
		public Color bodyAwake; //Field offset: 0x40
		public Color bodyStatic; //Field offset: 0x50
		public Color bodyKinematic; //Field offset: 0x60
		public Color bodyTimeOfImpactEvent; //Field offset: 0x70
		public Color bodyFastCollisions; //Field offset: 0x80
		public Color bodyMovingFast; //Field offset: 0x90
		public Color bodySpeedCapped; //Field offset: 0xA0
		public Color shapeTrigger; //Field offset: 0xB0
		public Color shapeOther; //Field offset: 0xC0
		public Color shapeBounds; //Field offset: 0xD0
		public Color contactSpeculative; //Field offset: 0xE0
		public Color contactAdded; //Field offset: 0xF0
		public Color contactPersisted; //Field offset: 0x100
		public Color contactNormal; //Field offset: 0x110
		public Color contactImpulse; //Field offset: 0x120
		public Color contactFriction; //Field offset: 0x130
		public Color solverIsland; //Field offset: 0x140
		private readonly ConstraintGraphArray m_ConstraintGraph; //Field offset: 0x150

	}

	public enum TransformWriteMode : int
	{
		Current = null,
		Interpolate = null,
		Extrapolate = null,
		Off = null,
	}

	private readonly PhysicsHandle m_PhysicsHandle; //Field offset: 0x0

	public object callbackTarget
	{
		 get { } //Length: 68
	}

	public bool isValid
	{
		 get { } //Length: 72
	}

	public BodyType type
	{
		 get { } //Length: 68
	}

	public override bool Equals(object obj) { }

	public bool Equals(PhysicsBody other) { }

	public object get_callbackTarget() { }

	public bool get_isValid() { }

	public BodyType get_type() { }

	public override int GetHashCode() { }

	public override string ToString() { }

}

