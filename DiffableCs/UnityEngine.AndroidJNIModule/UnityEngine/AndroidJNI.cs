namespace UnityEngine;

public static class AndroidJNI
{

	public static nint AllocObject(nint clazz) { }

	public static int AttachCurrentThread() { }

	public static bool CallBooleanMethod(nint obj, nint methodID, jvalue[] args) { }

	public static bool CallBooleanMethod(nint obj, nint methodID, Span<jvalue> args) { }

	public static bool CallBooleanMethodUnsafe(nint obj, nint methodID, jvalue* args) { }

	public static byte CallByteMethod(nint obj, nint methodID, jvalue[] args) { }

	public static char CallCharMethod(nint obj, nint methodID, Span<jvalue> args) { }

	public static char CallCharMethod(nint obj, nint methodID, jvalue[] args) { }

	public static char CallCharMethodUnsafe(nint obj, nint methodID, jvalue* args) { }

	public static double CallDoubleMethod(nint obj, nint methodID, jvalue[] args) { }

	public static double CallDoubleMethod(nint obj, nint methodID, Span<jvalue> args) { }

	public static double CallDoubleMethodUnsafe(nint obj, nint methodID, jvalue* args) { }

	public static float CallFloatMethod(nint obj, nint methodID, Span<jvalue> args) { }

	public static float CallFloatMethod(nint obj, nint methodID, jvalue[] args) { }

	public static float CallFloatMethodUnsafe(nint obj, nint methodID, jvalue* args) { }

	public static int CallIntMethod(nint obj, nint methodID, Span<jvalue> args) { }

	public static int CallIntMethod(nint obj, nint methodID, jvalue[] args) { }

	public static int CallIntMethodUnsafe(nint obj, nint methodID, jvalue* args) { }

	public static long CallLongMethod(nint obj, nint methodID, jvalue[] args) { }

	public static long CallLongMethod(nint obj, nint methodID, Span<jvalue> args) { }

	public static long CallLongMethodUnsafe(nint obj, nint methodID, jvalue* args) { }

	public static nint CallObjectMethod(nint obj, nint methodID, jvalue[] args) { }

	public static nint CallObjectMethod(nint obj, nint methodID, Span<jvalue> args) { }

	public static nint CallObjectMethodUnsafe(nint obj, nint methodID, jvalue* args) { }

	public static sbyte CallSByteMethod(nint obj, nint methodID, Span<jvalue> args) { }

	public static sbyte CallSByteMethod(nint obj, nint methodID, jvalue[] args) { }

	public static sbyte CallSByteMethodUnsafe(nint obj, nint methodID, jvalue* args) { }

	public static short CallShortMethod(nint obj, nint methodID, Span<jvalue> args) { }

	public static short CallShortMethod(nint obj, nint methodID, jvalue[] args) { }

	public static short CallShortMethodUnsafe(nint obj, nint methodID, jvalue* args) { }

	public static bool CallStaticBooleanMethod(nint clazz, nint methodID, jvalue[] args) { }

	public static bool CallStaticBooleanMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	public static bool CallStaticBooleanMethodUnsafe(nint clazz, nint methodID, jvalue* args) { }

	public static byte CallStaticByteMethod(nint clazz, nint methodID, jvalue[] args) { }

	public static char CallStaticCharMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	public static char CallStaticCharMethod(nint clazz, nint methodID, jvalue[] args) { }

	public static char CallStaticCharMethodUnsafe(nint clazz, nint methodID, jvalue* args) { }

	public static double CallStaticDoubleMethod(nint clazz, nint methodID, jvalue[] args) { }

	public static double CallStaticDoubleMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	public static double CallStaticDoubleMethodUnsafe(nint clazz, nint methodID, jvalue* args) { }

	public static float CallStaticFloatMethod(nint clazz, nint methodID, jvalue[] args) { }

	public static float CallStaticFloatMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	public static float CallStaticFloatMethodUnsafe(nint clazz, nint methodID, jvalue* args) { }

	public static int CallStaticIntMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	public static int CallStaticIntMethod(nint clazz, nint methodID, jvalue[] args) { }

