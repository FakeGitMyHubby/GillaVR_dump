namespace UnityEngine.UIElements;

internal interface IScreenRaycaster
{

	public IEnumerable<ValueTuple<Ray, Camera, bool>> MakeRay(Vector2 mousePosition, int pointerId, Nullable<int> targetDisplay) { }

	public void Update() { }

}

