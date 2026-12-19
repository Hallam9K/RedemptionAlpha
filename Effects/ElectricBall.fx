sampler uImage0 : register(s0);
sampler noiseTexture : register(s1);

float2 noiseImageSize;

float baseRatio;
float baseWidth;
float baseContrast;
float baseIntensity;

float peakRatio;
float peakContrast;
float peakIntensity;

float progress;
float uColor;
float Pi = 3.141592;
float4 PixelShaderFunction(float4 sampleColor : COLOR0, float2 coords : TEXCOORD0) : COLOR0
{
    float2 centerCoords = coords * 2 - 1;
    float distFromCenter = dot(centerCoords, centerCoords);
    float baseColor = pow(smoothstep(0, baseRatio, distFromCenter), baseContrast);
    if (distFromCenter > baseRatio)
        baseColor = 1 - smoothstep(baseRatio, baseRatio + baseWidth, distFromCenter);
    
    float2 direction = (1, 1);
    float ratio = acos(dot(direction, centerCoords) / (length(direction) * length(centerCoords))) / (Pi * 2);
    float4 noise = tex2D(noiseTexture, float2(ratio, progress) * noiseImageSize);
    
    float distFactor = pow(smoothstep(0, peakRatio, distFromCenter), peakContrast);
    float peakColor = distFactor * noise.r;
    if (distFromCenter > peakRatio)
        peakColor = (1 - smoothstep(peakRatio, 1, distFromCenter)) * noise.r;

    float4 tex = tex2D(uImage0, coords);
    baseColor *= uColor * baseIntensity;
    peakColor *= uColor * peakIntensity;
    return tex * (baseColor + peakColor) * sampleColor;
}
technique Technique1
{
    pass AutoloadPass
    {
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}