	public static int CallStaticIntMethodUnsafe(nint clazz, nint methodID, jvalue* args) { }

	public static long CallStaticLongMethod(nint clazz, nint methodID, jvalue[] args) { }

	public static long CallStaticLongMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	public static long CallStaticLongMethodUnsafe(nint clazz, nint methodID, jvalue* args) { }

	public static nint CallStaticObjectMethod(nint clazz, nint methodID, jvalue[] args) { }

	public static nint CallStaticObjectMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	public static nint CallStaticObjectMethodUnsafe(nint clazz, nint methodID, jvalue* args) { }

	public static sbyte CallStaticSByteMethod(nint clazz, nint methodID, jvalue[] args) { }

	public static sbyte CallStaticSByteMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	public static sbyte CallStaticSByteMethodUnsafe(nint clazz, nint methodID, jvalue* args) { }

	public static short CallStaticShortMethod(nint clazz, nint methodID, jvalue[] args) { }

	public static short CallStaticShortMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	public static short CallStaticShortMethodUnsafe(nint clazz, nint methodID, jvalue* args) { }

	public static string CallStaticStringMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	public static string CallStaticStringMethod(nint clazz, nint methodID, jvalue[] args) { }

	public static string CallStaticStringMethodUnsafe(nint clazz, nint methodID, jvalue* args) { }

	private static JStringBinding CallStaticStringMethodUnsafeInternal(nint clazz, nint methodID, jvalue* args) { }

	private static void CallStaticStringMethodUnsafeInternal_Injected(nint clazz, nint methodID, jvalue* args, out JStringBinding ret) { }

	public static void CallStaticVoidMethod(nint clazz, nint methodID, jvalue[] args) { }

	public static void CallStaticVoidMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	public static void CallStaticVoidMethodUnsafe(nint clazz, nint methodID, jvalue* args) { }

	public static string CallStringMethod(nint obj, nint methodID, Span<jvalue> args) { }

	public static string CallStringMethod(nint obj, nint methodID, jvalue[] args) { }

	public static string CallStringMethodUnsafe(nint obj, nint methodID, jvalue* args) { }

	private static JStringBinding CallStringMethodUnsafeInternal(nint obj, nint methodID, jvalue* args) { }

	private static void CallStringMethodUnsafeInternal_Injected(nint obj, nint methodID, jvalue* args, out JStringBinding ret) { }

	public static void CallVoidMethod(nint obj, nint methodID, Span<jvalue> args) { }

	public static void CallVoidMethod(nint obj, nint methodID, jvalue[] args) { }

	public static void CallVoidMethodUnsafe(nint obj, nint methodID, jvalue* args) { }

	internal static void CleanQueueGlobalRefs() { }

	private static nint ConvertToBooleanArray(bool[] array) { }

	private static nint ConvertToBooleanArray_Injected(ref ManagedSpanWrapper array) { }

	public static void DeleteGlobalRef(nint obj) { }

	public static void DeleteLocalRef(nint obj) { }

	public static void DeleteWeakGlobalRef(nint obj) { }

	public static int DetachCurrentThread() { }

	public static bool DumpReferenceTables() { }

	public static int EnsureLocalCapacity(int capacity) { }

	public static void ExceptionClear() { }

	public static void ExceptionDescribe() { }

	public static nint ExceptionOccurred() { }

	public static void FatalError(string message) { }

	private static void FatalError_Injected(ref ManagedSpanWrapper message) { }

	public static nint FindClass(string name) { }

	private static nint FindClass_Injected(ref ManagedSpanWrapper name) { }

	public static bool[] FromBooleanArray(nint array) { }

	private static void FromBooleanArray_Injected(nint array, out BlittableArrayWrapper ret) { }

	public static byte[] FromByteArray(nint array) { }

	private static void FromByteArray_Injected(nint array, out BlittableArrayWrapper ret) { }

	public static char[] FromCharArray(nint array) { }

	public static double[] FromDoubleArray(nint array) { }

	public static float[] FromFloatArray(nint array) { }

	public static int[] FromIntArray(nint array) { }

	public static long[] FromLongArray(nint array) { }

