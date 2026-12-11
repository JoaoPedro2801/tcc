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

void GerstnerWaves_float(float3 positionWS, float amountOfWaves, float baseAmplitude, float baseWaveNumber, float amplitudeMultiplier, float waveNumberMultiplier, float baseSteepness, float time, float2 baseDirection, float spread, float steepnessMultiplier, out float DisplacementY, out float DisplacementX, out float DisplacementZ, out float3 newNormal)
{
    float waveYDisplacement = 0.0;
    float waveXDisplacement = 0.0;
    float waveZDisplacement = 0.0;
    float amplitude = baseAmplitude;
    float waveNumber = baseWaveNumber;
    float2 direction;
    float steepnessFraction = baseSteepness / amountOfWaves;
    float normalX = 0;
    float normalY = 1;
    float normalZ = 0;

    int n = max(1, amountOfWaves / 35);
    int aux;

    for(int i = 0; i < (int)amountOfWaves; i++)
    {
        float seed  = GenerateValue(i * 5.742);
        direction = GenerateDirection(baseDirection, spread, seed);
        float3 newDirection = float3(direction.x, 0.0, direction.y);
        float omega = sqrt(9.8 * waveNumber);
        float Q_limit = 1.0 / (waveNumber * amplitude);
        float Q = min(steepnessFraction, Q_limit);
        Q = Q * steepnessMultiplier;

        float theta = waveNumber * dot(positionWS, normalize(newDirection)) - time * omega;
        
        float y = sin(theta) * amplitude;
        waveYDisplacement += y;

        float x = cos(theta) * amplitude * Q * direction.x;
        waveXDisplacement += x;
        
        float z = cos(theta) * amplitude * Q * direction.y;
        waveZDisplacement += z;

        normalX += -(amplitude * waveNumber * direction.x * cos(theta));
        normalY += - (amplitude * waveNumber * Q * sin(theta) * ((direction.x * direction.x) + (direction.y * direction.y)));
        normalZ += -(amplitude * waveNumber * direction.y * cos(theta));

        aux = (i + 1) % n;
        if (aux == 0)
        {
            amplitude *= amplitudeMultiplier;
            waveNumber *= waveNumberMultiplier;
        }
    }

    DisplacementY = waveYDisplacement;
    DisplacementX = waveXDisplacement;
    DisplacementZ = waveZDisplacement;
    
    float3 auxNormal = float3(normalX, normalY, normalZ);
    newNormal = normalize(auxNormal);
}