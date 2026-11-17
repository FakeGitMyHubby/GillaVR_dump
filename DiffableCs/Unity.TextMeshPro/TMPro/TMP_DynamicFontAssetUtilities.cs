namespace TMPro;

internal class TMP_DynamicFontAssetUtilities
{
	[CompilerGenerated]
	private sealed class <DelayedDestroyDropdownList>d__90 : Func<Triangle, IEnumerable<int>>, T, Func<Triangle, bool>
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float delay; //Field offset: 0x20
		public TMP_Dropdown <>4__this; //Field offset: 0x28

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <DelayedDestroyDropdownList>d__90(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private static TMP_DynamicFontAssetUtilities s_Instance; //Field offset: 0x0
	private Dictionary<ulong, FontReference> s_SystemFontLookup; //Field offset: 0x10
	private string[] s_SystemFontPaths; //Field offset: 0x18
	private uint s_RegularStyleNameHashCode; //Field offset: 0x20

	private static TMP_DynamicFontAssetUtilities() { }

	public TMP_DynamicFontAssetUtilities() { }

	private void InitializeSystemFontReferenceCache() { }

	public static bool TryGetSystemFontReference(string familyName, out FontReference fontRef) { }

	public static bool TryGetSystemFontReference(string familyName, string styleName, out FontReference fontRef) { }

	private bool TryGetSystemFontReferenceInternal(string familyName, string styleName, out FontReference fontRef) { }

}

