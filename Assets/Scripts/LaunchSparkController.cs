
using UnityEngine;

public class LaunchSparkController : MonoBehaviour
{
    [Header("Particle Systems")]
    [SerializeField] private ParticleSystem launch;
    [SerializeField] private ParticleSystem sparks;

    [Header("Spark Settings")]
    [SerializeField, Range(1, 100)]
    private float sparksPerSecond = 45f;

    [SerializeField] private float horizontalSpread = 0.35f;
    [SerializeField] private float downwardSpeed = 0.8f;

    private ParticleSystem.Particle[] launchParticles;
    private float emissionAccumulator;

    private void Awake()
    {
        if (launch == null || sparks == null)
        {
            Debug.LogError("Launch와 Sparks를 연결해주세요.", this);
            enabled = false;
            return;
        }

        launchParticles = new ParticleSystem.Particle[
            Mathf.Max(1, launch.main.maxParticles)
        ];
    }

    private void Update()
    {
        int count = launch.GetParticles(launchParticles);

        if (count == 0)
        {
            emissionAccumulator = 0f;
            return;
        }

        emissionAccumulator += sparksPerSecond * Time.deltaTime;

        int emitCount = Mathf.FloorToInt(emissionAccumulator);
        emissionAccumulator -= emitCount;

        for (int i = 0; i < emitCount; i++)
        {
            // 여러 발사체가 있다면 그중 하나를 선택
            int index = Random.Range(0, count);

            Vector3 position = launchParticles[index].position;

            // 작은 불꽃이 주변으로 퍼지면서 아래로 떨어짐
            Vector3 velocity = new Vector3(
                Random.Range(-horizontalSpread, horizontalSpread),
                Random.Range(-downwardSpeed, 0.2f),
                Random.Range(-horizontalSpread, horizontalSpread)
            );

            ParticleSystem.EmitParams spark =
                new ParticleSystem.EmitParams();

            spark.position = position;
            spark.velocity = velocity;

            sparks.Emit(spark, 1);
        }
    }
}
