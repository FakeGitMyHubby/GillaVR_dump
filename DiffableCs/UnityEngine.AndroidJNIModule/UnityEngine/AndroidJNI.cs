namespace UnityEngine;

[NativeConditional("PLATFORM_ANDROID")]
[NativeHeader("Modules/AndroidJNI/Public/AndroidJNIBindingsHelpers.h")]
[StaticAccessor("AndroidJNIBindingsHelpers", 2)]
public static class AndroidJNI
{

	[NativeMethod(IsThreadSafe = True)]
	public static nint AllocObject(nint clazz) { }

	[NativeMethod(IsThreadSafe = True)]
	public static int AttachCurrentThread() { }

	public static bool CallBooleanMethod(nint obj, nint methodID, jvalue[] args) { }

	public static bool CallBooleanMethod(nint obj, nint methodID, Span<jvalue> args) { }

	[NativeMethod(IsThreadSafe = True)]
	public static bool CallBooleanMethodUnsafe(nint obj, nint methodID, jvalue* args) { }

	[Obsolete("AndroidJNI.CallByteMethod is obsolete. Use AndroidJNI.CallSByteMethod method instead")]
	public static byte CallByteMethod(nint obj, nint methodID, jvalue[] args) { }

	public static char CallCharMethod(nint obj, nint methodID, Span<jvalue> args) { }

	public static char CallCharMethod(nint obj, nint methodID, jvalue[] args) { }

	[NativeMethod(IsThreadSafe = True)]
	public static char CallCharMethodUnsafe(nint obj, nint methodID, jvalue* args) { }

	public static double CallDoubleMethod(nint obj, nint methodID, jvalue[] args) { }

	public static double CallDoubleMethod(nint obj, nint methodID, Span<jvalue> args) { }

	[NativeMethod(IsThreadSafe = True)]
	public static double CallDoubleMethodUnsafe(nint obj, nint methodID, jvalue* args) { }

	public static float CallFloatMethod(nint obj, nint methodID, Span<jvalue> args) { }

	public static float CallFloatMethod(nint obj, nint methodID, jvalue[] args) { }

	[NativeMethod(IsThreadSafe = True)]
	public static float CallFloatMethodUnsafe(nint obj, nint methodID, jvalue* args) { }

	public static int CallIntMethod(nint obj, nint methodID, Span<jvalue> args) { }

	public static int CallIntMethod(nint obj, nint methodID, jvalue[] args) { }

	[NativeMethod(IsThreadSafe = True)]
	public static int CallIntMethodUnsafe(nint obj, nint methodID, jvalue* args) { }

	public static long CallLongMethod(nint obj, nint methodID, jvalue[] args) { }

	public static long CallLongMethod(nint obj, nint methodID, Span<jvalue> args) { }

	[NativeMethod(IsThreadSafe = True)]
	public static long CallLongMethodUnsafe(nint obj, nint methodID, jvalue* args) { }

	public static nint CallObjectMethod(nint obj, nint methodID, jvalue[] args) { }

	public static nint CallObjectMethod(nint obj, nint methodID, Span<jvalue> args) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint CallObjectMethodUnsafe(nint obj, nint methodID, jvalue* args) { }

	public static sbyte CallSByteMethod(nint obj, nint methodID, Span<jvalue> args) { }

	public static sbyte CallSByteMethod(nint obj, nint methodID, jvalue[] args) { }

	[NativeMethod(IsThreadSafe = True)]
	public static sbyte CallSByteMethodUnsafe(nint obj, nint methodID, jvalue* args) { }

	public static short CallShortMethod(nint obj, nint methodID, Span<jvalue> args) { }

	public static short CallShortMethod(nint obj, nint methodID, jvalue[] args) { }

	[NativeMethod(IsThreadSafe = True)]
	public static short CallShortMethodUnsafe(nint obj, nint methodID, jvalue* args) { }

	public static bool CallStaticBooleanMethod(nint clazz, nint methodID, jvalue[] args) { }

	public static bool CallStaticBooleanMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	[NativeMethod(IsThreadSafe = True)]
	public static bool CallStaticBooleanMethodUnsafe(nint clazz, nint methodID, jvalue* args) { }

	[Obsolete("AndroidJNI.CallStaticByteMethod is obsolete. Use AndroidJNI.CallStaticSByteMethod method instead")]
	public static byte CallStaticByteMethod(nint clazz, nint methodID, jvalue[] args) { }

