using UnityEngine;
public class MoveForward : MonoBehaviour
{
    private float speed = 20.0f;
    private PlayerController playerController;

    void Start() =>
    playerController = GameObject.Find("Player").GetComponent<PlayerController>();

    void Update()
    {
        if (playerController.GameOver == false)
        {
            transform.Translate(Vector3.left * speed * Time.deltaTime);
        }
        if (transform.position.x < -15 && gameObject.CompareTag("Obstacle"))
        {
            Destroy(gameObject);
        }
    }
}
