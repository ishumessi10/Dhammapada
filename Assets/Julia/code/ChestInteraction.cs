using UnityEngine;

public class ChestInteraction : MonoBehaviour
{
    public SpawnLoot lootSpawner;
    public GameObject interactionText;
    private Animator animator;
    private bool isPlayerNear = false;
    private bool isOpen = false;
    public AudioSource openAudio;

    void Start()
    {
        animator = GetComponent<Animator>();
        interactionText.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (isPlayerNear && Input.GetKeyDown(KeyCode.E))
        {
            if (!isOpen)
            {
                if (openAudio != null)
                    openAudio.Play();
                animator.SetTrigger("ChestOpen");
                isOpen = true;
                lootSpawner.spawnLoot = true;
                lootSpawner.hasBeenCollected = false;
                interactionText.SetActive(false);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = true;
            if (!isOpen)
            {
                interactionText.SetActive(true);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = false;
            interactionText.SetActive(false);
        }
    }
}
