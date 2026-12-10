
using System.Collections.Generic;
using UnityEngine;

public class ParticleManager : MonoBehaviour
{
    public static ParticleManager instance;

    [SerializeField] int poolSize = 10;

    Dictionary<ParticleSystem, List<ParticleSystem>> pools = new();

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public ParticleSystem PlayParticle(
        ParticleSystem prefab,
        Vector3 position,
        Color particleColor)
    {
        if (!pools.ContainsKey(prefab))
        {
            pools[prefab] = new List<ParticleSystem>();

            for (int i = 0; i < poolSize; i++)
            {
                ParticleSystem particles = Instantiate(prefab, transform);
                particles.gameObject.SetActive(false);
                pools[prefab].Add(particles);
            }
        }

        ParticleSystem selected = null;

        foreach (ParticleSystem particles in pools[prefab])
        {
            if (!particles.gameObject.activeSelf)
            {
                selected = particles;
                break;
            }
        }

        // All particles are currently in use.
        if (selected == null)
            return null;

        selected.transform.position = position;

        var main = selected.main;
        main.startColor = particleColor;

        selected.gameObject.SetActive(true);
        selected.Play();

        return selected;
    }

    void Update()
    {
        foreach (var pool in pools.Values)
        {
            foreach (ParticleSystem particles in pool)
            {
                if (particles.gameObject.activeSelf &&
                    !particles.IsAlive())
                {
                    particles.gameObject.SetActive(false);
                }
            }
        }
    }
}
