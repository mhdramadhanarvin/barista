using UnityEngine;

// Runtime UI tokens shared by the scene builder (HUD + world labels) and runtime scripts (pip/ring/glow colours,
// motion). Values are sRGB hex from assets/_palette.sculta (paint_cream, paint_sage, walnut, brass); brass is an
// accent only, never body text. One home for both build-time and play-time styling.
public static class UiTheme
{
    // Colors
    public static readonly Color Cream = Hex(0xF5EBDC);
    public static readonly Color CreamDeep = Hex(0xE3D5BF);   // secondary text on sage
    public static readonly Color Ink = Hex(0x2B1D14);
    public static readonly Color Sage = Hex(0x263A2E);
    public static readonly Color Walnut = Hex(0x4A2F1E);
    public static readonly Color Brass = Hex(0xC99A4B);
    public static readonly Color Rust = Hex(0xB4492F);
    public static readonly Color Leaf = Hex(0x4F7A4A);
    public static readonly Color Muted = new Color(0.45f, 0.40f, 0.33f);   // captions on cream
    public static readonly Color Scrim = new Color(Ink.r, Ink.g, Ink.b, 0.6f);
    public const float PanelAlpha = 0.86f;

    // Type
    public const float Caption = 18, Body = 24, Label = 32, Metric = 48, Hero = 72;

    // Space and radii
    public const float XS = 4, S = 8, M = 16, L = 24, XL = 32;
    public const float RSm = 12, RMd = 20, RLg = 28;

    // Motion (seconds)
    public const float Press = 0.12f, Panel = 0.2f;

    // Ease-out cubic, clamped.
    public static float Ease(float t)
    {
        t = Mathf.Clamp01(t);
        float inv = 1f - t;
        return 1f - inv * inv * inv;
    }

    static Color Hex(int rgb) => new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f);
}
