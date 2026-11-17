namespace Unity.Burst;

internal enum BurstTargetCpu : int
{
	Auto = null,
	X86_SSE2 = null,
	X86_SSE4 = null,
	X64_SSE2 = null,
	X64_SSE4 = null,
	AVX = null,
	AVX2 = null,
	WASM32 = null,
	ARMV7A_NEON32 = null,
	ARMV8A_AARCH64 = null,
	THUMB2_NEON32 = null,
	ARMV8A_AARCH64_HALFFP = null,
	ARMV9A = null,
}

