namespace Unity.U2D.Physics;

[IsReadOnly]
[MovedFrom(True, "UnityEngine.LowLevelPhysics2D", "UnityEngine.Physics2DModule", null)]
public struct PhysicsShape : IEquatable<T>
{
	public struct ContactFilter
	{
		public static PhysicsMask DefaultCategories; //Field offset: 0x0
		public static PhysicsMask DefaultContacts; //Field offset: 0x8
		public static ContactFilter Everything; //Field offset: 0x10
		public static ContactFilter defaultFilter; //Field offset: 0x28
		[SerializeField]
		internal PhysicsMask m_Categories; //Field offset: 0x0
		[SerializeField]
		internal PhysicsMask m_Contacts; //Field offset: 0x8
		[SerializeField]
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

	[IsReadOnly]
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
				[IsReadOnly]
				 get { } //Length: 8
			}

			public PhysicsBody body
			{
				[IsReadOnly]
				 get { } //Length: 8
			}

			public Vector2 linearVelocity
			{
				[IsReadOnly]
				 get { } //Length: 8
			}

			public PhysicsTransform physicsTransform
			{
				[IsReadOnly]
				 get { } //Length: 12
			}

			public Vector3 positionFrom
			{
				[IsReadOnly]
				 get { } //Length: 12
			}

			public Quaternion rotationFrom
			{
				[IsReadOnly]
				 get { } //Length: 12
			}

			public Transform transform
			{
				[IsReadOnly]
				 get { } //Length: 128
			}

			public TransformWriteMode transformWriteMode
			{
				[IsReadOnly]
				 get { } //Length: 8
			}

			[IsReadOnly]
			public float get_angularVelocity() { }

			[IsReadOnly]
			public PhysicsBody get_body() { }

			[IsReadOnly]
			public Vector2 get_linearVelocity() { }

			[IsReadOnly]
			public PhysicsTransform get_physicsTransform() { }

			[IsReadOnly]
			public Vector3 get_positionFrom() { }

			[IsReadOnly]
			public Quaternion get_rotationFrom() { }

			[IsReadOnly]
			public Transform get_transform() { }

			[IsReadOnly]
			public TransformWriteMode get_transformWriteMode() { }

			[IsReadOnly]
			public void GetPose(TransformPlane transformPlane, ref TransformPlaneCustom transformPlaneCustom, bool fast2D, out Vector3 position, out Quaternion rotation) { }

		}

		[Min(0)]
		[SerializeField]
		private float m_Friction; //Field offset: 0x0
		[Min(0)]
		[SerializeField]
		private float m_Bounciness; //Field offset: 0x4
		[FormerlySerializedAs("m_FrictionCombine")]
		[SerializeField]
		private MixingMode m_FrictionMixing; //Field offset: 0x8
		[FormerlySerializedAs("m_BouncinessCombine")]
		[SerializeField]
		private MixingMode m_BouncinessMixing; //Field offset: 0xC
		[Range(0, 65535)]
		[SerializeField]
		private ushort m_FrictionPriority; //Field offset: 0x10
		[Range(0, 65535)]
		[SerializeField]
		private ushort m_BouncinessPriority; //Field offset: 0x12
		[Min(0)]
		[SerializeField]
		private float m_RollingResistance; //Field offset: 0x14
		[SerializeField]
		private float m_TangentSpeed; //Field offset: 0x18
		[SerializeField]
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

