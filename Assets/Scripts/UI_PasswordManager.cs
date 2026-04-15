using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_PasswordManager : MonoBehaviour
{
    public GameObject txt_resultado;
    public TextMeshProUGUI txtresultadocontratexto;
    public TMP_InputField input_password;

    void Start()
    {
        txt_resultado.SetActive(false);
    }

    // Update is called once per frame
    public void validar(){
        txt_resultado.SetActive(true);
        txtresultadocontratexto.text=input_password.text;
    }
}