	public static nint[] FromObjectArray(nint array) { }

	private static void FromObjectArray_Injected(nint array, out BlittableArrayWrapper ret) { }

	public static nint FromReflectedField(nint refField) { }

	public static nint FromReflectedMethod(nint refMethod) { }

	public static sbyte[] FromSByteArray(nint array) { }

	public static short[] FromShortArray(nint array) { }

	public static int GetArrayLength(nint array) { }

	public static bool GetBooleanArrayElement(nint array, int index) { }

	public static bool GetBooleanField(nint obj, nint fieldID) { }

	public static byte GetByteArrayElement(nint array, int index) { }

	public static byte GetByteField(nint obj, nint fieldID) { }

	public static char GetCharArrayElement(nint array, int index) { }

	public static char GetCharField(nint obj, nint fieldID) { }

	private static NativeArray<ReturnType> GetDirectBuffer(nint buffer) { }

	public static sbyte* GetDirectBufferAddress(nint buffer) { }

	public static long GetDirectBufferCapacity(nint buffer) { }

	public static NativeArray<byte> GetDirectByteBuffer(nint buffer) { }

	public static NativeArray<sbyte> GetDirectSByteBuffer(nint buffer) { }

	public static double GetDoubleArrayElement(nint array, int index) { }

	public static double GetDoubleField(nint obj, nint fieldID) { }

	public static nint GetFieldID(nint clazz, string name, string sig) { }

	private static nint GetFieldID_Injected(nint clazz, ref ManagedSpanWrapper name, ref ManagedSpanWrapper sig) { }

	public static float GetFloatArrayElement(nint array, int index) { }

	public static float GetFloatField(nint obj, nint fieldID) { }

	public static int GetIntArrayElement(nint array, int index) { }

	public static int GetIntField(nint obj, nint fieldID) { }

	public static nint GetJavaVM() { }

	public static long GetLongArrayElement(nint array, int index) { }

	public static long GetLongField(nint obj, nint fieldID) { }

	public static nint GetMethodID(nint clazz, string name, string sig) { }

	private static nint GetMethodID_Injected(nint clazz, ref ManagedSpanWrapper name, ref ManagedSpanWrapper sig) { }

	public static nint GetObjectArrayElement(nint array, int index) { }

	public static nint GetObjectClass(nint obj) { }

	public static nint GetObjectField(nint obj, nint fieldID) { }

	internal static uint GetQueueGlobalRefsCount() { }

	public static sbyte GetSByteArrayElement(nint array, int index) { }

	public static sbyte GetSByteField(nint obj, nint fieldID) { }

	public static short GetShortArrayElement(nint array, int index) { }

	public static short GetShortField(nint obj, nint fieldID) { }

	public static bool GetStaticBooleanField(nint clazz, nint fieldID) { }

	public static byte GetStaticByteField(nint clazz, nint fieldID) { }

	public static char GetStaticCharField(nint clazz, nint fieldID) { }

	public static double GetStaticDoubleField(nint clazz, nint fieldID) { }

	public static nint GetStaticFieldID(nint clazz, string name, string sig) { }

	private static nint GetStaticFieldID_Injected(nint clazz, ref ManagedSpanWrapper name, ref ManagedSpanWrapper sig) { }

	public static float GetStaticFloatField(nint clazz, nint fieldID) { }

	public static int GetStaticIntField(nint clazz, nint fieldID) { }

	public static long GetStaticLongField(nint clazz, nint fieldID) { }

	public static nint GetStaticMethodID(nint clazz, string name, string sig) { }

	private static nint GetStaticMethodID_Injected(nint clazz, ref ManagedSpanWrapper name, ref ManagedSpanWrapper sig) { }

	public static nint GetStaticObjectField(nint clazz, nint fieldID) { }

	public static sbyte GetStaticSByteField(nint clazz, nint fieldID) { }

	public static short GetStaticShortField(nint clazz, nint fieldID) { }

	public static string GetStaticStringField(nint clazz, nint fieldID) { }

	private static JStringBinding GetStaticStringFieldInternal(nint clazz, nint fieldID) { }

