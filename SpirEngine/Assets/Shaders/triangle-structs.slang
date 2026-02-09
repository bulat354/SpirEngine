struct TriangleAccel {
    float4 row_u;
    float4 row_v;
    float4 row_w;
}

TriangleAccel buildAccelTriangle(float3 v0, float3 v1, float3 v2) {
    float3 e1 = v1 - v0; // Edge 1 -> 0
    float3 e2 = v2 - v0; // Edge 2 -> 0
    float3 normal = cross(e1, e2);

    float det = dot(normal, normal); // normal squared length
    float invDet = 1.0f / det;

    float3 ru = cross(e2, normal) * invDet;
    float3 rv = cross(normal, e1) * invDet;
    float3 rw = normal * invDet;

    TriangleAccel result;
    result.row_u = float4(ru, -dot(ru, v0));
    result.row_v = float4(rv, -dot(rv, v0));
    result.row_w = float4(rw, -dot(rw, v0));
    return result;
}

struct TriangleHitInfo {
    bool hit;
    float t;
    float2 uv;
    float3 point;
    float3 normal;
}

float affineDot(float4 row, float3 p)
{
    return dot(row.xyz, p) + row.w;
}

TriangleHitInfo intersectRayTriangleBW_backfaceCull(float3 o, float3 d, TriangleAccel tri) {
    const float EPSILON = 1e-10f;
    TriangleHitInfo hit = TriangleHitInfo(false, 0, float2(0), float3(0), float3(0));

    float ow = affineDot(tri.row_w, o);
    float dw = dot(tri.row_w.xyz, d);
    if (dw < EPSILON)
        return hit;

    float tNum = -ow;
    if (tNum < EPSILON)
        return hit;

    float ou = affineDot(tri.row_u, o);
    float du = dot(tri.row_u.xyz, d);
    float uNum = (ou * dw - ow * du);
    if (uNum < EPSILON || uNum > dw - EPSILON)
        return hit;

    float ov = affineDot(tri.row_v, o);
    float dv = dot(tri.row_v.xyz, d);
    float vNum = (ov * dw - ow * dv);
    if (vNum < EPSILON || uNum + vNum > dw - EPSILON)
        return hit;

    float inv = 1.0f / dw;
    hit.hit = true;
    hit.t = tNum * inv;
    hit.uv = float2(uNum, vNum) * inv;
    hit.point = o + d * hit.t;
    hit.normal = normalize(tri.row_w.xyz);
    return hit;
}

TriangleHitInfo intersectRayTriangleBW(float3 o, float3 d, TriangleAccel tri) {
    const float EPSILON = 1e-10f;
    TriangleHitInfo hit = TriangleHitInfo(false, 0, float2(0), float3(0), float3(0));

    float ow = affineDot(tri.row_w, o);
    float dw = dot(tri.row_w.xyz, d);
    float s = sign(dw);
    float absdw = abs(dw);
    if (absdw < EPSILON)
        return hit;

    float tNum = -ow * s;
    if (tNum < EPSILON)
        return hit;

    float ou = affineDot(tri.row_u, o);
    float du = dot(tri.row_u.xyz, d);
    float uNum = (ou * dw - ow * du) * s;
    if (uNum < EPSILON || uNum > absdw - EPSILON)
        return hit;

    float ov = affineDot(tri.row_v, o);
    float dv = dot(tri.row_v.xyz, d);
    float vNum = (ov * dw - ow * dv) * s;
    if (vNum < EPSILON || uNum + vNum > absdw - EPSILON)
        return hit;

    float inv = 1.0f / absdw;
    hit.hit = true;
    hit.t = tNum * inv;
    hit.uv = float2(uNum, vNum) * inv;
    hit.point = o + d * hit.t;
    hit.normal = normalize(tri.row_w.xyz);
    return hit;
}
