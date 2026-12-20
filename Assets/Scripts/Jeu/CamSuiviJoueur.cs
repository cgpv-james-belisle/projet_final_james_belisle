using UnityEngine;

/// <summary>
/// Classe de base assignée à la caméra du jeu pour qu
/// </summary>
public class CamSuiviJoueur : MonoBehaviour
{
    [SerializeField]
    private Transform posCamera;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = posCamera.position;
    }
}
