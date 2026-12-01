namespace Unity.U2D.Physics;

public struct PhysicsShapeDefinition
{
	public ContactFilter contactFilter; //Field offset: 0x0
	public SurfaceMaterial surfaceMaterial; //Field offset: 0x18
	private float m_Density; //Field offset: 0x38
	private bool m_IsTrigger; //Field offset: 0x3C
	private bool m_TriggerEvents; //Field offset: 0x3D
	private bool m_ContactEvents; //Field offset: 0x3E
	private bool m_HitEvents; //Field offset: 0x3F
	private bool m_ContactFilterCallbacks; //Field offset: 0x40
	private bool m_PreSolveCallbacks; //Field offset: 0x41
	private bool m_StartStaticContacts; //Field offset: 0x42
	private bool m_StartMassUpdate; //Field offset: 0x43
	private bool m_WorldDrawing; //Field offset: 0x44
	public MoverData moverData; //Field offset: 0x48

	public static PhysicsShapeDefinition defaultDefinition
	{
		 get { } //Length: 124
	}

	public PhysicsShapeDefinition() { }

	public PhysicsShapeDefinition(bool useSettings) { }

	public static PhysicsShapeDefinition get_defaultDefinition() { }

}

