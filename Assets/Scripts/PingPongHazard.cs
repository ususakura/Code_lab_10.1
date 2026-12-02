using UnityEngine;

public class PingPongHazard : MonoBehaviour
{
    public float speed = 2f;
    float direction = 1f;
  

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.right * 2f * direction * Time.deltaTime);

        if (transform.position.x > 9f)
        {
            direction = -1f;
        }
        else if (transform.position.x < -9f)
        {
            direction = 1f;
        }
        
    }
}
