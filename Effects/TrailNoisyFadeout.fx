matrix transformMatrix;

texture sampleTexture;
sampler2D samplerTex = sampler_state
{
    texture = <sampleTexture>;
    magfilter = LINEAR;
    minfilter = LINEAR;
    mipfilter = LINEAR;
    AddressU = wrap;
    AddressV = wrap;
};
texture noiseTexture;
sampler2D noiseTex = sampler_state
{
    texture = <noiseTexture>;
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

float flip;
float flipY;
float progress;
float colorBorder;
float outlineWidth;
float2 noiseResolution;
float4 lineColor;

float4 PixelShaderFunction(VertexShaderOutput input) : COLOR0
{
    float2 coords = input.TexCoords;
    float u = 1 - coords.x;
    float4 color = tex2D(samplerTex, float2(u, coords.y *= flip));
    color.a = color.r;
    
    float4 noise = tex2D(noiseTex, coords * noiseResolution);
    float opacity = saturate(noise.r + coords.x - 1 + progress * 2);
    color *= opacity < colorBorder ? 0 : 1;
    
    float borderOpacity = abs(opacity - colorBorder) < outlineWidth ? 1 : 0;
    float4 outline = lineColor * borderOpacity;
    color += outline * color.a;
    
    return color * input.Color;
}

technique Technique1
{
    pass PrimitivesPass
    {
        VertexShader = compile vs_3_0 VertexShaderFunction();
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
};