using System;
using Unity.VisualScripting;
using UnityEngine;

public class InputHandler : MonoBehaviour
{
   [SerializeField] private GameObject inventoryUI;
   [SerializeField] private Camera playerCamera;
   [SerializeField] private InputReader inputReader;
   
   
   private void Start()
   {
       
        inputReader.InteractEvent += OnInteract;
        inputReader.EnterInventoryEvent += OnEnterInventory;
        inputReader.ExitInventoryEvent += OnExitInventory;
         inventoryUI.SetActive(false);
   }

   private void OnExitInventory()
   {
         inventoryUI.SetActive(false);
   }

   private void OnEnterInventory()
   {
         inventoryUI.SetActive(true);
   }

   private void OnInteract()
   {
       TryToInteract();
   }
   
   

   private void TryToInteract()
   {
       Ray ray = playerCamera.ScreenPointToRay(Input.mousePosition);
         if (Physics.Raycast(ray, out RaycastHit hitInfo, 100f))
         {
              IInteractable interactable = hitInfo.collider.GetComponent<IInteractable>();
              if (interactable != null)
              {
                interactable.Interact(this.gameObject);
              }
         }
   }
}
