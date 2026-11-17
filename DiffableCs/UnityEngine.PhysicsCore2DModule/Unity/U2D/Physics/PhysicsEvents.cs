namespace Unity.U2D.Physics;

[IsReadOnly]
[MovedFrom(True, "UnityEngine.LowLevelPhysics2D", "UnityEngine.Physics2DModule", null)]
public struct PhysicsEvents
{
	[IsReadOnly]
	public struct BodyUpdateEvent
	{
		private readonly nint m_UserData; //Field offset: 0x0
		private readonly PhysicsTransform m_Transform; //Field offset: 0x8
		private readonly PhysicsBody m_Body; //Field offset: 0x18
		private readonly bool m_FellAsleep; //Field offset: 0x20

		public PhysicsBody body
		{
			 get { } //Length: 8
		}

		public bool fellAsleep
		{
			 get { } //Length: 8
		}

		public PhysicsTransform transform
		{
			 get { } //Length: 12
		}

		public PhysicsBody get_body() { }

		public bool get_fellAsleep() { }

		public PhysicsTransform get_transform() { }

		public override string ToString() { }

	}

	[IsReadOnly]
	public struct ContactBeginEvent
	{
		private readonly PhysicsShape m_ShapeA; //Field offset: 0x0
		private readonly PhysicsShape m_ShapeB; //Field offset: 0x8
		private readonly ContactId m_ContactId; //Field offset: 0x10

		public ContactId contactId
		{
			 get { } //Length: 16
		}

		public PhysicsShape shapeA
		{
			 get { } //Length: 8
		}

		public PhysicsShape shapeB
		{
			 get { } //Length: 8
		}

		public ContactId get_contactId() { }

		public PhysicsShape get_shapeA() { }

		public PhysicsShape get_shapeB() { }

		public override string ToString() { }

	}

	[IsReadOnly]
	public struct ContactEndEvent
	{
		private readonly PhysicsShape m_ShapeA; //Field offset: 0x0
		private readonly PhysicsShape m_ShapeB; //Field offset: 0x8
		private readonly ContactId m_ContactId; //Field offset: 0x10

		public ContactId contactId
		{
			 get { } //Length: 16
		}

		public PhysicsShape shapeA
		{
			 get { } //Length: 8
		}

		public PhysicsShape shapeB
		{
			 get { } //Length: 8
		}

		public ContactId get_contactId() { }

		public PhysicsShape get_shapeA() { }

		public PhysicsShape get_shapeB() { }

		public override string ToString() { }

	}

	[IsReadOnly]
	public struct ContactFilterEvent
	{
		private readonly PhysicsWorld m_PhysicsWorld; //Field offset: 0x0
		private readonly PhysicsShape m_ShapeA; //Field offset: 0x4
		private readonly PhysicsShape m_ShapeB; //Field offset: 0xC

		public PhysicsWorld physicsWorld
		{
			 get { } //Length: 8
		}

		public PhysicsShape shapeA
		{
			 get { } //Length: 8
		}

		public PhysicsShape shapeB
		{
			 get { } //Length: 8
		}

		public PhysicsWorld get_physicsWorld() { }

		public PhysicsShape get_shapeA() { }

		public PhysicsShape get_shapeB() { }

		public override string ToString() { }

	}

	[IsReadOnly]
	public struct JointThresholdEvent
	{
		private readonly PhysicsJoint m_Joint; //Field offset: 0x0
		private readonly nint m_UserData; //Field offset: 0x8

		public PhysicsJoint joint
		{
			 get { } //Length: 8
		}

		public PhysicsJoint get_joint() { }

		public override string ToString() { }

	}

	public struct MoverData
	{
		[Min(0)]
		[SerializeField]
		private float m_PushLimit; //Field offset: 0x0
		[SerializeField]
		private bool m_ClipVelocity; //Field offset: 0x4

		public MoverData() { }

	}

	public delegate PreSimulateEventHandler
	{

		public PreSimulateEventHandler(object object, nint method) { }

		public virtual void Invoke(PhysicsWorld world, float deltaTime) { }

	}

	[IsReadOnly]
	public struct PreSolveEvent
	{
		private readonly PhysicsWorld m_PhysicsWorld; //Field offset: 0x0
		private readonly PhysicsShape m_ShapeA; //Field offset: 0x4
		private readonly PhysicsShape m_ShapeB; //Field offset: 0xC
		private readonly Vector2 m_Point; //Field offset: 0x14
		private readonly Vector2 m_Normal; //Field offset: 0x1C

		public Vector2 normal
		{
			 get { } //Length: 8
		}

		public PhysicsWorld physicsWorld
		{
			 get { } //Length: 8
		}

		public Vector2 point
		{
			 get { } //Length: 8
		}

		public PhysicsShape shapeA
		{
			 get { } //Length: 8
		}

		public PhysicsShape shapeB
		{
			 get { } //Length: 8
		}

		public Vector2 get_normal() { }

		public PhysicsWorld get_physicsWorld() { }

		public Vector2 get_point() { }

		public PhysicsShape get_shapeA() { }

		public PhysicsShape get_shapeB() { }

