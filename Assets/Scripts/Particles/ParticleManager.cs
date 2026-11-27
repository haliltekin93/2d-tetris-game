using UnityEngine;

public class ParticleManager : MonoBehaviour
{
    public ParticleSystem[] allEfects;

    private void Start()
    {
        allEfects = GetComponentsInChildren<ParticleSystem>();
    }

    public void PlayEffect() 
    {
        foreach (ParticleSystem effect in allEfects)
        {
            effect.Stop();
            effect.Play();

        }
    }
}
