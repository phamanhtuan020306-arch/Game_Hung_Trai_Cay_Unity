using UnityEngine;

public class FallingItem : MonoBehaviour
{
    public bool isBomb;
    public int points = 10;
    public float fallSpeed = 3.2f;

    private void Update()
    {
        if (FruitCatcherGame.Instance == null ||
            !FruitCatcherGame.Instance.IsPlaying())
            return;

        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime);

        if (transform.position.y < -6f)
            Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (FruitCatcherGame.Instance == null ||
            !FruitCatcherGame.Instance.IsPlaying())
            return;

        if (isBomb)
            FruitCatcherGame.Instance.LoseLife();
        else
            FruitCatcherGame.Instance.AddScore(points);

        Destroy(gameObject);
    }
}
