namespace Unity.U2D.Physics;

public struct PhysicsChainDefinition
{
	private SurfaceMaterial m_SurfaceMaterial; //Field offset: 0x0
	private ContactFilter m_ContactFilter; //Field offset: 0x20
	private bool m_IsLoop; //Field offset: 0x38
	private bool m_TriggerEvents; //Field offset: 0x39

	public static PhysicsChainDefinition defaultDefinition
	{
		 get { } //Length: 112
	}

	public PhysicsChainDefinition() { }

	public PhysicsChainDefinition(bool useSettings) { }

	public static PhysicsChainDefinition get_defaultDefinition() { }

}

