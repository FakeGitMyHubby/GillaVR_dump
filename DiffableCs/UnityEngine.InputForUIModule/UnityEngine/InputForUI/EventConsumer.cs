namespace UnityEngine.InputForUI;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
internal delegate EventConsumer
{

	public EventConsumer(object object, nint method) { }

	public virtual bool Invoke(in Event ev) { }

}

