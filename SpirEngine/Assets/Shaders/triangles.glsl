#version 450
layout(row_major) uniform;
layout(row_major) buffer;

#line 11 0
struct SLANG_ParameterGroup_FrameData_0
{
    uint trianglesCount_0;
    vec3 _padding0_0;
};


#line 11
layout(binding = 0)
layout(std140) uniform block_SLANG_ParameterGroup_FrameData_0
{
    uint trianglesCount_0;
    vec3 _padding0_0;
}FrameData_0;

#line 8
layout(std430, binding = 2, set = 1) readonly buffer StructuredBuffer_vectorx3Cuintx2C3x3E_t_0 {
    uvec3 _data[];
} indices_0;

#line 4
layout(std430, binding = 0, set = 1) readonly buffer StructuredBuffer_vectorx3Cfloatx2C3x3E_t_0 {
    vec3 _data[];
} vertices_0;

#line 1 1
struct TriangleHavel_0
{
    vec3 normal_0;
    float d1_0;
    vec3 n1_0;
    float d2_0;
    vec3 n2_0;
    float d_0;
    uint v0_0;
    uint v1_0;
    uint v2_0;
    uint invalid_0;
};


#line 6 0
layout(std430, binding = 1, set = 1) buffer StructuredBuffer_TriangleHavel_t_0 {
    TriangleHavel_0 _data[];
} triangles_0;

#line 12 1
TriangleHavel_0 TriangleHavel_x24init_0(vec3 v0_1, vec3 v1_1, vec3 v2_1, uvec3 indices_1)
{

#line 12
    TriangleHavel_0 _S1;
    _S1.v0_0 = indices_1.x;
    _S1.v1_0 = indices_1.y;
    _S1.v2_0 = indices_1.z;

    vec3 edge1_0 = v1_1 - v0_1;
    vec3 edge2_0 = v2_1 - v0_1;
    vec3 normal_1 = cross(edge1_0, edge2_0);
    float det_0 = dot(edge1_0, normal_1);

    float invDet_0 = 1.0 / det_0;
    _S1.normal_0 = normalize(normal_1);
    vec3 _S2 = cross(edge2_0, normal_1) * invDet_0;

#line 24
    _S1.n1_0 = _S2;
    vec3 _S3 = cross(normal_1, edge1_0) * invDet_0;

#line 25
    _S1.n2_0 = _S3;
    _S1.d1_0 = - dot(_S2, v0_1);
    _S1.d2_0 = - dot(_S3, v0_1);
    _S1.d_0 = dot(normal_1, v0_1) * invDet_0;
    _S1.invalid_0 = uint((abs(det_0)) < 1.00000001335143196e-10);

#line 12
    return _S1;
}


#line 18 0
layout(local_size_x = 256, local_size_y = 1, local_size_z = 1) in;
void main()
{

#line 20
    uint ti_0 = gl_GlobalInvocationID.x;
    if(ti_0 >= (FrameData_0.trianglesCount_0))
    {

#line 22
        return;
    }
    uvec3 idx_0 = indices_0._data[uint(ti_0)];

#line 29
    triangles_0._data[uint(ti_0)] = TriangleHavel_x24init_0(vertices_0._data[uint(idx_0.x)], vertices_0._data[uint(idx_0.y)], vertices_0._data[uint(idx_0.z)], idx_0);
    return;
}

