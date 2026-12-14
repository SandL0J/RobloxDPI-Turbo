using System;

namespace RobloxDPITurbo
{
    /// <summary>
    /// Zero-allocation IPv4 region classifier for Roblox AS22697 (128.116.0.0/16) UDMUX game servers.
    /// Expects IPv4 addresses in host byte order (A.B.C.D => (A &lt;&lt; 24) | (B &lt;&lt; 16) | (C &lt;&lt; 8) | D).
    /// </summary>
    public static class RegionBlocker
    {
        private const uint RobloxAs22697Prefix = 0x80740000u; // 128.116.0.0
        private const uint Prefix16Mask = 0xFFFF0000u;

        /// <summary>
        /// Returns true if the IPv4 address (host byte order) belongs to Roblox AS22697 (128.116.0.0/16).
        /// </summary>
        public static bool IsRobloxUdmuxIp(uint ipHostOrder)
        {
            return (ipHostOrder & Prefix16Mask) == RobloxAs22697Prefix;
        }

        /// <summary>
        /// Returns true if the IPv4 address (host byte order) belongs to a European Roblox AS22697 subnet
        /// (Frankfurt, Amsterdam, London, Warsaw, Paris).
        /// </summary>
        public static bool IsEuRobloxIp(uint ipHostOrder)
        {
            if ((ipHostOrder & Prefix16Mask) != RobloxAs22697Prefix)
            {
                return false;
            }

            byte thirdOctet = (byte)((ipHostOrder >> 8) & 0xFFu);
            switch (thirdOctet)
            {
                // Frankfurt (DE)
                case 5:
                case 44:
                case 123:
                // Amsterdam (NL)
                case 21:
                case 121:
                // London (UK)
                case 33:
                case 119:
                // Warsaw (PL)
                case 31:
                case 124:
                // Paris (FR)
                case 4:
                case 122:
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>
        /// Returns true if the IPv4 address (host byte order) belongs to Roblox AS22697 (128.116.0.0/16)
        /// and is outside the European subnets (Frankfurt, Amsterdam, London, Warsaw, Paris).
        /// Non-Roblox IPv4 addresses always return false.
        /// </summary>
        public static bool IsNonEuRobloxIp(uint ipHostOrder)
        {
            if ((ipHostOrder & Prefix16Mask) != RobloxAs22697Prefix)
            {
                return false;
            }

            return !IsEuRobloxIp(ipHostOrder);
        }
    }
}
