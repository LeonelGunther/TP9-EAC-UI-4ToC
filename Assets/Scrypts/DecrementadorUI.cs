using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DecrementadorUI : MonoBehaviour
{
    public TMP_InputField imput_ingresenumero;
    public TextMeshProUGUI txt_Resultado;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
public void Restar()
{
    int numero = int.Parse(imput_ingresenumero.text);

    if (numero > 0)
    {
        int resultado = numero - 1;

        imput_ingresenumero.text = resultado.ToString();
        txt_Resultado.text = "Resultado: " + resultado;
    }
    else
    {
        txt_Resultado.text = "No puede ser menor que 0";
    }
}

}
