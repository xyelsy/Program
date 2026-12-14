using TMPro;
using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class AccountUI : MonoBehaviour
{
    [Header("输入框")]
    public TMP_InputField nameInput;
    public TMP_InputField passwordInput;

    [Header("提示文字")]
    public TMP_Text message;

    /// <summary>登录按钮调用</summary>
    public void OnLogin()
    {
        if (!Account.Login(nameInput.text, passwordInput.text))
        {
            message.text = "账号或密码错误";
            return;
        }

        message.text = "登录成功";
        StartCoroutine(GoNext());
    }

    /// <summary>注册按钮调用</summary>
    public void OnRegister()
    {
        if (!Account.Register(nameInput.text, passwordInput.text))
        {
            message.text = "用户名已存在或输入为空";
            return;
        }

        message.text = "注册成功";

    }
    private IEnumerator GoNext()
    {
        yield return new WaitForSeconds(1.0f);
        SceneManager.LoadScene("Enter");
    }
}