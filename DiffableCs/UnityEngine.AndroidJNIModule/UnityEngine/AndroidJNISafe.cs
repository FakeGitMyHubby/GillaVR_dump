namespace UnityEngine;

internal class AndroidJNISafe
{

	public static bool CallBooleanMethod(nint obj, nint methodID, Span<jvalue> args) { }

	public static char CallCharMethod(nint obj, nint methodID, Span<jvalue> args) { }

	public static double CallDoubleMethod(nint obj, nint methodID, Span<jvalue> args) { }

	public static float CallFloatMethod(nint obj, nint methodID, Span<jvalue> args) { }

	public static int CallIntMethod(nint obj, nint methodID, Span<jvalue> args) { }

	public static long CallLongMethod(nint obj, nint methodID, Span<jvalue> args) { }

	public static nint CallObjectMethod(nint obj, nint methodID, Span<jvalue> args) { }

	public static nint CallObjectMethod(nint obj, nint methodID, jvalue[] args) { }

	public static sbyte CallSByteMethod(nint obj, nint methodID, Span<jvalue> args) { }

	public static short CallShortMethod(nint obj, nint methodID, Span<jvalue> args) { }

	public static bool CallStaticBooleanMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	public static char CallStaticCharMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	public static double CallStaticDoubleMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	public static float CallStaticFloatMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	public static int CallStaticIntMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	public static long CallStaticLongMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	public static nint CallStaticObjectMethod(nint clazz, nint methodID, jvalue[] args) { }

	public static nint CallStaticObjectMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	public static sbyte CallStaticSByteMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	public static short CallStaticShortMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	public static string CallStaticStringMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	public static string CallStaticStringMethod(nint clazz, nint methodID, jvalue[] args) { }

	public static void CallStaticVoidMethod(nint clazz, nint methodID, Span<jvalue> args) { }

	public static string CallStringMethod(nint obj, nint methodID, Span<jvalue> args) { }

	public static void CallVoidMethod(nint obj, nint methodID, Span<jvalue> args) { }

	public static void CheckException() { }

	public static void DeleteLocalRef(nint localref) { }

	public static void DeleteWeakGlobalRef(nint globalref) { }

	public static nint FindClass(string name) { }

	public static bool[] FromBooleanArray(nint array) { }

	public static byte[] FromByteArray(nint array) { }

	public static char[] FromCharArray(nint array) { }

	public static double[] FromDoubleArray(nint array) { }

	public static float[] FromFloatArray(nint array) { }

	public static int[] FromIntArray(nint array) { }

	public static long[] FromLongArray(nint array) { }

	public static nint FromReflectedMethod(nint refMethod) { }

	public static sbyte[] FromSByteArray(nint array) { }

	public static short[] FromShortArray(nint array) { }

	public static int GetArrayLength(nint array) { }

	public static bool GetBooleanField(nint obj, nint fieldID) { }

	public static char GetCharField(nint obj, nint fieldID) { }

	public static double GetDoubleField(nint obj, nint fieldID) { }

	public static nint GetFieldID(nint clazz, string name, string sig) { }

	public static float GetFloatField(nint obj, nint fieldID) { }

	public static int GetIntField(nint obj, nint fieldID) { }

	public static long GetLongField(nint obj, nint fieldID) { }

	public static nint GetMethodID(nint obj, string name, string sig) { }

	public static nint GetObjectArrayElement(nint array, int index) { }

	public static nint GetObjectClass(nint ptr) { }

	public static nint GetObjectField(nint obj, nint fieldID) { }

	public static sbyte GetSByteField(nint obj, nint fieldID) { }

	public static short GetShortField(nint obj, nint fieldID) { }

	public static bool GetStaticBooleanField(nint clazz, nint fieldID) { }

	public static char GetStaticCharField(nint clazz, nint fieldID) { }

	public static double GetStaticDoubleField(nint clazz, nint fieldID) { }

	public static nint GetStaticFieldID(nint clazz, string name, string sig) { }

	public static float GetStaticFloatField(nint clazz, nint fieldID) { }

	public static int GetStaticIntField(nint clazz, nint fieldID) { }

	public static long GetStaticLongField(nint clazz, nint fieldID) { }

	public static nint GetStaticMethodID(nint clazz, string name, string sig) { }

	public static nint GetStaticObjectField(nint clazz, nint fieldID) { }

	public static sbyte GetStaticSByteField(nint clazz, nint fieldID) { }

	public static short GetStaticShortField(nint clazz, nint fieldID) { }

	public static string GetStaticStringField(nint clazz, nint fieldID) { }

	public static string GetStringChars(nint str) { }

	public static string GetStringField(nint obj, nint fieldID) { }

	public static nint NewObject(nint clazz, nint methodID, Span<jvalue> args) { }

	public static nint NewString(string chars) { }

	public static void PushLocalFrame(int capacity) { }

	public static void QueueDeleteGlobalRef(nint globalref) { }

	public static void SetBooleanField(nint obj, nint fieldID, bool val) { }

	public static void SetCharField(nint obj, nint fieldID, char val) { }

	public static void SetDoubleField(nint obj, nint fieldID, double val) { }

	public static void SetFloatField(nint obj, nint fieldID, float val) { }

	public static void SetIntField(nint obj, nint fieldID, int val) { }

	public static void SetLongField(nint obj, nint fieldID, long val) { }

	public static void SetObjectField(nint obj, nint fieldID, nint val) { }

	public static void SetSByteField(nint obj, nint fieldID, sbyte val) { }

	public static void SetShortField(nint obj, nint fieldID, short val) { }

	public static void SetStaticBooleanField(nint clazz, nint fieldID, bool val) { }

	public static void SetStaticCharField(nint clazz, nint fieldID, char val) { }

	public static void SetStaticDoubleField(nint clazz, nint fieldID, double val) { }

	public static void SetStaticFloatField(nint clazz, nint fieldID, float val) { }

	public static void SetStaticIntField(nint clazz, nint fieldID, int val) { }

	public static void SetStaticLongField(nint clazz, nint fieldID, long val) { }

	public static void SetStaticObjectField(nint clazz, nint fieldID, nint val) { }

	public static void SetStaticSByteField(nint clazz, nint fieldID, sbyte val) { }

	public static void SetStaticShortField(nint clazz, nint fieldID, short val) { }

	public static void SetStaticStringField(nint clazz, nint fieldID, string val) { }

	public static void SetStringField(nint obj, nint fieldID, string val) { }

	public static nint ToBooleanArray(bool[] array) { }

	public static nint ToByteArray(byte[] array) { }

	public static nint ToCharArray(char[] array) { }

	public static nint ToDoubleArray(double[] array) { }

	public static nint ToFloatArray(float[] array) { }

	public static nint ToIntArray(int[] array) { }

	public static nint ToLongArray(long[] array) { }

	public static nint ToObjectArray(nint[] array, nint type) { }

	public static nint ToSByteArray(sbyte[] array) { }

	public static nint ToShortArray(short[] array) { }

}

