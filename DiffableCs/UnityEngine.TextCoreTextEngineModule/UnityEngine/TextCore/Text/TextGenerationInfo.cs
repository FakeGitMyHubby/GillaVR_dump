namespace UnityEngine.TextCore.Text;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
internal static class TextGenerationInfo
{
	[CompilerGenerated]
	private static int <CurrentGenerationIteration>k__BackingField; //Field offset: 0x0

	public static int CurrentGenerationIteration
	{
		[CompilerGenerated]
		 get { } //Length: 72
		[CompilerGenerated]
		private set { } //Length: 76
	}

	[NativeMethod(IsThreadSafe = True)]
	public static nint Create(bool isPermanent) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void Destroy(nint ptr) { }

	private static void DestroyAllTempAllocations() { }

	[CompilerGenerated]
	public static int get_CurrentGenerationIteration() { }

	public static void OnRepaintEnd() { }

	[CompilerGenerated]
	private static void set_CurrentGenerationIteration(int value) { }

}

