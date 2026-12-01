using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BarrePatience : MonoBehaviour
{
    private float niveauPatience;
    private float patienceMax;

    private InterfaceClient interfaceClient;
    private Image devantBarre;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        niveauPatience = patienceMax;
    }

    private IEnumerator CoroutineDrainPatience()
    {
        
        patienceMax--;
        yield return new WaitForSeconds(1.0f);
        if (patienceMax<=0)
        {

            yield break;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (gameObject.activeSelf)
        {
            StartCoroutine(CoroutineDrainPatience());
            devantBarre.fillAmount = niveauPatience/patienceMax;
        }
    }
}
