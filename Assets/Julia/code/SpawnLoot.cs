using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SpawnLoot : MonoBehaviour
{
    [SerializeField]
    public List<GameObject> loot = new List<GameObject>();
    public Transform spawnPoint;
    public bool hasBeenCollected = false;
    public bool spawnLoot = false;
    
    // Update is called once per frame
    void Update()
    {
        if (spawnLoot && !hasBeenCollected)
        {
            spawnLoot = false;
            Loot();
        }
    }

    void Loot() 
    {
        hasBeenCollected = true;
        int number = loot.Count;
        StartCoroutine(CreateLoot(number));
    }

    IEnumerator CreateLoot(int number)
    {
        this.GetComponent<Animator>().SetTrigger("ChestOpen");
        yield return new WaitForSeconds(1f);

        for (int i = 0; i < number; i++)
        {
            GameObject tempLoot = Instantiate(loot[i]);
            tempLoot.GetComponent<LootDrop>().startAnimation = true;
            tempLoot.transform.position = spawnPoint.position;
            yield return new WaitForSeconds(0.15f);
        }
    }
}
