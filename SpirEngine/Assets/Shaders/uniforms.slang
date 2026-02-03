#include "camera.slang"

[[vk::binding(0, 0)]]
cbuffer FrameData : register(b0, space0)
{
    CameraData cameraData;
    
    uint verticesCount;
    uint indicesCount;
    uint nodesCount;
    uint meshObjectsCount;
}

