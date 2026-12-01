namespace Oculus.Platform.BuildingBlocks;

public class EntitlementCheck : MonoBehaviour
{
	public bool quitAppOnNotEntitled; //Field offset: 0x20
	private Action UserFailedEntitlementCheck; //Field offset: 0x28
	private Action UserPassedEntitlementCheck; //Field offset: 0x30

	public event Action UserFailedEntitlementCheck
	{
		 add { } //Length: 156
		 remove { } //Length: 156
	}

	public event Action UserPassedEntitlementCheck
	{
		 add { } //Length: 156
		 remove { } //Length: 156
	}

	public EntitlementCheck() { }

	public void add_UserFailedEntitlementCheck(Action value) { }

	public void add_UserPassedEntitlementCheck(Action value) { }

	private void EntitlementCheckCallback(Message msg) { }

	public void PerformUserEntitlementCheck() { }

	public void PlatformInitializeCallback(Message<PlatformInitialize> msg) { }

	private void QuitAppOnFailure() { }

	public void remove_UserFailedEntitlementCheck(Action value) { }

	public void remove_UserPassedEntitlementCheck(Action value) { }

	private void Start() { }

}

