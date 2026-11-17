namespace Unity.U2D.Physics;

[MovedFrom(True, "UnityEngine.LowLevelPhysics2D", "UnityEngine.Physics2DModule", null)]
public struct PhysicsChainDefinition
{
	[SerializeField]
	private SurfaceMaterial m_SurfaceMaterial; //Field offset: 0x0
	[SerializeField]
	private ContactFilter m_ContactFilter; //Field offset: 0x20
	[SerializeField]
	private bool m_IsLoop; //Field offset: 0x38
	[SerializeField]
	private bool m_TriggerEvents; //Field offset: 0x39

	public static PhysicsChainDefinition defaultDefinition
	{
		 get { } //Length: 112
	}

	public PhysicsChainDefinition() { }

	public PhysicsChainDefinition(bool useSettings) { }

	public static PhysicsChainDefinition get_defaultDefinition() { }

}

