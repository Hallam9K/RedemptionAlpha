sampler Texture : register(s0);
sampler Noise : register(s1);

texture Mask;
sampler2D MaskSampler = sampler_state
{
    Texture = <Mask>;

    MinFilter = Linear;
    MagFilter = Linear;
    MipFilter = None;

    AddressU = Clamp;
    AddressV = Clamp;
};


float Time;
float Strength = 0.2;
float MaskStrength = 1.0;
float2 OffsetR = float2(0.1, 0.2);
float2 OffsetG = float2(0.005, 0);
float2 OffsetB = float2(-0.1, -0.2);

struct VertexInput
{
    float4 Position : POSITION;
    float2 Texture : TEXCOORD0;
    float4 Color : COLOR0;
};

struct VertexOutput
{
    float4 Position : POSITION;
    float2 Texture : TEXCOORD0;
    float4 Color : COLOR0;
};

float4 Pixel(VertexOutput input) : SV_Target0
{
    // Sample noise
    float4 noise = (tex2D(Noise, float2(Time * 0.005 + input.Texture.x, Time * 0.005 + input.Texture.y)) - 0.5);
    float2 coords = input.Texture + noise.xy;

    // Calculate shifts
    float2 shiftR = input.Texture + (noise.xy * Strength * OffsetR) + (noise.xy * Strength); // Red channel shift
    float2 shiftG = input.Texture + (noise.xy * Strength * OffsetG) + (noise.xy * Strength); // Green channel shift
    float2 shiftB = input.Texture + (noise.xy * Strength * OffsetB) + (noise.xy * Strength); // Blue channel shift
    float2 shiftA = input.Texture + (noise.xy * Strength); // Alpha channel shift, samples the color at the uv coordinates modified only by the distortion, nothing else
    
    // Sample color, calculate luminosity
    float4 cr = tex2D(Texture, shiftR);
    float4 cg = tex2D(Texture, shiftG);
    float4 cb = tex2D(Texture, shiftB);
    float4 ca = tex2D(Texture, shiftA);
    
    // Calculate color (greyscale)
    float4 color;
    
    color.r = (cr.r + cr.g + cr.b) / 3.0;
    color.g = (cg.r + cg.g + cg.b) / 3.0;
    color.b = (cb.r + cb.g + cb.b) / 3.0;
    color.a = ca.a;
    
    //Sample Mask
    float4 mask = tex2D(MaskSampler, input.Texture);
    float4 screen = tex2D(Texture, input.Texture);
    return lerp(screen, color, mask.a * MaskStrength);
}

technique ShaderTechnique
{
    pass ShaderPass
    {
        PixelShader = compile ps_3_0 Pixel();
    }
};