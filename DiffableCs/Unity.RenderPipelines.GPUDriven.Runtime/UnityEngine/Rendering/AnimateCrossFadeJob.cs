namespace UnityEngine.Rendering;

[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
internal struct AnimateCrossFadeJob : T
{
	public const int k_BatchSize = null; //Field offset: 0x0
	public const byte k_MeshLodTransitionToLowerLodBit = null; //Field offset: 0x0
	private const byte k_LODFadeOff = null; //Field offset: 0x0
	private const float k_CrossfadeAnimationTimeS = null; //Field offset: 0x0
	[ReadOnly]
	public float deltaTime; //Field offset: 0x0
	public NativeArray<byte> crossFadeArray; //Field offset: 0x8

	public void Execute(int instanceIndex) { }

}

