namespace System;

internal enum LazyState : int
{
	NoneViaConstructor = null,
	NoneViaFactory = null,
	NoneException = null,
	PublicationOnlyViaConstructor = null,
	PublicationOnlyViaFactory = null,
	PublicationOnlyWait = null,
	PublicationOnlyException = null,
	ExecutionAndPublicationViaConstructor = null,
	ExecutionAndPublicationViaFactory = null,
	ExecutionAndPublicationException = null,
}

