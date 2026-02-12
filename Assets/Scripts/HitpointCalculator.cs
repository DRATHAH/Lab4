using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.Mathematics.Geometry;
using UnityEngine;
using UnityEngine.UI;

public class HitpointCalculator : MonoBehaviour
{
    [Tooltip("Level of the character")]
    public int charLevel = 1;
    [Tooltip("Array of all the player's ability scores (STR, DEX, CON, WIS, INT, CHA)")]
    public int[] abilityScores = {10, 10, 10, 10, 10, 10};
    [Tooltip("Whether the character will benefit from the Tough feat")]
    public bool hasToughFeat = false;
    [Tooltip("Whether the character will benefit from the Stout feat")]
    public bool hasStoutFeat = false;
    [Tooltip("Whether hit die will be averaged or rolled")]
    public bool averagedHitDie = false;

    [Header("UI Objects")]
    public TMP_Dropdown classDropdown;
    public TMP_Dropdown raceDropdown;
    public TMP_Text levelText;
    public Slider levelSlider;
    public TMP_Text conText;
    public Slider conSlider;
    public Toggle toughToggle;
    public Toggle stoutToggle;
    public Toggle averagedToggle;
    public TMP_Text hpText;

    [Header("Values that don't change")]

    [Tooltip("Available races for the player to choose")]
    public string[] races = { "Aasimar", "Dragonborn", "Dwarf", "Elf", "Gnome", "Goliath", "Halfling", "Human", "Orc", "Tiefling" };

    // List of classes and their corresponding hit die amount
    public Dictionary<string, int> classHitDice = new Dictionary<string, int>
    {
        {"Artificer", 8},
        {"Barbarian", 12},
        {"Bard", 8},
        {"Cleric", 8},
        {"Druid", 8},
        {"Fighter", 10},
        {"Monk", 8},
        {"Ranger", 10},
        {"Rogue", 8},
        {"Paladin", 10},
        {"Sorcerer", 6},
        {"Wizard", 6},
        {"Warlock", 8},
    };

    // Races that get a bonus to their HP
    public Dictionary<string, int> raceHpMod = new Dictionary<string, int>
    {
        {"Dwarf", 2},
        {"Orc", 1},
        {"Goliath", 1}
    };

    string chosenRace = "Dwarf";
    string chosenClass = "Artificer";
    CharacterClass character;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Clamp the character's level between 1 and 20
        charLevel = Mathf.Clamp(charLevel, 1, 20);

        // Clamp the character's ability scores between 1 and 30
        for(int i = 0;i < abilityScores.Length; i++)
        {
            abilityScores[i] = Mathf.Clamp(abilityScores[i], 1, 30);
        }

        // Makes a dynamic dropdown for the classes in classHitDice
        List<string> classOptions = new List<string>();
        foreach(string name in classHitDice.Keys)
        {
            classOptions.Add(name);
        }
        classDropdown.ClearOptions();
        classDropdown.AddOptions(classOptions);

        // Makes a dynamic dropdown for the races in races
        List<string> raceOptions = new List<string>();
        foreach (string name in races)
        {
            raceOptions.Add(name);
        }
        raceDropdown.ClearOptions();
        raceDropdown.AddOptions(raceOptions);
    }

    // Visually display the value of the level slider
    public void SetLevelText()
    {
        levelText.text = "Choose Your Level: " + levelSlider.value;
    }

    // Visually display the value of the constitution slider
    public void SetConText()
    {
        conText.text = "Constitution: " + conSlider.value;
        abilityScores[2] = (int)conSlider.value;
    }

    public void CalculateHitpoints()
    {
        // Sets the chosen race and class based on the dropdowns
        chosenClass = classHitDice.Keys.ElementAt(classDropdown.value);
        chosenRace = races[raceDropdown.value];
        // Set level based on slider's value
        charLevel = (int)levelSlider.value;
        //Set feats based on toggles' value
        hasToughFeat = toughToggle.isOn;
        hasStoutFeat = stoutToggle.isOn;
        // Set averaged or rolled on toggle's value
        averagedHitDie = averagedToggle.isOn;


        // Find the chosen class' corresponding hit die
        int dice = 0;

        if (classHitDice.ContainsKey(chosenClass))
        {
            dice = classHitDice[chosenClass];
        }

        // Calculate average of the class' hit die. All characters start at the max dice value at level 1
        float total = dice;
        if (averagedHitDie)
        {
            float tempTotal = (dice + 1) * (dice / 2) / (float)dice * (charLevel - 1); // Convert to float to ensure decimal is included. Multiply by charLevel - 1 for class HP
            total += tempTotal;
        }
        else
        {
            // Roll the dice for every character level
            for (int i = 1; i < charLevel; i++)
            {
                total += Random.Range(1, dice + 1);
            }
        }

        // Calculate CON mod to HP. Formula = divide last digit of CON by 2
        int modifier = abilityScores[2] / 2 - 5;
        total += modifier * charLevel;
        
        // Calculate racial bonus to HP
        if (raceHpMod.ContainsKey(chosenRace))
        {
            total += raceHpMod[chosenRace] * charLevel;
        }

        // Calculate feat bonuses to HP
        if (hasStoutFeat)
        {
            total += charLevel;
        }
        if (hasToughFeat)
        {
            total += 2 * charLevel;
        }

        // Convert total to int to round down HP, clamp to min of 1 hp
        total = Mathf.Clamp((int)total, 1, Mathf.Infinity);

        // Set total health text to calculated health
        hpText.text = "Total HP: " + total;

        // Create/modify the character class with the stats
        if (character == null)
        {
            character = new CharacterClass((int)levelSlider.value, (int)total, chosenRace, chosenClass);
        }
        else
        {
            character.ModifyStats((int)levelSlider.value, (int)total, chosenRace, chosenClass);
        }
            character.PrintStats();
    }
}
