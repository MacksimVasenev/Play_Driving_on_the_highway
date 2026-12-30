using UnityEngine;

//Если у вас в последней битве анимация и музыка расходятся, попробуйте кинуть этот скрипт на _GameManager
public class LimitFPS : MonoBehaviour
{
    public void Start()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
    }
}