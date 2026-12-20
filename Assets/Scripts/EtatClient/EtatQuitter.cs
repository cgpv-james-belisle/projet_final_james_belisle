using UnityEngine;
/// <summary>
/// État du client lancé lorsqu'il doit quitter le restaurant
/// </summary>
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
        //On ne traite rien car le client ne revient pas une fois qu'il quitte.
        return this;
    }

    public override void OnSortir(Client client)
    {

    }
}
