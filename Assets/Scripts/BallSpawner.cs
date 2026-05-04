using UnityEngine;

public class BallSpawner : MonoBehaviour
{
    public GameObject ballPrefab;
    public Transform firePoint, player;
    public float spawnRate = 2f, ballSpeed = 5f;
    public Color ballColor = Color.white;

    void Start() => InvokeRepeating(nameof(SpawnBall), 1f, spawnRate);

    void SpawnBall()
    {
        var ball = Instantiate(ballPrefab, firePoint.position, Quaternion.identity);

        ball.GetComponent<Renderer>().material.color = ballColor;

        var dir = (player.position - firePoint.position).normalized;
        dir += new Vector3(Random.Range(-0.1f, 0.1f), 0, 0);

        var b = ball.GetComponent<Ball>();
        b.speed = ballSpeed;
        b.Move(dir.normalized);
    }
}