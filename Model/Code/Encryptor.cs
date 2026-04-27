using System.Text;
using System.Security.Cryptography;
using System;

namespace Model.Code
{
    public class Encryptor
    {
        public static string MD5Hash(string text)
        {
            MD5 md5 = new MD5CryptoServiceProvider();

            //compute hash from the bytes of text
            md5.ComputeHash(ASCIIEncoding.ASCII.GetBytes(text));

            //get hash result after compute it
            byte[] result = md5.Hash;

            StringBuilder strBuilder = new StringBuilder();
            for (int i = 0; i < result.Length; i++)
            {
                //change it into 2 hexadecimal digits
                //for each byte
                strBuilder.Append(result[i].ToString("x2"));
            }

            return strBuilder.ToString();
        }
        public static string EncryptB10(string inputStr)
        {
            int len = inputStr.Length;
            int sum = 10;
            char[] encryptedChars = new char[len];
            for (int i = 0; i < len; i++)
            {
                encryptedChars[i] = (char)((int)inputStr[i] + sum);
            }
            char[] newNameStr = new char[len];
            for (int i = 0; i < len; i++)
            { // reverse the name
                newNameStr[i] = encryptedChars[len - 1 - i];
            }
            for (int i = 0; i < len; i++)
            { // reverse the name
                encryptedChars[i] = newNameStr[i];
            }
            return String.Intern(new String(encryptedChars));
        }
        public static string DecryptB10(string inputStr)
        {
            int len = inputStr.Length;
            char[] decryptedChars = new char[len];
            for (int i = 0; i < len; i++)
            {
                decryptedChars[i] = (char)((int)inputStr[i] - 10);
            }
            char[] newNameStr = new char[len];
            for (int i = 0; i < len; i++)
            { // reverse the name
                newNameStr[i] = decryptedChars[len - 1 - i];
            }
            for (int i = 0; i < len; i++)
            { // reverse the name
                decryptedChars[i] = newNameStr[i];
            }
            return String.Intern(new String(decryptedChars));
        }
        public static string EncryptB1(string inputStr)
        {
            try
            {
                int len = inputStr.Length;
                int sum = 1;
                char[] encryptedChars = new char[len];
                for (int i = 0; i < len; i++)
                {
                    encryptedChars[i] = (char)((int)inputStr[i] + sum);
                }
                char[] newNameStr = new char[len];
                for (int i = 0; i < len; i++)
                { // reverse the name
                    newNameStr[i] = encryptedChars[len - 1 - i];
                }
                for (int i = 0; i < len; i++)
                { // reverse the name
                    encryptedChars[i] = newNameStr[i];
                }
                return String.Intern(new String(encryptedChars));
            }
            catch { return "EncryptB1-Error"; }
        }
        public static string DecryptB1(string inputStr)
        {
            int len = inputStr.Length;
            int sum = 1;
            char[] decryptedChars = new char[len];
            for (int i = 0; i < len; i++)
            {
                decryptedChars[i] = (char)((int)inputStr[i] - sum);
            }
            char[] newNameStr = new char[len];
            for (int i = 0; i < len; i++)
            { // reverse the name
                newNameStr[i] = decryptedChars[len - 1 - i];
            }
            for (int i = 0; i < len; i++)
            { // reverse the name
                decryptedChars[i] = newNameStr[i];
            }
            return String.Intern(new String(decryptedChars));
        }

        public static string RandomString(int size, bool lowerCase)
        {
            StringBuilder builder = new StringBuilder();
            Random random = new Random();
            char ch;
            for (int i = 0; i < size; i++)
            {
                ch = Convert.ToChar(Convert.ToInt32(Math.Floor(26 * random.NextDouble() + 65)));
                builder.Append(ch);
            }
            if (lowerCase)
                return builder.ToString().ToLower();
            return builder.ToString();
        }
        public static string EncryptB20(string inputStr, int phut)
        {
            string pathEncrypt = Encryptor.EncryptB10(inputStr);
            string randoms = Encryptor.RandomString(phut, true);
            return  randoms + "$$" + pathEncrypt;
        }
        public static Model.View.IntStr DecryptB20(string inputStr)
        {
            int timeout = 0;
            string Path = "";
            int vitri = inputStr.IndexOf("$$");
            try
            {
                string temp1 = inputStr.Substring(0, vitri);
                timeout = temp1.Length * 60;
                Path = inputStr.Substring(vitri + 2, inputStr.Length - vitri - 2);
            }
            catch { }
            Model.View.IntStr kq = new Model.View.IntStr(Path,timeout);
            return kq;
        }
    }
}