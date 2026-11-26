
using UnityEngine;

public class FireworksShowController : MonoBehaviour
{
    [Header("Music")]
    public AudioSource music;

    [Header("Color Prefabs (Project assets)")]
    public GameObject goldPrefab;
    public GameObject bluePrefab;
    public GameObject purplePrefab;
    public GameObject redPrefab;
    public GameObject greenPrefab;

    [Header("Spawn Points (Scene objects)")]
    public Transform spawnLeft;
    public Transform spawnCenter;
    public Transform spawnRight;

    [Header("Show Settings")]
    public float showDuration = 114.75f;
    public float effectLifetime = 8f;

    private enum FireworkColor { Gold, Blue, Purple, Red, Green }
    private enum SpawnLane { Left, Center, Right }

    private struct Shot
    {
        public readonly float time;
        public readonly FireworkColor color;
        public readonly SpawnLane lane;
        public readonly float launchSpeedScale;

        public Shot(
            float time,
            FireworkColor color,
            SpawnLane lane,
            float launchSpeedScale)
        {
            this.time = time;
            this.color = color;
            this.lane = lane;
            this.launchSpeedScale = launchSpeedScale;
        }
    }

    private static readonly Shot[] Schedule =
    {
        new Shot(  3.6f, FireworkColor.Gold,   SpawnLane.Center, 0.90f),
        new Shot( 12.5f, FireworkColor.Blue,   SpawnLane.Left,   1.00f),
        new Shot( 20.7f, FireworkColor.Purple, SpawnLane.Right,  1.08f),
        new Shot( 29.7f, FireworkColor.Gold,   SpawnLane.Center, 0.93f),
        new Shot( 37.2f, FireworkColor.Green,  SpawnLane.Left,   1.12f),
        new Shot( 44.0f, FireworkColor.Gold,   SpawnLane.Right,  1.04f),
        new Shot( 53.2f, FireworkColor.Blue,   SpawnLane.Center, 0.90f),
        new Shot( 61.9f, FireworkColor.Purple, SpawnLane.Left,   1.08f),
        new Shot( 71.3f, FireworkColor.Green,  SpawnLane.Right,  1.15f),
        new Shot( 75.9f, FireworkColor.Gold,   SpawnLane.Center, 1.20f),
        new Shot( 79.5f, FireworkColor.Red,    SpawnLane.Left,   0.95f),
        new Shot( 84.1f, FireworkColor.Blue,   SpawnLane.Right,  1.08f),
        new Shot( 94.2f, FireworkColor.Purple, SpawnLane.Center, 0.92f),
        new Shot(104.0f, FireworkColor.Gold,   SpawnLane.Center, 1.12f)
    };

    private int nextShot;
    private bool finished;

    private void Start()
    {
        if (music == null || music.clip == null)
        {
            Debug.LogError(
                "[Fireworks] Music AudioSource와 AudioClip을 연결하세요.",
                this
            );

            enabled = false;
            return;
        }

        nextShot = 0;
        finished = false;

        music.playOnAwake = false;
        music.loop = false;
        music.Stop();
        music.time = 0f;
        music.Play();
    }

    private void Update()
    {
        if (finished) return;

        if (!music.isPlaying)
        {
            finished = true;
            return;
        }

        // 오디오 재생 시각 확인
        double currentTime =
            (double)music.timeSamples / music.clip.frequency;

        while (nextShot < Schedule.Length &&
               currentTime >= Schedule[nextShot].time)
        {
            Fire(Schedule[nextShot]);
            nextShot++;
        }

        if (currentTime >= showDuration)
        {
            music.Stop();
            finished = true;
        }
    }

    private void Fire(Shot shot)
    {
        GameObject prefab = GetPrefab(shot.color);
        Transform spawn = GetSpawn(shot.lane);

        if (prefab == null || spawn == null)
        {
            Debug.LogWarning(
                $"[Fireworks] {shot.color} 또는 {shot.lane} 연결이 없습니다.",
                this
            );
            return;
        }

        // 프리팹을 지정 위치에 생성
        GameObject instance = Instantiate(
            prefab,
            spawn.position,
            prefab.transform.rotation
        );

        Transform launchObject =
            instance.transform.Find("Launch");

        if (launchObject != null &&
            launchObject.TryGetComponent(out ParticleSystem launch))
        {
            // 발사 속도 배율 변경
            // 실제 폭발 높이는 파티클의 이동 방향과 중력에 따라 달라짐
            var main = launch.main;

            main.startSpeedMultiplier *= 0.90f;

            // Launch만 실행
            launch.Play(false);
        }
        else
        {
            Debug.LogWarning(
                "[Fireworks] 프리팹의 직속 자식 'Launch'를 찾지 못했습니다.",
                instance
            );
        }

        // 이펙트가 끝나면 오브젝트 제거
        Destroy(instance, effectLifetime);
    }

    private GameObject GetPrefab(FireworkColor color)
    {
        switch (color)
        {
            case FireworkColor.Gold: return goldPrefab;
            case FireworkColor.Blue: return bluePrefab;
            case FireworkColor.Purple: return purplePrefab;
            case FireworkColor.Red: return redPrefab;
            case FireworkColor.Green: return greenPrefab;
            default: return null;
        }
    }

    private Transform GetSpawn(SpawnLane lane)
    {
        switch (lane)
        {
            case SpawnLane.Left: return spawnLeft;
            case SpawnLane.Center: return spawnCenter;
            case SpawnLane.Right: return spawnRight;
            default: return null;
        }
    }
}
