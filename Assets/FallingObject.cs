using UnityEngine;

public class FallingObject : MonoBehaviour
{
    public float fallSpeed = 3f;
    public float bottomLimit = -5f; 

    void Update()
    {
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime);

        if (transform.position.y < bottomLimit)
        {
            GameManager.Instance.SubtractScore(1);
            
            Destroy(gameObject);
        }
    }
}