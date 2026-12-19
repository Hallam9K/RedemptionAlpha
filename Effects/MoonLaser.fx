float uTime;
float repeats;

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


float4 PixelShaderFunction(VertexShaderOutput input) : COLOR0
{
    float2 coords = input.TexCoords;
    float2 uv = float2(coords.x *= -repeats, coords.y);

    float4 color0 = input.Color * clamp(sin(coords.y * 3.1415), 0, 0.5);
    float4 color1 = input.Color * clamp(sin(coords.y * 3.1415) * 1.5 - 0.5, 0, 1);
    float4 color2 = input.Color.a * clamp(sin(coords.y * 3.1415) * 2 - 1, 0, 1);

    float4 noise1 = tex2D(samplerTex0, uv + float2(uTime, 0));
    noise1.a = noise1.r;
    
    float4 noise2 = tex2D(samplerTex1, uv + float2(uTime, 0));
    noise2.a = noise2.r;

    return color0 + color1 * noise1 + color2 + color2 * noise2;
}
technique Technique1
{
    pass PrimitivesPass
    {
        VertexShader = compile vs_3_0 VertexShaderFunction();
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
};