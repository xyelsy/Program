using UnityEngine;

public static class Account
{
    public static string CurrentName;   // 当前登录的账号

    public static bool Register(string name, string pwd)
    {
        if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(pwd)) 
            return false;
        if (PlayerPrefs.HasKey("acc_" + name)) 
            return false;

        PlayerPrefs.SetString("acc_" + name, pwd + "|0");
        PlayerPrefs.Save();
        return true;
    }

    public static bool Login(string name, string pwd)
    {
        if (name == "0" && pwd == "0")
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
            CurrentName = null;
            Map.level = 0;
            return false;
        }//调试


        string data = PlayerPrefs.GetString("acc_" + name, "");
        if (data == "") 
            return false;

        string[] p = data.Split('|');
        if (p.Length < 2 || p[0] != pwd) 
            return false;
        CurrentName = name;
        Map.level = int.Parse(p[1]);     // 读进度，Parse转换字符串为int
        return true;
    }

    public static void SaveLevel(int level)
    {
        if (string.IsNullOrEmpty(CurrentName)) 
            return;

        string data = PlayerPrefs.GetString("acc_" + CurrentName, "");
        string[] p = data.Split('|');
        if (p.Length < 2) 
            return;

        PlayerPrefs.SetString("acc_" + CurrentName, p[0] + "|" + level);
        PlayerPrefs.Save();
    }
}