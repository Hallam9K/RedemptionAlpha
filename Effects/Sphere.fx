sampler uImage0 : register(s0);
float uTime;

float4 PixelShaderFunction(float4 sampleColor : COLOR0, float2 coords : TEXCOORD0) : COLOR0
{
    float x = 2 * coords.x - 1;
    float y = 2 * coords.y - 1;
    if (x * x + y * y > 1)
        return float4(0, 0, 0, 0);

    float angleX = 0.5f + asin(x) / 3.14159 + uTime % 60 / 60;
    float angleY = 0.5f + asin(y) / 3.14159;
    
    if (angleX > 1)
        angleX -= 1;
    
    float2 uv = float2(angleX, angleY);
    float4 color = tex2D(uImage0, uv);
    color.a = color.r;
    
    return color * sampleColor;
}

technique Technique1
{
    pass AutoloadPass
    {
        PixelShader = compile ps_2_0 PixelShaderFunction();
    }
}