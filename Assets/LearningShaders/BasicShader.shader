//#1

// ShaderLab is a Unity-specific wrapper language that connects Unity's materials with the actual shader code
Shader "CustomShaders/BasicShader"
{
    Properties
    {
        // Property types include Float, Integer, Color, Vector, Texture2D, Texture3D, Cubemap, Texture2DArray, CubemapArray
        // Syntax to declare: _NameOfProperty("Name of Property Displayed", PropertyType) = (default value)
        _BaseColor("Base Color", Color) = (1, 1, 1, 1)
    }
    SubShader
    {
        Tags
        {
            // This block contaisn key-value pair of data used to determine how and when to use a given a SubShader or Pass
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
        }

        Pass
        {
            // Here is where the actual shader code will be, which is used to draw and is written in High Level Shader Language (HLSL)
            //Start HLSL code block
            // Vertex Shader: Runs on every vertex. In this step the shader deals with where the mesh should be drawn on the screen. It takes every vertex of the mesh and transforms it from object space to clip space 
            // Fragment Shader: Runs on every pixel. In this step the pixels will be colored.
            HLSLPROGRAM
            // We need to tell the graphics API which functions to use as vertex and fragment shaders
            #pragma vertex vert
            #pragma fragment frag

            // Include Useful library
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            // Define properties used inside the shader (c-like syntax)
            float4 _BaseColor;

            // hold the variables that are passed from the mesh to the vertex shader (name can be anything but usually it's called appdata, VertexInput or Attributes)
            struct appdata
            {
                // To the graphics API the name chosen is meaningless so we give it a Semantic it will know we wanna pull some specific data into the variable
                float4 positionOS : POSITION; // to get the vertex position data
            };

            // We use this struct (vertex to fragment) to determine which data is passed from the vertex shader to the fragment shader
            struct v2f
            {
                float4 positionCS : SV_POSITION; // tells the rasterizer which position data to use when converting the mesh into pixels
            };

            // Now we can write the vertex shader
            // In this case we use v2f as the return type and pass an appdata v as parameter (v for vertex)
            v2f vert(appdata v)
            {
                v2f o = (v2f)0; // sets a default value
                // We need to apply the transformation between object space positions and clip space positions
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                return o;
            }

            // Now comes the fragment shader
            // the return type is float4 because we are just outputting a color to the screen
            float4 frag(v2f i) : SV_TARGET // refers to the screen output color
            {
                return _BaseColor;
            }

            


            // End block
            ENDHLSL
        }
    }
}