	private static void GetStaticStringFieldInternal_Injected(nint clazz, nint fieldID, out JStringBinding ret) { }

	public static string GetStringChars(nint str) { }

	private static JStringBinding GetStringCharsInternal(nint str) { }

	private static void GetStringCharsInternal_Injected(nint str, out JStringBinding ret) { }

	public static string GetStringField(nint obj, nint fieldID) { }

	private static JStringBinding GetStringFieldInternal(nint obj, nint fieldID) { }

	private static void GetStringFieldInternal_Injected(nint obj, nint fieldID, out JStringBinding ret) { }

	public static int GetStringLength(nint str) { }

	public static string GetStringUTFChars(nint str) { }

	private static void GetStringUTFChars_Injected(nint str, out ManagedSpanWrapper ret) { }

	public static int GetStringUTFLength(nint str) { }

	public static nint GetSuperclass(nint clazz) { }

	public static int GetVersion() { }

	private static void InvokeAction(Action action) { }

	public static void InvokeAttached(Action action) { }

	public static bool IsAssignableFrom(nint clazz1, nint clazz2) { }

	public static bool IsInstanceOf(nint obj, nint clazz) { }

	public static bool IsSameObject(nint obj1, nint obj2) { }

	public static nint NewBooleanArray(int size) { }

	public static nint NewByteArray(int size) { }

	public static nint NewCharArray(int size) { }

	public static nint NewDirectByteBuffer(NativeArray<byte> buffer) { }

	public static nint NewDirectByteBuffer(NativeArray<sbyte> buffer) { }

	public static nint NewDirectByteBuffer(byte* buffer, long capacity) { }

	private static nint NewDirectByteBufferFromNativeArray(NativeArray<FieldType> buffer) { }

	public static nint NewDoubleArray(int size) { }

	public static nint NewFloatArray(int size) { }

	public static nint NewGlobalRef(nint obj) { }

	public static nint NewIntArray(int size) { }

	public static nint NewLocalRef(nint obj) { }

	public static nint NewLongArray(int size) { }

	public static nint NewObject(nint clazz, nint methodID, jvalue[] args) { }

	public static nint NewObject(nint clazz, nint methodID, Span<jvalue> args) { }

	public static nint NewObjectA(nint clazz, nint methodID, jvalue* args) { }

	public static nint NewObjectArray(int size, nint clazz, nint obj) { }

	public static nint NewSByteArray(int size) { }

	public static nint NewShortArray(int size) { }

	public static nint NewString(char[] chars) { }

	public static nint NewString(string chars) { }

	private static nint NewString_Injected(ref ManagedSpanWrapper chars) { }

	private static nint NewStringFromStr(string chars) { }

	private static nint NewStringFromStr_Injected(ref ManagedSpanWrapper chars) { }

	public static nint NewStringUTF(string bytes) { }

	private static nint NewStringUTF_Injected(ref ManagedSpanWrapper bytes) { }

	public static nint NewWeakGlobalRef(nint obj) { }

	public static nint PopLocalFrame(nint ptr) { }

	public static int PushLocalFrame(int capacity) { }

	internal static void QueueDeleteGlobalRef(nint obj) { }

	public static int RegisterNatives(nint clazz, JNINativeMethod[] methods) { }

	private static nint RegisterNativesAllocate(int length) { }

	private static int RegisterNativesAndFree(nint clazz, nint natives, int n) { }

	private static void RegisterNativesSet(nint natives, int idx, string name, string signature, nint fnPtr) { }

	private static void RegisterNativesSet_Injected(nint natives, int idx, ref ManagedSpanWrapper name, ref ManagedSpanWrapper signature, nint fnPtr) { }

	private static void ReleaseStringChars(JStringBinding str) { }

	private static void ReleaseStringChars_Injected(in JStringBinding str) { }

	public static void SetBooleanArrayElement(nint array, int index, bool val) { }

	public static void SetBooleanArrayElement(nint array, int index, byte val) { }

	public static void SetBooleanField(nint obj, nint fieldID, bool val) { }

	public static void SetByteArrayElement(nint array, int index, sbyte val) { }

