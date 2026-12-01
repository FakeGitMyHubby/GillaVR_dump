namespace Unity.U2D.Physics;

public struct PhysicsWorldDefinition
{
	private Vector2 m_Gravity; //Field offset: 0x0
	private SimulationType m_SimulationType; //Field offset: 0x8
	private int m_SimulationSubSteps; //Field offset: 0xC
	private int m_SimulationWorkers; //Field offset: 0x10
	private TransformWriteMode m_TransformWriteMode; //Field offset: 0x14
	private TransformTweenMode m_TransformTweenMode; //Field offset: 0x18
	private TransformPlane m_TransformPlane; //Field offset: 0x1C
	private TransformPlaneCustom m_TransformPlaneCustom; //Field offset: 0x20
	private bool m_SyncInterpolation; //Field offset: 0xCC
	private bool m_SleepingAllowed; //Field offset: 0xCD
	private bool m_ContinuousAllowed; //Field offset: 0xCE
	private bool m_ContactFilterCallbacks; //Field offset: 0xCF
	private bool m_PreSolveCallbacks; //Field offset: 0xD0
	private bool m_AutoBodyUpdateCallbacks; //Field offset: 0xD1
	private bool m_AutoContactCallbacks; //Field offset: 0xD2
	private bool m_AutoTriggerCallbacks; //Field offset: 0xD3
	private bool m_AutoJointThresholdCallbacks; //Field offset: 0xD4
	private float m_BounceThreshold; //Field offset: 0xD8
	private float m_ContactHitEventThreshold; //Field offset: 0xDC
	private float m_ContactFrequency; //Field offset: 0xE0
	private float m_ContactDamping; //Field offset: 0xE4
	private float m_ContactSpeed; //Field offset: 0xE8
	private float m_ContactRecycleDistance; //Field offset: 0xEC
	private float m_MaximumLinearSpeed; //Field offset: 0xF0
	private DrawOptions m_DrawOptions; //Field offset: 0xF4
	private DrawFillOptions m_DrawFillOptions; //Field offset: 0xF8
	private DrawContactType m_DrawContactType; //Field offset: 0xFC
	private IgnoreFilter m_DrawFilter; //Field offset: 0x100
	private float m_DrawThickness; //Field offset: 0x104
	private float m_DrawFillAlpha; //Field offset: 0x108
	private float m_DrawPointScale; //Field offset: 0x10C
	private float m_DrawNormalScale; //Field offset: 0x110
	private float m_DrawForceScale; //Field offset: 0x114
	private DrawColors m_DrawColors; //Field offset: 0x118
	private WorldCapacity m_Capacity; //Field offset: 0x3E8

	public static PhysicsWorldDefinition defaultDefinition
	{
		 get { } //Length: 124
	}

	public PhysicsWorldDefinition() { }

	public PhysicsWorldDefinition(bool useSettings) { }

	public static PhysicsWorldDefinition get_defaultDefinition() { }

}

