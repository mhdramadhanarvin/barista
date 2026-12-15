using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Writes a TMP text on in play mode: characters appear in reading order, each fading in like a chalk stroke.
// Edit mode shows the full text.
[RequireComponent(typeof(TMP_Text))]
public class ChalkWriter : MonoBehaviour
{
    public float charsPerSecond = 18f;
    public float fadeSeconds = 0.15f;
    public float startDelay = 0.5f;

    IEnumerator Start()
    {
        var tmp = GetComponent<TMP_Text>();
        tmp.ForceMeshUpdate();
        var info = tmp.textInfo;
        var order = new List<int>();
        for (int i = 0; i < info.characterCount; i++)
        {
            if (info.characterInfo[i].isVisible)
            {
                order.Add(i);
            }
        }
        var end = order.Count / charsPerSecond + fadeSeconds;
        for (float t = -startDelay; ; t += Time.deltaTime)
        {
            for (int n = 0; n < order.Count; n++)
            {
                var ch = info.characterInfo[order[n]];
                var a = (byte)(255 * Mathf.Clamp01((t - n / charsPerSecond) / fadeSeconds));
                var cols = info.meshInfo[ch.materialReferenceIndex].colors32;
                for (int v = 0; v < 4; v++)
                {
                    cols[ch.vertexIndex + v].a = a;
                }
            }
            tmp.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
            if (t > end)
            {
                yield break;
            }
            yield return null;
        }
    }
}
