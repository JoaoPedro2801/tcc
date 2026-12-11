#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

float GenerateValue(float x)
{
    return frac(sin(x * 2964.5654) * 2938.6238);
}

float2 GenerateDirection(float2 baseDirection, float spread, float seed)
{
    float baseAngle = atan2(baseDirection.y, baseDirection.x);
    float variation = lerp(-spread, spread, seed);
    float finalAngle = baseAngle + variation;
    return float2(cos(finalAngle), sin(finalAngle));
}

void GerstnerWaves_float(float3 positionWS, float amountOfWaves, float2 amplitudeRange, float2 lengthRange, float time, float2 baseDirection, float spread, out float DisplacementY, out float DisplacementX, out float DisplacementZ, out float3 newNormal)
{
    float waveHeight = 0.0;
    float waveXDisplacement = 0.0;
    float waveZDisplacement = 0.0;
    float amplitude;
    float length;
    float steepness;
    float2 direction;
    float totalAmplitude = 0.0;

    float3 tangent = float3(1.0, 0.0, 0.0);
    float3 binormal = float3(0.0, 0.0, 1.0);

    for(int i = 0; i < (int)amountOfWaves; i++)
    {
        float randLen = GenerateValue(i * 1.234);
        float randAmp  = GenerateValue(i * 4.567);
        float randDir  = GenerateValue(i * 3.141);
        float randStp  = GenerateValue(i * 9.365); 

        length = lerp(lengthRange.x, lengthRange.y, randLen);
        amplitude = lerp(amplitudeRange.x, amplitudeRange.y, randAmp);
        direction = GenerateDirection(baseDirection, spread, randDir);
        float3 newDirection = float3(direction.x, 0.0, direction.y);
        totalAmplitude += amplitude;

        float k = (2.0 * PI) / length;
        float omega = sqrt(9.8 * k);

        float maxSteepnessLimit = 1.0 / (k * amplitude);
        
        float finalStp = randStp;
        if (randStp > 0.9) 
        {
            finalStp = 1.0;
        }

        steepness = finalStp * maxSteepnessLimit;

        float theta = k * dot(positionWS, normalize(newDirection)) + time * omega;
        
        float y = sin(theta) * amplitude;
        waveHeight += y;

        float x = cos(theta) * amplitude * steepness * direction.x;
        waveXDisplacement += x;
        
        float z = cos(theta) * amplitude * steepness * direction.y;
        waveZDisplacement += z;

        float WA = k * amplitude;
        
        tangent.x -= steepness * WA * direction.x * direction.x * sin(theta);
        tangent.y += WA * direction.x * cos(theta);
        tangent.z -= steepness * WA * direction.x * direction.y * sin(theta);

        binormal.x -= steepness * WA * direction.x * direction.y * sin(theta);
        binormal.y += WA * direction.y * cos(theta);
        binormal.z -= steepness * WA * direction.y * direction.y * sin(theta);
    }
    
    float scaleFactor = 1.0;
    if (totalAmplitude > 0.0)
    {
        scaleFactor = amplitudeRange.y / totalAmplitude;
    }

    DisplacementY = waveHeight * scaleFactor;
    DisplacementX = waveXDisplacement * scaleFactor;
    DisplacementZ = waveZDisplacement * scaleFactor;
    
    tangent.y *= scaleFactor;
    binormal.y *= scaleFactor;
    tangent.z *= scaleFactor;
    binormal.x *= scaleFactor;

    tangent.x = 1.0 + (tangent.x - 1.0) * scaleFactor;
    binormal.z = 1.0 + (binormal.z - 1.0) * scaleFactor; 

    newNormal = normalize(cross(binormal, tangent));
}