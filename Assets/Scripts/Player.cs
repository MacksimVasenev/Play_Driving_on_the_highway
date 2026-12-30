using UnityEngine;


//Делаем джвижение игроку (с бесконечным движением прямо)
public class Player : MonoBehaviour
{
    private float speed;
    private float horizontalspeed;
    private float hInput;
    private GameB _gameManager;
    private Timer _timer;

    private void Start()
    {
        _gameManager = GameObject.Find("GameManager1").GetComponent<GameB>();
        _timer = GameObject.Find("GameManager1").GetComponent<Timer>();
    }

    private void FormulaSpeed()
    {
        this.transform.Translate(Vector3.forward * speed * Time.deltaTime);
        hInput = Input.GetAxis("Horizontal") * horizontalspeed;
        this.transform.Translate(Vector3.right * hInput * Time.deltaTime);
    }

    private void Speed()
    {
        speed = 10f;
        horizontalspeed = 5f;
    }

    private void Update()
    {
        Speeding();
        FormulaSpeed();
    }

    private void OnCollisionEnter(Collision collision)
    {
       if (collision.gameObject.tag == "Stina")
        {
            _gameManager.HP -= 1;
        }
    }

    private void Speeding()
    {
        if (_timer._time > 200)
        {
            speed = 20f;
            horizontalspeed = 10f;
        }

        else if (_timer._time > 150)
        {
            speed = 15f;
            horizontalspeed = 7.5f;
        }

        else if (_timer._time > 120)
        {
            speed = 14f;
            horizontalspeed = 7f;
        }

        else if (_timer._time > 90)
        {
            speed = 13f;
            horizontalspeed = 6.5f;
        }

        else if (_timer._time > 60)
        {
            speed = 12f;
            horizontalspeed = 6f;
        }

        else if (_timer._time > 30)
        {
            speed = 11f;
            horizontalspeed = 5.5f;
        }

        else
        {
            Speed();
        }
    }
}