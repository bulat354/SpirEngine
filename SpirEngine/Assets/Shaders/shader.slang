#include "uniforms.slang"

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

[shader("fragment")]
float4 fragmentMain(VSOutput input) : SV_Target {
    var ray = generateCameraRay(cameraData, input.position.xy);
    return float4(ray.direction, 1);
}