	public static char CallStaticCharMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	public static char CallStaticCharMethod(nint clazz, nint methodID, jvalue[] args) { }

	[NativeMethod(IsThreadSafe = True)]
	public static char CallStaticCharMethodUnsafe(nint clazz, nint methodID, jvalue* args) { }

	public static double CallStaticDoubleMethod(nint clazz, nint methodID, jvalue[] args) { }

	public static double CallStaticDoubleMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	[NativeMethod(IsThreadSafe = True)]
	public static double CallStaticDoubleMethodUnsafe(nint clazz, nint methodID, jvalue* args) { }

	public static float CallStaticFloatMethod(nint clazz, nint methodID, jvalue[] args) { }

	public static float CallStaticFloatMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	[NativeMethod(IsThreadSafe = True)]
	public static float CallStaticFloatMethodUnsafe(nint clazz, nint methodID, jvalue* args) { }

	public static int CallStaticIntMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	public static int CallStaticIntMethod(nint clazz, nint methodID, jvalue[] args) { }

	[NativeMethod(IsThreadSafe = True)]
	public static int CallStaticIntMethodUnsafe(nint clazz, nint methodID, jvalue* args) { }

	public static long CallStaticLongMethod(nint clazz, nint methodID, jvalue[] args) { }

	public static long CallStaticLongMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	[NativeMethod(IsThreadSafe = True)]
	public static long CallStaticLongMethodUnsafe(nint clazz, nint methodID, jvalue* args) { }

	public static nint CallStaticObjectMethod(nint clazz, nint methodID, jvalue[] args) { }

	public static nint CallStaticObjectMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint CallStaticObjectMethodUnsafe(nint clazz, nint methodID, jvalue* args) { }

	public static sbyte CallStaticSByteMethod(nint clazz, nint methodID, jvalue[] args) { }

	public static sbyte CallStaticSByteMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	[NativeMethod(IsThreadSafe = True)]
	public static sbyte CallStaticSByteMethodUnsafe(nint clazz, nint methodID, jvalue* args) { }

	public static short CallStaticShortMethod(nint clazz, nint methodID, jvalue[] args) { }

	public static short CallStaticShortMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	[NativeMethod(IsThreadSafe = True)]
	public static short CallStaticShortMethodUnsafe(nint clazz, nint methodID, jvalue* args) { }

	public static string CallStaticStringMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	public static string CallStaticStringMethod(nint clazz, nint methodID, jvalue[] args) { }

	public static string CallStaticStringMethodUnsafe(nint clazz, nint methodID, jvalue* args) { }

	[NativeMethod(IsThreadSafe = True)]
	private static JStringBinding CallStaticStringMethodUnsafeInternal(nint clazz, nint methodID, jvalue* args) { }

	private static void CallStaticStringMethodUnsafeInternal_Injected(nint clazz, nint methodID, jvalue* args, out JStringBinding ret) { }

	public static void CallStaticVoidMethod(nint clazz, nint methodID, jvalue[] args) { }

	public static void CallStaticVoidMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void CallStaticVoidMethodUnsafe(nint clazz, nint methodID, jvalue* args) { }

	public static string CallStringMethod(nint obj, nint methodID, Span<jvalue> args) { }

	public static string CallStringMethod(nint obj, nint methodID, jvalue[] args) { }

	public static string CallStringMethodUnsafe(nint obj, nint methodID, jvalue* args) { }

	[NativeMethod(IsThreadSafe = True)]
	private static JStringBinding CallStringMethodUnsafeInternal(nint obj, nint methodID, jvalue* args) { }

	private static void CallStringMethodUnsafeInternal_Injected(nint obj, nint methodID, jvalue* args, out JStringBinding ret) { }

	public static void CallVoidMethod(nint obj, nint methodID, Span<jvalue> args) { }

	public static void CallVoidMethod(nint obj, nint methodID, jvalue[] args) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void CallVoidMethodUnsafe(nint obj, nint methodID, jvalue* args) { }

	[NativeMethod(IsThreadSafe = True)]
	internal static void CleanQueueGlobalRefs() { }

	[NativeMethod(IsThreadSafe = True)]
	private static nint ConvertToBooleanArray(bool[] array) { }

