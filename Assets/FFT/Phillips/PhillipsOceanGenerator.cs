using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering;

public class PhillipsOceanGenerator : MonoBehaviour
{
    public ComputeShader computeShader;
    public RenderTexture renderTexture;
    public RenderTexture timeEvolvedTex;
    public RenderTexture PingTex;
    public RenderTexture PongTex;
    public RenderTexture NormalPingTex;
    public RenderTexture NormalPongTex;
    public RenderTexture SlopeSpectrumlTex;
    public RenderTexture NormalTex;
    public RenderTexture DisplacementSpectrumTex;
    public RenderTexture DisplacementPingTex;
    public RenderTexture DisplacementPongTex;
    public float lambda = 1.0f;
    public float amplitudeConstant;
    public Vector2 windDirection;
    public float windSpeed;
    public float patchSize;
    public RawImage rawImage;
    private float m = 2;
    private float s;
    public int N; 
    public float heightScale = 1.0f;
    public float normalStrength = 0.5f;

    private int kernelInit;
    private int kernelUpdate;
    private int kernelBitRevHor;
    private int kernelBitRevVert;
    private int kernelIFFTHor;
    private int kernelIFFTVert;
    private int kernelCenterCorrection;
    private int kernelSlopeSpectrum;
    private int kernelGenerateNormalMap;
    private int kernelHorizDisp;

    public Material oceanMaterial;

    void Start()
    {
        kernelInit = computeShader.FindKernel("CSMain");
        kernelUpdate = computeShader.FindKernel("TimeEvolution");
        kernelBitRevHor = computeShader.FindKernel("BitReversal_Horizontal");
        kernelBitRevVert = computeShader.FindKernel("BitReversal_Vertical");
        kernelIFFTHor = computeShader.FindKernel("IFFT_Horizontal");
        kernelIFFTVert = computeShader.FindKernel("IFFT_Vertical");
        kernelCenterCorrection = computeShader.FindKernel("CenterCorrection");
        kernelSlopeSpectrum = computeShader.FindKernel("GenerateSlopeSpectrum");
        kernelGenerateNormalMap = computeShader.FindKernel("GenerateNormalMap");
        kernelHorizDisp = computeShader.FindKernel("HorizontalDisplacementSpectrum");

        renderTexture = new RenderTexture(256, 256, 0, RenderTextureFormat.ARGBFloat);
        renderTexture.enableRandomWrite = true;
        renderTexture.Create();

        timeEvolvedTex = new RenderTexture(256, 256, 0, RenderTextureFormat.ARGBFloat);
        timeEvolvedTex.enableRandomWrite = true;
        timeEvolvedTex.Create();

        PingTex = new RenderTexture(256, 256, 0, RenderTextureFormat.ARGBFloat);
        PingTex.enableRandomWrite = true;
        PingTex.wrapMode = TextureWrapMode.Repeat;
        PingTex.Create();

        PongTex = new RenderTexture(256, 256, 0, RenderTextureFormat.ARGBFloat);
        PongTex.enableRandomWrite = true;
        PongTex.wrapMode = TextureWrapMode.Repeat;
        PongTex.Create();

        NormalPingTex = new RenderTexture(256, 256, 0, RenderTextureFormat.ARGBFloat);
        NormalPingTex.enableRandomWrite = true;
        NormalPingTex.Create();

        NormalPongTex = new RenderTexture(256, 256, 0, RenderTextureFormat.ARGBFloat);
        NormalPongTex.enableRandomWrite = true;
        NormalPongTex.Create();

        SlopeSpectrumlTex = new RenderTexture(256, 256, 0, RenderTextureFormat.ARGBFloat);
        SlopeSpectrumlTex.enableRandomWrite = true;
        SlopeSpectrumlTex.Create();

        NormalTex = new RenderTexture(256, 256, 0, RenderTextureFormat.ARGBFloat);
        NormalTex.enableRandomWrite = true;
        NormalTex.filterMode = FilterMode.Bilinear;
        NormalTex.wrapMode = TextureWrapMode.Repeat;
        NormalTex.Create();

        DisplacementSpectrumTex = new RenderTexture(256, 256, 0, RenderTextureFormat.ARGBFloat);
        DisplacementSpectrumTex.enableRandomWrite = true;
        DisplacementSpectrumTex.Create();

        DisplacementPingTex = new RenderTexture(256, 256, 0, RenderTextureFormat.ARGBFloat);
        DisplacementPingTex.enableRandomWrite = true;
        DisplacementPingTex.wrapMode = TextureWrapMode.Repeat;
        DisplacementPingTex.Create();

        DisplacementPongTex = new RenderTexture(256, 256, 0, RenderTextureFormat.ARGBFloat);
        DisplacementPongTex.enableRandomWrite = true;
        DisplacementPongTex.wrapMode = TextureWrapMode.Repeat;
        DisplacementPongTex.Create();

        computeShader.SetTexture(kernelInit, "Result", renderTexture);

        computeShader.SetTexture(kernelUpdate, "H0Tex", renderTexture);
        computeShader.SetTexture(kernelUpdate, "H0ktTex", timeEvolvedTex);

        computeShader.SetTexture(kernelBitRevHor, "H0ktTex", timeEvolvedTex);
        computeShader.SetTexture(kernelBitRevHor, "PingTex", PingTex);
        computeShader.SetTexture(kernelBitRevHor, "NormalPingTex", NormalPingTex);
        computeShader.SetTexture(kernelBitRevHor, "SlopeSpectrumlTex", SlopeSpectrumlTex);
        computeShader.SetTexture(kernelBitRevHor, "DisplacementSpectrumTex", DisplacementSpectrumTex);
        computeShader.SetTexture(kernelBitRevHor, "DisplacementPingTex", DisplacementPingTex);

        computeShader.SetTexture(kernelBitRevVert, "PingTex", PingTex);
        computeShader.SetTexture(kernelBitRevVert, "PongTex", PongTex);
        computeShader.SetTexture(kernelBitRevVert, "NormalPingTex", NormalPingTex);
        computeShader.SetTexture(kernelBitRevVert, "NormalPongTex", NormalPongTex);
        computeShader.SetTexture(kernelBitRevVert, "DisplacementPingTex", DisplacementPingTex);
        computeShader.SetTexture(kernelBitRevVert, "DisplacementPongTex", DisplacementPongTex);

        computeShader.SetTexture(kernelIFFTHor, "PingTex", PingTex);
        computeShader.SetTexture(kernelIFFTHor, "NormalPingTex", NormalPingTex);
        computeShader.SetTexture(kernelIFFTHor, "DisplacementPingTex", DisplacementPingTex);

        computeShader.SetTexture(kernelIFFTVert, "PongTex", PongTex);
        computeShader.SetTexture(kernelIFFTVert, "NormalPongTex", NormalPongTex);
        computeShader.SetTexture(kernelIFFTVert, "DisplacementPongTex", DisplacementPongTex);

        computeShader.SetTexture(kernelCenterCorrection, "PongTex", PongTex);
        computeShader.SetTexture(kernelCenterCorrection, "NormalPongTex", NormalPongTex);
        computeShader.SetTexture(kernelCenterCorrection, "DisplacementPongTex", DisplacementPongTex);

        computeShader.SetTexture(kernelSlopeSpectrum, "SlopeSpectrumlTex", SlopeSpectrumlTex);
        computeShader.SetTexture(kernelSlopeSpectrum, "H0ktTex", timeEvolvedTex);

        computeShader.SetTexture(kernelGenerateNormalMap, "NormalPongTex", NormalPongTex);
        computeShader.SetTexture(kernelGenerateNormalMap, "NormalTex", NormalTex);

        computeShader.SetTexture(kernelHorizDisp, "H0ktTex", timeEvolvedTex);
        computeShader.SetTexture(kernelHorizDisp, "DisplacementSpectrumTex", DisplacementSpectrumTex);

        computeShader.SetInt("N", N);
        computeShader.SetFloat("heightScale", heightScale);
        computeShader.SetFloat("normalStrength", normalStrength);
        computeShader.SetFloat("amplitude", amplitudeConstant);
        computeShader.SetFloat("windSpeed", windSpeed);
        computeShader.SetFloat("patchSize", patchSize);
        computeShader.SetVector("windDirection", windDirection);
        computeShader.Dispatch(kernelInit, renderTexture.width / 8, renderTexture.height / 8, 1);

        rawImage.texture = NormalTex;

        oceanMaterial.SetTexture("_DisplacementMap", PongTex);
        oceanMaterial.SetTexture("_NormalMap", NormalTex);
        Invoke(nameof(LogSlopeStats), 2f); 
    }

