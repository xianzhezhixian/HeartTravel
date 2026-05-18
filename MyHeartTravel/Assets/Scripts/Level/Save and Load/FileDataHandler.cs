using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.IO;

public class FileDataHandler 
{
    private string dataDirPath = "";
    private string dataFileName = "";

    private bool encryptData = false;
    private string codeWord = "xianxian";

    public FileDataHandler(string _dataDirPath, string _dataFileName,bool _encryptData)
    {
        dataDirPath = _dataDirPath;
        dataFileName = _dataFileName;
        encryptData = _encryptData;
    }
    //把数据转化为JSON格式，通过文件流进文件保存
    public void Save(GameData _data)
    {
        //构建完整路径
        string fullPath = Path.Combine(dataDirPath, dataFileName);
        //Debug.Log(fullPath);

        try 
        {
            //Directory.CreateDirectory：创建指定的目录路径
            //Path.GetDirectoryName：获取完整路径中的目录部分
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
            //将数据转换为JSON格式
            //true：表示是否格式化输出，设置为true则输出的JSON字符串会包含缩进和换行符，便于阅读；
            //设置为false则输出的JSON字符串会是紧凑格式，不包含任何空白字符。
            string dataToStore = JsonUtility.ToJson(_data,true);
            if (encryptData)
                dataToStore = EncryptDecrypt(dataToStore);
            //使用FileStream和StreamWriter写入文件
            //using语句：确保在代码块执行完毕后自动释放资源
            //FileStream：用于创建或打开文件
            //StreamWriter：用于将字符写入文件
            using (FileStream stream = new FileStream(fullPath,FileMode.Create))
            {
                using(StreamWriter writer = new StreamWriter(stream))
                {
                    writer.Write(dataToStore);
                }
            }
        }
        catch (Exception e)
        {
            Debug.LogError("尝试存储文件出现错误： " + fullPath + "\n" +e);
        }
    }

    public GameData Load()
    {
        string fullPath = Path.Combine(dataDirPath, dataFileName);
        GameData loadData = null;
        if(File.Exists(fullPath))
        {
            try
            {
                string dataToLoad = "";
                using (FileStream stream = new FileStream(fullPath, FileMode.Open))
                {
                    using (StreamReader reader = new StreamReader(stream))
                    {
                        dataToLoad = reader.ReadToEnd();
                    }
                }
                if (encryptData)
                    dataToLoad = EncryptDecrypt(dataToLoad);
                loadData = JsonUtility.FromJson<GameData>(dataToLoad);

            }
            catch (Exception e)
            {
                Debug.LogError("尝试读取文件出现错误： " + fullPath + "\n" + e);
            }
        }
        return loadData;
    }

    public void Delete()
    {
        string fullPath = Path.Combine(dataDirPath, dataFileName);

        if(File.Exists(fullPath))
            File.Delete(fullPath);
    }
    //明文^密钥 -> 密文
    //密文^密钥 -> 明文
    private string EncryptDecrypt(string _data)
    {
        string modifiedData = "";

        for (int i = 0; i < _data.Length; i++)
        {
            modifiedData += (char)(_data[i] ^ codeWord[i % codeWord.Length]);
        }
        return modifiedData;
    }
}
