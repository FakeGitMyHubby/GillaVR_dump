namespace UnityEngine.InputSystem.UI;

[HelpURL("https://docs.unity3d.com/Packages/com.unity.inputsystem@1.19/manual/UISupport.html#multiplayer-uis")]
public class MultiplayerEventSystem : EventSystem
{
	[SerializeField]
	[Tooltip("If set, only process mouse and navigation events for any game objects which are children of this game object.")]
	private GameObject m_PlayerRoot; //Field offset: 0x60

	public GameObject playerRoot
	{
		 get { } //Length: 8
		 set { } //Length: 28
	}

	public MultiplayerEventSystem() { }

	public GameObject get_playerRoot() { }

	private void InitializePlayerRoot() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public void set_playerRoot(GameObject value) { }

	protected override void Update() { }

}

