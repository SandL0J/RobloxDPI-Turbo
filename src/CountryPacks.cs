using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace RobloxDPITurbo
{
    public sealed class CountryPack
    {
        public string Id { get; set; }
        public string Code { get; set; }
        public string NameTr { get; set; }
        public string NameEn { get; set; }
        public string FilePath { get; set; }
        public int DomainCount { get; set; }

        public string GetDisplayName(string lang)
        {
            string label = (lang == "en" && !string.IsNullOrEmpty(NameEn)) ? NameEn : NameTr;
            if (string.IsNullOrEmpty(label))
            {
                label = Id;
            }
            if (!string.IsNullOrEmpty(Code))
            {
                return "[" + Code + "] " + label + " (" + DomainCount.ToString() + ")";
            }
            return label + " (" + DomainCount.ToString() + ")";
        }

        public override string ToString()
        {
            return GetDisplayName(L.CurrentLanguage);
        }
    }

    public static class CountryPacks
    {
        public static string GetCountriesDirectory(string baseDirectory)
        {
            return Path.Combine(Path.Combine(baseDirectory, "lists"), "countries");
        }

        public static List<CountryPack> DiscoverAll(string baseDirectory)
        {
            List<CountryPack> result = new List<CountryPack>();
            try
            {
                string dir = GetCountriesDirectory(baseDirectory);
                if (!Directory.Exists(dir))
                {
                    return result;
                }

                string[] files = Directory.GetFiles(dir, "*.txt", SearchOption.TopDirectoryOnly);
                Array.Sort(files, StringComparer.OrdinalIgnoreCase);

                for (int i = 0; i < files.Length; i++)
                {
                    CountryPack pack = ParsePackFile(files[i]);
                    if (pack != null)
                    {
                        result.Add(pack);
                    }
                }

                // Keep Turkey (TR) packs at the top by default, then alphabetical by code/name
                result.Sort(delegate(CountryPack a, CountryPack b)
                {
                    bool aTr = string.Equals(a.Code, "TR", StringComparison.OrdinalIgnoreCase);
                    bool bTr = string.Equals(b.Code, "TR", StringComparison.OrdinalIgnoreCase);
                    if (aTr != bTr)
                    {
                        return aTr ? -1 : 1;
                    }
                    int cmpCode = string.Compare(a.Code ?? "", b.Code ?? "", StringComparison.OrdinalIgnoreCase);
                    if (cmpCode != 0)
                    {
                        return cmpCode;
                    }
                    return string.Compare(a.Id ?? "", b.Id ?? "", StringComparison.OrdinalIgnoreCase);
                });
            }
            catch
            {
                // Ignore directory read errors
            }
            return result;
        }

        private static CountryPack ParsePackFile(string filePath)
        {
            try
            {
                string fileNameNoExt = Path.GetFileNameWithoutExtension(filePath);
                string id = fileNameNoExt;
                string code = "";
                string nameTr = "";
                string nameEn = "";
                int count = 0;

                string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i].Trim();
                    if (line.Length == 0)
                    {
                        continue;
                    }

                    if (line.StartsWith("#"))
                    {
                        string meta = line.Substring(1).Trim();
                        if (meta.StartsWith("@id:", StringComparison.OrdinalIgnoreCase))
                        {
                            id = meta.Substring(4).Trim();
                        }
                        else if (meta.StartsWith("@code:", StringComparison.OrdinalIgnoreCase))
                        {
                            code = meta.Substring(6).Trim().ToUpperInvariant();
                        }
                        else if (meta.StartsWith("@name_tr:", StringComparison.OrdinalIgnoreCase))
                        {
                            nameTr = meta.Substring(9).Trim();
                        }
                        else if (meta.StartsWith("@name_en:", StringComparison.OrdinalIgnoreCase))
                        {
                            nameEn = meta.Substring(9).Trim();
                        }
                        continue;
                    }

                    count++;
                }

                if (string.IsNullOrEmpty(nameTr))
                {
                    nameTr = fileNameNoExt.Replace('_', ' ');
                }
                if (string.IsNullOrEmpty(nameEn))
                {
                    nameEn = nameTr;
                }
                if (string.IsNullOrEmpty(code) && fileNameNoExt.Length >= 2)
                {
                    int sep = fileNameNoExt.IndexOf('_');
                    if (sep == 2)
                    {
                        code = fileNameNoExt.Substring(0, 2).ToUpperInvariant();
                    }
                }

                CountryPack pack = new CountryPack();
                pack.Id = id;
                pack.Code = code;
                pack.NameTr = nameTr;
                pack.NameEn = nameEn;
                pack.FilePath = filePath;
                pack.DomainCount = count;
                return pack;
            }
            catch
            {
                return null;
            }
        }
    }
}
