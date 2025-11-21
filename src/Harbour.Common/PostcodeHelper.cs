namespace Harbour.Common
{
    public static class PostcodeHelper
    {
        public static string Area(string postcode)
        {
            if (postcode == null) return "";
            postcode = postcode.Trim().ToUpper();
            string a = "";
            for (int i = 0; i < postcode.Length; i++)
            {
                if (char.IsLetter(postcode[i])) a += postcode[i];
                else break;
            }
            return a;
        }
    }
}
