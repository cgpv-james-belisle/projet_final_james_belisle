using UnityEngine;

public class EtatAttenteFile : EtatClient
{
    public override void OnEntrer(Client client)
    {
        //Puisqu'il attend, il ne bouge plus.
        client.AnimateurModele.SetBool("Deplacement", false);
    }
    public override EtatClient OnExecuter(Client client)
    {
        if (client.Agent.velocity.magnitude > 0.0f)
        {
            return new EtatDeplacement();
        }
        return this;
    }

    public override void OnSortir(Client client)
    {

    }
}
