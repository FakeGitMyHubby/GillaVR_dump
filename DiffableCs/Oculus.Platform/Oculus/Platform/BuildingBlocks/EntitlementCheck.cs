namespace Oculus.Platform.BuildingBlocks;

public class EntitlementCheck : MonoBehaviour
{
	public bool quitAppOnNotEntitled; //Field offset: 0x20
	[CompilerGenerated]
	private Action UserFailedEntitlementCheck; //Field offset: 0x28
	[CompilerGenerated]
	private Action UserPassedEntitlementCheck; //Field offset: 0x30

	public event Action UserFailedEntitlementCheck
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public event Action UserPassedEntitlementCheck
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public EntitlementCheck() { }

	[CompilerGenerated]
	public void add_UserFailedEntitlementCheck(Action value) { }

	[CompilerGenerated]
	public void add_UserPassedEntitlementCheck(Action value) { }

	private void EntitlementCheckCallback(Message msg) { }

	public void PerformUserEntitlementCheck() { }

	public void PlatformInitializeCallback(Message<PlatformInitialize> msg) { }

	private void QuitAppOnFailure() { }

	[CompilerGenerated]
	public void remove_UserFailedEntitlementCheck(Action value) { }

	[CompilerGenerated]
	public void remove_UserPassedEntitlementCheck(Action value) { }

	private void Start() { }

}

