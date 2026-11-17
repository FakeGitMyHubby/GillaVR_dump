namespace Unity.U2D.Physics;

[MovedFrom(True, "UnityEngine.LowLevelPhysics2D", "UnityEngine.Physics2DModule", null)]
public struct PhysicsWorldDefinition
{
	[SerializeField]
	private Vector2 m_Gravity; //Field offset: 0x0
	[FormerlySerializedAs("m_SimulationMode")]
	[SerializeField]
	private SimulationType m_SimulationType; //Field offset: 0x8
	[Min(1)]
	[SerializeField]
	private int m_SimulationSubSteps; //Field offset: 0xC
	[Range(1, 64)]
	[SerializeField]
	private int m_SimulationWorkers; //Field offset: 0x10
	[SerializeField]
	private TransformWriteMode m_TransformWriteMode; //Field offset: 0x14
	[FormerlySerializedAs("m_TransformTweening")]
	[SerializeField]
	private TransformTweenMode m_TransformTweenMode; //Field offset: 0x18
	[SerializeField]
	private TransformPlane m_TransformPlane; //Field offset: 0x1C
	[SerializeField]
	private TransformPlaneCustom m_TransformPlaneCustom; //Field offset: 0x20
	[SerializeField]
	private bool m_SyncInterpolation; //Field offset: 0xCC
	[SerializeField]
	private bool m_SleepingAllowed; //Field offset: 0xCD
	[SerializeField]
	private bool m_ContinuousAllowed; //Field offset: 0xCE
	[SerializeField]
	private bool m_ContactFilterCallbacks; //Field offset: 0xCF
	[SerializeField]
	private bool m_PreSolveCallbacks; //Field offset: 0xD0
	[SerializeField]
	private bool m_AutoBodyUpdateCallbacks; //Field offset: 0xD1
	[SerializeField]
	private bool m_AutoContactCallbacks; //Field offset: 0xD2
	[SerializeField]
	private bool m_AutoTriggerCallbacks; //Field offset: 0xD3
	[SerializeField]
	private bool m_AutoJointThresholdCallbacks; //Field offset: 0xD4
	[Min(0)]
	[SerializeField]
	private float m_BounceThreshold; //Field offset: 0xD8
	[Min(0)]
	[SerializeField]
	private float m_ContactHitEventThreshold; //Field offset: 0xDC
	[Min(0)]
	[SerializeField]
	private float m_ContactFrequency; //Field offset: 0xE0
	[Min(0)]
	[SerializeField]
	private float m_ContactDamping; //Field offset: 0xE4
	[Min(0)]
	[SerializeField]
	private float m_ContactSpeed; //Field offset: 0xE8
	[Min(0)]
	[SerializeField]
	private float m_ContactRecycleDistance; //Field offset: 0xEC
	[Min(0)]
	[SerializeField]
	private float m_MaximumLinearSpeed; //Field offset: 0xF0
	[SerializeField]
	private DrawOptions m_DrawOptions; //Field offset: 0xF4
	[SerializeField]
	private DrawFillOptions m_DrawFillOptions; //Field offset: 0xF8
	[SerializeField]
	private DrawContactType m_DrawContactType; //Field offset: 0xFC
	[SerializeField]
	private IgnoreFilter m_DrawFilter; //Field offset: 0x100
	[Range(1, 5)]
	[SerializeField]
	private float m_DrawThickness; //Field offset: 0x104
	[Range(0, 1)]
	[SerializeField]
	private float m_DrawFillAlpha; //Field offset: 0x108
	[Range(0.0001, 10)]
	[SerializeField]
	private float m_DrawPointScale; //Field offset: 0x10C
	[Range(0.0001, 10)]
	[SerializeField]
	private float m_DrawNormalScale; //Field offset: 0x110
	[FormerlySerializedAs("m_DrawImpulseScale")]
	[Range(0.0001, 10)]
	[SerializeField]
	private float m_DrawForceScale; //Field offset: 0x114
	[SerializeField]
	private DrawColors m_DrawColors; //Field offset: 0x118
	[SerializeField]
	private WorldCapacity m_Capacity; //Field offset: 0x3E8

	public static PhysicsWorldDefinition defaultDefinition
	{
		 get { } //Length: 124
	}

	public PhysicsWorldDefinition() { }

	public PhysicsWorldDefinition(bool useSettings) { }

	public static PhysicsWorldDefinition get_defaultDefinition() { }

}

