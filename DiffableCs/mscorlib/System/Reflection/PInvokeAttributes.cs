namespace System.Reflection;

[Flags]
internal enum PInvokeAttributes : int
{
	NoMangle = null,
	CharSetMask = null,
	CharSetNotSpec = null,
	CharSetAnsi = null,
	CharSetUnicode = null,
	CharSetAuto = null,
	BestFitUseAssem = null,
	BestFitEnabled = null,
	BestFitDisabled = null,
	BestFitMask = null,
	ThrowOnUnmappableCharUseAssem = null,
	ThrowOnUnmappableCharEnabled = null,
	ThrowOnUnmappableCharDisabled = null,
	ThrowOnUnmappableCharMask = null,
	SupportsLastError = null,
	CallConvMask = null,
	CallConvWinapi = null,
	CallConvCdecl = null,
	CallConvStdcall = null,
	CallConvThiscall = null,
	CallConvFastcall = null,
	MaxValue = null,
}

