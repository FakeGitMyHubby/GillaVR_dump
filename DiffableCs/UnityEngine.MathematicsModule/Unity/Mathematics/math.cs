namespace Unity.Mathematics;

[Il2CppEagerStaticClassConstruction]
public static class math
{
	public enum RotationOrder : byte
	{
		XYZ = null,
		XZY = null,
		YXZ = null,
		YZX = null,
		ZXY = null,
		ZYX = null,
		Default = null,
	}


	public static float3 abs(float3 x) { }

	public static float4 abs(float4 x) { }

	public static float abs(float x) { }

	public static bool any(bool2 x) { }

	public static bool any(bool4 x) { }

	public static float4 asfloat(uint4 x) { }

	public static float3 asfloat(uint3 x) { }

	public static float asfloat(uint x) { }

	public static uint4 asuint(float4 x) { }

	public static uint3 asuint(float3 x) { }

	public static uint2 asuint(float2 x) { }

	public static uint asuint(float x) { }

	public static uint4 asuint(int4 x) { }

	public static uint2 asuint(int2 x) { }

	public static uint3 asuint(int3 x) { }

	public static float atan(float x) { }

	public static float2 atan(float2 x) { }

	public static int ceillog2(int x) { }

	public static long ceilpow2(long x) { }

	public static int ceilpow2(int x) { }

	public static int2 ceilpow2(int2 x) { }

	public static uint ceilpow2(uint x) { }

	public static double clamp(double valueToClamp, double lowerBound, double upperBound) { }

	public static float clamp(float valueToClamp, float lowerBound, float upperBound) { }

	public static int clamp(int valueToClamp, int lowerBound, int upperBound) { }

	public static uint clamp(uint valueToClamp, uint lowerBound, uint upperBound) { }

	public static float cos(float x) { }

	public static float3 cos(float3 x) { }

	public static int countbits(long x) { }

	public static int countbits(uint x) { }

	public static int countbits(ulong x) { }

	public static float3 cross(float3 x, float3 y) { }

	public static uint csum(uint2 x) { }

	public static uint csum(uint3 x) { }

	public static uint csum(uint4 x) { }

	public static float csum(float3 x) { }

	public static float determinant(float2x2 m) { }

	public static float determinant(float3x3 m) { }

	public static float distance(float3 x, float3 y) { }

	public static float distancesq(float4 x, float4 y) { }

	public static float distancesq(float3 x, float3 y) { }

	public static float dot(float2 x, float2 y) { }

	public static float dot(float3 x, float3 y) { }

	public static float dot(float4 x, float4 y) { }

	public static float f16tof32(uint x) { }

	public static float2 float2(float x, float y) { }

	public static float2x2 float2x2(float2 c0, float2 c1) { }

	public static float3 float3(float x, float y, float z) { }

	public static float3 float3(float x, float2 yz) { }

	public static float3 float3(float2 xy, float z) { }

	public static float3x3 float3x3(quaternion rotation) { }

	public static float3x3 float3x3(float m00, float m01, float m02, float m10, float m11, float m12, float m20, float m21, float m22) { }

	public static float3x3 float3x3(float3 c0, float3 c1, float3 c2) { }

	public static float4 float4(float2 xy, float z, float w) { }

	public static float4 float4(float x, float y, float z, float w) { }

	public static float4 float4(float2 xy, float2 zw) { }

	public static float4 float4(float3 xyz, float w) { }

	public static float4x4 float4x4(float4 c0, float4 c1, float4 c2, float4 c3) { }

	public static double floor(double x) { }

	public static int floorlog2(int x) { }

	public static uint hash(uint2 v) { }

	public static uint hash(uint3 v) { }

	public static uint hash(quaternion q) { }

	public static uint hash(bool2 v) { }

	public static uint hash(uint4 v) { }

	public static uint hash(int4 v) { }

	public static uint hash(int3 v) { }

	public static uint hash(float4x4 v) { }

	public static uint hash(float4x3 v) { }

	public static uint hash(float4 v) { }

	public static uint hash(int2 v) { }

	public static uint hash(float3 v) { }

	public static uint hash(float2x2 v) { }

	public static uint hash(float2 v) { }

	public static uint hash(bool4 v) { }

	public static uint hash(float3x3 v) { }

	public static int2 int2(int x, int y) { }

	public static float3x3 inverse(float3x3 m) { }

	public static bool4 isnan(float4 x) { }

	public static float length(float2 x) { }

	public static float length(float3 x) { }

	public static float length(float4 x) { }

	public static float lengthsq(float x) { }

	public static float lengthsq(float4 x) { }

	public static float lengthsq(float3 x) { }

	public static float lengthsq(float2 x) { }

	public static float3 lerp(float3 start, float3 end, float t) { }

	public static float lerp(float start, float end, float t) { }

	public static double log2(double x) { }

	public static float log2(float x) { }

	public static int lzcnt(ulong x) { }

	public static int lzcnt(uint x) { }

	public static int lzcnt(int x) { }

	public static uint max(uint x, uint y) { }

	public static int2 max(int2 x, int2 y) { }

	public static int max(int x, int y) { }

	public static long max(long x, long y) { }

	public static ulong max(ulong x, ulong y) { }

	public static float max(float x, float y) { }

	public static double max(double x, double y) { }

	public static float3 max(float3 x, float3 y) { }

	public static uint min(uint x, uint y) { }

	public static int min(int x, int y) { }

	public static long min(long x, long y) { }

	public static float min(float x, float y) { }

	public static float3 min(float3 x, float3 y) { }

	public static double min(double x, double y) { }

	public static float4x4 mul(float4x4 a, float4x4 b) { }

	public static quaternion mul(quaternion a, quaternion b) { }

	public static float3 mul(float3x3 a, float3 b) { }

	public static float3x3 mul(float3x3 a, float3x3 b) { }

	public static float4 mul(float4x4 a, float4 b) { }

	public static float2 normalize(float2 x) { }

	public static float3 normalize(float3 x) { }

	public static quaternion quaternion(float4 value) { }

	public static float radians(float x) { }

	public static float rcp(float x) { }

	public static float2 rcp(float2 x) { }

	public static float3 rotate(quaternion q, float3 v) { }

	public static float rsqrt(float x) { }

	public static uint select(uint falseValue, uint trueValue, bool test) { }

	public static uint2 select(uint2 falseValue, uint2 trueValue, bool2 test) { }

	public static uint4 select(uint4 falseValue, uint4 trueValue, bool4 test) { }

	public static float3 sin(float3 x) { }

	public static float sin(float x) { }

	public static void sincos(float3 x, out float3 s, out float3 c) { }

	public static float sqrt(float x) { }

	public static float3 transform(float4x4 a, float3 b) { }

	public static float3x3 transpose(float3x3 v) { }

	public static int tzcnt(uint x) { }

	public static int tzcnt(long x) { }

	public static int tzcnt(int x) { }

	public static int tzcnt(ulong x) { }

	public static uint2 uint2(uint x, uint y) { }

	public static uint3 uint3(uint x, uint y, uint z) { }

	public static uint4 uint4(uint x, uint y, uint z, uint w) { }

}

