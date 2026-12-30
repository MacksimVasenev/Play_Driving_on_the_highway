using UnityEngine;

public class BonusesScript : MonoBehaviour
{
    public GameB gameManager_;

    public void Start()
    {
        gameManager_ = GameObject.Find("GameManager1").GetComponent<GameB>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Gplayer")
        {
            Destroy(this.gameObject);
            gameManager_.Items += 1;
        }
    }
}