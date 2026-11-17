namespace Unity.U2D.Physics;

[IsReadOnly]
[MovedFrom(True, "UnityEngine.LowLevelPhysics2D", "UnityEngine.Physics2DModule", null)]
public struct PhysicsWorld : IEquatable<T>
{
	[DefaultMember("Item")]
	private struct ConstraintGraphArray
	{
		public Color graphConstraint0; //Field offset: 0x0
		public Color graphConstraint1; //Field offset: 0x10
		public Color graphConstraint2; //Field offset: 0x20
		public Color graphConstraint3; //Field offset: 0x30
		public Color graphConstraint4; //Field offset: 0x40
		public Color graphConstraint5; //Field offset: 0x50
		public Color graphConstraint6; //Field offset: 0x60
		public Color graphConstraint7; //Field offset: 0x70
		public Color graphConstraint8; //Field offset: 0x80
		public Color graphConstraint9; //Field offset: 0x90
		public Color graphConstraint10; //Field offset: 0xA0
		public Color graphConstraint11; //Field offset: 0xB0
		public Color graphConstraint12; //Field offset: 0xC0
		public Color graphConstraint13; //Field offset: 0xD0
		public Color graphConstraint14; //Field offset: 0xE0
		public Color graphConstraint15; //Field offset: 0xF0
		public Color graphConstraint16; //Field offset: 0x100
		public Color graphConstraint17; //Field offset: 0x110
		public Color graphConstraint18; //Field offset: 0x120
		public Color graphConstraint19; //Field offset: 0x130
		public Color graphConstraint20; //Field offset: 0x140
		public Color graphConstraint21; //Field offset: 0x150
		public Color graphConstraint22; //Field offset: 0x160
		public Color graphConstraint23; //Field offset: 0x170

	}

	public enum DrawContactType : int
	{
		Point = null,
		AnchorA = null,
		AnchorB = null,
		Average = null,
	}

	[Flags]
	public enum DrawFillOptions : int
	{
		Interior = null,
		Outline = null,
		Orientation = null,
		All = null,
	}

	[Flags]
	public enum DrawOptions : int
	{
		Off = null,
		SelectedBodies = null,
		SelectedShapes = null,
		SelectedShapeBounds = null,
		SelectedJoints = null,
		AllBodies = null,
		AllShapes = null,
		AllShapeBounds = null,
		AllJoints = null,
		AllContactPoints = null,
		AllContactNormal = null,
		AllContactImpulse = null,
		AllContactForces = null,
		AllContactFriction = null,
		AllCustom = null,
		AllSolverIslands = null,
		DefaultAll = null,
		DefaultSelected = null,
	}

	[IsReadOnly]
	public struct DrawResults
	{
		[IsReadOnly]
		public struct CapsuleGeometryElement
		{
			public readonly PhysicsTransform transform; //Field offset: 0x0
			public readonly float radius; //Field offset: 0x10
			public readonly float length; //Field offset: 0x14
			public readonly float elementDepth; //Field offset: 0x18
			public readonly DrawFillOptions drawFillOptions; //Field offset: 0x1C
			public readonly Color color; //Field offset: 0x20

			public static int Size() { }

		}

		[IsReadOnly]
		public struct CircleGeometryElement
		{
			public readonly PhysicsTransform transform; //Field offset: 0x0
			public readonly float radius; //Field offset: 0x10
			public readonly float elementDepth; //Field offset: 0x14
			public readonly DrawFillOptions drawFillOptions; //Field offset: 0x18
			public readonly Color color; //Field offset: 0x1C

			public static int Size() { }

		}

		[IsReadOnly]
		public struct LineElement
		{
			public readonly PhysicsTransform transform; //Field offset: 0x0
			public readonly float length; //Field offset: 0x10
			public readonly float elementDepth; //Field offset: 0x14
			public readonly Color color; //Field offset: 0x18

			public static int Size() { }

		}

		[IsReadOnly]
		public struct PolygonGeometryElement
		{
			public readonly PhysicsTransform transform; //Field offset: 0x0
			public readonly Vector2 p0; //Field offset: 0x10
			public readonly Vector2 p1; //Field offset: 0x18
			public readonly Vector2 p2; //Field offset: 0x20
			public readonly Vector2 p3; //Field offset: 0x28
			public readonly Vector2 p4; //Field offset: 0x30
			public readonly Vector2 p5; //Field offset: 0x38
			public readonly Vector2 p6; //Field offset: 0x40
			public readonly Vector2 p7; //Field offset: 0x48
			public readonly int count; //Field offset: 0x50
			public readonly float radius; //Field offset: 0x54
			public readonly float elementDepth; //Field offset: 0x58
			public readonly DrawFillOptions drawFillOptions; //Field offset: 0x5C
			public readonly Color color; //Field offset: 0x60

			public static int Size() { }

		}

		internal readonly PhysicsBuffer m_PolygonGeometryElements; //Field offset: 0x0
		internal readonly PhysicsBuffer m_CircleGeometryElements; //Field offset: 0x10
		internal readonly PhysicsBuffer m_CapsuleGeometryElements; //Field offset: 0x20
		internal readonly PhysicsBuffer m_LineElements; //Field offset: 0x30
		internal readonly PhysicsBuffer m_PointElements; //Field offset: 0x40

		public NativeArray<CapsuleGeometryElement> capsuleGeometryArray
		{
			 get { } //Length: 72
		}

		public NativeArray<CircleGeometryElement> circleGeometryArray
		{
			 get { } //Length: 72
		}

		public bool isValid
		{
			 get { } //Length: 56
		}

