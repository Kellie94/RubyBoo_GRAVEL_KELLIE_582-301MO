using System.Collections.Generic;
using UnityEngine;

public class VariablesManager : MonoBehaviour
{
    public static VariablesManager instance;

    // Glisse ici tous les fichiers de ton dossier "Variables"
    public List<ScriptableObject> variablesAGarderEnMemoire;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
