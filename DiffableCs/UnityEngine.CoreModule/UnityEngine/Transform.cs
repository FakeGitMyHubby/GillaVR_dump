namespace UnityEngine;

[NativeHeader("Configuration/UnityConfigure.h")]
[NativeHeader("Runtime/Transform/ScriptBindings/TransformScriptBindings.h")]
[NativeHeader("Runtime/Transform/Transform.h")]
[RequiredByNativeCode]
public class Transform : Component, AlignOfHelper<UnsafeList<EmbeddedLODBuffer>>
{
	public delegate ReapplyDrivenProperties
	{

		public ReapplyDrivenProperties(object object, nint method) { }

		public virtual void Invoke(RectTransform driven) { }

	}


	public int childCount
	{
		[NativeMethod("GetChildrenCount")]
		 get { } //Length: 112
	}

	public Vector3 eulerAngles
	{
		 get { } //Length: 76
		 set { } //Length: 84
	}

	public Vector3 forward
	{
		 get { } //Length: 124
	}

	[NativeProperty("HasChangedDeprecated")]
	public bool hasChanged
	{
		 get { } //Length: 112
		 set { } //Length: 120
	}

	public Vector3 localEulerAngles
	{
		 get { } //Length: 76
		 set { } //Length: 84
	}

	public Vector3 localPosition
	{
		 get { } //Length: 144
		 set { } //Length: 136
	}

	public Quaternion localRotation
	{
		 get { } //Length: 140
		 set { } //Length: 136
	}

	public Vector3 localScale
	{
		 get { } //Length: 144
		 set { } //Length: 136
	}

	public Matrix4x4 localToWorldMatrix
	{
		 get { } //Length: 160
	}

	public Vector3 lossyScale
	{
		[NativeMethod("GetWorldScaleLossy")]
		 get { } //Length: 144
	}

	public Transform parent
	{
		 get { } //Length: 4
		 set { } //Length: 172
	}

	internal Transform parentInternal
	{
		 get { } //Length: 4
		 set { } //Length: 8
	}

	public Vector3 position
	{
		 get { } //Length: 144
		 set { } //Length: 136
	}

	public Vector3 right
	{
		 get { } //Length: 124
	}

	public Transform root
	{
		 get { } //Length: 4
	}

	public Quaternion rotation
	{
		 get { } //Length: 140
		 set { } //Length: 136
	}

	public Vector3 up
	{
		 get { } //Length: 124
	}

	public Matrix4x4 worldToLocalMatrix
	{
		 get { } //Length: 160
	}

	protected Transform() { }

	public Transform Find(string n) { }

	[FreeFunction(HasExplicitThis = True)]
	private Transform FindRelativeTransformWithPath(string path, bool isActiveOnly) { }

	private static nint FindRelativeTransformWithPath_Injected(nint _unity_self, ref ManagedSpanWrapper path, bool isActiveOnly) { }

	[NativeMethod("GetChildrenCount")]
	public int get_childCount() { }

	private static int get_childCount_Injected(nint _unity_self) { }

	public Vector3 get_eulerAngles() { }

	public Vector3 get_forward() { }

	public bool get_hasChanged() { }

	private static bool get_hasChanged_Injected(nint _unity_self) { }

	public Vector3 get_localEulerAngles() { }

	public Vector3 get_localPosition() { }

	private static void get_localPosition_Injected(nint _unity_self, out Vector3 ret) { }

	public Quaternion get_localRotation() { }

	private static void get_localRotation_Injected(nint _unity_self, out Quaternion ret) { }

	public Vector3 get_localScale() { }

	private static void get_localScale_Injected(nint _unity_self, out Vector3 ret) { }

	public Matrix4x4 get_localToWorldMatrix() { }

	private static void get_localToWorldMatrix_Injected(nint _unity_self, out Matrix4x4 ret) { }

	[NativeMethod("GetWorldScaleLossy")]
	public Vector3 get_lossyScale() { }

	private static void get_lossyScale_Injected(nint _unity_self, out Vector3 ret) { }

	public Transform get_parent() { }

	internal Transform get_parentInternal() { }

	public Vector3 get_position() { }

	private static void get_position_Injected(nint _unity_self, out Vector3 ret) { }

	public Vector3 get_right() { }

	public Transform get_root() { }

	public Quaternion get_rotation() { }

	private static void get_rotation_Injected(nint _unity_self, out Quaternion ret) { }

	public Vector3 get_up() { }

	public Matrix4x4 get_worldToLocalMatrix() { }

	private static void get_worldToLocalMatrix_Injected(nint _unity_self, out Matrix4x4 ret) { }

	[FreeFunction("GetChild", HasExplicitThis = True, ThrowsException = True)]
	public Transform GetChild(int index) { }

	private static nint GetChild_Injected(nint _unity_self, int index) { }

