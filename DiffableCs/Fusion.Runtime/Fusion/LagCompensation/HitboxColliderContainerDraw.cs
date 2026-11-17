namespace Fusion.LagCompensation;

public class HitboxColliderContainerDraw : T, Action<GlyphsEnumerable>
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__3 : T, Action<Record>, T
	{
		private int <>1__state; //Field offset: 0x10
		private HitboxColliderContainerDraw <>2__current; //Field offset: 0x18
		public SnapshotHistoryDraw <>4__this; //Field offset: 0x20
		private int <i>5__1; //Field offset: 0x28

		private HitboxColliderContainerDraw System.Collections.Generic.IEnumerator<Fusion.LagCompensation.HitboxColliderContainerDraw>.Current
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
		public <GetEnumerator>d__3(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private HitboxColliderContainerDraw System.Collections.Generic.IEnumerator<Fusion.LagCompensation.HitboxColliderContainerDraw>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	internal HitboxSnapshot _container; //Field offset: 0x10
	private ColliderDrawInfo _drawInfo; //Field offset: 0x18

	public HitboxColliderContainerDraw() { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__2))]
	public IEnumerator<ColliderDrawInfo> GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

