using UnityEngine;

public class QuestGiver : MonoBehaviour
{
    public bool questCompleted = false;
    public GameObject followerNPC;

    void Update()
    {
        if (questCompleted)
        {
            followerNPC.GetComponent<editAi>().ActivateFollower();
        }
    }
}
