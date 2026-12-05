using UnityEngine;

public class ClientVerification : MonoBehaviour
{
    [Header("Référence vers le Chaudron")]
    public Chaudron chaudronRef;

    [Header("Activation Fin Heureuse")]
    [SerializeField] private GameObject Damage;

    // Fonction appelée lorsqu'interraction avec client
    public void InteragirAvecClient()
    {
        if (chaudronRef == null)
        {
            Debug.LogWarning("La référence vers le chaudron est manquante !");
            return;
        }

        // 1. Vérification potion verte
        if (chaudronRef.potionVerte)
        {
            Debug.Log("Le client reçoit la Potion Verte ! Merci !");

            // Mettez votre logique de succès ici (ex: donner des points, faire partir le client)

            // Remettre le chaudron vide
            ResetChaudronEtPotions();
        }
        // 2. Sinon, vérification échec
        else if (chaudronRef.potionEchec)
        {
            Debug.Log("Le client reçoit une potion ratée... Beurk !");


            // Mettez votre logique d'échec ici (ex: baisser la patience du client)
            if (Damage != null)
            {
                Damage.SetActive(true);
            }
            // Remettre le chaudron vide
            ResetChaudronEtPotions();
        }
        else
        {
            Debug.Log("Le chaudron est vide ou aucune potion n'a été brassée !");
        }
    }

    // Après client prend potion, on remet les variables à false
    void ResetChaudronEtPotions()
    {
        // Cache les objets visuels des potions
        if (chaudronRef.VarPotionVerte != null) chaudronRef.VarPotionVerte.SetActive(false);
        if (chaudronRef.VarPotionEchec != null) chaudronRef.VarPotionEchec.SetActive(false);

        // Remet les booléens à false
        chaudronRef.potionVerte = false;
        chaudronRef.potionEchec = false;

        // Vide le Slot 1 (Niveaux 1, 2 et 3)
        chaudronRef.slot1Rouge = false;
        chaudronRef.slot1Jaune = false;
        chaudronRef.slot1Bleu = false;
        chaudronRef.slot1ChampignonMauve = false;
        chaudronRef.slot1FleurMauve = false;
        chaudronRef.slot1Citrouille = false;
        chaudronRef.slot1ChampignonOrange = false;
        chaudronRef.slot1Placeholder = false;
        chaudronRef.slot1Placeholder2 = false;

        // Vide le Slot 2 (Niveaux 1, 2 et 3)
        chaudronRef.slot2Rouge = false;
        chaudronRef.slot2Jaune = false;
        chaudronRef.slot2Bleu = false;
        chaudronRef.slot2ChampignonMauve = false;
        chaudronRef.slot2FleurMauve = false;
        chaudronRef.slot2Citrouille = false;
        chaudronRef.slot2ChampignonOrange = false;
        chaudronRef.slot2Placeholder = false;
        chaudronRef.slot2Placeholder2 = false;
    }
}