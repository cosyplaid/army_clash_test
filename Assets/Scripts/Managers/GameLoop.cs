using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameLoop : MonoBehaviour
{
    public static GameLoop Instance { get; private set; }
    private List<IUpdatable> updatableObjects = new List<IUpdatable>();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(this.gameObject);
    }

    public void Register(IUpdatable updatableObject)
    {
        updatableObjects.Add(updatableObject);
    }

    private void Update()
    {
        foreach (var obj in updatableObjects)
        {
            obj.CustomUpdate();
        }
    }
}
