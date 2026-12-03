using System.Collections.Generic;
using System.Linq;

namespace ZapretControl.Model
{
    internal class YoutubeWS
    {
        private static readonly Dictionary<string, YoutubeWS> Modes = new();

        static YoutubeWS()
        {
            Modes.Add(Disabled, new(""));
            Modes.Add("ws-fake", new("--lua-desync=fake:blob=gz:tcp_seq=-10000:tcp_ack=-66000:ip_id=zero:repeats=5 --lua-desync=multidisorder:pos=1,midsld:ip_id=zero") { Extra = "--blob=gz:0x00000000" });
            Modes.Add("ws-disorder", new("--lua-desync=multidisorder:pos=1,midsld-1:ip_id=zero"));
            Modes.Add("ws-disorder2", new("--lua-desync=multidisorder:pos=1,sld+2,midsld+2,endhost-3:ip_id=zero"));
        }

        public YoutubeWS(string actions)
        {
            Actions = actions;
        }

        public static string Disabled => "disabled";
        public static List<string> Keys => Modes.Keys.ToList();
        public string Actions { get; set; }
        public string Extra { get; set; }

        public static (string Options, string Profile) GetArguments(string mode)
        {
            if (string.IsNullOrEmpty(mode) || mode == Disabled) { return ("", ""); }
            if (!Modes.TryGetValue(mode, out var M)) { return ("", ""); }

            var options = "--wf-tcp-empty=1 --ipcache-hostname=1 --lua-init=@\".\\lua\\wssize-compensate.lua\" --lua-init=@\".\\lua\\wssize-retry.lua\"";
            if (M.Extra.Length > 0) { options += $" {M.Extra}"; }

            var profile = $"--name=GooglevideoWS --filter-tcp=443 --hostlist-domains=googlevideo.com --payload=all --in-range=-s1 --lua-desync=wssize_first_retry --lua-desync=wssize_compensate --in-range=x --lua-desync=wssize:wsize=1:scale=1 --payload=tls_client_hello {M.Actions} --new";
            return (options, profile);
        }
    }
}