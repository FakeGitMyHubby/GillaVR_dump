namespace Unity.U2D.Physics;

public sealed class PhysicsCoreSettings2D : ScriptableObject
{
	internal bool m_UsePhysicsLayers; //Field offset: 0x18
	internal LayerNames m_PhysicsLayerNames; //Field offset: 0x20
	internal PhysicsWorldDefinition m_PhysicsWorldDefinition; //Field offset: 0x28
	internal PhysicsBodyDefinition m_PhysicsBodyDefinition; //Field offset: 0x424
	internal PhysicsShapeDefinition m_PhysicsShapeDefinition; //Field offset: 0x468
	internal PhysicsChainDefinition m_PhysicsChainDefinition; //Field offset: 0x4B8
	internal PhysicsDistanceJointDefinition m_PhysicsDistanceJointDefinition; //Field offset: 0x4F8
	internal PhysicsFixedJointDefinition m_PhysicsFixedJointDefinition; //Field offset: 0x570
	internal PhysicsHingeJointDefinition m_PhysicsHingeJointDefinition; //Field offset: 0x5C8
	internal PhysicsRelativeJointDefinition m_PhysicsRelativeJointDefinition; //Field offset: 0x638
	internal PhysicsSliderJointDefinition m_PhysicsSliderJointDefinition; //Field offset: 0x6AC
	internal PhysicsWheelJointDefinition m_PhysicsWheelJointDefinition; //Field offset: 0x71C
	internal TransformChangeMode m_TransformChangeMode; //Field offset: 0x788
	internal ContactFilterMode m_ContactFilterMode; //Field offset: 0x78C
	internal ContactFilterGroupMode m_ContactFilterGroupMode; //Field offset: 0x790
	internal int m_MaximumWorlds; //Field offset: 0x794
	internal int m_ConcurrentSimulations; //Field offset: 0x798
	internal float m_LengthUnitsPerMeter; //Field offset: 0x79C
	internal RenderingMode m_RenderingMode; //Field offset: 0x7A0
	internal bool m_DisableSimulation; //Field offset: 0x7A4
	internal bool m_AlwaysDrawWorlds; //Field offset: 0x7A5

	public bool alwaysDrawWorlds
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int concurrentSimulations
	{
		 get { } //Length: 8
		 set { } //Length: 28
	}

	public ContactFilterGroupMode contactFilterGroupMode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ContactFilterMode contactFilterMode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool disableSimulation
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float lengthUnitsPerMeter
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	public int maximumWorlds
	{
		 get { } //Length: 8
		 set { } //Length: 28
	}

	public PhysicsBodyDefinition physicsBodyDefinition
	{
		 get { } //Length: 16
		 set { } //Length: 12
	}

	public PhysicsChainDefinition physicsChainDefinition
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	public PhysicsDistanceJointDefinition physicsDistanceJointDefinition
	{
		 get { } //Length: 16
		 set { } //Length: 12
	}

	public PhysicsFixedJointDefinition physicsFixedJointDefinition
	{
		 get { } //Length: 16
		 set { } //Length: 12
	}

	public PhysicsHingeJointDefinition physicsHingeJointDefinition
	{
		 get { } //Length: 16
		 set { } //Length: 12
	}

	public LayerNames physicsLayerNames
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public PhysicsRelativeJointDefinition physicsRelativeJointDefinition
	{
		 get { } //Length: 16
		 set { } //Length: 12
	}

	public PhysicsShapeDefinition physicsShapeDefinition
	{
		 get { } //Length: 16
		 set { } //Length: 12
	}

	public PhysicsSliderJointDefinition physicsSliderJointDefinition
	{
		 get { } //Length: 16
		 set { } //Length: 12
	}

	public PhysicsWheelJointDefinition physicsWheelJointDefinition
	{
		 get { } //Length: 16
		 set { } //Length: 12
	}

	public PhysicsWorldDefinition physicsWorldDefinition
	{
		 get { } //Length: 16
		 set { } //Length: 12
	}

	public RenderingMode renderingMode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public TransformChangeMode transformChangeMode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool usePhysicsLayers
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public PhysicsCoreSettings2D() { }

	public bool get_alwaysDrawWorlds() { }

	public int get_concurrentSimulations() { }

	public ContactFilterGroupMode get_contactFilterGroupMode() { }

	public ContactFilterMode get_contactFilterMode() { }

