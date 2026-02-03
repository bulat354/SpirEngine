#include "structs.slang"

struct CameraData {
    float3 position;
    float tanHalfFovX;

    float3 right;
    float aspectRatio;

    float3 up;
    float _padding1;
    
    float3 forward;
    float _padding2;
}

Ray generateCameraRay(CameraData camera, float2 pixelCoord) {
    float2 ndc = pixelCoord * 2.0 - 1.0;

    float horizontal = ndc.x * camera.tanHalfFovX;
    float vertical = -ndc.y * camera.aspectRatio * camera.tanHalfFovX;

    float3 direction = camera.forward + horizontal * camera.right + vertical * camera.up;

    return Ray(camera.position, normalize(direction));
}
