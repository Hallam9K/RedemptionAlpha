sampler uImage0 : register(s0);
sampler uImage1 : register(s1);
float3 uColor;
float3 uSecondaryColor;
float uOpacity;
float uSaturation;
float uRotation;
float uTime;
float4 uSourceRect;
float2 uWorldPosition;
float uDirection;
float3 uLightSource;
float2 uImageSize0;
float2 uImageSize1;
float2 uTargetPosition;
float4 uLegacyArmorSourceRect;
float2 uLegacyArmorSheetSize;

float4 PixelShaderFunction(float4 sampleColor : COLOR0, float2 coords : TEXCOORD0) : COLOR0
{
    float4 color = tex2D(uImage0, coords);
    float4 up = tex2D(uImage0, coords + float2(0.0f, 2 / uImageSize0.y));
    float4 down = tex2D(uImage0, coords - float2(0.0f, 2 / uImageSize0.y));
    float4 left = tex2D(uImage0, coords + float2(2 / uImageSize0.x, 0.0f));
    float4 right = tex2D(uImage0, coords - float2(2 / uImageSize0.x, 0.0f));
    
    float glowOpacity = 0;
    if(color.a == 0)
        glowOpacity = up.a + down.a + left.a + right.a;
    float4 glow = float4(uColor * glowOpacity, glowOpacity / 4);
    
    float luminosity = (color.r + color.g + color.b) / 3;
    color.rgb = uSecondaryColor * luminosity;

    return color * sampleColor * color.a + glow * sampleColor * glowOpacity;
}

technique Technique1
{
    pass DyePass
    {
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}