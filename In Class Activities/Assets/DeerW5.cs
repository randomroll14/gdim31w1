using UnityEngine;
using UnityEngine.AI;

public class DeerW5 : MonoBehaviour
{
    [SerializeField] private GameObject objectToWalkTowards;

    void Start()
    {
        NavMeshAgent deerMesh = GetComponent<NavMeshAgent>();
        Vector3 locationToMoveTo = objectToWalkTowards.GetComponent<Transform>().position;
        deerMesh.SetDestination(locationToMoveTo);
    }
}