	public bool get_disableSimulation() { }

	public float get_lengthUnitsPerMeter() { }

	public int get_maximumWorlds() { }

	public PhysicsBodyDefinition get_physicsBodyDefinition() { }

	public PhysicsChainDefinition get_physicsChainDefinition() { }

	public PhysicsDistanceJointDefinition get_physicsDistanceJointDefinition() { }

	public PhysicsFixedJointDefinition get_physicsFixedJointDefinition() { }

	public PhysicsHingeJointDefinition get_physicsHingeJointDefinition() { }

	public LayerNames get_physicsLayerNames() { }

	public PhysicsRelativeJointDefinition get_physicsRelativeJointDefinition() { }

	public PhysicsShapeDefinition get_physicsShapeDefinition() { }

	public PhysicsSliderJointDefinition get_physicsSliderJointDefinition() { }

	public PhysicsWheelJointDefinition get_physicsWheelJointDefinition() { }

	public PhysicsWorldDefinition get_physicsWorldDefinition() { }

	public RenderingMode get_renderingMode() { }

	public TransformChangeMode get_transformChangeMode() { }

	public bool get_usePhysicsLayers() { }

	private bool GetAlwaysDrawWorlds() { }

	private int GetConcurrentSimulations() { }

	private ContactFilterGroupMode GetContactFilterGroupMode() { }

	private ContactFilterMode GetContactFilterMode() { }

	private bool GetDisableSimulation() { }

	private float GetLengthUnitsPerMeter() { }

	private int GetMaximumWorlds() { }

	private void GetPhysicsBodyDefinition(out PhysicsBodyDefinition definition) { }

	private void GetPhysicsChainDefinition(out PhysicsChainDefinition definition) { }

	private void GetPhysicsDistanceJointDefinition(out PhysicsDistanceJointDefinition definition) { }

	private void GetPhysicsFixedJointDefinition(out PhysicsFixedJointDefinition definition) { }

	private void GetPhysicsHingeJointDefinition(out PhysicsHingeJointDefinition definition) { }

	private void GetPhysicsLayerNames(out LayerNames layerNames) { }

	private void GetPhysicsRelativeJointDefinition(out PhysicsRelativeJointDefinition definition) { }

	private void GetPhysicsShapeDefinition(out PhysicsShapeDefinition definition) { }

	private void GetPhysicsSliderJointDefinition(out PhysicsSliderJointDefinition definition) { }

	private void GetPhysicsWheelJointDefinition(out PhysicsWheelJointDefinition definition) { }

	private void GetPhysicsWorldDefinition(out PhysicsWorldDefinition definition) { }

	private RenderingMode GetRenderingMode() { }

	private TransformChangeMode GetTransformChangeMode() { }

	private bool GetUsePhysicsLayers() { }

	private void Reset() { }

	public void set_alwaysDrawWorlds(bool value) { }

	public void set_concurrentSimulations(int value) { }

	public void set_contactFilterGroupMode(ContactFilterGroupMode value) { }

	public void set_contactFilterMode(ContactFilterMode value) { }

	public void set_disableSimulation(bool value) { }

	public void set_lengthUnitsPerMeter(float value) { }

	public void set_maximumWorlds(int value) { }

	public void set_physicsBodyDefinition(PhysicsBodyDefinition value) { }

	public void set_physicsChainDefinition(PhysicsChainDefinition value) { }

	public void set_physicsDistanceJointDefinition(PhysicsDistanceJointDefinition value) { }

	public void set_physicsFixedJointDefinition(PhysicsFixedJointDefinition value) { }

	public void set_physicsHingeJointDefinition(PhysicsHingeJointDefinition value) { }

	public void set_physicsLayerNames(LayerNames value) { }

	public void set_physicsRelativeJointDefinition(PhysicsRelativeJointDefinition value) { }

	public void set_physicsShapeDefinition(PhysicsShapeDefinition value) { }

	public void set_physicsSliderJointDefinition(PhysicsSliderJointDefinition value) { }

	public void set_physicsWheelJointDefinition(PhysicsWheelJointDefinition value) { }

	public void set_physicsWorldDefinition(PhysicsWorldDefinition value) { }

	public void set_renderingMode(RenderingMode value) { }

	public void set_transformChangeMode(TransformChangeMode value) { }

	public void set_usePhysicsLayers(bool value) { }

}

