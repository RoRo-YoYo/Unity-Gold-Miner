using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;


[RequireComponent(typeof(Rigidbody2D))]
public class Items : MonoBehaviour
{
    /// <summary>
    /// Determine what the item is
    /// </summary>
    public enum itemTypes
    {
        Gold,    // 0
        Diamond, // 1
        Rock,    // 2
        Animal,   // 3
        Tnt,   // 3
    }

    public itemTypes currentItemType;
    
    private bool isGold;
    private bool isDiamond;
    private bool isRock;
    private bool isAnimal;
    private bool isTnt;
    
    
    /// <summary>
    /// Determine what the the size of an item is
    /// </summary>
    public enum itemSizes
    {
        extraSmall,
        Small,    // 0
        Medium, // 1
        Large,    // 2
        ExtraLarge,   // 3
    }
    
    public itemSizes currentItemSize;

    private bool isExtraSmall;
    private bool isSmall;
    private bool isMedium;
    private bool isLarge;
    private bool isExtraLarge;
    
    // Control Size of Item
    private Vector3 extraSmallScale = new Vector3(0.03f, 0.03f, 1f);
    private Vector3 smallScale = new Vector3(0.15f, 0.16f, 1f);
    private Vector3 mediumScale = new Vector3(0.275f, 0.275f, 1f);
    private Vector3 largeScale = new Vector3(0.615f,0.565f,1f);
    
    // The value of the item
    private int valueCurrency;
    
    // The reel back speed of the item
    private float reelBackSpeed;


    void Start()
    {
        isGold = (currentItemType == itemTypes.Gold);
        isDiamond = (currentItemType == itemTypes.Diamond);
        isRock = (currentItemType == itemTypes.Rock);
        isAnimal = (currentItemType == itemTypes.Animal);
        isTnt = (currentItemType == itemTypes.Tnt);


        // Only Gold and Rock have different size.
        isExtraSmall = (currentItemSize == itemSizes.extraSmall || isDiamond ); // Only Gold and Rock have different size. Diamond is always small
        isSmall = (currentItemSize == itemSizes.Small); // Animal and Diamond is always extra small
        isMedium = (currentItemSize == itemSizes.Medium || isTnt || isAnimal); // Tnt and Animal is always medium
        isLarge = (currentItemSize == itemSizes.Large);

        DetermineValueCurrency();
        DetermineReelBackSpeed();
    }

    /// <summary>
    /// Initialize value currency and real back speed based on item types and size
    /// </summary>
    private void DetermineValueCurrency()
    {
        if (isRock || isTnt)
        {
            valueCurrency = 0;  // Tnt nor Rock have no value
        }
        else if (isGold)
        {
            
            if (isExtraSmall)
            { valueCurrency = 15; }
            else if (isSmall)
            { valueCurrency = 25; }
            else if (isMedium)
            { valueCurrency = 75; }
            else if (isLarge)
            { valueCurrency = 125; }
            else if (isExtraLarge)
            { valueCurrency = 170; }
        }
        else if (isDiamond)
        {
            valueCurrency = 175;
        }
        else if (isAnimal)
        {
            valueCurrency = 5;
        }
        else // catch-all
        {
            valueCurrency = 0;
        }
    }





    /// <summary>
    /// Initialize real back speed based on size
    /// </summary>
    private void DetermineReelBackSpeed()
    {
        if (isExtraSmall)
        {
            reelBackSpeed = 7.5f; 
            this.transform.localScale = extraSmallScale;  
        }

        else if (isSmall)
        {
            reelBackSpeed = 5.5f; 
            this.transform.localScale = smallScale;

        }
        else if (isMedium)
        {
            reelBackSpeed = 2.5f; 
            this.transform.localScale = mediumScale;
        }
        else if (isLarge)
        {
            reelBackSpeed = 0.5f;
            this.transform.localScale = largeScale;
        }
        else // Default Speed
        {reelBackSpeed = 10f;}
    }
    
    /// <summary>
    /// Allow other game object to access valueCurrency
    /// </summary>
    public int GetValueCurrency()
    {
        return valueCurrency;
    }
    
    /// <summary>
    /// Allow other game object to access reelBackSpeed
    /// </summary>
    public float GetReelBackSpeed()
    {
        return  reelBackSpeed;
    }
    
    /// <summary>
    /// Allow other game object to access isRock
    /// </summary>
    public bool IsRock()
    {
        return isRock;
    }
}
