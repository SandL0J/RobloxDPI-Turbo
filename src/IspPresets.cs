using System;

namespace RobloxDPITurbo
{
    public sealed class IspPreset
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public DpiMode Mode { get; set; }
        public string DnsServer { get; set; }
        public bool UseDoH { get; set; }
        public string DoHUrl { get; set; }
        public bool BlockQuic { get; set; }
        public string DescriptionTr { get; set; }
        public string DescriptionEn { get; set; }

        public IspPreset()
        {
            Id = string.Empty;
            Name = string.Empty;
            Mode = DpiMode.ZeroStutterAutoTtl;
            DnsServer = "1.1.1.1";
            UseDoH = false;
            DoHUrl = "https://1.1.1.1/dns-query";
            BlockQuic = true;
            DescriptionTr = string.Empty;
            DescriptionEn = string.Empty;
        }

        public IspPreset(
            string id,
            string name,
            DpiMode mode,
            string dnsServer,
            bool useDoH,
            string doHUrl,
            bool blockQuic,
            string descriptionTr,
            string descriptionEn)
        {
            Id = id ?? string.Empty;
            Name = name ?? string.Empty;
            Mode = mode;
            DnsServer = dnsServer ?? "1.1.1.1";
            UseDoH = useDoH;
            DoHUrl = doHUrl ?? string.Empty;
            BlockQuic = blockQuic;
            DescriptionTr = descriptionTr ?? string.Empty;
            DescriptionEn = descriptionEn ?? string.Empty;
        }

        public string GetDescription(string lang)
        {
            if (!string.IsNullOrEmpty(lang) &&
                lang.StartsWith("en", StringComparison.OrdinalIgnoreCase))
            {
                return DescriptionEn;
            }
            return DescriptionTr;
        }

        public override string ToString()
        {
            return Name;
        }
    }

    public static class IspPresets
    {
        private static readonly IspPreset[] Presets = new IspPreset[]
        {
            new IspPreset(
                "superonline",
                "Superonline Fiber",
                DpiMode.SuperonlineBadSeq,
                "1.1.1.1",
                true,
                "https://1.1.1.1/dns-query",
                true,
                "Superonline Fiber DPI filtresi için BadSeq + Cloudflare DoH (1.1.1.1) + QUIC engelleme.",
                "BadSeq + Cloudflare DoH (1.1.1.1) + QUIC blocking tuned for Superonline Fiber DPI."),

            new IspPreset(
                "turktelekom",
                "Türk Telekom",
                DpiMode.ZeroStutterAutoTtl,
                "1.1.1.1",
                false,
                "https://1.1.1.1/dns-query",
                true,
                "Türk Telekom hatları için takılmasız Auto-TTL + Cloudflare DNS (1.1.1.1).",
                "Zero-stutter Auto-TTL + Cloudflare DNS (1.1.1.1) tuned for Türk Telekom lines."),

            new IspPreset(
                "turknet",
                "TurkNet",
                DpiMode.PureFragmentation,
                "1.1.1.1",
                false,
                "https://1.1.1.1/dns-query",
                true,
                "TurkNet için sahte paketsiz saf TLS parçalaması + Cloudflare DNS (1.1.1.1).",
                "Pure TLS fragmentation without fake packets + Cloudflare DNS (1.1.1.1) for TurkNet."),

            new IspPreset(
                "kablonet",
                "Kablonet",
                DpiMode.ZeroStutterAutoTtl,
                "208.67.222.222:5353",
                false,
                "https://1.1.1.1/dns-query",
                true,
                "Kablonet (Türksat) için Auto-TTL + OpenDNS 5353 portu (DNS yönlendirme koruması).",
                "Auto-TTL + OpenDNS port 5353 (DNS hijack protection) tuned for Kablonet (Türksat).")
        };

        public static IspPreset[] GetAll()
        {
            IspPreset[] copy = new IspPreset[Presets.Length];
            Array.Copy(Presets, copy, Presets.Length);
            return copy;
        }

        public static IspPreset FindById(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return null;
            }

            string trimmed = id.Trim();
            for (int i = 0; i < Presets.Length; i++)
            {
                if (string.Equals(Presets[i].Id, trimmed, StringComparison.OrdinalIgnoreCase))
                {
                    return Presets[i];
                }
            }

            return null;
        }
    }
}
