matrix transformMatrix;
float uTime;
float4 uColor;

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

float strength;
float repeats;

float4 PixelShaderFunction(VertexShaderOutput input) : COLOR0
{
    float2 coords = input.TexCoords;

    float2 uv = float2(coords.x *= repeats, coords.y);
    
    float4 noise = tex2D(samplerTex0, uv + float2(uTime, 0));
    noise.a = noise.r;
    
    float4 extra = tex2D(samplerTex1, uv + float2(uTime * 2, 0));
    extra.a = extra.r;
    extra *= uColor;
    extra *= clamp(cos(coords.x * 3.1415 / 4) * strength, 0, 1);
    
    float4 c = input.Color + input.Color * noise + extra; //base color + noise + extra
    float opacity = clamp(sin(coords.y * 3.1415) * strength, 0, strength);

    return c * opacity;
}
technique Technique1
{
    pass PrimitivesPass
    {
        VertexShader = compile vs_3_0 VertexShaderFunction();
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
};