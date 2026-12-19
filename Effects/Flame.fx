sampler uImage0 : register(s0);
sampler noiseTexture : register(s1);

float2 uImageSize0;
float4 uSourceRect;

float Pi = 3.141592;
float noiseIntensity;
float2 noiseOffset;
float progress;
float fadeoutFactor = 10;
float opacityFactor = 0.1;
float visibleRatio = 0.25;

float4 PixelShaderFunction(float4 sampleColor : COLOR0, float2 coords : TEXCOORD0) : COLOR0
{
    float2 uv = float2(coords.x, (coords.y * uImageSize0.y - uSourceRect.y) / uSourceRect.w);
    
    float4 tex = tex2D(uImage0, coords);
    float4 noise = tex2D(noiseTexture, (coords + noiseOffset) * 0.5);

    float2 centerCoords = uv * 2 - 1;
    float distFromCenter = dot(centerCoords, centerCoords);
    float opacity1 = saturate(((noise.r * noiseIntensity + distFromCenter * (1 - noiseIntensity)) - progress) * fadeoutFactor);
    
    float2 direction = (1, 1);
    float ratio = acos(dot(direction, centerCoords) / (length(direction) * length(centerCoords))) / (Pi * 2);
    float opacity2 = smoothstep(0.5 * (1 - visibleRatio), 0.5 * (1 + visibleRatio), ratio);
    
    return tex * sampleColor * opacity1 * pow(opacity2, opacityFactor);
}
technique Technique1
{
    pass AutoloadPass
    {
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}