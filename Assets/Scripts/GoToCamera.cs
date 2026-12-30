using UnityEngine;


//Следование камры за игроком (машиной)
public class GoToCamera : MonoBehaviour
{
    private Vector3 camOffSet = new Vector3(0f, 3.0f, -2.0f);
    private Transform pTarget;

    private void Start()
    {
        pTarget = GameObject.FindWithTag("Gplayer").transform;
    }

    private void LateUpdate()
    {
        this.transform.position = pTarget.TransformPoint(camOffSet);
        this.transform.rotation = Quaternion.Euler(13.431f, 0f, 0f);
    }
}