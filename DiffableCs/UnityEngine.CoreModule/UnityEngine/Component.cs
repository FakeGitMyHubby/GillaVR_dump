namespace UnityEngine;

public class Component : Object
{

	public GameObject gameObject
	{
		 get { } //Length: 140
	}

	public string tag
	{
		 set { } //Length: 32
	}

	public Transform transform
	{
		 get { } //Length: 140
	}

	public Component() { }

	public void BroadcastMessage(string methodName, object parameter, SendMessageOptions options) { }

	private static void BroadcastMessage_Injected(nint _unity_self, ref ManagedSpanWrapper methodName, object parameter, SendMessageOptions options) { }

	public GameObject get_gameObject() { }

	private static nint get_gameObject_Injected(nint _unity_self) { }

	public Transform get_transform() { }

	private static nint get_transform_Injected(nint _unity_self) { }

	public T GetComponent() { }

	public Component GetComponent(Type type) { }

	internal Component GetComponentFastPath(Type type) { }

	private static Component GetComponentFastPath_Injected(nint _unity_self, Type type) { }

	public Component GetComponentInChildren(Type t, bool includeInactive) { }

	public T GetComponentInChildren(bool includeInactive) { }

	public T GetComponentInChildren() { }

	public T GetComponentInParent(bool includeInactive) { }

	public Component GetComponentInParent(Type t, bool includeInactive) { }

	public T GetComponentInParent() { }

	public T[] GetComponents() { }

	public void GetComponents(Type type, List<Component> results) { }

	public void GetComponents(List<T> results) { }

	private void GetComponentsForListInternal(Type searchType, object resultList) { }

	private static void GetComponentsForListInternal_Injected(nint _unity_self, Type searchType, object resultList) { }

	public void GetComponentsInChildren(List<T> results) { }

	public T[] GetComponentsInChildren() { }

	public void GetComponentsInChildren(bool includeInactive, List<T> result) { }

	public T[] GetComponentsInChildren(bool includeInactive) { }

	public T[] GetComponentsInParent() { }

	public void GetComponentsInParent(bool includeInactive, List<T> results) { }

	public T[] GetComponentsInParent(bool includeInactive) { }

	public void SendMessage(string methodName, object value, SendMessageOptions options) { }

	private static void SendMessage_Injected(nint _unity_self, ref ManagedSpanWrapper methodName, object value, SendMessageOptions options) { }

	public void set_tag(string value) { }

	public bool TryGetComponent(Type type, out Component component) { }

	public bool TryGetComponent(out T component) { }

}

