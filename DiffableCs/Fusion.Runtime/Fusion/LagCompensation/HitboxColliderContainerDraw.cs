namespace Fusion.LagCompensation;

public class HitboxColliderContainerDraw : IntegratedSubsystem<XRMeshSubsystemDescriptor>, T
{
	private sealed class <GetEnumerator>d__3 : InputFeatureUsage<Vector3>, T, InputProcessor<TControl>
	{
		private int <>1__state; //Field offset: 0x10
		private HitboxColliderContainerDraw <>2__current; //Field offset: 0x18
		public SnapshotHistoryDraw <>4__this; //Field offset: 0x20
		private int <i>5__1; //Field offset: 0x28

		private HitboxColliderContainerDraw System.Collections.Generic.IEnumerator<Fusion.LagCompensation.HitboxColliderContainerDraw>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <GetEnumerator>d__3(int <>1__state) { }

		private bool MoveNext() { }

		private HitboxColliderContainerDraw System.Collections.Generic.IEnumerator<Fusion.LagCompensation.HitboxColliderContainerDraw>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	internal HitboxSnapshot _container; //Field offset: 0x10
	private ColliderDrawInfo _drawInfo; //Field offset: 0x18

	public HitboxColliderContainerDraw() { }

	public IEnumerator<ColliderDrawInfo> GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

