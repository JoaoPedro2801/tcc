#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

float GenerateValue(int i)
{
    return frac(sin(i * 2964.5654) * 2938.6238);
}

float2 GenerateDirection(float2 baseDirection, float spread, float seed)
{
    float baseAngle = atan2(baseDirection.y, baseDirection.x);
    float variation = lerp(-spread, spread, seed);
    float finalAngle = baseAngle + variation;
    return float2(cos(finalAngle), sin(finalAngle));
}

void SineWaves_float(float3 positionWS, float amountOfWaves, float2 amplitudeRange, float2 lengthRange, float time, float2 baseDirection, float spread, out float Displacement, out float3 newNormal)
{
    float waveHeight = 0.0;
    float amplitude;
    float length;
    float2 direction;
    float valueGenerated;
    float totalAmplitude;
    float cosTheta;
    float partialX = 0.0;
    float partialZ = 0.0;

    for(int i = 0; i < (int)amountOfWaves; i++)
    {
        float randLen = GenerateValue(i * 1.234);
        float randAmp  = GenerateValue(i * 4.567);
        float randDir  = GenerateValue(i * 3.141);

        length = lerp(lengthRange.x, lengthRange.y, randLen);
        amplitude = lerp(amplitudeRange.x, amplitudeRange.y, randAmp);
        direction = GenerateDirection(baseDirection, spread, randDir);
        float3 newDirection = float3(direction.x, 0, direction.y);
        totalAmplitude += amplitude;

        float k = (2.0 * PI) / length;
        float omega = sqrt(9.8 * k);

        float y = sin(k * dot(positionWS, normalize(newDirection)) + time * omega) * amplitude;
        waveHeight += y;

        cosTheta = cos(k * dot(positionWS, normalize(newDirection)) + time * omega);
        partialX += amplitude * cosTheta * k * direction.x;
        partialZ += amplitude * cosTheta * k * direction.y;
    }
    
    float scaleFactor = 0.0;
    if (totalAmplitude > 0.0)
    {
        scaleFactor = amplitudeRange.y / totalAmplitude;
    }
    partialX *= scaleFactor;
    partialZ *= scaleFactor;

    Displacement = waveHeight * scaleFactor;
    float3 auxNormal = float3(-partialX, 1, -partialZ);
    newNormal = normalize(auxNormal);
}