namespace UnityEngine.UIElements;

public static class INotifyValueChangedExtensions
{

	public static bool RegisterValueChangedCallback(INotifyValueChanged<TValueType> control, EventCallback<ChangeEvent<TValueType>> callback) { }

	public static bool UnregisterValueChangedCallback(INotifyValueChanged<T> control, EventCallback<ChangeEvent<T>> callback) { }

}

