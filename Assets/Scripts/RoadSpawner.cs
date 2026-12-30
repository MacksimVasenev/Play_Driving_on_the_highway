using UnityEngine;

//Бесконечная дорога

public class RoadSpawner : MonoBehaviour
{
    public Transform Points;
    public GameObject Prefabs;

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Gplayer")
        {
            Instantiate(Prefabs, Points.position, Quaternion.identity);
        }
    }
}