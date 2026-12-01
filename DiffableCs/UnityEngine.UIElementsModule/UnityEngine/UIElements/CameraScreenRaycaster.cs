namespace UnityEngine.UIElements;

internal class CameraScreenRaycaster : T
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<AbstractGenericMenu> <>9__25_0; //Field offset: 0x8
		public static EventCallback<FocusEvent, RuntimePanel> <>9__25_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal AbstractGenericMenu <.ctor>b__25_0() { }

		internal void <.ctor>b__25_1(FocusEvent e, RuntimePanel p) { }

	}

	public class CameraRayEnumerator : IEnumerator<TSource>, T, IEnumerator<TSource>, T, IEnumerator<TSource>
	{
		private Camera[] m_Cameras; //Field offset: 0x10
		private int m_LayerMask; //Field offset: 0x18
		private Vector2 m_MousePosition; //Field offset: 0x1C
		private Nullable<int> m_TargetDisplay; //Field offset: 0x24
		private int m_Index; //Field offset: 0x2C
		private Camera m_CurrentCamera; //Field offset: 0x30
		private Ray m_CurrentRay; //Field offset: 0x38
		private bool m_IsInsideCameraRect; //Field offset: 0x50

		public ValueTuple<Ray, Camera, bool> Current
		{
			 get { } //Length: 136
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 116
		}

		public CameraRayEnumerator() { }

		public void Dispose() { }

		public ValueTuple<Ray, Camera, bool> get_Current() { }

		public IEnumerator<ValueTuple<Ray, Camera, bool>> GetEnumerator() { }

		public static CameraRayEnumerator GetPooled(Camera[] cameras, int layerMask, Vector2 mousePosition, Nullable<int> targetDisplay) { }

		public bool MoveNext() { }

		public void Reset() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	public Camera[] cameras; //Field offset: 0x10
	public Camera[] singleCamera; //Field offset: 0x18
	public int layerMask; //Field offset: 0x20

	public CameraScreenRaycaster() { }

	private static bool IsValid(Camera camera, int layerMask, Nullable<int> targetDisplay) { }

	public IEnumerable<ValueTuple<Ray, Camera, bool>> MakeRay(Vector2 mousePosition, int pointerId, Nullable<int> targetDisplay) { }

	private static bool MakeRay(Camera camera, Vector2 mousePosition, out Ray ray) { }

	public virtual void Update() { }

}

