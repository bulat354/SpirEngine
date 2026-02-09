#include "triangle-structs.slang"

[[vk::binding(0, 1)]]
StructuredBuffer<float3> VerticesBuffer;
[[vk::binding(1, 1)]]
StructuredBuffer<uint3> IndicesBuffer;
[[vk::binding(0, 2)]]
RWStructuredBuffer<TriangleAccel> TrianglesBuffer;

[[vk::binding(0, 0)]]
cbuffer FrameData : register(b0, space0) {
    uint trianglesCount;
    float3 _padding0;
}

[shader("compute")]
[numthreads(256, 1, 1)]
void main(uint3 dispatchThreadId : SV_DispatchThreadID)
{
    uint ti = dispatchThreadId.x;
    if (ti >= trianglesCount)
        return;

    uint3 idx = IndicesBuffer[ti];
    float3 v0 = VerticesBuffer[idx.x];
    float3 v1 = VerticesBuffer[idx.y];
    float3 v2 = VerticesBuffer[idx.z];

    TrianglesBuffer[ti] = buildAccelTriangle(v0, v1, v2);
}
