matrix transformMatrix;
texture uTexture0;
sampler2D samplerTex0 = sampler_state
{
    texture = <uTexture0>;
    magfilter = LINEAR;
    minfilter = LINEAR;
    mipfilter = LINEAR;
    AddressU = wrap;
    AddressV = wrap;
};
texture uTexture1;
sampler2D samplerTex1 = sampler_state
{
    texture = <uTexture1>;
    magfilter = LINEAR;
    minfilter = LINEAR;
    mipfilter = LINEAR;
    AddressU = wrap;
    AddressV = wrap;
};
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
float screwCoord(float x)
{
    float result = 0;
    if (x > 0.5)
        result = 1 - sqrt(2 - x * 2);
    else
        result = sqrt(x * 2);
    
    return result;
}
float uTime;
float repeats;
float intensity;
float4 PixelShaderFunction(VertexShaderOutput input) : COLOR0
{
    float2 coords = input.TexCoords;

    float u = frac(coords.x * 0.66 + uTime * 3);
    float v1 = frac(screwCoord(coords.y) + coords.x * repeats + uTime * 2);
    float v2 = frac(1 - screwCoord(coords.y) + coords.x * repeats + uTime * 2);
    
    float4 trail = tex2D(samplerTex0, float2(u, v1));
    float4 trailUnder = tex2D(samplerTex0, float2(u, v2));
    trail.a = trail.r;
    trailUnder.a = trailUnder.r;

    float opacity = sin(coords.y * 3.1415) * 0.25 + 0.75 - smoothstep(0.5, 1, coords.x);
    
    float4 c = tex2D(samplerTex1, float2(coords.x + uTime * 3, coords.y + uTime * 2));
    c.a = c.r;
    float4 extra = c * input.Color * opacity * 10 * intensity;
    
    float4 base = (0, 0, 0, 0);
    
    if (trail.r < 0.4)
        base = trailUnder * input.Color * opacity * 0.25f * intensity;
        
    if (trail.r >= 0.4)
        base = trail * input.Color * opacity * intensity;

    if (coords.y < 0.1 || coords.y > 0.9)
        base = (0, 0, 0, 0);
    
    return base + extra;
}
technique Technique1
{
    pass PrimitivesPass
    {
        VertexShader = compile vs_3_0 VertexShaderFunction();
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
};