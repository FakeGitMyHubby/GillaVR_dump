namespace Unity.U2D.Physics;

public struct PhysicsShape : T
{
	public struct ContactFilter
	{
		public static PhysicsMask DefaultCategories; //Field offset: 0x0
		public static PhysicsMask DefaultContacts; //Field offset: 0x8
		public static ContactFilter Everything; //Field offset: 0x10
		public static ContactFilter defaultFilter; //Field offset: 0x28
		internal PhysicsMask m_Categories; //Field offset: 0x0
		internal PhysicsMask m_Contacts; //Field offset: 0x8
		internal int m_GroupIndex; //Field offset: 0x10

		private static ContactFilter() { }

		public ContactFilter(PhysicsMask categories, PhysicsMask contacts, int groupIndex = null) { }

	}

	public enum ContactFilterGroupMode : int
	{
		Group = null,
		Filtering = null,
	}

	public enum ContactFilterMode : int
	{
		Both = null,
		Either = null,
	}

	public struct ContactId
	{
		private readonly int m_IndexId; //Field offset: 0x0
		private readonly ushort m_WorldId; //Field offset: 0x4
		private readonly ushort m_Padding; //Field offset: 0x6
		private readonly int m_GenerationId; //Field offset: 0x8

		public bool isValid
		{
			 get { } //Length: 80
		}

		public bool get_isValid() { }

		public override string ToString() { }

	}

	public enum MixingMode : int
	{
		Average = null,
		Mean = null,
		Multiply = null,
		Minimum = null,
		Maximum = null,
	}

	public enum ShapeType : int
	{
		Circle = null,
		Capsule = null,
		Segment = null,
		Polygon = null,
		ChainSegment = null,
	}

	public struct SurfaceMaterial
	{
		public struct TransformWriteTween
		{
			private PhysicsBody m_Body; //Field offset: 0x0
			private TransformWriteMode m_TransformWriteMode; //Field offset: 0x8
			private PhysicsTransform m_PhysicsTransform; //Field offset: 0xC
			private EntityId m_TransformId; //Field offset: 0x20
			private int m_TransformDepth; //Field offset: 0x28
			private Vector2 m_LinearVelocity; //Field offset: 0x2C
			private float m_AngularVelocity; //Field offset: 0x34
			private Vector3 m_PositionFrom; //Field offset: 0x38
			private Quaternion m_RotationFrom; //Field offset: 0x44

			public float angularVelocity
			{
				 get { } //Length: 8
			}

			public PhysicsBody body
			{
				 get { } //Length: 8
			}

			public Vector2 linearVelocity
			{
				 get { } //Length: 8
			}

			public PhysicsTransform physicsTransform
			{
				 get { } //Length: 12
			}

			public Vector3 positionFrom
			{
				 get { } //Length: 12
			}

			public Quaternion rotationFrom
			{
				 get { } //Length: 12
			}

			public Transform transform
			{
				 get { } //Length: 128
			}

			public TransformWriteMode transformWriteMode
			{
				 get { } //Length: 8
			}

			public float get_angularVelocity() { }

			public PhysicsBody get_body() { }

			public Vector2 get_linearVelocity() { }

			public PhysicsTransform get_physicsTransform() { }

			public Vector3 get_positionFrom() { }

			public Quaternion get_rotationFrom() { }

			public Transform get_transform() { }

			public TransformWriteMode get_transformWriteMode() { }

			public void GetPose(TransformPlane transformPlane, ref TransformPlaneCustom transformPlaneCustom, bool fast2D, out Vector3 position, out Quaternion rotation) { }

		}

		private float m_Friction; //Field offset: 0x0
		private float m_Bounciness; //Field offset: 0x4
		private MixingMode m_FrictionMixing; //Field offset: 0x8
		private MixingMode m_BouncinessMixing; //Field offset: 0xC
		private ushort m_FrictionPriority; //Field offset: 0x10
		private ushort m_BouncinessPriority; //Field offset: 0x12
		private float m_RollingResistance; //Field offset: 0x14
		private float m_TangentSpeed; //Field offset: 0x18
		private Color32 m_CustomColor; //Field offset: 0x1C

		public static SurfaceMaterial defaultMaterial
		{
			 get { } //Length: 96
		}

		public SurfaceMaterial() { }

		public static SurfaceMaterial get_defaultMaterial() { }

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

	public ShapeType shapeType
	{
		 get { } //Length: 68
	}

	public override bool Equals(object obj) { }

	public bool Equals(PhysicsShape other) { }

	public object get_callbackTarget() { }

	public bool get_isValid() { }

	public ShapeType get_shapeType() { }

	public override int GetHashCode() { }

	public override string ToString() { }

}