	private static nint ConvertToBooleanArray_Injected(ref ManagedSpanWrapper array) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void DeleteGlobalRef(nint obj) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void DeleteLocalRef(nint obj) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void DeleteWeakGlobalRef(nint obj) { }

	[NativeMethod(IsThreadSafe = True)]
	public static int DetachCurrentThread() { }

	[NativeMethod(IsThreadSafe = True)]
	public static bool DumpReferenceTables() { }

	[NativeMethod(IsThreadSafe = True)]
	public static int EnsureLocalCapacity(int capacity) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void ExceptionClear() { }

	[NativeMethod(IsThreadSafe = True)]
	public static void ExceptionDescribe() { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint ExceptionOccurred() { }

	[NativeMethod(IsThreadSafe = True)]
	public static void FatalError(string message) { }

	private static void FatalError_Injected(ref ManagedSpanWrapper message) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint FindClass(string name) { }

	private static nint FindClass_Injected(ref ManagedSpanWrapper name) { }

	[NativeMethod(IsThreadSafe = True)]
	public static bool[] FromBooleanArray(nint array) { }

	private static void FromBooleanArray_Injected(nint array, out BlittableArrayWrapper ret) { }

	[NativeMethod(IsThreadSafe = True)]
	[Obsolete("AndroidJNI.FromByteArray is obsolete. Use AndroidJNI.FromSByteArray method instead")]
	public static byte[] FromByteArray(nint array) { }

	private static void FromByteArray_Injected(nint array, out BlittableArrayWrapper ret) { }

	[NativeMethod(IsThreadSafe = True)]
	public static char[] FromCharArray(nint array) { }

	[NativeMethod(IsThreadSafe = True)]
	public static double[] FromDoubleArray(nint array) { }

	[NativeMethod(IsThreadSafe = True)]
	public static float[] FromFloatArray(nint array) { }

	[NativeMethod(IsThreadSafe = True)]
	public static int[] FromIntArray(nint array) { }

	[NativeMethod(IsThreadSafe = True)]
	public static long[] FromLongArray(nint array) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint[] FromObjectArray(nint array) { }

	private static void FromObjectArray_Injected(nint array, out BlittableArrayWrapper ret) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint FromReflectedField(nint refField) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint FromReflectedMethod(nint refMethod) { }

	[NativeMethod(IsThreadSafe = True)]
	public static sbyte[] FromSByteArray(nint array) { }

	[NativeMethod(IsThreadSafe = True)]
	public static short[] FromShortArray(nint array) { }

	[NativeMethod(IsThreadSafe = True)]
	public static int GetArrayLength(nint array) { }

	[NativeMethod(IsThreadSafe = True)]
	public static bool GetBooleanArrayElement(nint array, int index) { }

	[NativeMethod(IsThreadSafe = True)]
	public static bool GetBooleanField(nint obj, nint fieldID) { }

	[Obsolete("AndroidJNI.GetByteArrayElement is obsolete. Use AndroidJNI.GetSByteArrayElement method instead")]
	public static byte GetByteArrayElement(nint array, int index) { }

	[Obsolete("AndroidJNI.GetByteField is obsolete. Use AndroidJNI.GetSByteField method instead")]
	public static byte GetByteField(nint obj, nint fieldID) { }

	[NativeMethod(IsThreadSafe = True)]
	public static char GetCharArrayElement(nint array, int index) { }

	[NativeMethod(IsThreadSafe = True)]
	public static char GetCharField(nint obj, nint fieldID) { }

	private static NativeArray<T> GetDirectBuffer(nint buffer) { }

	[NativeMethod(IsThreadSafe = True)]
	public static sbyte* GetDirectBufferAddress(nint buffer) { }

	[NativeMethod(IsThreadSafe = True)]
	public static long GetDirectBufferCapacity(nint buffer) { }

	public static NativeArray<byte> GetDirectByteBuffer(nint buffer) { }

	public static NativeArray<sbyte> GetDirectSByteBuffer(nint buffer) { }

	[NativeMethod(IsThreadSafe = True)]
	public static double GetDoubleArrayElement(nint array, int index) { }

	[NativeMethod(IsThreadSafe = True)]
	public static double GetDoubleField(nint obj, nint fieldID) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint GetFieldID(nint clazz, string name, string sig) { }

	private static nint GetFieldID_Injected(nint clazz, ref ManagedSpanWrapper name, ref ManagedSpanWrapper sig) { }

	[NativeMethod(IsThreadSafe = True)]
	public static float GetFloatArrayElement(nint array, int index) { }

	[NativeMethod(IsThreadSafe = True)]
	public static float GetFloatField(nint obj, nint fieldID) { }

	[NativeMethod(IsThreadSafe = True)]
	public static int GetIntArrayElement(nint array, int index) { }

	[NativeMethod(IsThreadSafe = True)]
	public static int GetIntField(nint obj, nint fieldID) { }

	[NativeMethod(IsThreadSafe = True)]
	[StaticAccessor("jni", 2)]
	public static nint GetJavaVM() { }

	[NativeMethod(IsThreadSafe = True)]
	public static long GetLongArrayElement(nint array, int index) { }

	[NativeMethod(IsThreadSafe = True)]
	public static long GetLongField(nint obj, nint fieldID) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint GetMethodID(nint clazz, string name, string sig) { }

	private static nint GetMethodID_Injected(nint clazz, ref ManagedSpanWrapper name, ref ManagedSpanWrapper sig) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint GetObjectArrayElement(nint array, int index) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint GetObjectClass(nint obj) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint GetObjectField(nint obj, nint fieldID) { }

	[NativeMethod(IsThreadSafe = True)]
	internal static uint GetQueueGlobalRefsCount() { }

	[NativeMethod(IsThreadSafe = True)]
	public static sbyte GetSByteArrayElement(nint array, int index) { }

	[NativeMethod(IsThreadSafe = True)]
	public static sbyte GetSByteField(nint obj, nint fieldID) { }

	[NativeMethod(IsThreadSafe = True)]
	public static short GetShortArrayElement(nint array, int index) { }

	[NativeMethod(IsThreadSafe = True)]
	public static short GetShortField(nint obj, nint fieldID) { }

	[NativeMethod(IsThreadSafe = True)]
	public static bool GetStaticBooleanField(nint clazz, nint fieldID) { }

	[Obsolete("AndroidJNI.GetStaticByteField is obsolete. Use AndroidJNI.GetStaticSByteField method instead")]
	public static byte GetStaticByteField(nint clazz, nint fieldID) { }

	[NativeMethod(IsThreadSafe = True)]
	public static char GetStaticCharField(nint clazz, nint fieldID) { }

	[NativeMethod(IsThreadSafe = True)]
	public static double GetStaticDoubleField(nint clazz, nint fieldID) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint GetStaticFieldID(nint clazz, string name, string sig) { }

	private static nint GetStaticFieldID_Injected(nint clazz, ref ManagedSpanWrapper name, ref ManagedSpanWrapper sig) { }

	[NativeMethod(IsThreadSafe = True)]
	public static float GetStaticFloatField(nint clazz, nint fieldID) { }

	[NativeMethod(IsThreadSafe = True)]
	public static int GetStaticIntField(nint clazz, nint fieldID) { }

	[NativeMethod(IsThreadSafe = True)]
	public static long GetStaticLongField(nint clazz, nint fieldID) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint GetStaticMethodID(nint clazz, string name, string sig) { }

	private static nint GetStaticMethodID_Injected(nint clazz, ref ManagedSpanWrapper name, ref ManagedSpanWrapper sig) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint GetStaticObjectField(nint clazz, nint fieldID) { }

	[NativeMethod(IsThreadSafe = True)]
	public static sbyte GetStaticSByteField(nint clazz, nint fieldID) { }

	[NativeMethod(IsThreadSafe = True)]
	public static short GetStaticShortField(nint clazz, nint fieldID) { }

	public static string GetStaticStringField(nint clazz, nint fieldID) { }

	[NativeMethod(IsThreadSafe = True)]
	private static JStringBinding GetStaticStringFieldInternal(nint clazz, nint fieldID) { }

	private static void GetStaticStringFieldInternal_Injected(nint clazz, nint fieldID, out JStringBinding ret) { }

	public static string GetStringChars(nint str) { }

	[NativeMethod(IsThreadSafe = True)]
	private static JStringBinding GetStringCharsInternal(nint str) { }

	private static void GetStringCharsInternal_Injected(nint str, out JStringBinding ret) { }

	public static string GetStringField(nint obj, nint fieldID) { }

	[NativeMethod(IsThreadSafe = True)]
	private static JStringBinding GetStringFieldInternal(nint obj, nint fieldID) { }

	private static void GetStringFieldInternal_Injected(nint obj, nint fieldID, out JStringBinding ret) { }

	[NativeMethod(IsThreadSafe = True)]
	public static int GetStringLength(nint str) { }

	[NativeMethod(IsThreadSafe = True)]
	public static string GetStringUTFChars(nint str) { }

	private static void GetStringUTFChars_Injected(nint str, out ManagedSpanWrapper ret) { }

	[NativeMethod(IsThreadSafe = True)]
	public static int GetStringUTFLength(nint str) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint GetSuperclass(nint clazz) { }

	[NativeMethod(IsThreadSafe = True)]
	public static int GetVersion() { }

	[RequiredByNativeCode]
	private static void InvokeAction(Action action) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void InvokeAttached(Action action) { }

	[NativeMethod(IsThreadSafe = True)]
	public static bool IsAssignableFrom(nint clazz1, nint clazz2) { }

	[NativeMethod(IsThreadSafe = True)]
	public static bool IsInstanceOf(nint obj, nint clazz) { }

	[NativeMethod(IsThreadSafe = True)]
	public static bool IsSameObject(nint obj1, nint obj2) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint NewBooleanArray(int size) { }

	[Obsolete("AndroidJNI.NewByteArray is obsolete. Use AndroidJNI.NewSByteArray method instead")]
	public static nint NewByteArray(int size) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint NewCharArray(int size) { }

	public static nint NewDirectByteBuffer(NativeArray<byte> buffer) { }

	public static nint NewDirectByteBuffer(NativeArray<sbyte> buffer) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint NewDirectByteBuffer(byte* buffer, long capacity) { }

	private static nint NewDirectByteBufferFromNativeArray(NativeArray<T> buffer) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint NewDoubleArray(int size) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint NewFloatArray(int size) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint NewGlobalRef(nint obj) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint NewIntArray(int size) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint NewLocalRef(nint obj) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint NewLongArray(int size) { }

	public static nint NewObject(nint clazz, nint methodID, jvalue[] args) { }

	public static nint NewObject(nint clazz, nint methodID, Span<jvalue> args) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint NewObjectA(nint clazz, nint methodID, jvalue* args) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint NewObjectArray(int size, nint clazz, nint obj) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint NewSByteArray(int size) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint NewShortArray(int size) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint NewString(char[] chars) { }

	public static nint NewString(string chars) { }

	private static nint NewString_Injected(ref ManagedSpanWrapper chars) { }

	[NativeMethod(IsThreadSafe = True)]
	private static nint NewStringFromStr(string chars) { }

	private static nint NewStringFromStr_Injected(ref ManagedSpanWrapper chars) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint NewStringUTF(string bytes) { }

	private static nint NewStringUTF_Injected(ref ManagedSpanWrapper bytes) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint NewWeakGlobalRef(nint obj) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint PopLocalFrame(nint ptr) { }

	[NativeMethod(IsThreadSafe = True)]
	public static int PushLocalFrame(int capacity) { }

	[NativeMethod(IsThreadSafe = True)]
	internal static void QueueDeleteGlobalRef(nint obj) { }

	public static int RegisterNatives(nint clazz, JNINativeMethod[] methods) { }

	[NativeMethod(IsThreadSafe = True)]
	private static nint RegisterNativesAllocate(int length) { }

	[NativeMethod(IsThreadSafe = True)]
	private static int RegisterNativesAndFree(nint clazz, nint natives, int n) { }

	[NativeMethod(IsThreadSafe = True)]
	private static void RegisterNativesSet(nint natives, int idx, string name, string signature, nint fnPtr) { }

	private static void RegisterNativesSet_Injected(nint natives, int idx, ref ManagedSpanWrapper name, ref ManagedSpanWrapper signature, nint fnPtr) { }

	[NativeMethod(IsThreadSafe = True)]
	private static void ReleaseStringChars(JStringBinding str) { }

	private static void ReleaseStringChars_Injected(in JStringBinding str) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void SetBooleanArrayElement(nint array, int index, bool val) { }

	[Obsolete("AndroidJNI.SetBooleanArrayElement(IntPtr, int, byte) is obsolete. Use AndroidJNI.SetBooleanArrayElement(IntPtr, int, bool) method instead")]
	public static void SetBooleanArrayElement(nint array, int index, byte val) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void SetBooleanField(nint obj, nint fieldID, bool val) { }

	[Obsolete("AndroidJNI.SetByteArrayElement is obsolete. Use AndroidJNI.SetSByteArrayElement method instead")]
	public static void SetByteArrayElement(nint array, int index, sbyte val) { }

	[Obsolete("AndroidJNI.SetByteField is obsolete. Use AndroidJNI.SetSByteField method instead")]
	public static void SetByteField(nint obj, nint fieldID, byte val) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void SetCharArrayElement(nint array, int index, char val) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void SetCharField(nint obj, nint fieldID, char val) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void SetDoubleArrayElement(nint array, int index, double val) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void SetDoubleField(nint obj, nint fieldID, double val) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void SetFloatArrayElement(nint array, int index, float val) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void SetFloatField(nint obj, nint fieldID, float val) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void SetIntArrayElement(nint array, int index, int val) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void SetIntField(nint obj, nint fieldID, int val) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void SetLongArrayElement(nint array, int index, long val) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void SetLongField(nint obj, nint fieldID, long val) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void SetObjectArrayElement(nint array, int index, nint obj) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void SetObjectField(nint obj, nint fieldID, nint val) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void SetSByteArrayElement(nint array, int index, sbyte val) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void SetSByteField(nint obj, nint fieldID, sbyte val) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void SetShortArrayElement(nint array, int index, short val) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void SetShortField(nint obj, nint fieldID, short val) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void SetStaticBooleanField(nint clazz, nint fieldID, bool val) { }

	[Obsolete("AndroidJNI.SetStaticByteField is obsolete. Use AndroidJNI.SetStaticSByteField method instead")]
	public static void SetStaticByteField(nint clazz, nint fieldID, byte val) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void SetStaticCharField(nint clazz, nint fieldID, char val) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void SetStaticDoubleField(nint clazz, nint fieldID, double val) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void SetStaticFloatField(nint clazz, nint fieldID, float val) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void SetStaticIntField(nint clazz, nint fieldID, int val) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void SetStaticLongField(nint clazz, nint fieldID, long val) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void SetStaticObjectField(nint clazz, nint fieldID, nint val) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void SetStaticSByteField(nint clazz, nint fieldID, sbyte val) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void SetStaticShortField(nint clazz, nint fieldID, short val) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void SetStaticStringField(nint clazz, nint fieldID, string val) { }

	private static void SetStaticStringField_Injected(nint clazz, nint fieldID, ref ManagedSpanWrapper val) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void SetStringField(nint obj, nint fieldID, string val) { }

	private static void SetStringField_Injected(nint obj, nint fieldID, ref ManagedSpanWrapper val) { }

	[NativeMethod(IsThreadSafe = True)]
	public static int Throw(nint obj) { }

	[NativeMethod(IsThreadSafe = True)]
	public static int ThrowNew(nint clazz, string message) { }

	private static int ThrowNew_Injected(nint clazz, ref ManagedSpanWrapper message) { }

	public static nint ToBooleanArray(bool[] array) { }

	[NativeMethod(IsThreadSafe = True)]
	[Obsolete("AndroidJNI.ToByteArray is obsolete. Use AndroidJNI.ToSByteArray method instead")]
	public static nint ToByteArray(byte[] array) { }

	private static nint ToByteArray_Injected(ref ManagedSpanWrapper array) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint ToCharArray(char* array, int length) { }

	public static nint ToCharArray(char[] array) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint ToDoubleArray(double* array, int length) { }

	public static nint ToDoubleArray(double[] array) { }

	public static nint ToFloatArray(float[] array) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint ToFloatArray(float* array, int length) { }

	public static nint ToIntArray(int[] array) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint ToIntArray(int* array, int length) { }

	public static nint ToLongArray(long[] array) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint ToLongArray(long* array, int length) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint ToObjectArray(nint* array, int length, nint arrayClass) { }

	public static nint ToObjectArray(nint[] array) { }

	public static nint ToObjectArray(nint[] array, nint arrayClass) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint ToReflectedField(nint clazz, nint fieldID, bool isStatic) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint ToReflectedMethod(nint clazz, nint methodID, bool isStatic) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint ToSByteArray(sbyte* array, int length) { }

	public static nint ToSByteArray(sbyte[] array) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint ToShortArray(short* array, int length) { }

	public static nint ToShortArray(short[] array) { }

	[NativeMethod(IsThreadSafe = True)]
	public static int UnregisterNatives(nint clazz) { }

}

