using UnityEngine;

namespace CTScanner.Imaging
{
    // Represents raw CT data (Hounsfield Units essentially)
    public class CTSlice
    {
        public float[] rawData; // 0.0 to 1.0 (Normalized HU)
        public int width;
        public int height;
        public float zPos;

        public CTSlice(int w, int h, float z)
        {
            width = w;
            height = h;
            zPos = z;
            rawData = new float[w * h];
        }
    }

    public static class SliceGenerator
    {
        // 0.0 = Air (-1000 HU)
        // 0.5 = Water (0 HU)
        // 1.0 = Dense Bone (+1000 HU)
        
        public static CTSlice GenerateSliceData(int width, int height, float zPos)
        {
            CTSlice slice = new CTSlice(width, height, zPos);
            float center = width / 2.0f;
            
            // Anatomical Variation based on Z
            // Z ranges 0..200mm roughly in our sim
            
            float skullRadius = width * 0.35f;
            float brainRadius = width * 0.30f;
            
            // Perlin offsets
            float zScale = zPos * 0.05f;

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                    float val = 0.05f; // Baseline Air/Noise

                    // Noise background (Air noise)
                    val += Mathf.PerlinNoise(x * 0.1f, y * 0.1f) * 0.02f;

                    // 1. Skull Bone (High Density ~0.9)
                    // Deform skull slightly
                    float deform = Mathf.Sin(Mathf.Atan2(y-center, x-center) * 3f + zScale) * 5f;
                    
                    if (dist < skullRadius + deform)
                    {
                        if (dist > brainRadius + deform)
                        {
                            // Bone
                            val = 0.95f;
                        }
                        else
                        {
                            // 2. Brain Tissue (Soft ~0.4 - 0.6)
                            float tissueStructure = Mathf.PerlinNoise(x * 0.05f, y * 0.05f + zScale);
                            val = 0.45f + (tissueStructure * 0.15f);

                            // 3. Ventricles (Fluid ~0.5 / Water)
                            // Butterfly shape approximation
                            float dx = Mathf.Abs(x - center);
                            float dy = y - center; // signed
                            // Simple shape check
                            if (dx < 30 && Mathf.Abs(dy) < 15)
                            {
                                // Darker fluid
                                val = 0.35f; 
                            }
                            
                            // 4. Tumor / Lesion (Random based on Z)
                            // Let's put a "tumor" at Z=100 (+/- 10)
                            if (Mathf.Abs(zPos - 100) < 10)
                            {
                                float tx = center + 40;
                                float ty = center + 20;
                                if (Vector2.Distance(new Vector2(x,y), new Vector2(tx, ty)) < 15)
                                {
                                    val = 0.65f; // Dense lesion
                                }
                            }
                        }
                    }

                    slice.rawData[y * width + x] = val;
                }
            }
            return slice;
        }

        public static Color[] ApplyWindowLevel(CTSlice slice, float window, float level)
        {
            // Input Val is 0..1
            // Window/Level also mapped to 0..1 range for simplicity in this Sim
            // Normal CT: Level=40HU, Window=80HU
            // Here: Level=0.5, Window=0.1
            
            Color[] pixels = new Color[slice.width * slice.height];
            
            float min = level - (window / 2.0f);
            float max = level + (window / 2.0f);
            float range = max - min;
            if (range < 0.001f) range = 0.001f;

            for (int i = 0; i < slice.rawData.Length; i++)
            {
                float v = slice.rawData[i];
                float displayVal = (v - min) / range;
                displayVal = Mathf.Clamp01(displayVal);
                pixels[i] = new Color(displayVal, displayVal, displayVal, 1.0f);
            }
            return pixels;
        }
    }
}
