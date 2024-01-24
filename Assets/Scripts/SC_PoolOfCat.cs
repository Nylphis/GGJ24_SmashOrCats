using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SC_PoolOfCat : MonoBehaviour
{
    public static SC_PoolOfCat instance;
    public List<GameObject> catPool = new List<GameObject>();
    public List<GameObject> catType = new List<GameObject>();

    private void Awake()
    {
        instance = this;
        SetUpPool();
    }
    private void SetUpPool()
    {
        foreach(GameObject cat in catType)
        {
            var c = Instantiate(cat, transform);
            catPool.Add(c);
        }
        foreach(GameObject cat in catPool)
        {
            cat.SetActive(false);
        }
    }

    //la fonction à appeler quand j'ai besoin de récupérer un chat
    public GameObject GetCatFromPool()
    {
        var cat = catPool[Random.Range(0, catPool.Count)];
        cat.SetActive(true);
        return cat;
    }

    public void ReturnCatToPool(GameObject catToReturn)
    {
        catToReturn.SetActive(false);
        catToReturn.transform.parent = transform;
    }

}