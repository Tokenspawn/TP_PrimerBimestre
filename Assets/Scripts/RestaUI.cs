using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class RestaUI : MonoBehaviour
{
    public TMP_InputField int_num1;
    public TMP_InputField int_num2;
    public TextMeshProUGUI txt_respuesta;
    void Start()
    {
        
    }

    public void ShowNumSquare()
    {
        int num1 = int.Parse(int_num1.text);
        int num2 = int.Parse(int_num2.text);
        int Respuesta = (num1-num2);
        if(Respuesta < 0){
            txt_respuesta.text = "Error";
        }
        else{
            txt_respuesta.text = Respuesta.ToString();
        }
   }
}
