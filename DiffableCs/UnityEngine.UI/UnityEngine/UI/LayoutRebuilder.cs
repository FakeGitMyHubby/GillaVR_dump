namespace UnityEngine.UI;

public class LayoutRebuilder : IEnumerable<T>
{
	[CompilerGenerated]
	private sealed class <DelayedSetDirty>d__57 : IEnumerable<T>, T, IEnumerable<T>
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public RectTransform rectTransform; //Field offset: 0x20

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
		public <DelayedSetDirty>d__57(int <>1__state) { }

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

	private static ObjectPool<LayoutRebuilder> s_Rebuilders; //Field offset: 0x0
	private RectTransform m_ToRebuild; //Field offset: 0x10
	private int m_CachedHashFromTransform; //Field offset: 0x18

	public Transform transform
	{
		 get { } //Length: 8
	}

	private static LayoutRebuilder() { }

	public LayoutRebuilder() { }

	private void Clear() { }

	public override bool Equals(object obj) { }

	public static void ForceRebuildLayoutImmediate(RectTransform layoutRoot) { }

	public Transform get_transform() { }

	public override int GetHashCode() { }

	public void GraphicUpdateComplete() { }

	private void Initialize(RectTransform controller) { }

	public bool IsDestroyed() { }

	public void LayoutComplete() { }

	public static void MarkLayoutForRebuild(RectTransform rect) { }

	private static void MarkLayoutRootForRebuild(RectTransform controller) { }

	private void PerformLayoutCalculation(RectTransform rect, UnityAction<Component> action) { }

	private void PerformLayoutControl(RectTransform rect, UnityAction<Component> action) { }

	private static void ReapplyDrivenProperties(RectTransform driven) { }

	public void Rebuild(CanvasUpdate executing) { }

	private static void StripDisabledBehavioursFromList(List<Component> components) { }

	public override string ToString() { }

	private static bool ValidController(RectTransform layoutRoot, List<Component> comps) { }

}

