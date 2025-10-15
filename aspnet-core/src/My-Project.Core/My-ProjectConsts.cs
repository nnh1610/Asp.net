using My-Project.Debugging;

namespace My-Project
{
    public class My-ProjectConsts
    {
        public const string LocalizationSourceName = "My-Project";

        public const string ConnectionStringName = "Default";

        public const bool MultiTenancyEnabled = true;


        /// <summary>
        /// Default pass phrase for SimpleStringCipher decrypt/encrypt operations
        /// </summary>
        public static readonly string DefaultPassPhrase =
            DebugHelper.IsDebug ? "gsKxGZ012HLL3MI5" : "acf89359de8c42818e11f86cbd015a01";
    }
}
