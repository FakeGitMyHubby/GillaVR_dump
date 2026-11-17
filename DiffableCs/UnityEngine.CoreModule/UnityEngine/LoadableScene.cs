namespace UnityEngine;

[NativeHeader("Runtime/Export/SceneManager/LoadableScene.h")]
[RequiredByNativeCode]
[VisibleToOtherModules]
internal struct LoadableScene : Action<InputUser, InputUserChange, InputDevice>
{
	[NativeName("guid")]
	[SerializeField]
	internal GUID m_SceneGUID; //Field offset: 0x0
	[SerializeField]
	private LoadableSceneFlags m_Flags; //Field offset: 0x10

	[ExcludeFromDocs]
	public override bool Equals(object other) { }

	[ExcludeFromDocs]
	public bool Equals(LoadableScene other) { }

	[ExcludeFromDocs]
	public override int GetHashCode() { }

	[ExcludeFromDocs]
	public override string ToString() { }

}