	public IEnumerator GetEnumerator() { }

	private Transform GetParent() { }

	private static nint GetParent_Injected(nint _unity_self) { }

	public void GetPositionAndRotation(out Vector3 position, out Quaternion rotation) { }

	private static void GetPositionAndRotation_Injected(nint _unity_self, out Vector3 position, out Quaternion rotation) { }

	private Transform GetRoot() { }

	private static nint GetRoot_Injected(nint _unity_self) { }

	public int GetSiblingIndex() { }

	private static int GetSiblingIndex_Injected(nint _unity_self) { }

	[FreeFunction("Internal_LookAt", HasExplicitThis = True)]
	private void Internal_LookAt(Vector3 worldPosition, Vector3 worldUp) { }

	private static void Internal_LookAt_Injected(nint _unity_self, in Vector3 worldPosition, in Vector3 worldUp) { }

	public Vector3 InverseTransformDirection(Vector3 direction) { }

	private static void InverseTransformDirection_Injected(nint _unity_self, in Vector3 direction, out Vector3 ret) { }

	public Vector3 InverseTransformPoint(Vector3 position) { }

	private static void InverseTransformPoint_Injected(nint _unity_self, in Vector3 position, out Vector3 ret) { }

	public Vector3 InverseTransformVector(Vector3 vector) { }

	private static void InverseTransformVector_Injected(nint _unity_self, in Vector3 vector, out Vector3 ret) { }

	[FreeFunction("Internal_IsChildOrSameAsOtherTransform", HasExplicitThis = True)]
	public bool IsChildOf(Transform parent) { }

	private static bool IsChildOf_Injected(nint _unity_self, nint parent) { }

	public void LookAt(Vector3 worldPosition) { }

	public void Rotate(float xAngle, float yAngle, float zAngle, Space relativeTo) { }

	public void Rotate(Vector3 eulers, Space relativeTo) { }

	public void RotateAround(Vector3 point, Vector3 axis, float angle) { }

	[NativeMethod("RotateAround")]
	internal void RotateAroundInternal(Vector3 axis, float angle) { }

	private static void RotateAroundInternal_Injected(nint _unity_self, in Vector3 axis, float angle) { }

	public void set_eulerAngles(Vector3 value) { }

	public void set_hasChanged(bool value) { }

	private static void set_hasChanged_Injected(nint _unity_self, bool value) { }

	public void set_localEulerAngles(Vector3 value) { }

	public void set_localPosition(Vector3 value) { }

	private static void set_localPosition_Injected(nint _unity_self, in Vector3 value) { }

	public void set_localRotation(Quaternion value) { }

	private static void set_localRotation_Injected(nint _unity_self, in Quaternion value) { }

	public void set_localScale(Vector3 value) { }

	private static void set_localScale_Injected(nint _unity_self, in Vector3 value) { }

	public void set_parent(Transform value) { }

	internal void set_parentInternal(Transform value) { }

	public void set_position(Vector3 value) { }

	private static void set_position_Injected(nint _unity_self, in Vector3 value) { }

	public void set_rotation(Quaternion value) { }

	private static void set_rotation_Injected(nint _unity_self, in Quaternion value) { }

	public void SetAsFirstSibling() { }

	private static void SetAsFirstSibling_Injected(nint _unity_self) { }

	public void SetAsLastSibling() { }

	private static void SetAsLastSibling_Injected(nint _unity_self) { }

	public void SetLocalPositionAndRotation(Vector3 localPosition, Quaternion localRotation) { }

	private static void SetLocalPositionAndRotation_Injected(nint _unity_self, in Vector3 localPosition, in Quaternion localRotation) { }

	[FreeFunction("SetParent", HasExplicitThis = True)]
	public void SetParent(Transform parent, bool worldPositionStays) { }

	public void SetParent(Transform p) { }

	private static void SetParent_Injected(nint _unity_self, nint parent, bool worldPositionStays) { }

	public void SetPositionAndRotation(Vector3 position, Quaternion rotation) { }

	private static void SetPositionAndRotation_Injected(nint _unity_self, in Vector3 position, in Quaternion rotation) { }

	public void SetSiblingIndex(int index) { }

	private static void SetSiblingIndex_Injected(nint _unity_self, int index) { }

	public Vector3 TransformDirection(Vector3 direction) { }

	private static void TransformDirection_Injected(nint _unity_self, in Vector3 direction, out Vector3 ret) { }

	public Vector3 TransformPoint(Vector3 position) { }

	private static void TransformPoint_Injected(nint _unity_self, in Vector3 position, out Vector3 ret) { }

	public Vector3 TransformVector(Vector3 vector) { }

	private static void TransformVector_Injected(nint _unity_self, in Vector3 vector, out Vector3 ret) { }

}

