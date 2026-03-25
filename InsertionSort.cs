using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class InsertionSort : MonoBehaviour
{
    public List <int> inList = new List <int>();
    public List <int> sortList = new List <int>();

    public void Start()
    {
        sortList.Add(inList[0]);
        inList.RemoveAt(0);

        if (inList[0] > sortList[0])
        {
            sortList.Add (inList[0]);
            inList.RemoveAt(0);
        }
        else 
        {
            sortList.Add(sortList[0]);
            sortList[0] = inList[0];
            inList.RemoveAt(0);
        }


        int l = inList.Count ;// made into this variable because inLIst.count keeps changing messsing with the for statementw

        for (int i = 0; i < l; i++)
        {
            int n = inList[0];

            if (n > sortList[sortList.Count - 1])
            {
                sortList.Add(n);
            }

            else
            {
                SuperAdd(n);
            }
            
            inList.RemoveAt(0);
        }
        
    }

    public void SuperAdd(int input)
    {
        Debug.Log("input is " + input);
        
        sortList.Add(0);

        int Length = sortList.Count -1;

        for (int i = 0; i < sortList.Count; i++)        
        {
            int check = Length - i; // this is bad and makes the programs slower, I am doing this to make things easier for us to read

            if (i == Length)
            {
                Debug.Log("last in list hit");
                Debug.Log("check is " + sortList[check]);
                if (sortList[check] > input)
                {
                    sortList[1] = sortList[0];
                    sortList[0] = input;
                    Debug.Log("final swap");
                    return;
                }
                else
                {
                    sortList[1] = input;
                    return;
                }
            }

            if (i == 0)
            {
                // if the script is here we know that the answer is input is lower
                Debug.Log("checked = 0");
                sortList[Length] = sortList[Length -1];

                    // ok so the problem is the new int added to sort list is 0 and then it is compared to the input
                    // hence it is instantly placed at the front
                                                   
            }

            else if (sortList[check] > input)
            {
                Debug.Log(sortList[check] +  " > " + input);
                Shift(check); // this dose not need to be a meathod but for readability it is
                Debug.Log("applied");
            }
            
            else
            {
                Debug.Log(sortList[check] + " < " + input);
                Shift(check);// this dose not need to be a meathod but for readability it is
                sortList[check + 1] = input;
                return;
            }
        }        
    }

    public void Shift(int Check)
    {
        sortList[Check + 1] = sortList[Check]; // again here it would be more optimal to use something like = sortList[sortList.Count + n but i want to read this as it is confusing
        
    }


}
