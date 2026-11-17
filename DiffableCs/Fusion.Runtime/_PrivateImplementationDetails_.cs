//Type is in global namespace

[CompilerGenerated]
internal sealed class <PrivateImplementationDetails>
{
	internal class HitboxSnapshot : Action<bool, string>
	{
		private const int HIGH_COLLIDERS_CAPACITY = null; //Field offset: 0x0
		private HitboxCollider[] _colliders; //Field offset: 0x10
		private int _collidersCount; //Field offset: 0x18
		private int _collidersTempCount; //Field offset: 0x1C
		private int _collidersFreeHead; //Field offset: 0x20
		internal ILagCompensationBroadphase _broadphase; //Field offset: 0x28
		internal int Tick; //Field offset: 0x30
		internal int DataTick; //Field offset: 0x34

		internal int CollidersCapacity
		{
			 get { } //Length: 24
		}

		internal int CollidersCount
		{
			 get { } //Length: 12
		}

		internal HitboxSnapshot(Mapper mapper, List<HitboxRoot> initialObjects, int hitboxCapacity, float expansionFactor) { }

		internal void Add(HitboxRoot h, LagCompensationStatisticsManager lagCompStatManager) { }

		internal void CopyFrom(int tick, int dataTick, HitboxSnapshot from) { }

		internal int get_CollidersCapacity() { }

		internal int get_CollidersCount() { }

		public HitboxCollider GetCollider(int index) { }

		public HitboxCollider GetNextCollider(out int index) { }

		public HitboxCollider GetNextTempCollider(out int tmpIndex) { }

		public static void ProcessBroadphaseRootCandidates(Query query, IHitboxColliderContainer fromContainer, HashSet<HitboxRoot> rootCandidates, HashSet<int> processedColliderIndices, IHitboxColliderContainer toContainer = null) { }

		public void QueryBroadphase(Query query, HashSet<HitboxRoot> broadphaseCandidates) { }

		public void ReleaseCollider(int index) { }

		public void ReleaseTempColliders() { }

		internal bool Remove(HitboxRoot hr) { }

		private void ResizeCollidersArray(int minimumIncrease) { }

		internal void Update(HitboxRoot h, LagCompensationStatisticsManager lagCompStatManager) { }

	}

	internal static readonly __StaticArrayInitTypeSize=228 0E00945FCD9615D7ED8B6235BE46F41DC1DC88BBB4A252F705E87A4AFDBF93BD; //Field offset: 0x0 || Has Field RVA (address hidden for diffability)

}

