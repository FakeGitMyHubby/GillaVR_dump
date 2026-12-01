namespace UnityEngine.Rendering;

internal struct AnimateCrossFadeJob : List<MatEntry>
{
	public const int k_BatchSize = null; //Field offset: 0x0
	public const byte k_MeshLodTransitionToLowerLodBit = null; //Field offset: 0x0
	private const byte k_LODFadeOff = null; //Field offset: 0x0
	private const float k_CrossfadeAnimationTimeS = null; //Field offset: 0x0
	public float deltaTime; //Field offset: 0x0
	public NativeArray<byte> crossFadeArray; //Field offset: 0x8

	public void Execute(int instanceIndex) { }

}

