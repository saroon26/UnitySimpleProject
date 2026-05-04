using UnityEngine;
using UnityEngine.SceneManagement;

public class Move : MonoBehaviour
{
    
    public float moveSpeed = 5f;
    private float moveInput;
    public AudioSource pickupSound;
    public Score scoreManager;
    public float maxTime = 15f;
    float timer = 0f;
    public GameObject winPanel;

    void Update()
    {
        moveInput = Input.GetAxis("Horizontal");
        transform.Translate(Vector3.right * -moveInput * moveSpeed * Time.deltaTime);

        timer += Time.deltaTime;

        if (timer >= maxTime)
        {
            Time.timeScale = 0f;
            winPanel.SetActive(true);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {
            pickupSound.Play();
            scoreManager.AddScore(1);
            Destroy(collision.gameObject);
        }
    }
}