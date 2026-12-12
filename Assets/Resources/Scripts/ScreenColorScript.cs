using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class ScreenColorScript : MonoBehaviour
{
    public Volume volume;
    public Bloom bloom;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Bloom temp;
        if (volume.profile.TryGet<Bloom>(out temp))
        {
            bloom = temp;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (bloom.tint.value != Color.white || bloom.intensity.value != 0.5f)
        {
            bloom.tint.value = Color.Lerp(bloom.tint.value, Color.white, 1f * Time.deltaTime);
            bloom.intensity.value = Mathf.Lerp(bloom.intensity.value, 0.2f, 5f * Time.deltaTime);
        }
            
    }
}
