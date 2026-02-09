#include "structs.slang"

struct VSInput {
    float2 position : Position;
};

struct VSOutput {
    float4 position : SV_Position;
};

[shader("vertex")]
VSOutput vertexMain(VSInput input) {
    VSOutput output;
    output.position = float4(input.position, 0, 1);
    return output;
}


// ======================================== Fragment Shader ==========================================

[[vk::binding(0, 0)]]
cbuffer FrameData : register(b0, space0)
{
    CameraData camera;

    int meshObjectsCount;
    float3 fd_padding0;
}

// [[vk::binding(0, 1)]]
// StructuredBuffer<float3> VerticesBuffer : register(t0, space1);
// [[vk::binding(1, 1)]]
// StructuredBuffer<uint3> IndicesBuffer : register(t1, space1);
[[vk::binding(0, 1)]]
RWStructuredBuffer<TriangleAccel> TrianglesBuffer : register(u0, space2);

[[vk::binding(0, 2)]]
StructuredBuffer<MeshObject> MeshObjects : register(t0, space3);

[shader("fragment")]
float4 fragmentMain(VSOutput input) : SV_Target {
    float3 result = float3(0);
    for (uint i = 0; i < SAMPLES; i++) {
        var ray = camera.generateCameraRay(input.position.xy + R2_SAMPLES[i]);
        var hit = intersectRayObjectsSimple(ray);
        if (hit.hit)
            result += float3(1 - hit.t * 0.1);
    }
    
    return float4(result * INV_SAMPLES, 1);
}


// ======================================== Fragment Shader Functions ==========================================

HitInfo intersectRayObjectsSimple(Ray ray) {
    HitInfo result;
    result.hit = false;
    
    for (uint i = 0; i < meshObjectsCount; i++) {
        MeshObject meshObj = MeshObjects[i];
        HitInfo hit = intersectRayObjectSimple(meshObj, ray);
        if (hit.hit && (!result.hit || hit.t < result.t))
            result = hit;
    }

    return result;
}

HitInfo intersectRayObjectSimple(MeshObject mesh, Ray ray) {
    HitInfo result;
    result.hit = false;
    if (mesh.meshTrianglesCount == 0)
        return result;

    ray.origin = mul(mesh.worldToObject, float4(ray.origin, 1)).xyz;
    ray.direction = mul(mesh.worldToObject, float4(ray.direction, 0)).xyz;

    for (uint i = 0; i < mesh.meshTrianglesCount; i++) {
        var tri = TrianglesBuffer[i + mesh.meshTrianglesOffset];
        var hit = intersectRayTriangleBW_backfaceCull(ray.origin, ray.direction, tri);
        if (hit.hit && (!result.hit || hit.t < result.t))
            result = HitInfo(hit, mesh);
    }

    result.meshObject = mesh;
    return result;
}

