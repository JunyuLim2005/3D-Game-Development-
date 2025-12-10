using UnityEngine;

public class CampFire : Interactable
{
    //enum campNo {0, 1, 2, 3};
    [SerializeField] public int campNo = 0;

    public override void Interact(PlayerManager manager)
    {
        base.Interact(manager);
        ActiveCampFire(manager);

    }

    public void ActiveCampFire(PlayerManager manager)
    {
        PlayerInventory playerInventory;
        PlayerLocomotion playerLocomotion;
        AnimatorHandler animatorHandler;

        playerInventory = manager.GetComponent<PlayerInventory>();
        playerLocomotion = manager.GetComponent<PlayerLocomotion>();
        animatorHandler = manager.GetComponentInChildren<AnimatorHandler>();

        playerLocomotion.rigidbody.linearVelocity = Vector3.zero;
        animatorHandler.PlayTargetAnimation("PickUp", true);

        
        if (GameObject.FindGameObjectWithTag("CampFire") != null)
        {
            GameObject.FindGameObjectWithTag("CampFire").tag = "Interactable";
        }

        gameObject.tag = "CampFire";
    }
}
