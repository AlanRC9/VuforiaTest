using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CharacterManager : MonoBehaviour
{
    [SerializeField] private GameObject[] charactersList = new GameObject[3];

    private void Start()
    {
        ChangeCharacter(0);
    }

    public void ChangeCharacter(int characterIndex)
    {
        foreach (GameObject character in charactersList)
        {
            if (character == charactersList[characterIndex])
            {
                character.SetActive(true);
            }
            else character.SetActive(false);
        }
    }


}
