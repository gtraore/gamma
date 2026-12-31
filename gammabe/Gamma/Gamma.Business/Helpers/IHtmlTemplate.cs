using System.IO;

namespace Gamma.Business.Helpers
{
    public abstract class HtmlTemplate
    {
        protected string _templatePath;
        protected string _outputPath;
        protected string _htmlString;
        protected string _fileName;

        protected abstract void ReplaceHtmlVariables();
        public abstract byte[] GetData();
        public abstract string GetTemplateName();
        public abstract string GetTemplateFolder();

        /// <summary>
        /// Get the generated name of the file.
        /// </summary>
        /// <returns></returns>
        public abstract string GetGeneratedFileName();

        public void SetTemplatePath(string path)
        {
            _htmlString = File.ReadAllText($"{path}\\{GetTemplateFolder()}\\{GetTemplateName()}.html");
            _templatePath = $"{path}\\{GetTemplateFolder()}\\";
        }

        public void SetOutputPath(string path)
        {
            _outputPath = path;
        }
    }
}
