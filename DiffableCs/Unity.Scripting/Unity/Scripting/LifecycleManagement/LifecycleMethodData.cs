namespace Unity.Scripting.LifecycleManagement;

internal sealed class LifecycleMethodData
{
	public readonly string FullName; //Field offset: 0x10
	public readonly Action Callback; //Field offset: 0x18

	public LifecycleMethodData(string fullName, Action callback) { }

}

