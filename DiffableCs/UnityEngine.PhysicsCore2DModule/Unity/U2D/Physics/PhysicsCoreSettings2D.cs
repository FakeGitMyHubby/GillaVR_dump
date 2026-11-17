namespace Unity.U2D.Physics;

[RequiredByNativeCode]
public sealed class PhysicsCoreSettings2D : ScriptableObject
{
	[SerializeField]
	internal bool m_UsePhysicsLayers; //Field offset: 0x18
	[SerializeField]
	internal LayerNames m_PhysicsLayerNames; //Field offset: 0x20
	[SerializeField]
	internal PhysicsWorldDefinition m_PhysicsWorldDefinition; //Field offset: 0x28
	[SerializeField]
	internal PhysicsBodyDefinition m_PhysicsBodyDefinition; //Field offset: 0x424
	[SerializeField]
	internal PhysicsShapeDefinition m_PhysicsShapeDefinition; //Field offset: 0x468
	[SerializeField]
	internal PhysicsChainDefinition m_PhysicsChainDefinition; //Field offset: 0x4B8
	[SerializeField]
	internal PhysicsDistanceJointDefinition m_PhysicsDistanceJointDefinition; //Field offset: 0x4F8
	[SerializeField]
	internal PhysicsFixedJointDefinition m_PhysicsFixedJointDefinition; //Field offset: 0x570
	[SerializeField]
	internal PhysicsHingeJointDefinition m_PhysicsHingeJointDefinition; //Field offset: 0x5C8
	[SerializeField]
	internal PhysicsRelativeJointDefinition m_PhysicsRelativeJointDefinition; //Field offset: 0x638
	[SerializeField]
	internal PhysicsSliderJointDefinition m_PhysicsSliderJointDefinition; //Field offset: 0x6AC
	[SerializeField]
	internal PhysicsWheelJointDefinition m_PhysicsWheelJointDefinition; //Field offset: 0x71C
	[SerializeField]
	internal TransformChangeMode m_TransformChangeMode; //Field offset: 0x788
	[SerializeField]
	internal ContactFilterMode m_ContactFilterMode; //Field offset: 0x78C
	[SerializeField]
	internal ContactFilterGroupMode m_ContactFilterGroupMode; //Field offset: 0x790
	[Range(1, 1024)]
	[SerializeField]
	internal int m_MaximumWorlds; //Field offset: 0x794
	[Range(1, 64)]
	[SerializeField]
	internal int m_ConcurrentSimulations; //Field offset: 0x798
	[Range(1E-05, 10000)]
	[SerializeField]
	internal float m_LengthUnitsPerMeter; //Field offset: 0x79C
	[SerializeField]
	internal RenderingMode m_RenderingMode; //Field offset: 0x7A0
	[SerializeField]
	internal bool m_DisableSimulation; //Field offset: 0x7A4
	[SerializeField]
	internal bool m_AlwaysDrawWorlds; //Field offset: 0x7A5

	public bool alwaysDrawWorlds
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[Range(1, 64)]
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

	[RequiredByNativeCode]
	private bool GetAlwaysDrawWorlds() { }

	[RequiredByNativeCode]
	private int GetConcurrentSimulations() { }

	[RequiredByNativeCode]
	private ContactFilterGroupMode GetContactFilterGroupMode() { }

	[RequiredByNativeCode]
	private ContactFilterMode GetContactFilterMode() { }

	[RequiredByNativeCode]
	private bool GetDisableSimulation() { }

	[RequiredByNativeCode]
	private float GetLengthUnitsPerMeter() { }

	[RequiredByNativeCode]
	private int GetMaximumWorlds() { }

	[RequiredByNativeCode]
	private void GetPhysicsBodyDefinition(out PhysicsBodyDefinition definition) { }

	[RequiredByNativeCode]
	private void GetPhysicsChainDefinition(out PhysicsChainDefinition definition) { }

	[RequiredByNativeCode]
	private void GetPhysicsDistanceJointDefinition(out PhysicsDistanceJointDefinition definition) { }

	[RequiredByNativeCode]
	private void GetPhysicsFixedJointDefinition(out PhysicsFixedJointDefinition definition) { }

	[RequiredByNativeCode]
	private void GetPhysicsHingeJointDefinition(out PhysicsHingeJointDefinition definition) { }

	[RequiredByNativeCode]
	private void GetPhysicsLayerNames(out LayerNames layerNames) { }

	[RequiredByNativeCode]
	private void GetPhysicsRelativeJointDefinition(out PhysicsRelativeJointDefinition definition) { }

	[RequiredByNativeCode]
	private void GetPhysicsShapeDefinition(out PhysicsShapeDefinition definition) { }

	[RequiredByNativeCode]
	private void GetPhysicsSliderJointDefinition(out PhysicsSliderJointDefinition definition) { }

	[RequiredByNativeCode]
	private void GetPhysicsWheelJointDefinition(out PhysicsWheelJointDefinition definition) { }

	[RequiredByNativeCode]
	private void GetPhysicsWorldDefinition(out PhysicsWorldDefinition definition) { }

	[RequiredByNativeCode]
	private RenderingMode GetRenderingMode() { }

	[RequiredByNativeCode]
	private TransformChangeMode GetTransformChangeMode() { }

	[RequiredByNativeCode]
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

