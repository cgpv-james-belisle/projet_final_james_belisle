using UnityEngine;

/// <summary>
/// Classe gérant l'état lorsque le client patiente en file.
/// </summary>
public class EtatAttenteFile : EtatClient
{
    public override void OnEntrer(Client client)
    {
        //Puisqu'il attend, il ne bouge plus.
        client.AnimateurModele.SetBool("Deplacement", false);
    }
    public override EtatClient OnExecuter(Client client)
    {
        if (client.Agent.pathPending)
            return this;
        // Si le chemin n'est pas fait complètement et que l'on est encore loins de la destination, on se déplace
        if (!client.Agent.hasPath && client.Agent.remainingDistance > 0.1f)
        {
            return new EtatDeplacement();
        }
        return this;
    }

    public override void OnSortir(Client client)
    {

    }
}
