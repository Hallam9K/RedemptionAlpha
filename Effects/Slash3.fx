matrix transformMatrix;
bool horizontalFlip;
float xRepeats;
float contrast;
float edgeBorder;
float tipBorderIn;
float tipBorderOut;
float4 tipColor;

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
    if (horizontalFlip)
        coords.y = 1 - coords.y;

    float4 color = tex2D(samplerTex, float2(coords.x * xRepeats, clamp(edgeBorder * coords.y - edgeBorder + 1, 0, 1)));
    float greyscale = (color.r + color.g + color.b) / 3;
    color.a = pow(greyscale, contrast);

    if (coords.y > tipBorderIn && coords.y < tipBorderOut)
    {
        float interpolant = (coords.y - tipBorderIn) / (tipBorderOut - tipBorderIn);
        color = lerp(color, tipColor, interpolant <= 0.5 ? interpolant : 1 - interpolant);
    }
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