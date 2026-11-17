namespace System.Net;

internal enum IgnoreCertProblem : int
{
	not_time_valid = null,
	ctl_not_time_valid = null,
	not_time_nested = null,
	invalid_basic_constraints = null,
	all_not_time_valid = null,
	allow_unknown_ca = null,
	wrong_usage = null,
	invalid_name = null,
	invalid_policy = null,
	end_rev_unknown = null,
	ctl_signer_rev_unknown = null,
	ca_rev_unknown = null,
	root_rev_unknown = null,
	all_rev_unknown = null,
	none = null,
}