    void Update()
    {
        computeShader.SetFloat("time", Time.time);
        computeShader.SetFloat("lambda", lambda);
        computeShader.Dispatch(kernelUpdate, timeEvolvedTex.width / 8, timeEvolvedTex.height / 8, 1);

        computeShader.Dispatch(kernelHorizDisp, DisplacementSpectrumTex.width / 8, DisplacementSpectrumTex.height / 8, 1);

        computeShader.Dispatch(kernelSlopeSpectrum, SlopeSpectrumlTex.width / 8, SlopeSpectrumlTex.height / 8, 1);

        computeShader.Dispatch(kernelBitRevHor, PingTex.width / 8, PingTex.height / 8, 1);
        
        s = math.log2(N);

        for (int i = 1; i <= s; i++)
        {
            m = math.pow(2, i);
            computeShader.SetInt("m", (int)m);
            computeShader.Dispatch(kernelIFFTHor, PingTex.width / 8, PingTex.height / 8, 1);
        }

        computeShader.SetTexture(kernelBitRevVert, "PongTex", PongTex);
        computeShader.Dispatch(kernelBitRevVert, PongTex.width / 8, PongTex.height / 8, 1);
        for (int j = 1; j <= s; j++)
        {
            m = math.pow(2, j);
            computeShader.SetInt("m", (int)m);
            computeShader.Dispatch(kernelIFFTVert, PongTex.width / 8, PongTex.height / 8, 1);
        }

        computeShader.Dispatch(kernelCenterCorrection, PongTex.width / 8, PongTex.height / 8, 1);

        computeShader.Dispatch(kernelGenerateNormalMap, NormalTex.width / 8, NormalTex.height / 8, 1);
    }

    void LogSlopeStats()
{
    AsyncGPUReadback.Request(NormalPongTex, 0, req =>
    {
        if (req.hasError) return;
        var data = req.GetData<Vector4>();
        float maxX = 0, maxZ = 0;
        for (int i = 0; i < data.Length; i++)
        {
            maxX = Mathf.Max(maxX, Mathf.Abs(data[i].x));
            maxZ = Mathf.Max(maxZ, Mathf.Abs(data[i].z));
        }
        Debug.Log($"max |slopeX| = {maxX}   max |slopeZ| = {maxZ}");
    });
}
}
