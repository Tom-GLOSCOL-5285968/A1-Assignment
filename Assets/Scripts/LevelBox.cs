using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelBox : MonoBehaviour
{
    public MeshRenderer indicatorLight;
    public Transform endTransformPoint;
    public LayerMask overlayMask;

    public GameObject popupUIItemPrefab;
    public Transform popupUIContainer;


    //public bool BoxComplete => _boxInputFlow >= completionCheckFlow;
    public bool boxComplete;

    public List<ResourceFlow> completionCheck;

    void Awake()
    {
        for (int i = 0; i < completionCheck.Count; i++)
        {
            GameObject popupUIItem = Instantiate(popupUIItemPrefab, Vector3.zero, Quaternion.identity, popupUIContainer);
            popupUIItem.transform.localPosition = Vector3.zero;
            popupUIItem.transform.localRotation = Quaternion.identity;
            //popupUIItem.transform.SetSiblingIndex(0);
            popupUIItem.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = $"per {completionCheck[i].seconds}s";
            popupUIItem.transform.GetChild(0).GetChild(4).GetComponent<TextMeshProUGUI>().text = $"{completionCheck[i].count}x";
            popupUIItem.transform.GetChild(0).GetChild(3).GetComponent<Image>().sprite = GameController.instance.itemIcons[completionCheck[i].type];
        }

        popupUIContainer.GetComponentInParent<Billboard>().RecalcFadeImgs();
        
    }

    [ContextMenu("Calculate")]
    public bool Calc()
    {
        Collider[] colliders;
        if((colliders = Physics.OverlapSphere(endTransformPoint.position, GameController.instance.snapUnits, overlayMask)).Length == 0) { return false; }

        BaseMachine baseMachine = colliders.Where(w => w.GetComponent<BaseMachine>()).ToArray()[0].GetComponent<BaseMachine>();
        Dictionary<string, ResourceFlow> outputs = baseMachine.Outputs;

        bool success = true;
        for (int i = 0; i < completionCheck.Count; i++)
        {
            if(completionCheck[i] <= outputs[completionCheck[i].type]) { success = false; break; }
        }

        MaterialPropertyBlock block = new MaterialPropertyBlock();
        block.SetColor("_BaseColor", success ? new Color32(0x00, 0xFF, 0x00, 0xFF) : new Color32(0xFF, 0x00, 0x00, 0xFF));
        indicatorLight.SetPropertyBlock(block);

        boxComplete = success;

        return success;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

[Serializable]
public class ResourceFlow : IEquatable<ResourceFlow>, IComparable<ResourceFlow>
{
    public enum FlowType
    {
        Liquid,
        Item,
    }

    public FlowType flowType;
    public string type; // bread, water
    public int count; // 5l water
    public float seconds; // flow rate per second

    public float FlowRate => seconds > 0 ? count / seconds : 0f;
    private const float Tolerance = 0.0001f;


    public int CompareTo(ResourceFlow other)
    {
        if (other is null) return 1;

        // Optional: Ensure types match before comparing rates
        int typeComparison = string.Compare(type, other.type, StringComparison.OrdinalIgnoreCase);
        if (typeComparison != 0)
        {
            // Throws an error if comparing "bread" > "water", OR return typeComparison to sort alphabetically
            throw new ArgumentException($"Cannot compare flow rates of different types: '{type}' and '{other.type}'.");
        }

        float diff = FlowRate - other.FlowRate;

        // If the difference is tiny, treat them as equal
        if (Math.Abs(diff) < Tolerance) return 0;

        return diff < 0 ? -1 : 1;
    }

    // 2. Relational Operators (<, >, <=, >=)
    public static bool operator <(ResourceFlow left, ResourceFlow right)
    {
        if (left is null) return right is not null;
        return left.CompareTo(right) < 0;
    }

    public static bool operator >(ResourceFlow left, ResourceFlow right)
    {
        if (left is null) return false;
        return left.CompareTo(right) > 0;
    }

    public static bool operator <=(ResourceFlow left, ResourceFlow right)
    {
        if (left is null) return true;
        return left.CompareTo(right) <= 0;
    }

    public static bool operator >=(ResourceFlow left, ResourceFlow right)
    {
        if (left is null) return right is null;
        return left.CompareTo(right) >= 0;
    }

    // 3. Equality Operators (== and !=)
    public static bool operator ==(ResourceFlow left, ResourceFlow right)
    {
        if (left is null) return right is null;
        return left.Equals(right);
    }

    public static bool operator !=(ResourceFlow left, ResourceFlow right) => !(left == right);

    public bool Equals(ResourceFlow other)
    {
        if (other is null) return false;
        bool sameType = string.Equals(type, other.type, StringComparison.OrdinalIgnoreCase);
        bool sameRate = Math.Abs(FlowRate - other.FlowRate) < Tolerance;
        return sameType && sameRate;
    }

    public override bool Equals(object obj) => Equals(obj as ResourceFlow);

    public override int GetHashCode()
    {
        // Round FlowRate to match the Tolerance so equal items produce the same hash
        float roundedRate = MathF.Round(FlowRate, 4);
        return HashCode.Combine(type?.ToLowerInvariant(), roundedRate);
    }
}