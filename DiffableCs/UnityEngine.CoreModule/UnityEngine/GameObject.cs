namespace UnityEngine;

[ExcludeFromPreset]
[NativeHeader("Runtime/Export/Scripting/GameObject.bindings.h")]
[UsedByNativeCode]
public sealed class GameObject : Object
{

	public bool activeInHierarchy
	{
		[NativeMethod(Name = "IsActive")]
		 get { } //Length: 112
	}

	public bool activeSelf
	{
		[NativeMethod(Name = "IsSelfActive")]
		 get { } //Length: 112
	}

	public GameObject gameObject
	{
		 get { } //Length: 4
	}

	public int layer
	{
		 get { } //Length: 112
		 set { } //Length: 120
	}

	public Scene scene
	{
		[FreeFunction("GameObjectBindings::GetScene", HasExplicitThis = True)]
		 get { } //Length: 128
	}

	public ulong sceneCullingMask
	{
		[FreeFunction(Name = "GameObjectBindings::GetSceneCullingMask", HasExplicitThis = True)]
		 get { } //Length: 112
	}

	public string tag
	{
		[FreeFunction("GameObjectBindings::GetTag", HasExplicitThis = True)]
		 get { } //Length: 332
		[FreeFunction("GameObjectBindings::SetTag", HasExplicitThis = True)]
		 set { } //Length: 468
	}

	public Transform transform
	{
		[FreeFunction("GameObjectBindings::GetTransform", HasExplicitThis = True)]
		 get { } //Length: 140
	}

	public GameObject(string name, Type[] components) { }

	public GameObject() { }

	public GameObject(string name) { }

	public T AddComponent() { }

	[TypeInferenceRule(0)]
	public Component AddComponent(Type componentType) { }

	public bool CompareTag(string tag) { }

	[FreeFunction(Name = "GameObjectBindings::CompareTag", HasExplicitThis = True)]
	private bool CompareTag_Internal(string tag) { }

	private static bool CompareTag_Internal_Injected(nint _unity_self, ref ManagedSpanWrapper tag) { }

	[FreeFunction("GameObjectBindings::CreatePrimitive")]
	public static GameObject CreatePrimitive(PrimitiveType type) { }

	private static nint CreatePrimitive_Injected(PrimitiveType type) { }

	[FreeFunction(Name = "GameObjectBindings::Find")]
	public static GameObject Find(string name) { }

	private static nint Find_Injected(ref ManagedSpanWrapper name) { }

	[NativeMethod(Name = "IsActive")]
	public bool get_activeInHierarchy() { }

	private static bool get_activeInHierarchy_Injected(nint _unity_self) { }

	[NativeMethod(Name = "IsSelfActive")]
	public bool get_activeSelf() { }

	private static bool get_activeSelf_Injected(nint _unity_self) { }

	public GameObject get_gameObject() { }

	public int get_layer() { }

	private static int get_layer_Injected(nint _unity_self) { }

	[FreeFunction("GameObjectBindings::GetScene", HasExplicitThis = True)]
	public Scene get_scene() { }

	private static void get_scene_Injected(nint _unity_self, out Scene ret) { }

	[FreeFunction(Name = "GameObjectBindings::GetSceneCullingMask", HasExplicitThis = True)]
	public ulong get_sceneCullingMask() { }

	private static ulong get_sceneCullingMask_Injected(nint _unity_self) { }

	[FreeFunction("GameObjectBindings::GetTag", HasExplicitThis = True)]
	public string get_tag() { }

	private static void get_tag_Injected(nint _unity_self, out ManagedSpanWrapper ret) { }

	[FreeFunction("GameObjectBindings::GetTransform", HasExplicitThis = True)]
	public Transform get_transform() { }

	private static nint get_transform_Injected(nint _unity_self) { }

	public T GetComponent() { }

	[FreeFunction(Name = "GameObjectBindings::GetComponentFromType", HasExplicitThis = True, ThrowsException = True)]
	[TypeInferenceRule(0)]
	public Component GetComponent(Type type) { }

	private static nint GetComponent_Injected(nint _unity_self, Type type) { }

	[FreeFunction(Name = "GameObjectBindings::GetComponentFastPath", HasExplicitThis = True, ThrowsException = True)]
	internal Component GetComponentFastPath(Type type) { }

