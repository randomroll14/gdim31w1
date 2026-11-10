using UnityEngine;

// Write the BatW6 class here.
public class BatW6 : MonoBehaviour
{
    [SerializeField] private float speed = 3f;
    [SerializeField] private GameObject player;

    public void StartChase()
    {
        transform.position = Vector3.MoveTowards(transform.position, player.transform.position, speed * Time.deltaTime);
    }

    public void StopChase()
    {
        transform.position = Vector3.MoveTowards(transform.position, player.transform.position, 0);
    }
}