		public override string ToString() { }

	}

	[IsReadOnly]
	public struct TransformChangeEvent
	{
		private readonly EntityId m_TransformId; //Field offset: 0x0
		private readonly TransformChangeReason m_ChangeReason; //Field offset: 0x8

		public Transform transform
		{
			 get { } //Length: 132
		}

		public Transform get_transform() { }

	}

	[IsReadOnly]
	public struct TransformTweenWriteEvent
	{
		private readonly PhysicsWorld m_World; //Field offset: 0x0
		private readonly float m_InterpolationTime; //Field offset: 0x4
		private readonly float m_ExtrapolationTime; //Field offset: 0x8
		private readonly TransformPlane m_TransformPlane; //Field offset: 0xC
		private readonly TransformPlaneCustom m_TransfomPlaneCustom; //Field offset: 0x10
		private readonly NativeArray<TransformWriteTween> m_TransformWriteTweens; //Field offset: 0xC0

		internal TransformTweenWriteEvent(PhysicsWorld world, float interpolationTime, float extrapolationTime, TransformPlane transformPlane, TransformPlaneCustom transfomPlaneCustom, ref NativeArray<TransformWriteTween> transformWriteTweens) { }

	}

	[IsReadOnly]
	public struct TransformWriteEvent
	{
		private readonly PhysicsWorld m_World; //Field offset: 0x0
		private readonly SimulationType m_SimulationType; //Field offset: 0x4
		private readonly TransformPlane m_TransformPlane; //Field offset: 0x8
		private readonly TransformPlaneCustom m_TransfomPlaneCustom; //Field offset: 0xC
		private readonly TransformTweenMode m_TransformTweenMode; //Field offset: 0xB8
		private readonly NativeArray<TransformWriteTween> m_TransformWriteTweens; //Field offset: 0xC0

		internal TransformWriteEvent(PhysicsWorld world, SimulationType simulationType, TransformPlane transformPlane, TransformPlaneCustom transfomPlaneCustom, TransformTweenMode transformTweenMode, ref NativeArray<TransformWriteTween> transformWriteTweens) { }

	}

	[IsReadOnly]
	public struct TriggerBeginEvent
	{
		private readonly PhysicsShape m_TriggerShape; //Field offset: 0x0
		private readonly PhysicsShape m_VisitorShape; //Field offset: 0x8

		public PhysicsShape triggerShape
		{
			 get { } //Length: 8
		}

		public PhysicsShape visitorShape
		{
			 get { } //Length: 8
		}

		public PhysicsShape get_triggerShape() { }

		public PhysicsShape get_visitorShape() { }

		public override string ToString() { }

	}

	[IsReadOnly]
	public struct TriggerEndEvent
	{
		private readonly PhysicsShape m_TriggerShape; //Field offset: 0x0
		private readonly PhysicsShape m_VisitorShape; //Field offset: 0x8

		public PhysicsShape triggerShape
		{
			 get { } //Length: 8
		}

		public PhysicsShape visitorShape
		{
			 get { } //Length: 8
		}

		public PhysicsShape get_triggerShape() { }

		public PhysicsShape get_visitorShape() { }

		public override string ToString() { }

	}

	public delegate WorldDrawResultsEventHandler
	{

		public WorldDrawResultsEventHandler(object object, nint method) { }

		public virtual void Invoke(PhysicsWorld world, ref DrawResults drawResults) { }

	}

	[CompilerGenerated]
	private static PreSimulateEventHandler s_PreSimulate; //Field offset: 0x0
	[CompilerGenerated]
	private static PreSimulateEventHandler s_PostSimulate; //Field offset: 0x8
	[CompilerGenerated]
	private static WorldDrawResultsEventHandler s_WorldDrawResults; //Field offset: 0x10
	[CompilerGenerated]
	private static WorldDefinitionChangeEventHandler s_WorldDefinitionChange; //Field offset: 0x18

	[RequiredByNativeCode]
	private static void InvokePostSimulate(PhysicsWorld world, float deltaTime) { }

	[RequiredByNativeCode]
	private static void InvokePreSimulate(PhysicsWorld world, float deltaTime) { }

	[RequiredByNativeCode]
	internal static void InvokeWorldDefinitionChangeEvent(PhysicsWorld world) { }

	[RequiredByNativeCode]
	internal static void InvokeWorldDrawResultsEvent(PhysicsWorld world, ref DrawResults drawResults) { }

	[RequiredByNativeCode]
	private static void SendBodyUpdateCallbacks(PhysicsWorld world) { }

	[RequiredByNativeCode]
	private static void SendContactCallbacks(PhysicsWorld world) { }

	[RequiredByNativeCode]
	private static bool SendContactFilterCallback(object callbackTarget, ContactFilterEvent contactFilterEvent) { }

	[RequiredByNativeCode]
	private static void SendJointThresholdCallbacks(PhysicsWorld world) { }

	[RequiredByNativeCode]
	private static bool SendPreSolveCallback(object callbackTarget, PreSolveEvent preSolveEvent) { }

	[RequiredByNativeCode]
	private static void SendTriggerCallbacks(PhysicsWorld world) { }

}