	private static Component GetComponentFastPath_Injected(nint _unity_self, Type type) { }

	public T GetComponentInChildren(bool includeInactive) { }

	[FreeFunction(Name = "GameObjectBindings::GetComponentInChildren", HasExplicitThis = True, ThrowsException = True)]
	[TypeInferenceRule(0)]
	public Component GetComponentInChildren(Type type, bool includeInactive) { }

	[ExcludeFromDocs]
	public T GetComponentInChildren() { }

	private static nint GetComponentInChildren_Injected(nint _unity_self, Type type, bool includeInactive) { }

	[ExcludeFromDocs]
	public T GetComponentInParent() { }

	public T GetComponentInParent(bool includeInactive) { }

	[FreeFunction(Name = "GameObjectBindings::GetComponentInParent", HasExplicitThis = True, ThrowsException = True)]
	[TypeInferenceRule(0)]
	public Component GetComponentInParent(Type type, bool includeInactive) { }

	private static nint GetComponentInParent_Injected(nint _unity_self, Type type, bool includeInactive) { }

	public T[] GetComponents() { }

	public void GetComponents(List<T> results) { }

	public T[] GetComponentsInChildren() { }

	public T[] GetComponentsInChildren(bool includeInactive) { }

	public void GetComponentsInChildren(bool includeInactive, List<T> results) { }

	public T[] GetComponentsInParent(bool includeInactive) { }

	public void GetComponentsInParent(bool includeInactive, List<T> results) { }

	private Array GetComponentsInternal(bool useSearchTypeAsArrayReturnType, bool recursive, bool includeInactive, bool reverse, out List<T> resultList) { }

	[FreeFunction(Name = "GameObjectBindings::GetComponentsInternal", HasExplicitThis = True, ThrowsException = True)]
	private Array GetComponentsInternal(Type type, bool useSearchTypeAsArrayReturnType, bool recursive, bool includeInactive, bool reverse, object resultList) { }

	private static Array GetComponentsInternal_Injected(nint _unity_self, Type type, bool useSearchTypeAsArrayReturnType, bool recursive, bool includeInactive, bool reverse, object resultList) { }

	[FreeFunction(Name = "MonoAddComponentWithType", HasExplicitThis = True)]
	private Component Internal_AddComponentWithType(Type componentType) { }

	private static nint Internal_AddComponentWithType_Injected(nint _unity_self, Type componentType) { }

	[FreeFunction(Name = "GameObjectBindings::Internal_CreateGameObject")]
	private static void Internal_CreateGameObject(GameObject self, string name) { }

	private static void Internal_CreateGameObject_Injected(GameObject self, ref ManagedSpanWrapper name) { }

	public bool IsDestroying() { }

	private static bool IsDestroying_Injected(nint _unity_self) { }

	[FreeFunction(Name = "Scripting::SendScriptingMessage", HasExplicitThis = True)]
	public void SendMessage(string methodName, object value, SendMessageOptions options) { }

	public void SendMessage(string methodName, SendMessageOptions options) { }

	private static void SendMessage_Injected(nint _unity_self, ref ManagedSpanWrapper methodName, object value, SendMessageOptions options) { }

	public void set_layer(int value) { }

	private static void set_layer_Injected(nint _unity_self, int value) { }

	[FreeFunction("GameObjectBindings::SetTag", HasExplicitThis = True)]
	public void set_tag(string value) { }

	private static void set_tag_Injected(nint _unity_self, ref ManagedSpanWrapper value) { }

	[NativeMethod(Name = "SetSelfActive")]
	public void SetActive(bool value) { }

	private static void SetActive_Injected(nint _unity_self, bool value) { }

	public bool TryGetComponent(out T component) { }

	public bool TryGetComponent(Type type, out Component component) { }

	[FreeFunction(Name = "GameObjectBindings::TryGetComponentFastPath", HasExplicitThis = True, ThrowsException = True)]
	internal Component TryGetComponentFastPath(Type type) { }

	private static Component TryGetComponentFastPath_Injected(nint _unity_self, Type type) { }

	[FreeFunction(Name = "GameObjectBindings::TryGetComponentFromType", HasExplicitThis = True, ThrowsException = True)]
	[TypeInferenceRule(0)]
	internal Component TryGetComponentInternal(Type type) { }

	private static nint TryGetComponentInternal_Injected(nint _unity_self, Type type) { }

}

