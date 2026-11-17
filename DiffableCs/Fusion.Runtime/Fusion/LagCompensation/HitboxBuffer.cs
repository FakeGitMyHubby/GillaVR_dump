namespace Fusion.LagCompensation;

internal class HitboxBuffer
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__4 : T, Action<TValue1, TValue2>, T
	{
		private int <>1__state; //Field offset: 0x10
		private BVHNodeDrawInfo <>2__current; //Field offset: 0x18
		public BVHDraw <>4__this; //Field offset: 0x20
		private BVHNode <node>5__1; //Field offset: 0x28

		private BVHNodeDrawInfo System.Collections.Generic.IEnumerator<Fusion.LagCompensation.BVHNodeDrawInfo>.Current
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
		public <GetEnumerator>d__4(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private BVHNodeDrawInfo System.Collections.Generic.IEnumerator<Fusion.LagCompensation.BVHNodeDrawInfo>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	internal HitboxSnapshot[] _buffer; //Field offset: 0x10
	private Mapper _mapper; //Field offset: 0x18
	private int _head; //Field offset: 0x20
	private int _advanced; //Field offset: 0x24
	internal int Tick; //Field offset: 0x28
	private bool _loggedAboutMissingSnapshots; //Field offset: 0x2C
	private readonly HashSet<HitboxRoot> _broadphaseCandidates; //Field offset: 0x30
	private readonly HashSet<int> _colliderCandidates; //Field offset: 0x38

	internal BVH BVH
	{
		 get { } //Length: 168
	}

	internal HitboxSnapshot Current
	{
		 get { } //Length: 52
	}

	internal int Length
	{
		 get { } //Length: 24
	}

	internal HitboxBuffer(List<HitboxRoot> initialObjects, int bufferSize, int hitboxCapacity, float expansionFactor) { }

	internal void Add(HitboxRoot root, LagCompensationStatisticsManager lagCompStatManager) { }

	internal void Advance(int tick, int dataTick) { }

	internal BVH get_BVH() { }

	internal HitboxSnapshot get_Current() { }

	internal int get_Length() { }

	private void GetClosestSnapshotForTick(int tick, out HitboxSnapshot snapshot) { }

	private int GetClosestTick(Query query) { }

	private void InitColliderCandidatesForNarrowPhase(IHitboxColliderContainer container, HashSet<int> candidates) { }

	internal bool PerformQuery(Query query, List<HitboxHit> hits) { }

	internal void PositionQueryInternal(ref PositionRotationQueryParams param, out Vector3 position, out Quaternion rotation) { }

	internal void PosUpdateRefit() { }

	internal static Quaternion QuaternionFromMatrix(Matrix4x4 m) { }

	private void QueryBroadphase(Query query, HashSet<int> processedColliderIndices, out IHitboxColliderContainer container) { }

	internal bool Remove(HitboxRoot root) { }

	internal void Update(HitboxRoot root, LagCompensationStatisticsManager lagCompStatManager) { }

}

