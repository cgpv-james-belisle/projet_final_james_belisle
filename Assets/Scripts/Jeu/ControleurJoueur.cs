using UnityEngine;
using UnityEngine.InputSystem;
/// <summary>
/// Classe gérant les contrôles de joueur sur son avatar et la caméra à la première personne
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class ControleurJoueur : MonoBehaviour
{
    //Tous les extraits de code traitant du mouvement du joueur et de la caméra sont empruntés à ce tutoriel youtube: https://youtu.be/v_ncMFEoHTg?si=6MaxwKT96vmI9iP-
    private Camera cameraJoueur;
    private CharacterController controlleurJoueur;

    [SerializeField]
    private float sensibiliteCamera = 0.2f;

    #region Mouvement et inputs
    [SerializeField]
    private float vitesseMarche = 4.0f; //3.5f est la vitesse de marche des clients

    private float mouvementActuel = 0.0f;
    private Vector3 directionMouvement = Vector3.zero; //Initialiser rapidement
    private float angleCamera = 0.0f;
    [SerializeField]
    private float limitAngleCamera = 90.0f;

    private InputAction inputMouvement;
    private InputAction inputCamera;

    [SerializeField]
    private GameObject interfaceOptions;

    [SerializeField]
    private PlayerInput playerInput;

    #endregion

    private bool afficherOptions;
    /// <summary>
    /// Détermine si le modèle du joueur tourne avec la souris ou non
    /// </summary>
    private bool rotationJoueur; 

    /// <summary>
    /// Singleton de la classe, puisqu'elle n'est utilisée qu'une seule fois
    /// </summary>
    public static ControleurJoueur Instance {  get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        afficherOptions = false;
        rotationJoueur = true;
        //Seul la caméra a ce composant, donc aucun problème pour utiliser cette ligne
        cameraJoueur = GetComponentInChildren<Camera>();
        controlleurJoueur = GetComponent<CharacterController>();
        //J'utilise les actions de base du playerinput d'unity pour ce script
        inputMouvement = InputSystem.actions.FindAction("Move");
        inputCamera = InputSystem.actions.FindAction("Look");
        mouvementActuel = vitesseMarche;
        VerouillerSouris();

        InputAction actionOptions = playerInput.actions.FindAction("Player/Options");
        actionOptions.performed += AfficherOptions;
    }
    /// <summary>
    /// Méthode qui permet la vue à la première personne avec contrôle de caméra
    /// </summary>
    public void VerouillerSouris()
    {
        //Vérification au cas où assigner le curseur à locked deux fois d'affilée cause des problèmes
        if (Cursor.lockState == CursorLockMode.None)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            rotationJoueur = true;
        }
    }
    /// <summary>
    /// Méthode qui permet l'interaction avec l'interface
    /// </summary>
    public void DeverouillerSouris()
    {
        if (Cursor.lockState == CursorLockMode.Locked){
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            rotationJoueur = false;
        }
    }
    /// <summary>
    /// Méthode qui permet d'alterner entre afficher et cacher le menu options durant le jeu
    /// </summary>
    /// <param name="contexte">Le contexte de l'action du joueur</param>
    private void AfficherOptions(InputAction.CallbackContext contexte)
    {
        //Pour faire un toggle
        afficherOptions = !afficherOptions;
        if (afficherOptions == true){
            ControleurJeu.Instance.PauserJeu();
            DeverouillerSouris();
            interfaceOptions.SetActive(true);
        } else
        {
            ControleurJeu.Instance.ContinuerJeu();
            VerouillerSouris();
            interfaceOptions.SetActive(false);
        }

    }
    
        

    // Update is called once per frame
    void Update()
    {
        Vector2 mouvement = inputMouvement.ReadValue<Vector2>();
        Vector2 sourisDelta = Mouse.current.delta.ReadValue();
        GestionMouvement(mouvement);
        GestionSouris(sourisDelta);
    }
    /// <summary>
    /// Méthode qui gère le déplacement du joueur selon ses touches
    /// </summary>
    /// <param name="mouvement">Matrice du mouvement du joueur sur X, Y, et Z</param>
    private void GestionMouvement(Vector2 mouvement)
    {
        Vector3 avant = transform.forward;
        Vector3 droite = transform.right;
        float valeurBaseY = directionMouvement.y;

        Vector2 vitesse = new Vector2(mouvement.y * mouvementActuel, mouvement.x * mouvementActuel);
        directionMouvement = (avant * vitesse.x) + (droite * vitesse.y);
        directionMouvement.y = valeurBaseY;

        controlleurJoueur.Move(directionMouvement*Time.deltaTime);
    }
    /// <summary>
    /// Méthode qui gère la rotation de la caméra et du modèle du joueur
    /// </summary>
    /// <param name="sourisDelta">Mouvement de la souris</param>
    private void GestionSouris(Vector2 sourisDelta)
    {
        //Petit détail pour la qualité de vie selon moi: le mouvement de la caméra suit pas la souris en mode libre.
        if (rotationJoueur)
        {
            angleCamera += -sourisDelta.y * sensibiliteCamera;
            angleCamera = Mathf.Clamp(angleCamera, -limitAngleCamera, limitAngleCamera);

            cameraJoueur.transform.localRotation = Quaternion.Euler(angleCamera, 0, 0);
            transform.rotation *= Quaternion.Euler(0, sourisDelta.x * sensibiliteCamera, 0);
        }
        
    }
}
