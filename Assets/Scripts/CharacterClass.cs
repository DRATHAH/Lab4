using UnityEngine;

public class CharacterClass
{
    public int level;
    public int hitpoints;
    public string race;
    public string charClass;

    // Create the class with a level, hitpoints, race, and class
    public CharacterClass(int _level, int _hitpoints, string _race, string _class)
    {
        level = _level;
        hitpoints = _hitpoints;
        race = _race;
        charClass = _class;
    }

    // Modify the class with updated stats
    public void ModifyStats(int _level, int _hitpoints, string _race, string _class)
    {
        level = _level;
        hitpoints = _hitpoints;
        race = _race;
        charClass = _class;
    }

    // Print the stats to the console
    public void PrintStats()
    {
        Debug.Log("Level: " + level + " | Hitpoints: " + hitpoints + " | Race: " + race + " | Class: " + charClass);
    }
}
