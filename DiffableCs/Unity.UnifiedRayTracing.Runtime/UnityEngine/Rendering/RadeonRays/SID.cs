namespace UnityEngine.Rendering.RadeonRays;

internal static class SID
{
	public static readonly int g_vertices; //Field offset: 0x0
	public static readonly int g_indices; //Field offset: 0x4
	public static readonly int g_scratch_buffer; //Field offset: 0x8
	public static readonly int g_bvh; //Field offset: 0xC
	public static readonly int g_bvh_leaves; //Field offset: 0x10
	public static readonly int g_buffer; //Field offset: 0x14
	public static readonly int g_primitive_refs_offset; //Field offset: 0x18
	public static readonly int g_morton_codes_offset; //Field offset: 0x1C
	public static readonly int g_constants_num_keys; //Field offset: 0x20
	public static readonly int g_constants_input_keys_offset; //Field offset: 0x24
	public static readonly int g_constants_part_sums_offset; //Field offset: 0x28
	public static readonly int g_constants_output_keys_offset; //Field offset: 0x2C
	public static readonly int g_constants_num_blocks; //Field offset: 0x30
	public static readonly int g_constants_bit_shift; //Field offset: 0x34
	public static readonly int g_input_keys_offset; //Field offset: 0x38
	public static readonly int g_group_histograms_offset; //Field offset: 0x3C
	public static readonly int g_output_keys_offset; //Field offset: 0x40
	public static readonly int g_input_values_offset; //Field offset: 0x44
	public static readonly int g_output_values_offset; //Field offset: 0x48
	public static readonly int g_aabb_offset; //Field offset: 0x4C
	public static readonly int g_constants_vertex_stride; //Field offset: 0x50
	public static readonly int g_constants_triangle_count; //Field offset: 0x54
	public static readonly int g_constants_ray_count; //Field offset: 0x58
	public static readonly int g_ray_count; //Field offset: 0x5C
	public static readonly int g_rays; //Field offset: 0x60
	public static readonly int g_hits; //Field offset: 0x64
	public static readonly int g_constants_min_prims_per_treelet; //Field offset: 0x68
	public static readonly int g_treelet_count_offset; //Field offset: 0x6C
	public static readonly int g_treelet_roots_offset; //Field offset: 0x70
	public static readonly int g_primitive_counts_offset; //Field offset: 0x74
	public static readonly int g_treelet_dispatch_buffer; //Field offset: 0x78
	public static readonly int g_treelet_offset; //Field offset: 0x7C
	public static readonly int g_remainder_treelets; //Field offset: 0x80
	public static readonly int g_bvh_offset; //Field offset: 0x84
	public static readonly int g_bvh_leaves_offset; //Field offset: 0x88
	public static readonly int g_instance_infos; //Field offset: 0x8C
	public static readonly int g_bottom_bvhs; //Field offset: 0x90
	public static readonly int g_indices_offset; //Field offset: 0x94
	public static readonly int g_base_index; //Field offset: 0x98
	public static readonly int g_vertices_offset; //Field offset: 0x9C
	public static readonly int g_bvh_node_count; //Field offset: 0xA0
	public static readonly int g_trace_index_buffer; //Field offset: 0xA4
	public static readonly int g_trace_vertex_buffer; //Field offset: 0xA8
	public static readonly int g_trace_vertex_stride; //Field offset: 0xAC
	public static readonly int g_sorted_prim_refs_offset; //Field offset: 0xB0
	public static readonly int g_temp_indices_offset; //Field offset: 0xB4
	public static readonly int g_internal_node_range_offset; //Field offset: 0xB8
	public static readonly int g_cluster_validity_offset; //Field offset: 0xBC
	public static readonly int g_cluster_range_offset; //Field offset: 0xC0
	public static readonly int g_neighbor_offset; //Field offset: 0xC4
	public static readonly int g_cluster_to_node_offset; //Field offset: 0xC8
	public static readonly int g_deltas_offset; //Field offset: 0xCC
	public static readonly int g_leaf_parents_offset; //Field offset: 0xD0

	private static SID() { }

}

