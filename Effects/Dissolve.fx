sampler uImage0 : register(s0);
float2 uImageSize0;

texture noiseTexture;
float2 noiseSize;
sampler2D noiseTex = sampler_state
{
    texture = <noiseTexture>;
    magfilter = LINEAR;
    minfilter = LINEAR;
    mipfilter = LINEAR;
    AddressU = clamp;
    AddressV = clamp;
};

float progress;
float4 uSourceRect;
float4 uColor;
float2 noiseStrength;
float discolorSpeed;
float pileHeight;

float4 OriginalPixelShader(float4 color : COLOR0, float2 uv : TEXCOORD0) : COLOR0
{
    float2 pixelPos = uv * uImageSize0;

    float cellX = floor(pixelPos.x / 2.0) * 2.0;
    float cellY = floor(pixelPos.y / 2.0) * 2.0;

    float columnProgress = cellX / max(uImageSize0.x - 2.0, 1.0);
    float rowProgress = cellY / max(uImageSize0.y - 2.0, 1.0);
        
    float randomDelay = tex2D(noiseTex, float2(cellX / 2.0, cellY / 2.0) * noiseSize).r;
    float horizontalDelay = columnProgress * randomDelay * noiseStrength;
    float startTime = rowProgress * 0.68 + horizontalDelay;

    float fallProgress = (progress - startTime) / 0.30;
    
    float4 sampledColor = tex2D(uImage0, uv);
    float tint = smoothstep(-discolorSpeed, 0, fallProgress);
    sampledColor = lerp(sampledColor, sampledColor * uColor, tint);

    if (fallProgress <= 0.0)
        return sampledColor * color;

    return float4(0, 0, 0, 0);
}
float4 ParticlePixelShader(float4 color : COLOR0, float2 uv : TEXCOORD0) : COLOR0
{
    float2 pixelPos = uv * uImageSize0;

    float pixelX = pixelPos.x;
    float pixelY = pixelPos.y;

    float cellX = floor(pixelX / 2.0) * 2.0;

    float fallLimit = min(uSourceRect.w, 64.0);
    float baseY = floor((pixelY - fallLimit) / 2.0) * 2.0;

    float4 result = float4(0, 0, 0, 0);
    float newSourceY = 100;
    bool found = false;
    
    [loop]
    for (int i = 0; i < 33; i++)
    {
        float sourceY = baseY + i * 2.0;

        if (sourceY < 0.0 || sourceY >= uImageSize0.y)
            continue;

        if (sourceY > pixelY)
            continue;

        float columnProgress = cellX / max(uImageSize0.x - 2.0, 1.0);
        float rowProgress = sourceY / max(uImageSize0.y - 2.0, 1.0);
        
        float randomDelay = tex2D(noiseTex, float2(cellX / 2.0, sourceY / 2.0) * noiseSize).r;
        float horizontalDelay = columnProgress * randomDelay * noiseStrength;
        float startTime = rowProgress * 0.68 + horizontalDelay;

        float fallProgress = (progress - startTime) / 0.30;

        if (fallProgress < 0.0)
            fallProgress = 0.0;

        if (fallProgress <= 0.0)
            continue;

        float fallOffset = fallLimit * fallProgress * fallProgress;
        float bottomY = uImageSize0.y - (pileHeight * randomDelay);
        fallOffset = min(fallOffset, max(bottomY - sourceY, 0.0));
        
        float currentY = sourceY + fallOffset;
        float localY = pixelY - currentY;
        
        if (localY < 0.0 || localY >= 2.0)
            continue;

        float2 samplePos = float2(pixelX, sourceY + localY);
        float2 sampleUV = (samplePos + 0.5) / uImageSize0;

        float4 sampledColor = tex2D(uImage0, sampleUV);
        sampledColor = lerp(sampledColor, sampledColor * uColor, 1);

        if (sampledColor.a > 0.001)
        {
            if (sourceY < newSourceY)
            {
                result = sampledColor;
                newSourceY = sourceY;
                found = true;
            }
        }
    }

    if (!found)
        return float4(0, 0, 0, 0);

    return result * color;
}
technique Dissolve
{
    pass P0
    {
        PixelShader = compile ps_3_0 OriginalPixelShader();
    }
    pass P1
    {
        PixelShader = compile ps_3_0 ParticlePixelShader();
    }
}