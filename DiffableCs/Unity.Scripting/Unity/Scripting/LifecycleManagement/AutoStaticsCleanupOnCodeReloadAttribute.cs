namespace Unity.Scripting.LifecycleManagement;

[AttributeUsage(908, AllowMultiple = True)]
internal sealed class AutoStaticsCleanupOnCodeReloadAttribute : Attribute
{
	[CompilerGenerated]
	private CleanupStrategy <CleanupStrategy>k__BackingField; //Field offset: 0x10

	public CleanupStrategy CleanupStrategy
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public AutoStaticsCleanupOnCodeReloadAttribute() { }

	[CompilerGenerated]
	public CleanupStrategy get_CleanupStrategy() { }

	[CompilerGenerated]
	public void set_CleanupStrategy(CleanupStrategy value) { }

}

