using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[System.Serializable]
public class InventoryItem
{
    public ResourceSO resource;
    public int amount;

    public InventoryItem(ResourceSO resource, int amount)
    {
        this.resource = resource;
        this.amount = amount;
    }
}
public class PlayerMovement : MonoBehaviour
{

    public static PlayerMovement Instance { get; private set; }
    [Header("stats")]
    [SerializeField] private float speed = 0;
    [SerializeField] private float dashSpeed = 0;
    [SerializeField] private float collectionRadius = 0;
    [SerializeField] private float maximumCollectionDistance = 0;
    [SerializeField] private List<InventoryItem> inventory = new List<InventoryItem>();

    public int selectedSlot { get; private set; } = 0;



    [Header("layermasks")]
    [SerializeField] private LayerMask resourceMask;

    [Header("inputs")]
    [SerializeField] private InputActionReference horizontal;
    [SerializeField] private InputActionReference vertical;
    [SerializeField] private InputActionReference dash;
    [SerializeField] private InputActionReference pickup;
    [SerializeField] private InputActionReference scroll;
    [SerializeField] private InputActionReference place;
    [SerializeField] private InputActionReference interact;
    [SerializeField] private InputActionReference escape;

    [Header("prefabs")]

    [SerializeField] private List<GameObject> prefabs;

    [Header("references")]

    [SerializeField] private GameObject craftMenu;


    [Header("properties")]
    private Rigidbody2D rb2D;
    private bool canDash = false;

    private bool canPickup = false;
    private float pickupTimer = 0;
    private bool canPlace = false;

    private bool isCrafting = false;


    public delegate void InventoryChange();
    public static event InventoryChange OnInventoryChange;
    public static event InventoryChange OnInventoryScroll;

    private void Awake()
    {
        Instance = this;
        rb2D = GetComponent<Rigidbody2D>();
    }
    public InventoryItem GetInventoryIndex(int index)
    {
        if (index >= inventory.Count)
            return null;
        return inventory[index];
    }
    public List<InventoryItem> GetInventory()
    {
        return inventory;
    }
    private void Update()
    {

        if (scroll.action.ReadValue<float>() < 0)
        {
            selectedSlot++;
            OnInventoryScroll?.Invoke();
        }
        if (scroll.action.ReadValue<float>() > 0)
        {
            selectedSlot--;
            OnInventoryScroll?.Invoke();
        }
        selectedSlot = Mathf.Min(Mathf.Max(selectedSlot, 0), 9);



    }
    private void FixedUpdate()
    {
        if (isCrafting && escape.action.ReadValue<float>() == 1)
        {
            isCrafting = false;
            craftMenu.SetActive(false);
        }
        if (isCrafting)
            return;
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        transform.up = new Vector3(mousePosition.x, mousePosition.y, 0) - transform.position;

        Vector2 velocity = Vector2.zero;

        velocity.y = vertical.action.ReadValue<float>();
        velocity.x = horizontal.action.ReadValue<float>();

        velocity.Normalize();

        velocity *= speed;

        rb2D.AddForce(velocity, ForceMode2D.Impulse);

        if (dash.action.ReadValue<float>() == 1)
        {
            if (canDash)
            {

                velocity.x = mousePosition.x - transform.position.x;
                velocity.y = mousePosition.y - transform.position.y;


                velocity.Normalize();

                velocity *= dashSpeed;

                rb2D.AddForce(velocity, ForceMode2D.Impulse);
                canDash = false;
            }
        }
        else
        {
            canDash = true;
        }


        if (pickup.action.ReadValue<float>() == 1)
        {
            if (canPickup)
            {
                RaycastHit2D hits = Physics2D.CircleCast(mousePosition, collectionRadius, Vector2.zero, 0, resourceMask);
                if (hits && Vector2.Distance(transform.position, hits.transform.parent.position) < maximumCollectionDistance)
                {
                    pickupTimer += Time.deltaTime;
                    if (pickupTimer > hits.transform.parent.GetComponent<Item>().resource.destroyTime)
                    {
                        bool hasItem = false;
                        foreach (InventoryItem x in inventory)
                        {
                            if (x.resource == hits.transform.parent.GetComponent<Item>().resource)
                            {
                                x.amount++;
                                hasItem = true;
                                break;
                            }
                        }
                        if (!hasItem)
                            inventory.Add(new InventoryItem(hits.transform.parent.GetComponent<Item>().resource, 1));
                        Destroy(hits.transform.parent.gameObject);

                        OnInventoryChange?.Invoke();

                        canPickup = false;
                    }
                }

            }
        }
        else
        {
            canPickup = true;
            pickupTimer = 0;
        }

        if (place.action.ReadValue<float>() == 1)
        {
            if (canPlace && selectedSlot < inventory.Count)
            {
                GameObject x = Instantiate(prefabs[inventory[selectedSlot].resource.resourceID]);
                x.transform.position = mousePosition;
                inventory[selectedSlot].amount--;
                if (inventory[selectedSlot].amount <= 0)
                {
                    inventory.RemoveAt(selectedSlot);
                }
                OnInventoryChange?.Invoke();
                canPlace = false;
            }
        }
        else
        {
            canPlace = true;
        }

        if (interact.action.ReadValue<float>() == 1)
        {
            RaycastHit2D[] hits = Physics2D.CircleCastAll(mousePosition, collectionRadius, Vector2.zero, 0, resourceMask);
            foreach (RaycastHit2D hit in hits)
            {
                if (hit.transform.parent.tag == "workBench")
                {
                    isCrafting = true;
                    craftMenu.SetActive(true);
                    break;
                }
            }
        }

    }

    public void AddResource(ResourceSO resource)
    {
        bool hasItem = false;
        foreach (InventoryItem x in inventory)
        {
            if (x.resource == resource)
            {
                x.amount++;
                hasItem = true;
                break;
            }
        }
        if (!hasItem)
            inventory.Add(new InventoryItem(resource, 1));
        OnInventoryChange?.Invoke();
    }

    public void UseResources(InventoryItem resource)
    {
        foreach (InventoryItem x in inventory)
        {
            if (x.resource == resource.resource)
            {
                x.amount -= resource.amount;
                if (x.amount <= 0)
                {
                    inventory.Remove(x);
                }
                break;
            }
        }
    }
}
