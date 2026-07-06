using UnityEngine;

public static class MathfExtension
{
    public static float Remap(float input, float minA, float maxA, float minB, float maxB)
    {
        float t = Mathf.InverseLerp(minA, maxA, input);
        return Mathf.Lerp(minB, maxB, t);
    }
    public static float Remap(float input, Vector2 a, Vector2 b)
    {
        float t = Mathf.InverseLerp(a.x, a.y, input);
        return Mathf.Lerp(b.x, b.y, t);
    }
    public static float Clamp(float value, Vector2 clamp)
    {
        if (value < clamp.x)
        {
            value = clamp.x;
        }
        else if (value > clamp.y)
        {
            value = clamp.y;
        }

        return value;
    }
}
