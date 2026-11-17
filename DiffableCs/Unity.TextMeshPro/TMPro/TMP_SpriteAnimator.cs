namespace TMPro;

[DisallowMultipleComponent]
[TMPHelpURL("index")]
public class TMP_SpriteAnimator : MonoBehaviour
{
	public class LineBreakingTable
	{
		public HashSet<uint> leadingCharacters; //Field offset: 0x10
		public HashSet<uint> followingCharacters; //Field offset: 0x18

		public LineBreakingTable() { }

	}

	private Dictionary<int, bool> m_animations; //Field offset: 0x20
	private TMP_Text m_TextComponent; //Field offset: 0x28

	public TMP_SpriteAnimator() { }

	private void Awake() { }

	public void DoSpriteAnimation(int currentCharacter, TMP_SpriteAsset spriteAsset, int start, int end, int framerate) { }

	[IteratorStateMachine(typeof(<DoSpriteAnimationInternal>d__7))]
	private IEnumerator DoSpriteAnimationInternal(int currentCharacter, TMP_SpriteAsset spriteAsset, int start, int end, int framerate) { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void StopAllAnimations() { }

}

