using NUnit.Framework;
using System;
using UnityEngine;
using System.Collections.Generic;
public class NameGenerator : MonoBehaviour
{
    public string randName;
    [SerializeField] List<String> vowels;
    [SerializeField] List<String> letters;
    [SerializeField] List<String> suffixes;
    private void Awake()
    {
        randName = GenerateRandomLetter() + GenerateRandomVowel() + GenerateRandomLetter() + GenerateRandomVowel() + GenerateRandomLetter() + GenerateRandomSuffix();
        
    }

    string GenerateRandomLetter()
    {
        string randLet = letters[UnityEngine.Random.Range(0, letters.Count)];
        return randLet;
    }
    string GenerateRandomVowel()
    {
        string randVow = vowels[UnityEngine.Random.Range(0, vowels.Count)];
        
        return randVow;
    }

    string GenerateRandomSuffix()
    {
        string randSuff = suffixes[UnityEngine.Random.Range(0, suffixes.Count)];
        return randSuff;
    }
}
