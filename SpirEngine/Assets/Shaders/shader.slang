struct VSInput {
    float2 position : Position;
};

struct VSOutput {
    float4 position : SV_Position;
    float4 color : fsin_Color;
};

[shader("vertex")]
VSOutput vertexMain(VSInput input) {
    VSOutput output;
    output.position = float4(input.position, 0, 1);
    output.color = float4(input.position * 0.5 + float2(0.5, 0.5), 0, 1);
    return output;
}

// Fragment Shader
[shader("fragment")]
float4 fragmentMain(VSOutput input) : SV_Target {
    // Orange cube
    return input.color;
}
