using UnityEngine;

public class BasketPlayer : MonoBehaviour
{
    public float moveSpeed = 8f;
    private float halfWidth;

    private void Start()
    {
        halfWidth = GetComponent<Collider2D>().bounds.extents.x;
    }

    private void Update()
    {
        if (FruitCatcherGame.Instance == null ||
            !FruitCatcherGame.Instance.IsPlaying())
            return;

        float direction = 0f;

        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
            direction -= 1f;

        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
            direction += 1f;

        Vector3 position = transform.position;
        position.x += direction * moveSpeed * Time.deltaTime;

        Camera cam = Camera.main;
        float screenHalfWidth = cam.orthographicSize * cam.aspect;
        position.x = Mathf.Clamp(position.x,
            -screenHalfWidth + halfWidth,
            screenHalfWidth - halfWidth);

        transform.position = position;
    }

    public void ResetPosition()
    {
        transform.position = new Vector3(0f, -3.75f, 0f);
    }
}
