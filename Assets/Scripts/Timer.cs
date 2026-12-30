using UnityEngine;
using UnityEngine.UI;

//Секундомер

    public class Timer : MonoBehaviour
    {
        [HideInInspector]  public float _time = 0;
        public Text timetext;

    private void Start()
        {
            timetext.text = _time.ToString();
        }

        private void Update()
        {
            _time += Time.deltaTime;
            timetext.text = Mathf.Round(_time).ToString();
        }
    }