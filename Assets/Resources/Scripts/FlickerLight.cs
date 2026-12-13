using UnityEngine;
// This script makes a light flicker by randomly changing its intensity over time.
public class FlickerLight : MonoBehaviour
{
    private Light myLight;
    public float minIntensity = .5f;
    public float maxIntensity = 10f;
    public float minDelay = 0.02f;
    public float maxDelay = 0.2f;
    private bool isFlickering = true;
    private float normalIntensity;

    void Start()
        {
            myLight = GetComponent<Light>();
            normalIntensity = myLight.intensity;
            StartCoroutine(Flicker());
        }

    private System.Collections.IEnumerator Flicker()
    {
        while (isFlickering)
        {
            myLight.intensity = Random.Range(minIntensity, maxIntensity);
            yield return new WaitForSeconds(Random.Range(minDelay, maxDelay));
        }
    }

    public void StopFlickering()
    {
        isFlickering = false;
        myLight.intensity = normalIntensity;
    }
}
