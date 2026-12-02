using UnityEngine;

public class HazardController : MonoBehaviour
{
    // for loop and array to track
    [SerializeField]GameObject[] prefab;
    [SerializeField]Vector3[] position;
    GameObject[] clones = new GameObject[2];
   
    //direction for pingpong harzard
    float direction = 1f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < 2; i++)
        {
            clones[i] = Instantiate(prefab[i], position[i], Quaternion.identity);
        }
    }

    // Update is called once per frame
    void Update()
    {
        // reset movement
        clones[0].transform.Translate(Vector3.right * 2f * Time.deltaTime);

        if (clones[0].transform.position.x > 9f)
        {
            resetPosition(0);
        }
        
        
        //pingpong movement
        clones[1].transform.Translate(Vector3.right * 2f * direction * Time.deltaTime);

        if ( clones[1].transform.position.x > 9f)
        {
            direction = -1f;
        }
        else if ( clones[1].transform.position.x < -9f)
        {
            direction = 1f;
        }
    }

    void resetPosition(int i)
    {
        clones[i].transform.position = position[i];
    }
}
