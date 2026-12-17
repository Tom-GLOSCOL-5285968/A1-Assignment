using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UIMachineDef;

public class BaseMachine : MonoBehaviour
{
    [Header("Static Vars")]

    public LevelBox box;
    private UIMachineDef uidef;
    
    // type transport has dynamic recipe allowing for the connected inputs and outputs added and removed as 
    public MachineRecipe recipe;
    public MachineType type;

    public GameObject AlertUI; // useless
    public GameObject RequiredUI; // transport = inoutsList
    public Transform RequiredUIContainer;
    public GameObject RequiredUIItem;



    [Header("Active Vars")]

    public List<(BaseMachine machine, string type)> inputs = new List<(BaseMachine machine, string type)>();
    public Dictionary<string, ResourceFlow> Outputs
    {
        get
        {
            return Process(inputs);
        }
    }

    public void Awake()
    {
        box = GetComponentInParent<LevelBox>();
        recipe.Dictionarise();
    }

    void Start()
    {
        RequiredUI.SetActive(true);
        AlertUI.SetActive(true);
    }

    private int _beforeMissing;
    private BaseMachine _beforeMachine;
    public void FixedUpdate() // Slower more controled
    {
        /*
        if(type == MachineType.Transport)
        {

            return;
        }
        */

        List<string> missingInputs = GetMissingInputs();
        if(_beforeMissing == missingInputs.Count) { return; }
        _beforeMissing = missingInputs.Count;

        AlertUI.SetActive(missingInputs.Count > 0);
        RequiredUI.SetActive(missingInputs.Count > 0);

        for (int i = 1; i < RequiredUIContainer.childCount; i++)
        {
            if(missingInputs.Count == 0) { Destroy(RequiredUIContainer.GetChild(RequiredUIContainer.childCount - 1)); continue; }

            Transform child = RequiredUIContainer.GetChild(i);
            //RequiredUIContainer.GetChild(i).GetChild(1)
            child.GetChild(1).GetComponent<TextMeshProUGUI>().text = $"per {recipe.inputsDict[missingInputs[0]].seconds}s";
            child.GetChild(0).GetChild(4).GetComponent<TextMeshProUGUI>().text = $"{recipe.inputsDict[missingInputs[0]].count}x";
            child.GetChild(0).GetChild(3).GetComponent<Image>().sprite = GameController.instance.itemIcons[recipe.inputsDict[missingInputs[0]].type];

            missingInputs.RemoveAt(0);
        }

        if(missingInputs.Count > 0)
        {
            foreach(string missingInput in missingInputs)
            {
                GameObject uiItem = Instantiate(RequiredUIItem, Vector3.zero, Quaternion.identity, RequiredUIContainer);
                uiItem.transform.localPosition = Vector3.zero;
                uiItem.transform.localRotation = Quaternion.identity;

                uiItem.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = $"per {recipe.inputsDict[missingInput].seconds}s";
                uiItem.transform.GetChild(0).GetChild(4).GetComponent<TextMeshProUGUI>().text = $"{recipe.inputsDict[missingInput].count}x";
                uiItem.transform.GetChild(0).GetChild(3).GetComponent<Image>().sprite = GameController.instance.itemIcons[recipe.inputsDict[missingInput].type];
            }

            RequiredUIContainer.GetComponentInParent<Billboard>().RecalcFadeImgs();
        }


        List<string> GetMissingInputs()
        {
            // Get all connected input types
            HashSet<string> connectedInputTypes = new HashSet<string>(inputs.Select(i => i.type));
            
            // Find recipe inputs that are NOT connected
            return recipe.inputsDict.Keys
                .Where(recipeInput => !connectedInputTypes.Contains(recipeInput))
                .ToList();
        }
    }

    public void AttachAdjMachine(BaseMachine mach, string inputResourceType)
    {
        // this machine is oven and mach is wire

        // this machine is oven
        // input resource type is bread
        inputs.Add((mach, inputResourceType));
    }

    public void ClickedTransportMachine()
    {
        RequiredUI.GetComponentInParent<Billboard>().ChangeState(true);
    }

    

    public Dictionary<string, ResourceFlow> Process(List<(BaseMachine machine, string type)> inputs)
    {
        // get inputs by getting outputs of the input machine
        // this causes chain event

        // check each input string type against recipe

        // List of machine with output key for dictionary

        if(recipe.inputsDict.Count == 0) { return recipe.outputsDict; }
        
        for (int i = 0; i < inputs.Count; i++)
        {
            if(inputs[i].machine.Outputs[inputs[i].type] >= recipe.inputsDict[inputs[i].type]) { return null; }
        }

        // all inputs are sufficent
        return recipe.outputsDict;
    }

    public void SetDef(UIMachineDef def) => uidef = def;

    public enum MachineType
    {
        Transport,
        Process,
        Generator

    }
}

[Serializable]
public class MachineRecipe
{
    [SerializeField] private List<ResourceFlow> outputs;
    [SerializeField] private List<ResourceFlow> inputs;

    public Dictionary<string, ResourceFlow> outputsDict;
    public Dictionary<string, ResourceFlow> inputsDict;

    public void Dictionarise()
    {
        outputsDict = outputs.ToDictionary(d => d.type);
        inputsDict = inputs.ToDictionary(d => d.type);
    }
}
