namespace Fusion.LagCompensation;

public class RaycastAllQuery : RaycastQuery
{
	private RaycastHit[] _physXRaycastHits; //Field offset: 0xC0
	private RaycastHit2D[] _box2DRaycastHits; //Field offset: 0xC8

	public RaycastAllQuery(ref RaycastQueryParams raycastQueryParams) { }

	public RaycastAllQuery(ref RaycastQueryParams raycastQueryParams, RaycastHit[] physXRaycastHitsCache, RaycastHit2D[] box2DRaycastHitCache) { }

	internal override bool NarrowPhase(IHitboxColliderContainer container, HashSet<int> candidates, List<HitboxHit> hits) { }

	internal override void PerformStaticQuery(NetworkRunner runner, List<LagCompensatedHit> hits, HitOptions options) { }

}