	public static void SetByteField(nint obj, nint fieldID, byte val) { }

	public static void SetCharArrayElement(nint array, int index, char val) { }

	public static void SetCharField(nint obj, nint fieldID, char val) { }

	public static void SetDoubleArrayElement(nint array, int index, double val) { }

	public static void SetDoubleField(nint obj, nint fieldID, double val) { }

	public static void SetFloatArrayElement(nint array, int index, float val) { }

	public static void SetFloatField(nint obj, nint fieldID, float val) { }

	public static void SetIntArrayElement(nint array, int index, int val) { }

	public static void SetIntField(nint obj, nint fieldID, int val) { }

	public static void SetLongArrayElement(nint array, int index, long val) { }

	public static void SetLongField(nint obj, nint fieldID, long val) { }

	public static void SetObjectArrayElement(nint array, int index, nint obj) { }

	public static void SetObjectField(nint obj, nint fieldID, nint val) { }

	public static void SetSByteArrayElement(nint array, int index, sbyte val) { }

	public static void SetSByteField(nint obj, nint fieldID, sbyte val) { }

	public static void SetShortArrayElement(nint array, int index, short val) { }

	public static void SetShortField(nint obj, nint fieldID, short val) { }

	public static void SetStaticBooleanField(nint clazz, nint fieldID, bool val) { }

	public static void SetStaticByteField(nint clazz, nint fieldID, byte val) { }

	public static void SetStaticCharField(nint clazz, nint fieldID, char val) { }

	public static void SetStaticDoubleField(nint clazz, nint fieldID, double val) { }

	public static void SetStaticFloatField(nint clazz, nint fieldID, float val) { }

	public static void SetStaticIntField(nint clazz, nint fieldID, int val) { }

	public static void SetStaticLongField(nint clazz, nint fieldID, long val) { }

	public static void SetStaticObjectField(nint clazz, nint fieldID, nint val) { }

	public static void SetStaticSByteField(nint clazz, nint fieldID, sbyte val) { }

	public static void SetStaticShortField(nint clazz, nint fieldID, short val) { }

	public static void SetStaticStringField(nint clazz, nint fieldID, string val) { }

	private static void SetStaticStringField_Injected(nint clazz, nint fieldID, ref ManagedSpanWrapper val) { }

	public static void SetStringField(nint obj, nint fieldID, string val) { }

	private static void SetStringField_Injected(nint obj, nint fieldID, ref ManagedSpanWrapper val) { }

	public static int Throw(nint obj) { }

	public static int ThrowNew(nint clazz, string message) { }

	private static int ThrowNew_Injected(nint clazz, ref ManagedSpanWrapper message) { }

	public static nint ToBooleanArray(bool[] array) { }

	public static nint ToByteArray(byte[] array) { }

	private static nint ToByteArray_Injected(ref ManagedSpanWrapper array) { }

	public static nint ToCharArray(char* array, int length) { }

	public static nint ToCharArray(char[] array) { }

	public static nint ToDoubleArray(double* array, int length) { }

	public static nint ToDoubleArray(double[] array) { }

	public static nint ToFloatArray(float[] array) { }

	public static nint ToFloatArray(float* array, int length) { }

	public static nint ToIntArray(int[] array) { }

	public static nint ToIntArray(int* array, int length) { }

	public static nint ToLongArray(long[] array) { }

	public static nint ToLongArray(long* array, int length) { }

	public static nint ToObjectArray(nint* array, int length, nint arrayClass) { }

	public static nint ToObjectArray(nint[] array) { }

	public static nint ToObjectArray(nint[] array, nint arrayClass) { }

	public static nint ToReflectedField(nint clazz, nint fieldID, bool isStatic) { }

	public static nint ToReflectedMethod(nint clazz, nint methodID, bool isStatic) { }

	public static nint ToSByteArray(sbyte* array, int length) { }

	public static nint ToSByteArray(sbyte[] array) { }

	public static nint ToShortArray(short* array, int length) { }

	public static nint ToShortArray(short[] array) { }

	public static int UnregisterNatives(nint clazz) { }

}

