using UnityEngine;

public class ParticleHelper : MonoBehaviour
{
    public static ParticleSystem playParticle(ParticleSystem particlePrefab, Vector3 position, Color particleColor)
    {
        ParticleSystem particles = Instantiate(particlePrefab, position, Quaternion.identity);
        var main = particles.main;
        main.startColor = particleColor;
        return particles;
    }
}