		public NativeArray<LineElement> lineArray
		{
			 get { } //Length: 72
		}

		public NativeArray<PointElement> pointArray
		{
			 get { } //Length: 72
		}

		public NativeArray<PolygonGeometryElement> polygonGeometryArray
		{
			 get { } //Length: 72
		}

		public NativeArray<CapsuleGeometryElement> get_capsuleGeometryArray() { }

		public NativeArray<CircleGeometryElement> get_circleGeometryArray() { }

		public bool get_isValid() { }

		public NativeArray<LineElement> get_lineArray() { }

		public NativeArray<PointElement> get_pointArray() { }

		public NativeArray<PolygonGeometryElement> get_polygonGeometryArray() { }

		public override string ToString() { }

	}

	[Flags]
	public enum IgnoreFilter : int
	{
		None = null,
		IgnoreStaticBodies = null,
		IgnoreKinematicBodies = null,
		IgnoreDynamicBodies = null,
		IgnoreTriggerShapes = null,
		IgnoreNonTriggerShapes = null,
		IgnoreCircleShapes = null,
		IgnoreCapsuleShapes = null,
		IgnorePolygonShapes = null,
		IgnoreSegmentShapes = null,
		IgnoreChainSegmentShapes = null,
	}

	public enum RenderingMode : int
	{
		EditorOnly = null,
		DevelopmentPlayer = null,
		AnyPlayer = null,
	}

	public enum SimulationType : int
	{
		FixedUpdate = null,
		Update = null,
		Script = null,
	}

	public enum TransformChangeMode : int
	{
		Off = null,
		FrameStart = null,
		FixedUpdate = null,
		Update = null,
	}

	[Flags]
	public enum TransformChangeReason : int
	{
		WorldPosition = null,
		WorldRotation = null,
		WorldScale = null,
		LocalPosition = null,
		LocalRotation = null,
		LocalScale = null,
		Animation = null,
		ParentHierarchy = null,
		AnyWorld = null,
		AnyLocal = null,
		Any = null,
	}

	public enum TransformPlane : int
	{
		XY = null,
		XZ = null,
		ZY = null,
		Custom = null,
	}

	public struct TransformPlaneCustom : T
	{
		[SerializeField]
		internal Vector3 m_Translate; //Field offset: 0x0
		[SerializeField]
		internal Vector3 m_Rotate; //Field offset: 0xC
		[Range(0.001, 10)]
		[SerializeField]
		internal float m_Scale; //Field offset: 0x18
		private Matrix4x4 m_ToCustom; //Field offset: 0x1C
		private Matrix4x4 m_FromCustom; //Field offset: 0x5C
		private Quaternion m_CustomRotation; //Field offset: 0x9C

		public Matrix4x4 toCustom
		{
			[IsReadOnly]
			 get { } //Length: 28
		}

		public TransformPlaneCustom() { }

		private void CalculatePlaneCustom() { }

		[IsReadOnly]
		public Matrix4x4 get_toCustom() { }

		[IsReadOnly]
		internal void PlaneProjection(in PhysicsTransform physicsTransform, out Vector3 position, out Quaternion rotation) { }

		[IsReadOnly]
		public Vector3 ToPosition(Vector2 position) { }

		private void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

		private void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	}

	public enum TransformTweenMode : int
	{
		Off = null,
		Parallel = null,
		Sequential = null,
		Custom = null,
	}

	public enum TransformWriteMode : int
	{
		Off = null,
		Fast2D = null,
		Slow3D = null,
		Custom = null,
	}

	public struct WorldCapacity
	{
		[Min(0)]
		[SerializeField]
		private int m_StaticShapeCount; //Field offset: 0x0
		[Min(0)]
		[SerializeField]
		private int m_DynamicShapeCount; //Field offset: 0x4
		[Min(0)]
		[SerializeField]
		private int m_StaticBodyCount; //Field offset: 0x8
		[Min(0)]
		[SerializeField]
		private int m_DynamicBodyCount; //Field offset: 0xC
		[Min(0)]
		[SerializeField]
		private int m_ContactCount; //Field offset: 0x10

	}

	internal readonly ushort m_Index1; //Field offset: 0x0
	private readonly ushort m_Generation; //Field offset: 0x2

	public static bool alwaysDrawWorlds
	{
		 get { } //Length: 40
	}

	public static bool isRenderingAllowed
	{
		 get { } //Length: 40
	}

	public bool isValid
	{
		 get { } //Length: 72
	}

	public static int maximumWorldsAllocated
	{
		 get { } //Length: 40
	}

	internal static void DrawAllWorlds(PhysicsAABB drawAABB) { }

	public override bool Equals(object obj) { }

	public bool Equals(PhysicsWorld other) { }

	public static bool get_alwaysDrawWorlds() { }

	public static bool get_isRenderingAllowed() { }

	public bool get_isValid() { }

	public static int get_maximumWorldsAllocated() { }

	public override int GetHashCode() { }

	public void SendBodyUpdateCallbacks() { }

	public void SendContactCallbacks() { }

	public void SendJointThresholdCallbacks() { }

	public void SendTriggerCallbacks() { }

	public static void SetTransform(Transform transform, ref Vector3 position, ref Quaternion rotation, bool transformChangedEvent = null) { }

	public static void SetTransformAccess(ref TransformAccess transformAccess, ref Vector3 position, ref Quaternion rotation, bool transformChangedEvent = null) { }

	internal void SetTransformWriteTweens(ReadOnlySpan<TransformWriteTween> transformWriteTweens) { }

	public override string ToString() { }

}

