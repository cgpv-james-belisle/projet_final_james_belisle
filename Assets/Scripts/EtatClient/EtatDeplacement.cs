using UnityEngine;

public class EtatDeplacement : EtatClient
{
    public override void OnEntrer(Client client)
    {
        client.AnimateurModele.SetBool("Deplacement", true);
        Debug.Log("Entrer"); //Il semblerait que la machine à état lance entrer trop souvent
    }
    public override EtatClient OnExecuter(Client client)
    {
        //Contrairement ça ce que je croyais, rigidbody ne donne pas la vélocité de l'objet s'il a navMeshAgent dessus, il faut demander à l'agent à la place.
        if (client.Agent.velocity.magnitude == 0.0f)
        {
            return new EtatAttenteFile();
        }
        
        return this;
    }

    public override void OnSortir(Client client)
    {
        client.AnimateurModele.SetBool("Deplacement", false);
    }
}
