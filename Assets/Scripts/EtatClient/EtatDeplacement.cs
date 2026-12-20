using UnityEngine;

/// <summary>
/// Classe gérant l'état dans lequel le client est en mouvement
/// </summary>
public class EtatDeplacement : EtatClient
{
    public override void OnEntrer(Client client)
    {
        client.AnimateurModele.SetBool("Deplacement", true);
    }
    public override EtatClient OnExecuter(Client client)
    {
        //Autres vérification sur le statut du chemin de l'agent, pour ne pas avoir un bug à start, lorsqu'il ne bouge pas, et que le jeu considère cela comme l'état d'attente
        if (client.Agent.pathPending || !client.Agent.hasPath) //Si on est en train de calculer, on reste dans l'état jusqu'il ait un chemin
            return this;
        //Si le chemin n'est pas fini, on reste en déplacement
        if (client.Agent.pathStatus != UnityEngine.AI.NavMeshPathStatus.PathComplete)
            return this;
        //Il faut demander à l'agent s'il ne reste pas du chemin à faire avant d'arriver à destination, puis changer d'état si oui
        if (client.Agent.remainingDistance <=0.1f)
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
