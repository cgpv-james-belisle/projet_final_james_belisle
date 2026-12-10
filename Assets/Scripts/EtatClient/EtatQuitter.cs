using UnityEngine;

public class EtatQuitter : EtatClient
{
    public override void OnEntrer(Client client)
    {

        //On dirige le client vers la sortie
        client.ChangerDestination(FileAttente.Instance.PositionEntree.transform.position);
        client.AnimateurModele.SetBool("Deplacement", true);
    }
    public override EtatClient OnExecuter(Client client)
    {
        //if (client.Agent.velocity.magnitude != 0)
        //{
        //    return new EtatDeplacement();
        //}
        return this;
    }

    public override void OnSortir(Client client)
    {

    }
}
