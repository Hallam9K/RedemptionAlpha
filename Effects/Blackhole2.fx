texture sampleTexture;
sampler2D samplerTex = sampler_state
{
    texture = <sampleTexture>;
    magfilter = LINEAR;
    minfilter = LINEAR;
    mipfilter = LINEAR;
    AddressU = Clamp;
    AddressV = Clamp;
};

float coreThreshold;
float edgeSoftness;

float glowIntensity;
float4 glowColor;
float ringIntensity;
float ringWidth;
float4 ringColor;

matrix transformMatrix;

struct VertexShaderInput
{
    float4 Position : POSITION;
    float2 TexCoords : TEXCOORD0;
    float4 Color : COLOR0;
};

struct VertexShaderOutput
{
    float4 Position : POSITION;
    float2 TexCoords : TEXCOORD0;
    float4 Color : COLOR0;
};

VertexShaderOutput VertexShaderFunction(VertexShaderInput input)
{
    VertexShaderOutput output;
    
    output.Color = input.Color;
    output.TexCoords = input.TexCoords;
    output.Position = mul(input.Position, transformMatrix);

    return output;
}
float4 PixelShaderFunction(VertexShaderOutput input) : COLOR0
{
    float alpha = tex2D(samplerTex, input.TexCoords).r;
    float core = smoothstep(coreThreshold - edgeSoftness, coreThreshold + edgeSoftness, alpha);
    
    float glow = alpha * (1 - core) * glowIntensity;
    float ring = exp(-pow((alpha - coreThreshold) / ringWidth, 2)) * ringIntensity;
    
    float3 resultGlow = glowColor.rgb * glow * (1.0 - core);
    float3 resultRing = ringColor.rgb * ring * (1.0 - core);
    float resultAlpha = saturate(core + glow + ring);

    return float4(resultGlow + resultRing, resultAlpha);
}

technique Blackhole
{
    pass P0
    {
        VertexShader = compile vs_3_0 VertexShaderFunction();
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
};