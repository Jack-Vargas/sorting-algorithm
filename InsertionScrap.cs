using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.Windows;

public class InsertionScrap : MonoBehaviour
{
/*

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < sortList.Count; i++)
        {
            int check = Length - i; // this is bad and makes the programs slower, I am doing this to make things easier for us to read

            if (i == Length)
            {
                Debug.Log("last in list hit");
                if (check > input)
                {
                    Shift(check);// this dose not need to be a meathod but for readability it is
                    sortList[0] = input;
                    return;
                }
                else
                {
                    sortList[1] = input;
                    return;
                }
                return;
            }

            if (i == 0)
            {
                // if the script is here we know that the answer is input is lower
                Debug.Log("checked = 0");
                sortList[Length] = sortList[Length - 1];

                // ok so the problem is the new int added to sort list is 0 and then it is compared to the input
                // hence it is instantly placed at the front

            }

            else if (sortList[check] > input)
            {
                Debug.Log(sortList[check] + " > " + input);
                Shift(check); // this dose not need to be a meathod but for readability it is
                Debug.Log("applied");
            }

            else
            {
                Debug.Log(sortList[check] + " < " + input);
                Shift(check);// this dose not need to be a meathod but for readability it is
                sortList[sortList.Count - i - 2] = input;
                return;
            }
        }
    }

    public void Shift(int Check)
    {
        sortList[Check + 1] = sortList[Check]; // again here it would be more optimal to use something like = sortList[sortList.Count + n but i want to read this as it is confusing

    }
    }
*/
}
