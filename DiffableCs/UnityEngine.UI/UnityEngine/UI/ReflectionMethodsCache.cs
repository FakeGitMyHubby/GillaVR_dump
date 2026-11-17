namespace UnityEngine.UI;

internal class ReflectionMethodsCache
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<Toggle> <>9__13_0; //Field offset: 0x8
		public static Func<Toggle, bool> <>9__14_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <ActiveToggles>b__14_0(Toggle x) { }

		internal bool <AnyTogglesOn>b__13_0(Toggle x) { }

	}

	public delegate GetRaycastNonAllocCallback
	{

		public GetRaycastNonAllocCallback(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(Ray r, RaycastHit[] results, float f, int i, AsyncCallback callback, object object) { }

		public virtual int EndInvoke(IAsyncResult result) { }

		public virtual int Invoke(Ray r, RaycastHit[] results, float f, int i) { }

	}

	public delegate GetRayIntersectionAllCallback
	{

		public GetRayIntersectionAllCallback(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(Ray r, float f, int i, AsyncCallback callback, object object) { }

		public virtual RaycastHit2D[] EndInvoke(IAsyncResult result) { }

		public virtual RaycastHit2D[] Invoke(Ray r, float f, int i) { }

	}

	public delegate Raycast2DCallback
	{

		public Raycast2DCallback(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(Vector2 p1, Vector2 p2, float f, int i, AsyncCallback callback, object object) { }

		public virtual RaycastHit2D EndInvoke(IAsyncResult result) { }

		public virtual RaycastHit2D Invoke(Vector2 p1, Vector2 p2, float f, int i) { }

	}

	public delegate Raycast3DCallback
	{

		public Raycast3DCallback(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(Ray r, out RaycastHit hit, float f, int i, AsyncCallback callback, object object) { }

		public virtual bool EndInvoke(out RaycastHit hit, IAsyncResult result) { }

		public virtual bool Invoke(Ray r, out RaycastHit hit, float f, int i) { }

	}

	public delegate RaycastAllCallback
	{

		public RaycastAllCallback(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(Ray r, float f, int i, AsyncCallback callback, object object) { }

		public virtual RaycastHit[] EndInvoke(IAsyncResult result) { }

		public virtual RaycastHit[] Invoke(Ray r, float f, int i) { }

	}

	private static ReflectionMethodsCache s_ReflectionMethodsCache; //Field offset: 0x0
	public Raycast3DCallback raycast3D; //Field offset: 0x10
	public RaycastAllCallback raycast3DAll; //Field offset: 0x18
	public GetRaycastNonAllocCallback getRaycastNonAlloc; //Field offset: 0x20
	public Raycast2DCallback raycast2D; //Field offset: 0x28
	public GetRayIntersectionAllCallback getRayIntersectionAll; //Field offset: 0x30
	public GetRayIntersectionAllNonAllocCallback getRayIntersectionAllNonAlloc; //Field offset: 0x38

	public static ReflectionMethodsCache Singleton
	{
		 get { } //Length: 132
	}

	public ReflectionMethodsCache() { }

	public static ReflectionMethodsCache get_Singleton() { }

}

