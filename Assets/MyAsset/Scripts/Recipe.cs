using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public struct CuttingResult
{
    public string name;
    public int[] numNodes;

    public CuttingResult(string name, int[] numNodes)
    {
        this.name = name;
        this.numNodes = numNodes;
    }
}

public class Recipe : MonoBehaviour
{
    [System.Serializable]
    class Ingredient
    {
        [SerializeField]
        GameObject prefab;

        [SerializeField]
        int[] targetScore;

        public string GetName()
        {
            return this.prefab.name;
        }

        public float CalcScore(int[] numNodes)
        {
            float error = 0f;
            float sum = 0f;

            for (int i = 0; i < this.targetScore.Length; i++)
            {
                error += Mathf.Abs(targetScore[i] - numNodes[i]);
                sum += targetScore[i];
            }

            return (1f - error / sum) * 100f;
        }


    }

    [SerializeField]
    List<Ingredient> ingredients;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    Ingredient GetMatchIngredient(string name)
    {
        Ingredient matchIngredient = null;

        foreach (Ingredient ingredient in this.ingredients)
        {
            if (name == ingredient.GetName())
            {
                matchIngredient = ingredient;
                break;
            }
        }

        return matchIngredient;
    }

    /// <summary>
    /// 調理結果を受け取り、スコアを計算する。
    /// </summary>
    public float CalcScore(List<CuttingResult> cuttingResults)
    {
        Ingredient ingredient;

        foreach (CuttingResult cResult in cuttingResults)
        {
            ingredient = this.GetMatchIngredient(cResult.name);
            Debug.Log("score : " + ingredient.CalcScore(cResult.numNodes).ToString());
        }

        return 1f;
    }
}
