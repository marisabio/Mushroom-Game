using EasyTextEffects;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonHoverEvent : MonoBehaviour
{
    private TextEffect textEffect;

    void Start()
    {
        textEffect = GetComponentInChildren<TextEffect>();
    }

    public void StartTextWigleEffect()
    {
        textEffect.StartManualEffects();
    }

    public void StopTextWigleEffect()
    {
        textEffect.StopManualEffects();
    }
}
