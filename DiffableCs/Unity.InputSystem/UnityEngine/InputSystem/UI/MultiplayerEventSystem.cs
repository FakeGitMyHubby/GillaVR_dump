namespace UnityEngine.InputSystem.UI;

public class MultiplayerEventSystem : EventSystem
{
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

