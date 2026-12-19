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
float2 noiseRepeat;
float sharpness;
float2 progress;
float opacityBorder;
float outlineWidth;
float4 lineColor;

float4 PixelShaderFunction(VertexShaderOutput input) : COLOR0
{
    float2 coords = input.TexCoords;
    float u = 1 - coords.x;
    float4 color = tex2D(samplerTex, float2(u, coords.y *= flip));
    color.a = color.r;
    
    float4 noise = tex2D(noiseTex, coords * noiseRepeat);
    float a = noise.r + u.x * sharpness - sharpness;
    float b = noise.r - u.x * sharpness + sharpness + 1;
    float fadeInProgress = saturate(a + progress.x * (sharpness + 2));
    float fadeOutProgress = saturate(b - progress.y * (sharpness + 2));
    float opacity = saturate(fadeInProgress * fadeOutProgress);
    color *= opacity < opacityBorder ? 0 : 1;
    
    float borderOpacity = abs(opacity - opacityBorder) < outlineWidth ? 1 : 0;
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