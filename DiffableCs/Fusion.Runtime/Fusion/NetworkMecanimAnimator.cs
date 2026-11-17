namespace Fusion;

[AddComponentMenu("Fusion/Network Mecanim Animator")]
[DisallowMultipleComponent]
[HelpURL("https://doc.photonengine.com/fusion/v2/manual/sync-components/network-network-mecanim-animator")]
[NetworkBehaviourWeaved(-1)]
public sealed class NetworkMecanimAnimator : NetworkBehaviour, Action<InputUpdateType>, T
{
	public struct DictionaryInitializer`2
	{

		public static NetworkDictionary<K, V> op_Implicit(DictionaryInitializer<K, V> arr) { }

	}

	private const int BITS_PER_BOOL = null; //Field offset: 0x0
	[InlineHelp]
	public Animator Animator; //Field offset: 0x68
	[InlineHelp]
	[SerializeField]
	public RenderSource ApplyTiming; //Field offset: 0x70
	[ExpandableEnum]
	[InlineHelp]
	[SerializeField]
	internal AnimatorSyncSettings SyncSettings; //Field offset: 0x74
	[InlineHelp]
	[SerializeField]
	internal int[] StateHashes; //Field offset: 0x78
	[InlineHelp]
	[SerializeField]
	internal int[] TriggerHashes; //Field offset: 0x80
	[InlineHelp]
	[ReadOnly]
	[SerializeField]
	internal int TotalWords; //Field offset: 0x88
	private readonly HashSet<int> _pendingTriggers; //Field offset: 0x90
	private AnimatorData _animatorData; //Field offset: 0x98
	private bool _isInitialized; //Field offset: 0xD8
	private int _lastAppliedTick; //Field offset: 0xDC

	public override Nullable<int> DynamicWordCount
	{
		 get { } //Length: 104
	}

	public NetworkMecanimAnimator() { }

	private void ApplyAnimatorData(NetworkBehaviourBuffer buffer) { }

	private void ApplyLayerWeights(NetworkBehaviourBuffer buffer, ref int wordOffset) { }

	private void ApplyParameters(NetworkBehaviourBuffer buffer, ref int wordOffset) { }

	private void ApplyStates(NetworkBehaviourBuffer buffer, ref int wordOffset) { }

	private void CaptureAnimatorData() { }

	private void CaptureLayerWeights(ref int wordOffset) { }

	private void CaptureParameters(ref int wordOffset) { }

	private void CaptureStates(ref int wordOffset) { }

	private void EnsureInitialized() { }

	private void Fusion.IAfterAllTicks.AfterAllTicks(bool resimulation, int tickCount) { }

	public override Nullable<int> get_DynamicWordCount() { }

	public override void Render() { }

	public void SetTrigger(int triggerHash, bool passThroughOnInputAuthority = null) { }

	public void SetTrigger(string trigger, bool passThroughOnInputAuthority = null) { }

	public override void Spawned() { }

}

