#include "triangle-structs.slang"

struct Ray {
    float3 origin;
    float3 direction;
    float3 invDir;
}

static const uint SAMPLES = 4;
static const float INV_SAMPLES = 1.0f / SAMPLES;
static const float2 R2_ALPHA = float2(0.7548776662466927f, 0.5698402909980532f);
static const float2 R2_SAMPLES[4] = {
    frac(float2(0.5f) + float(1) * R2_ALPHA),
    frac(float2(0.5f) + float(2) * R2_ALPHA),
    frac(float2(0.5f) + float(3) * R2_ALPHA),
    frac(float2(0.5f) + float(4) * R2_ALPHA),
};

struct CameraData {
    float3 position;
    float halfTanFovY;

    float3 forward;
    float halfTanFovX;

    float3 up;
    float invScreenWidth;
    
    float3 right;
    float invScreenHeight;

    Ray generateCameraRay(float2 pixelCoord) {
        float horizontal = (pixelCoord.x * invScreenWidth - 1) * this.halfTanFovX;
        float vertical = -(pixelCoord.y * invScreenHeight - 1) * this.halfTanFovY;

        float3 direction = this.forward + horizontal * this.right + vertical * this.up;

        return Ray(this.position, normalize(direction));
    }
}

struct HitInfo {
    bool hit;

    MeshObject meshObject;
    float t;
    float2 uv;
    float3 point;
    float3 normal;

    __init(TriangleHitInfo h, MeshObject obj) {
        hit = h.hit;
        t = h.t;
        uv = h.uv;
        point = h.point;
        normal = h.normal;
        meshObject = obj;
    }
}

struct MeshObject {
    float4x4 objectToWorld;
    float4x4 worldToObject;

    uint meshTrianglesOffset;
    uint meshTrianglesCount;

    float2 _padding;
}

TriangleHitInfo intersectRayTriangleMT(Ray ray, float3 v0, float3 v1, float3 v2) {
    const float EPSILON = 1e-10f;
    TriangleHitInfo hit = TriangleHitInfo(false, 0, float2(0), float3(0), float3(0));

    float3 e1 = v1 - v0;
    float3 e2 = v2 - v0;

    float3 pvec = cross(ray.direction, e2);            // D × e2
    float  det  = dot(e1, pvec);                // e1 · (D × e2)

    if (abs(det) < 1e-30f)
        return hit;

    float invDet = 1.0f / det;

    float3 tvec = ray.origin - v0;               // O - v0
    float  u    = dot(tvec, pvec) * invDet;     // β₁

    if (u < EPSILON || u > 1.0f - EPSILON)
        return hit;

    float3 qvec = cross(tvec, e1);              // (O - v0) × e1
    float  v    = dot(ray.direction, qvec) * invDet;   // β₂

    if (v < EPSILON || u + v > 1.0f - EPSILON)
        return hit;

    float t = dot(e2, qvec) * invDet;
    if (t < EPSILON)
        return hit;

    hit.hit = true;
    hit.t = t;
    hit.uv = float2(u, v);
    hit.point = ray.origin + t * ray.direction;
    hit.normal = cross(e1, e2);
    return hit;
}
