namespace UnityEngine;

public class AndroidJavaObject : PlayFabRequestEvent<DeleteNintendoRequest>
{
	private static bool enableDebugPrints; //Field offset: 0x0
	internal GlobalJavaObjectRef m_jobject; //Field offset: 0x10
	internal GlobalJavaObjectRef m_jclass; //Field offset: 0x18

	private void _AndroidJavaObject(nint constructorID, object[] args) { }

	private void _AndroidJavaObject(string className, object[] args) { }

	protected void _Call(string methodName, object[] args) { }

	protected void _Call(nint methodID, object[] args) { }

	protected ReturnType _Call(string methodName, object[] args) { }

	protected ReturnType _Call(nint methodID, object[] args) { }

	protected FieldType _CallStatic(nint methodID, object[] args) { }

	protected FieldType _CallStatic(string methodName, object[] args) { }

	protected void _CallStatic(nint methodID, object[] args) { }

	protected void _CallStatic(string methodName, object[] args) { }

	protected ReturnType _Get(nint fieldID) { }

	protected ReturnType _Get(string fieldName) { }

	protected nint _GetRawClass() { }

	protected nint _GetRawObject() { }

	protected ReturnType _GetStatic(string fieldName) { }

	protected ReturnType _GetStatic(nint fieldID) { }

	protected void _Set(nint fieldID, FieldType val) { }

	protected void _Set(string fieldName, FieldType val) { }

	protected void _SetStatic(string fieldName, FieldType val) { }

	protected void _SetStatic(nint fieldID, FieldType val) { }

	internal AndroidJavaObject() { }

	public AndroidJavaObject(string className, string[] args) { }

	public AndroidJavaObject(string className, AndroidJavaRunnable[] args) { }

	public AndroidJavaObject(string className, AndroidJavaObject[] args) { }

	public AndroidJavaObject(string className, AndroidJavaClass[] args) { }

	public AndroidJavaObject(string className, AndroidJavaProxy[] args) { }

	public AndroidJavaObject(nint clazz, nint constructorID, object[] args) { }

	public AndroidJavaObject(nint jobject) { }

	public AndroidJavaObject(string className, object[] args) { }

	internal static AndroidJavaClass AndroidJavaClassDeleteLocalRef(nint jclass) { }

	internal static AndroidJavaObject AndroidJavaObjectDeleteLocalRef(nint jobject) { }

	public void Call(nint methodID, T[] args) { }

	public void Call(string methodName, T[] args) { }

	public ReturnType Call(string methodName, object[] args) { }

	public T Call(nint methodID, object[] args) { }

	public void Call(string methodName, object[] args) { }

	public ReturnType Call(nint methodID, T[] args) { }

	public FieldType Call(string methodName, FieldType[] args) { }

	public void Call(nint methodID, object[] args) { }

	public void CallStatic(string methodName, T[] args) { }

	public void CallStatic(nint methodID, object[] args) { }

	public void CallStatic(nint methodID, T[] args) { }

	public void CallStatic(string methodName, object[] args) { }

	public ReturnType CallStatic(string methodName, ReturnType[] args) { }

	public ReturnType CallStatic(nint methodID, T[] args) { }

	public ReturnType CallStatic(string methodName, object[] args) { }

	public T CallStatic(nint methodID, object[] args) { }

	public AndroidJavaObject CloneReference() { }

	protected void DebugPrint(string call, string methodName, string signature, object[] args) { }

	protected void DebugPrint(string msg) { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	protected override void Finalize() { }

	internal static FieldType FromJavaArray(nint jobject) { }

	internal static FieldType FromJavaArrayDeleteLocalRef(nint jobject) { }

	public T Get(nint fieldID) { }

	public T Get(string fieldName) { }

	public nint GetRawClass() { }

	public nint GetRawObject() { }

	public FieldType GetStatic(string fieldName) { }

	public FieldType GetStatic(nint fieldID) { }

	public void Set(nint fieldID, FieldType val) { }

	public void Set(string fieldName, FieldType val) { }

	public void SetStatic(nint fieldID, FieldType val) { }

	public void SetStatic(string fieldName, FieldType val) { }

}

